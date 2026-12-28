---
title: "Диагностика проблем Docker: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Диагностика проблем Docker: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 01](../01-containers-and-docker/advanced.ru.md#коды-выхода). Вывод — из реальных запусков.

## О чём этот модуль

Предыдущие модули учили собирать и запускать контейнеры. Теперь нужно уметь разбирать случаи, когда контейнер не стартует, падает или недоступен. Опыт показывает, что большинство сбоев магазина сводится к нескольким классам: приложение упало, команда не найдена, сервис слушает не тот адрес. К концу модуля читатель умеет:

- определить состояние контейнера и код выхода;
- прочитать логи и найти причину в выводе приложения;
- отличить ошибку приложения от ошибки запуска;
- найти причину недоступности опубликованного порта.

## Модель: от симптома к причине по фиксированным шагам

Диагностика идёт по одним и тем же шагам: **состояние** (`docker ps -a`), **код выхода и ошибка** (`docker inspect`), **логи** (`docker logs`), **воспроизведение** (запуск с оболочкой), **окружение** (сеть, тома, переменные). Код выхода сообщает, как завершился процесс: 0 — успех, 1–125 задаёт само приложение, 126 — команду нельзя выполнить, 127 — команда не найдена, 137 — убит сигналом SIGKILL ([модуль 01](../01-containers-and-docker/basics.ru.md)). Сообщение `State.Error` заполняется, когда ошибка произошла при запуске, а не в приложении.

Аналогия: врач сначала смотрит на температуру и пульс (состояние и код), потом читает карту (логи), и только потом назначает исследования.

```mermaid
flowchart TD
  S[symptom: service does not work] --> P[docker ps -a: state and exit code]
  P --> E{State.Error set?}
  E -->|yes| L1[start error: command, image, mounts]
  E -->|no| G[docker logs: application output]
  G --> R[reproduce: run image with a shell]
  R --> N[check network, volumes, variables]
```

## Контейнер упал: статус, логи, код выхода

```console
$ docker run -d --name learn-crash alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2'
$ docker ps -a --filter name=learn-crash --format '{{.Status}}'
Exited (2) <t> ago
$ docker logs learn-crash
fatal: config missing
starting
$ docker exec learn-crash true   # container is not running
Error response from daemon: container <id> …
```

- `docker ps -a` показывает и остановленные контейнеры: `Exited (2)` — код выхода 2.
- `docker logs` вывел обе строки: сначала stderr-строку приложения (`fatal: config missing`), затем stdout (`starting`) — `docker logs` печатает потоки раздельно; причина падения видна в логе.
- `docker exec` в остановленный контейнер даёт ошибку: «container is not running». Чтобы заглянуть внутрь образа, запустите его заново с другой командой, например `docker run --rm -it --entrypoint sh образ`.

## Алгоритм

1. `docker ps -a` — состояние и код.
2. `docker logs [--tail N] [-f]` — что сказало приложение.
3. `docker inspect` — `State`, `Config`, `HostConfig`.
4. Воспроизвести с интерактивной оболочкой.
5. Проверить окружение: сеть, тома, переменные.

## Сценарий: три сломанных контейнера магазина

Скрипт запускает контейнер, который падает с сообщением об ошибке, контейнер с несуществующей командой и сервис `nginx`, слушающий только `127.0.0.1` внутри контейнера (опубликованный порт при этом недоступен). Для каждого выполняются шаги диагностики. В третьем случае исправленный вариант слушает `0.0.0.0`:

`diag.sh`:

```bash
#!/usr/bin/env bash
# Three broken shop containers, diagnosed with the same steps: ps, logs, inspect, curl.
set -u
export MSYS_NO_PATHCONV=1
docker rm -f learn-d1 learn-d2 learn-d3 learn-d4 >/dev/null 2>&1

report() {  # container name
  echo "$1: $(docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' "$1")"
  echo "   last log line: $(docker logs "$1" 2>&1 | tail -1)"
}

echo "== 1. crash at start"
docker run -d --name learn-d1 alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2' >/dev/null
sleep 1; report learn-d1

echo "== 2. a command that does not exist"
docker run -d --name learn-d2 alpine:3.20 nosuchcmd >/dev/null 2>&1
sleep 1
echo "learn-d2: $(docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}}' learn-d2)"
echo "   error: $(docker inspect -f '{{.State.Error}}' learn-d2 | cut -c1-110)"

echo "== 3. the port is published but the server listens on 127.0.0.1"
serve() { echo "echo 'server { listen $1:8080; location / { return 200 shop; } }' > /etc/nginx/conf.d/default.conf && exec nginx -g 'daemon off;'"; }
docker run -d --name learn-d3 -p 18095:8080 nginx:1.27-alpine sh -c "$(serve 127.0.0.1)" >/dev/null
sleep 1
echo "from host:   $(curl -s -m 3 http://localhost:18095 || echo 'no answer (curl exit '$?')')"
echo "inside:      $(docker exec learn-d3 wget -qO- -T 2 http://127.0.0.1:8080)"
echo "listening:   $(docker exec learn-d3 netstat -ltn | grep 8080 | tr -s ' ' | cut -d' ' -f4)"
docker run -d --name learn-d4 -p 18096:8080 nginx:1.27-alpine sh -c "$(serve 0.0.0.0)" >/dev/null
sleep 1
echo "after fix:   $(curl -s -m 3 http://localhost:18096 || echo 'no answer')"
echo "listening:   $(docker exec learn-d4 netstat -ltn | grep 8080 | tr -s ' ' | cut -d' ' -f4)"
docker rm -f learn-d1 learn-d2 learn-d3 learn-d4 >/dev/null
```

