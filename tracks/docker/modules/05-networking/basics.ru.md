---
title: "Сети Docker: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Сети Docker: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 01](../01-containers-and-docker/basics.ru.md#публикация-портов). Вывод — из реальных запусков.

## О чём этот модуль

[Модуль 01](../01-containers-and-docker/basics.ru.md) публиковал порт контейнера на хосте. Но в магазине контейнеры общаются друг с другом: клиент обращается к API, API — к базе данных, а базу снаружи видеть не должны. К концу модуля читатель умеет:

- создать пользовательскую сеть и обратиться к контейнеру по имени;
- объяснить, почему в сети по умолчанию имён нет;
- разделить сервисы по сетям так, чтобы база была недоступна клиенту;
- понимать, что такое `localhost` внутри контейнера.

## Модель: виртуальные сети с собственным DNS

**Сеть типа bridge** — виртуальный коммутатор внутри хоста: контейнеры в одной сети видят друг друга, в разных — нет. В **пользовательской сети** Docker запускает встроенный **DNS** — службу имён, которая превращает имя контейнера в его адрес. IP-адрес контейнера меняется при каждом пересоздании, поэтому к контейнерам обращаются по именам. Контейнер можно подключить к нескольким сетям: он служит мостом между ними.

Аналогия: сеть — комната, в которой люди знают друг друга по именам. API стоит в двух комнатах сразу: в одной ему звонят клиенты, в другой он говорит с базой данных, а клиенты в комнату базы не заходят.

```mermaid
flowchart LR
  CL[client] --> FN[(learn-front)]
  FN --> API[learn-api]
  API --> BN[(learn-back)]
  BN --> DB[learn-db]
  CL -. no route .-> DB
```

## Пользовательская сеть и DNS по имени

```console
$ docker network create learn-net
<network id>
$ docker run -d --name learn-w1 --network learn-net nginx:1.27-alpine
<container id>
$ docker run --rm --network learn-net alpine:3.20 wget -qO- http://learn-w1 | head -4   # DNS by name
<!DOCTYPE html>
<html>
<head>
<title>Welcome to nginx!</title>
$ docker network ls --filter name=learn- --format '{{.Name}} {{.Driver}}'
learn-net bridge
```

Клиент обратился к `http://learn-w1` — имя контейнера разрешил встроенный DNS Docker. Порт 80 — порт самого контейнера: публиковать его на хосте не нужно.

## Сеть по умолчанию без DNS

```console
$ docker run -d --name learn-w2 nginx:1.27-alpine
$ docker run --rm alpine:3.20 wget -qO- -T 3 http://learn-w2
wget: bad address 'learn-w2'
```

В сети `bridge`, которую Docker создаёт сам и использует по умолчанию, имена контейнеров не разрешаются. Поэтому для связанных контейнеров всегда создавайте свою сеть.

## Без сети

```console
$ docker run --rm --network none alpine:3.20 ip -o addr | cut -d" " -f2,4
lo 127.0.0.1/8
lo ::1/128
```

В режиме `none` есть только loopback: ни внутренних, ни внешних соединений.

## Публикация портов

