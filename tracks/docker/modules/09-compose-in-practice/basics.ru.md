---
title: "Compose на практике: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Compose на практике: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 06](../06-compose/basics.ru.md). Вывод — из реального запуска (Docker Compose 5.3).

## О чём этот модуль

В [модуле 06](../06-compose/basics.ru.md) Compose запускал проект целиком, но порядок старта был слабым: `depends_on` ждёт только запуска контейнера, а не готовности сервиса. Клиент магазина, стартовавший раньше API, получит ошибку. К концу модуля читатель умеет:

- задать проверку здоровья (`healthcheck`) и дождаться состояния `healthy`;
- включать вспомогательные сервисы профилями и подставлять переменные;
- понимать приоритет значений `.env`, окружения оболочки и файла `compose.override.yaml`;
- проверить итоговую конфигурацию командой `docker compose config`.

## Модель: проект, который сам проверяет себя

**Проверка здоровья (healthcheck)** — команда, которую Docker периодически выполняет внутри контейнера: код 0 означает, что сервис работает. Состояние контейнера проходит путь `starting` → `healthy` (или `unhealthy`). Условие `service_healthy` в `depends_on` заставляет зависимый сервис ждать именно `healthy`. **Профиль (profile)** — метка сервиса: сервисы с профилем не запускаются по умолчанию. **Переменные** подставляются из окружения оболочки, затем из файла `.env`, затем берутся значения по умолчанию (`${GREETING:-hello}`). **Файл `compose.override.yaml`** автоматически накладывается на `compose.yaml`.

Аналогия: официант не подаёт блюдо, пока повар не скажет «готово»: «плита включена» (контейнер запущен) ещё ничего не значит.

```mermaid
flowchart TD
  U[docker compose up client] --> A[start api]
  A --> H{healthcheck passes?}
  H -->|starting| H
  H -->|healthy| C[start client]
  C --> X[client prints and exits]
  D[debug service: profile off] -.->|not started| U
```

## Проект с проверкой здоровья, переменными и профилем

```yaml
name: learn-prac
services:
  api:
    image: nginx:1.27-alpine
    ports:
      - "${API_PORT:-18090}:80"
    healthcheck:
      test: ["CMD", "wget", "-q", "-O", "/dev/null", "http://localhost/"]
      interval: 2s
      retries: 10
  client:
    image: alpine:3.20
    command: sh -c "wget -qO- http://api | head -1; echo GREETING=$$GREETING"
    environment:
      GREETING: ${GREETING:-hello}
    depends_on:
      api:
        condition: service_healthy
  debug:
    image: alpine:3.20
    command: sleep 300
    profiles: ["debug"]
```

- `api` — nginx с проверкой здоровья: `wget` по `localhost` каждые 2 с, до 10 попыток.
- `client` ждёт, пока `api` станет здоровым, затем печатает первую строку ответа и значение `GREETING`. `$$` — экранирование: Compose не подставляет переменную, а передаёт `$GREETING` оболочке контейнера.
- `debug` относится к профилю `debug` и по умолчанию не запускается.

Рядом лежат два файла:

```text
# .env
GREETING=from-env-file
```

```yaml
# compose.override.yaml
services:
  api:
    environment:
      MODE: dev
```

## Запуск и результаты

```console
$ docker compose config --services   # debug profile is off
api
client
$ docker compose --profile debug config --services
api
client
debug
$ docker compose up -d client   # starts api first, waits for healthy
$ docker compose ps -a --format '{{.Service}} {{.State}} {{.Health}}'
api running healthy
client exited
$ docker compose logs --no-log-prefix client
<!DOCTYPE html>
GREETING=from-env-file
$ docker compose config | grep -A1 environment   # .env and override merged
    environment:
      MODE: dev
    healthcheck:
--
    environment:
      GREETING: from-env-file
    image: alpine:3.20
$ GREETING=shell docker compose up -d --force-recreate client; logs
GREETING=shell
```

- Профиль `debug` выключен: `config --services` не показывает `debug`; с `--profile debug` он появляется.
- `up -d client` сначала запустил `api`, дождался статуса `healthy`, затем выполнил `client`; тот завершился (`exited`) — это команда-однократка.
- Значение `GREETING` пришло из `.env`; `compose.override.yaml` добавил `MODE: dev` в `api` (виден в `config`).
- Переменная окружения оболочки (`GREETING=shell`) перекрыла `.env`.

## Сценарий: клиент ждёт готовности API

Тот же проект с небольшим дополнением (`start_period: 3s` — льготный период в начале) проверен скриптом: он показывает состояние `api` сразу после запуска и после ожидания, вывод клиента и приоритет переменной оболочки над `.env`:

`health.sh`:

