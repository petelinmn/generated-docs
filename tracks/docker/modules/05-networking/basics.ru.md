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
updated: 2026-12-03
---

# Сети Docker: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-containers-and-docker/basics.ru.md#публикация-портов). Вывод — из реальных запусков.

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

## Типичные ошибки новичков

- ❌ Обращаться к контейнеру по `localhost` из другого контейнера → ✅ по имени сервиса: `localhost` внутри контейнера — он сам.
- ❌ Публиковать порты базы данных наружу без нужды → ✅ оставьте её только во внутренней сети.
- ❌ Полагаться на IP контейнера → ✅ имя.
- ❌ Ждать DNS в сети по умолчанию → ✅ создайте сеть.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [06 · Docker Compose](../06-compose/overview.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/basics.ru.md)

## Источники

- [Networking overview — Docker Docs](https://docs.docker.com/engine/network/)
- [Bridge network driver — Docker Docs](https://docs.docker.com/engine/network/drivers/bridge/)
- [Publishing ports — Docker Docs](https://docs.docker.com/engine/network/port-publishing/)