Чтобы открыть порт контейнера на хосте, используйте `-p хост:контейнер` (см. [модуль 01](../01-containers-and-docker/basics.ru.md#публикация-портов): `-p 18081:80`). Между контейнерами в одной сети публикация не нужна.

| Режим | Что даёт |
|---|---|
| пользовательская bridge-сеть | изоляция + DNS по именам |
| `bridge` по умолчанию | связь по IP, без DNS |
| `none` | нет сети |
| `host` | контейнер использует сетевой стек хоста (особенности Docker Desktop — в документации) |

## Сценарий: клиент, API и база в разных сетях

Скрипт создаёт сети `learn-front` и `learn-back`. API (`nginx`) подключён к обеим, «база» (тоже `nginx`, как заглушка) — только к `learn-back`. Функция `probe` запускает одноразовый контейнер в нужной сети и пробует открыть адрес:

`net.sh`:

```bash
#!/usr/bin/env bash
# Shop network: a client sees the api; only the api sees the database.
set -u
cleanup() { docker rm -f learn-api learn-db learn-plain >/dev/null 2>&1; docker network rm learn-front learn-back >/dev/null 2>&1; }
cleanup
docker network create learn-front >/dev/null
docker network create learn-back >/dev/null
docker run -d --name learn-api --network learn-front nginx:1.27-alpine >/dev/null
docker network connect learn-back learn-api
docker run -d --name learn-db --network learn-back nginx:1.27-alpine >/dev/null   # stands in for a database
sleep 2
probe() {  # $1 network, $2 target
  if docker run --rm --network "$1" alpine:3.20 wget -q -T 3 -O /dev/null "http://$2" 2>/tmp/err.txt
  then echo "from $1 to $2: reachable"
  else echo "from $1 to $2: $(head -1 /tmp/err.txt | sed 's/^wget: //')"; fi
}
probe learn-front learn-api
probe learn-front learn-db
probe learn-back learn-db
probe learn-front localhost
docker run -d --name learn-plain nginx:1.27-alpine >/dev/null
sleep 1
probe bridge learn-plain
echo "api networks: $(docker inspect -f '{{range $k,$v := .NetworkSettings.Networks}}{{$k}} {{end}}' learn-api)"
cleanup
```

```text
from learn-front to learn-api: reachable
from learn-front to learn-db: bad address 'learn-db'
from learn-back to learn-db: reachable
from learn-front to localhost: can't connect to remote host: Connection refused
from bridge to learn-plain: bad address 'learn-plain'
api networks: learn-back learn-front
```

### Разбор

- `learn-front → learn-api: reachable` — имя `learn-api` разрешено встроенным DNS пользовательской сети, публикация порта не нужна.
- `learn-front → learn-db: bad address` — базы нет в сети клиента, и её имя там неизвестно: изоляция работает без правил фаервола.
- `learn-back → learn-db: reachable` — в своей сети база видна.
- `localhost` из контейнера — это сам контейнер: порт 80 там никто не слушает, получен `Connection refused`.
- В сети `bridge` по умолчанию имя `learn-plain` не разрешается (`bad address`), поэтому для связанных контейнеров создают свою сеть.
- Строка `api networks` показывает, что API подключён к двум сетям.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сервисы, которые общаются между собой | пользовательская bridge-сеть | сеть по умолчанию: нет DNS |
| скрыть базу от внешней сети | отдельная сеть без `-p` | публикация порта БД на хосте |
| открыть сервис пользователю | `-p хост:контейнер` | прямой доступ по IP контейнера |
| полная изоляция | `--network none` | любая задача, которой нужна связь |
| несколько хостов | оверлейная сеть или Kubernetes | bridge: он действует в пределах одного хоста |

Сравнение с аналогами: в Docker Compose ([модуль 06](../06-compose/basics.ru.md)) сети создаются автоматически, а в Kubernetes адресацию по имени даёт Service ([трек Kubernetes](../../../kubernetes/overview.ru.md)).

## Попробуйте сами

1. Подключите базу ко второй сети командой `docker network connect learn-front learn-db` и повторите проверку из `learn-front`. Что изменится?
2. Запустите клиента с `--network none` и обратитесь к любому контейнеру по имени. Что получится?
3. Почему в сценарии для публикации API на хосте не нужен `-p`?

<details>
<summary>Ответы</summary>

1. База станет доступна из `learn-front` по имени (проверено запуском: `reachable`); изоляция исчезнет, поэтому такое подключение делают сознательно.
2. `bad address`: в сети `none` есть только loopback и нет DNS.
3. Клиент находится в той же сети, что и API: публикация нужна только для доступа с хоста или из внешней сети.

</details>

## Типичные ошибки новичков

- ❌ Обращаться к контейнеру по `localhost` из другого контейнера → ✅ по имени сервиса: `localhost` внутри контейнера — он сам.
- ❌ Публиковать порты базы данных наружу без нужды → ✅ оставьте её только во внутренней сети.
- ❌ Полагаться на IP контейнера → ✅ имя.
- ❌ Ждать DNS в сети по умолчанию → ✅ создайте сеть.

## Итоги

- В пользовательской bridge-сети контейнеры находят друг друга по имени через встроенный DNS; в сети по умолчанию имён нет.
- Контейнеры в разных сетях друг друга не видят: изоляция без правил фаервола.
- Один контейнер можно подключить к нескольким сетям и сделать мостом между ними.
- `localhost` внутри контейнера — сам контейнер.
- Порты публикуют только для доступа с хоста; между контейнерами одной сети публикация не нужна.

**Дальше:** несколько контейнеров, сетей и томов удобно описать одним файлом — в [модуле 06 о Compose](../06-compose/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [06 · Docker Compose](../06-compose/overview.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/basics.ru.md)

## Источники

- [Networking overview — Docker Docs](https://docs.docker.com/engine/network/)
- [Bridge network driver — Docker Docs](https://docs.docker.com/engine/network/drivers/bridge/)
- [Publishing ports — Docker Docs](https://docs.docker.com/engine/network/port-publishing/)