```bash
#!/usr/bin/env bash
# A client that waits for a healthy api, a profile that is off by default, and variable priority.
set -u
export MSYS_NO_PATHCONV=1
cd proj
docker compose down -v >/dev/null 2>&1
echo "services (default):      $(docker compose config --services | sort | tr '\n' ' ')"
echo "services (debug profile): $(docker compose --profile debug config --services | sort | tr '\n' ' ')"
docker compose up -d api >/dev/null 2>&1
echo "api right after up:      $(docker compose ps -a --format '{{.Service}} {{.Health}}' | head -1)"
docker compose up -d client >/dev/null 2>&1       # waits until api is healthy
echo "api after waiting:       $(docker compose ps -a --format '{{.Service}} {{.Health}}' | grep '^api')"
echo "client output:           $(docker compose logs --no-log-prefix client | tr '\n' ' ')"
GREETING=shell docker compose up -d --force-recreate client >/dev/null 2>&1
echo "client with shell var:   $(docker compose logs --no-log-prefix client | tr '\n' ' ')"
docker compose down -v >/dev/null 2>&1
```

```text
services (default):      api client 
services (debug profile): api client debug 
api right after up:      api starting
api after waiting:       api healthy
client output:           <!DOCTYPE html> GREETING=from-env-file 
client with shell var:   <!DOCTYPE html> GREETING=shell
```

### Разбор

- Профиль `debug` по умолчанию не входит в список сервисов; с `--profile debug` появляется.
- Сразу после `up -d api` состояние `starting`: проверка ещё не прошла.
- `up -d client` ждёт `service_healthy`, поэтому к моменту запуска клиента `api` уже `healthy` и клиент получает страницу (`<!DOCTYPE html>`).
- Значение `GREETING=from-env-file` взято из `.env`; при запуске с `GREETING=shell` переменная оболочки перекрывает `.env`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сервис должен дождаться готовности зависимости | `healthcheck` + `condition: service_healthy` | `depends_on` без условия |
| отладочные и редкие сервисы | `profiles` | отдельный файл на каждый случай |
| значения, зависящие от окружения | `.env`, переменные оболочки | вписывать значения в `compose.yaml` |
| локальные правки поверх общего файла | `compose.override.yaml` | правка общего файла в репозитории |
| повторные попытки соединения в приложении | логика повторов в коде | только ожидание готовности: сервис может упасть позже |

Сравнение с аналогами: в Kubernetes ту же роль играют пробы готовности и живости ([трек Kubernetes](../../../kubernetes/overview.ru.md)); в Compose проверка действует только при старте и в `ps`, перезапуск нездорового контейнера она не выполняет.

## Попробуйте сами

1. Запустите `API_PORT=18091 docker compose --profile debug up -d`. Какие сервисы и порты получите?
2. Выполните `docker compose up -d debug` без `--profile`. Запустится ли сервис с профилем?
3. Зачем в `command` написано `$$GREETING`, а не `$GREETING`?

<details>
<summary>Ответы</summary>

1. `api` с портом `18091->80`, `client` (он выполняется и завершается) и `debug` (работает): проверено запуском.
2. Да: если сервис с профилем назван в команде явно, Compose включает его профиль (проверено запуском).
3. Одиночный `$` подставил бы Compose при разборе файла из своего окружения; `$$` передаёт `$GREETING` в оболочку контейнера, где переменная задана в `environment`.

</details>

## Типичные ошибки новичков

- ❌ `depends_on` без условия при зависимости от готовности → ✅ `service_healthy`.
- ❌ Одиночный `$` в `command` → ✅ `$$`, если подстановка нужна внутри контейнера.
- ❌ Ожидать, что `.env` перекроет переменную оболочки → ✅ приоритет у оболочки.

## Итоги

- `healthcheck` показывает, что сервис готов, а не просто запущен; состояния — `starting`, `healthy`, `unhealthy`.
- `depends_on` с `service_healthy` ждёт готовности, без условия — только запуска.
- Профили оставляют вспомогательные сервисы выключенными по умолчанию.
- Значение переменной берётся из оболочки, затем из `.env`, затем из значения по умолчанию.
- `compose.override.yaml` накладывается автоматически; итог виден в `docker compose config`.

**Дальше:** как ограничить ресурсы контейнера, настроить перезапуск и логи — в [модуле 10](../10-runtime-configuration/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [06 · Docker Compose](../06-compose/advanced.ru.md)

## Источники

- [Environment variables precedence — Docker Docs](https://docs.docker.com/compose/how-tos/environment-variables/envvars-precedence/)
- [Control startup order — Docker Docs](https://docs.docker.com/compose/how-tos/startup-order/)
- [Profiles — Docker Docs](https://docs.docker.com/compose/how-tos/profiles/)