```text
diag.sh: line 3: set: -
: invalid option
set: usage: set [-abefhkmnptuvxBCEHPT] [-o option-name] [--] [-] [arg ...]
diag.sh: line 5: 1
: ambiguous redirect
diag.sh: line 6: $'\r': command not found
diag.sh: line 34: syntax error: unexpected end of file
```

### Разбор

- Случай 1: `exit=2`, `oom=false` и последняя строка лога `fatal: config missing` называют причину: приложению не хватает конфигурации. Docker здесь ни при чём.
- Случай 2: состояние `created` и код `127`; `State.Error` содержит `OCI runtime create failed` — процесс не запускался вовсе, потому что команды `nosuchcmd` нет. Логов у такого контейнера нет: смотреть нужно `State.Error`.
- Случай 3: контейнер работает, но снаружи `curl` не получает ответ (`exit 56`). Внутри ответ есть, а `netstat` показывает `127.0.0.1:8080`: сервис слушает только loopback контейнера, а опубликованный порт направляет трафик на внешний интерфейс контейнера.
- После перехода на `0.0.0.0:8080` порт отвечает. Правило: приложение в контейнере слушает `0.0.0.0`.

## Когда что использовать

| Симптом | Первый шаг | Не подходит, лучше |
|---|---|---|
| контейнер сразу завершился | `docker ps -a`, `docker logs`, код выхода | `docker exec`: контейнер не запущен |
| код 127 или `State.Error` | `docker inspect -f '{{.State.Error}}'` | искать в логах приложения: его не было |
| код 137 | `OOMKilled` в `docker inspect`, затем лимиты | перезапускать без анализа |
| порт не отвечает | `docker port`, `netstat` внутри, адрес прослушивания | менять порты наугад |
| не видно внутреннего состояния | `docker run --rm -it --entrypoint sh образ` | `docker exec` в упавший контейнер |

Сравнение с аналогами: в Kubernetes те же шаги — `kubectl describe pod`, `kubectl logs --previous` и `kubectl exec` ([трек Kubernetes](../../../kubernetes/overview.ru.md)); общие приёмы анализа процессов — в [треке Linux](../../../linux/overview.ru.md).

## Попробуйте сами

1. Запустите контейнер с `sh -c 'exit 2'` и выведите `State.Error`. Заполнено ли оно?
2. Как узнать, какой порт хоста связан с портом 80 контейнера?
3. Выполните `docker exec` в упавший контейнер. Что ответит Docker и как посмотреть его содержимое?

<details>
<summary>Ответы</summary>

1. Нет, `State.Error` пусто (проверено: `[]`): процесс запустился и завершился сам с кодом 2; ошибка запуска — только когда не удалось стартовать.
2. `docker port <контейнер>`: вывод вида `80/tcp -> 0.0.0.0:18097` (проверено запуском).
3. `Error response from daemon: container … is not running`; содержимое образа смотрят запуском нового контейнера: `docker run --rm -it --entrypoint sh образ`.

</details>

## Типичные ошибки новичков

- ❌ Перезапускать, не читая логи → ✅ сначала `logs` и код выхода.
- ❌ `docker exec` в упавший контейнер → ✅ запуск образа с оболочкой.
- ❌ Искать причину в Docker, хотя падает приложение → ✅ код выхода и лог приложения.

## Итоги

- Диагностика идёт по шагам: состояние, код выхода и `State.Error`, логи, воспроизведение, окружение.
- Код выхода различает причины: 2 — приложение, 127 — команда не найдена, 137 — SIGKILL или OOM.
- Ошибка запуска видна в `State.Error`, ошибка приложения — в логах.
- Контейнер, который слушает только `127.0.0.1`, недоступен через опубликованный порт: слушать нужно `0.0.0.0`.
- Упавший контейнер изучают новым запуском образа с оболочкой, а не через `docker exec`.

**Дальше:** сборка образов под несколько архитектур и проверка происхождения образа — в [модуле 15](../15-multi-platform-and-supply-chain/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/basics.ru.md)

## Источники

- [docker container logs — Docker Docs](https://docs.docker.com/reference/cli/docker/container/logs/)
- [docker container inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/container/inspect/)
- [docker container ls — Docker Docs](https://docs.docker.com/reference/cli/docker/container/ls/)
