---
title: "Docker Compose: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker Compose: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на модули [04](../04-volumes-and-data/basics.ru.md) и [05](../05-networking/basics.ru.md). Версия: Docker Compose 5.3. Вывод — из реального запуска; строки прогресса («Creating», «Starting») убраны, оставлены итоговые состояния.

## О чём этот модуль

В [модуле 04](../04-volumes-and-data/basics.ru.md) и [модуле 05](../05-networking/basics.ru.md) том, сети и контейнеры создавались отдельными длинными командами. Магазин состоит из нескольких сервисов, и повторять десяток команд при каждом запуске неудобно и ненадёжно. К концу модуля читатель умеет:

- описать приложение из нескольких контейнеров файлом `compose.yaml`;
- запустить, посмотреть, остановить и удалить весь проект одной командой;
- объяснить, какие сети, тома и имена Compose создаёт сам;
- отличать `down` от `down -v`.

## Модель: проект — это описание нужного состояния

**Docker Compose** читает файл `compose.yaml`, где перечислены **сервисы (services)** — контейнеры с их образом, портами и томами, а также общие **сети** и **тома**. Совокупность всего, что создано по одному файлу, называется **проектом (project)**; его имя становится префиксом имён. Файл декларативный: он описывает, что должно быть, а `docker compose up` приводит систему к этому состоянию. Для всех сервисов проекта создаётся общая сеть с DNS, поэтому сервисы находят друг друга по имени.

Аналогия: Compose — заказ на сервировку стола целиком по карточке: официанту не диктуют каждое блюдо заново, он сверяется с карточкой, а уборка тоже делается по ней.

```mermaid
flowchart TD
  F[compose.yaml] --> P[project learn-shop]
  P --> N[(network learn-shop_default)]
  P --> V[(volume learn-shop_pages)]
  P --> A[service api]
  P --> S[service seed]
  P --> C[service client]
  A --- N
  C --- N
  A --- V
  S --- V
```

## Файл compose.yaml

```yaml
name: learn-compose
services:
  web:
    image: nginx:1.27-alpine
    ports:
      - "18082:80"
    volumes:
      - data:/usr/share/nginx/html
    depends_on:
      - writer
  writer:
    image: alpine:3.20
    command: sh -c "echo 'hello from compose' > /data/index.html && sleep 300"
    volumes:
      - data:/data
volumes:
  data:
```

- `name` — имя проекта (иначе берётся имя папки).
- `web` использует образ `nginx`, публикует порт `18082` и подключает том `data` к папке со страницами.
- `writer` пишет страницу в тот же том и остаётся жить (`sleep 300`).
- `depends_on` запускает `writer` до `web`.

## Жизненный цикл проекта

```console
$ docker compose up -d
 Network learn-compose_default Created
 Volume learn-compose_data Created
 Container learn-compose-writer-1 Started
 Container learn-compose-web-1 Started
$ docker compose ps --format '{{.Service}} {{.State}}'
web running
writer running
$ curl -s http://localhost:18082
hello from compose
$ docker compose exec web ls /usr/share/nginx/html
50x.html
index.html
$ docker compose config --services
web
writer
$ docker compose down -v
 Container learn-compose-web-1 Removed
 Container learn-compose-writer-1 Removed
 Network learn-compose_default Removed
 Volume learn-compose_data Removed
$ docker ps -a --filter label=com.docker.compose.project=learn-compose -q | wc -l
0
```

- `up -d` создаёт сеть `learn-compose_default`, том `learn-compose_data` и контейнеры `learn-compose-<сервис>-1`.
- Страницу, записанную сервисом `writer`, отдаёт `web`: том общий.
- `down -v` удаляет контейнеры, сеть и (из-за `-v`) тома. Без `-v` тома остаются.

## Основные команды

| Команда | Что делает |
|---|---|
| `docker compose up -d` | создать и запустить проект в фоне |
| `docker compose ps` | сервисы проекта |
| `docker compose logs [сервис]` | логи |
| `docker compose exec сервис команда` | команда в работающем сервисе |
| `docker compose stop` / `start` | остановить / запустить без удаления |
| `docker compose down [-v]` | удалить контейнеры и сети (с `-v` и тома) |
| `docker compose config` | показать итоговую конфигурацию |

## Сценарий: проект магазина

Сервис `api` — веб-сервер, который отдаёт страницы из тома `pages`; `seed` один раз записывает в том страницу каталога и завершается; `client` — контейнер, из которого проверяют обращение по имени сервиса. Файл `compose.yaml`:

```yaml
name: learn-shop
services:
  api:
    image: nginx:1.27-alpine
    ports:
      - "18083:80"
    volumes:
      - pages:/usr/share/nginx/html
  seed:
    image: alpine:3.20
    command: ["sh", "-c", "echo 'catalog 3 items' > /pages/index.html"]
    volumes:
      - pages:/pages
  client:
    image: alpine:3.20
    command: sh -c "sleep 300"
    depends_on:
      - api
volumes:
  pages:
```

Скрипт запускает проект, проверяет доступ с хоста и по имени, затем выполняет `down` и `down -v`:

`up.sh`:

```bash
#!/usr/bin/env bash
# One file, one command: the shop project with a shared volume and a client that finds the api by service name.
set -u
export MSYS_NO_PATHCONV=1
cd proj
docker compose down -v >/dev/null 2>&1
docker compose up -d --quiet-pull >/dev/null 2>&1
sleep 3
echo "services: $(docker compose config --services | sort | tr '\n' ' ')"
docker compose ps --format '{{.Service}} {{.State}}' | sort
echo "from host:   $(curl -s http://localhost:18083)"
echo "by name:     $(docker compose exec -T client wget -qO- http://api)"
echo "volume:      $(docker volume ls --filter label=com.docker.compose.project=learn-shop --format '{{.Name}}')"
docker compose down >/dev/null 2>&1
echo "after down:  containers=$(docker ps -aq --filter label=com.docker.compose.project=learn-shop | wc -l | tr -d ' ') volume=$(docker volume ls -q --filter name=learn-shop_pages)"
docker compose down -v >/dev/null 2>&1
echo "after down -v: volume=[$(docker volume ls -q --filter name=learn-shop_pages)]"
```

```text
services: api client seed 
api running
client running
from host:   catalog 3 items
by name:     catalog 3 items
volume:      learn-shop_pages
after down:  containers=0 volume=learn-shop_pages
after down -v: volume=[]
```

### Разбор

- `services: api client seed` — `docker compose config --services` перечислил сервисы файла.
- `seed` отсутствует среди работающих: он выполнил команду и завершился; `api` и `client` работают.
- `from host: catalog 3 items` — страницу, записанную сервисом `seed`, отдаёт `api` через общий том и опубликованный порт 18083.
- `by name: catalog 3 items` — из `client` адрес `http://api` разрешается именем сервиса в сети проекта; публикация порта для этого не нужна.
- После `down` контейнеров нет, но том `learn-shop_pages` остался: данные не удаляются без явного `-v`. После `down -v` тома нет.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| среда разработки из нескольких сервисов | Compose | десяток команд `docker run` |
| тесты с зависимостями (БД, брокер) | Compose | общая БД разработчиков |
| небольшой сервер на одном хосте | Compose | много хостов: Kubernetes ([трек Kubernetes](../../../kubernetes/overview.ru.md)) |
| один контейнер | `docker run` | Compose: лишний файл |

Сравнение с аналогами: скрипт из `docker run` не отслеживает состояние и не умеет «привести к описанию»; Kubernetes решает ту же задачу для кластера, а Compose — для одного хоста. Практическое применение (проверки готовности, профили) — в [модуле 09](../09-compose-in-practice/basics.ru.md).

## Попробуйте сами

1. Запустите проект с `docker compose up -d --scale client=2`. Какие контейнеры появятся?
2. Запустите тот же файл с `docker compose -p learn-other up -d`. Как изменятся имена?
3. Уберите из `api` секцию `ports`. Перестанет ли работать обращение из `client`?

<details>
<summary>Ответы</summary>

1. `learn-shop-client-1` и `learn-shop-client-2` (проверено запуском) — два экземпляра сервиса; имена получают номера.
2. Префикс проекта меняется: `learn-other-api-1`, `learn-other-client-1`; сеть и том тоже получают префикс `learn-other_`, поэтому два проекта из одного файла не конфликтуют (кроме опубликованных портов хоста: второй проект с портом 18083 не стартует).
3. Нет: внутри сети проекта достаточно имени и порта контейнера (80); `ports` нужен только для доступа с хоста.

</details>

## Типичные ошибки новичков

- ❌ Использовать устаревшую команду `docker-compose` → ✅ `docker compose`.
- ❌ Ждать, что `depends_on` дождётся готовности базы → ✅ нужен `healthcheck` (см. продвинутый уровень).
- ❌ Забыть `-v` и удивляться, что данные остались → ✅ `down -v` удаляет тома.
- ❌ Обращаться между сервисами по `localhost` → ✅ по имени сервиса.

## Итоги

- `compose.yaml` описывает сервисы, сети и тома; `docker compose up -d` приводит систему к описанию.
- Имя проекта становится префиксом имён контейнеров, сети и тома.
- Сервисы проекта находят друг друга по имени в общей сети; порты публикуют только для доступа с хоста.
- `down` удаляет контейнеры и сети, а `down -v` ещё и тома.
- `depends_on` задаёт порядок запуска, но не ждёт готовности сервиса.

**Дальше:** как сделать образы меньше и сборку быстрее многоэтапными сборками — в [модуле 07](../07-multi-stage-and-buildkit/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [05 · Сети](../05-networking/basics.ru.md), [04 · Тома и данные](../04-volumes-and-data/basics.ru.md)

## Источники

- [Docker Compose overview — Docker Docs](https://docs.docker.com/compose/)
- [Compose file reference — Docker Docs](https://docs.docker.com/reference/compose-file/)
- [docker compose up — Docker Docs](https://docs.docker.com/reference/cli/docker/compose/up/)
