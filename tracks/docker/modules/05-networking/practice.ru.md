---
title: "Практикум: сети"
lang: ru
track: docker
kind: module
doc: practice
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Практикум: сети

🌐 **Русский** · [English](practice.en.md)

Пользовательские сети, DNS по именам, изоляция, несколько сетей, алиасы и публикация портов. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Порты 18084 и 18085 должны быть свободны.

```bash
docker pull -q alpine:3.20
docker pull -q nginx:1.27-alpine
```

```text
docker.io/library/alpine:3.20
docker.io/library/nginx:1.27-alpine
```

## Часть 1. Своя сеть и DNS по имени

```bash
docker network create learn-net
docker run -d --name learn-w1 --network learn-net nginx:1.27-alpine
sleep 1
docker run --rm --network learn-net alpine:3.20 wget -qO- http://learn-w1 | head -4      # found by container name
docker network ls --filter name=learn-net --format '{{.Name}} {{.Driver}}'
```

```text
<id>
<id>
<!DOCTYPE html>
<html>
<head>
<title>Welcome to nginx!</title>
learn-net bridge
```

**Проверка:** в ответе начало приветственной страницы nginx.

## Часть 2. В сети по умолчанию DNS по имени нет

```bash
docker run -d --name learn-w2 nginx:1.27-alpine                              # the default bridge network
docker run --rm alpine:3.20 wget -qO- -T 3 http://learn-w2                    # expect: bad address
docker inspect -f '{{.NetworkSettings.Networks.bridge.IPAddress}}' learn-w2   # by address it is reachable
```

```text
<id>
wget: bad address 'learn-w2'
172.17.0.2
```

## Часть 3. Алиасы

```bash
docker run -d --name learn-w3 --network learn-net --network-alias web nginx:1.27-alpine
docker run -d --name learn-w4 --network learn-net --network-alias web nginx:1.27-alpine
sleep 1
docker run --rm --network learn-net alpine:3.20 nslookup web 127.0.0.11 | grep -c '^Address: 172'   # one name, two addresses
```

```text
<id>
<id>
2
```

## Часть 4. Несколько сетей: изоляция базы

`learn-api` подключён к обеим сетям, «база» — только к внутренней.

```bash
docker network create learn-front
docker network create learn-back
docker run -d --name learn-api --network learn-front nginx:1.27-alpine
docker network connect learn-back learn-api
docker run -d --name learn-db --network learn-back nginx:1.27-alpine
sleep 1
docker run --rm --network learn-front alpine:3.20 wget -q -T 3 -O /dev/null http://learn-api && echo "front -> api: ok"
docker run --rm --network learn-front alpine:3.20 wget -q -T 3 -O /dev/null http://learn-db || echo "front -> db: no"
docker run --rm --network learn-back alpine:3.20 wget -q -T 3 -O /dev/null http://learn-db && echo "back -> db: ok"
docker inspect -f '{{range $k,$v := .NetworkSettings.Networks}}{{$k}} {{end}}' learn-api
```

```text
<id>
<id>
<id>
<id>
front -> api: ok
wget: bad address 'learn-db'
front -> db: no
back -> db: ok
learn-back learn-front
```

## Часть 5. Привязка порта к интерфейсу

```bash
docker run -d --name learn-local -p 127.0.0.1:18084:80 nginx:1.27-alpine     # reachable from this machine only
docker run -d --name learn-all -p 18085:80 nginx:1.27-alpine                 # on all interfaces
docker port learn-local
docker port learn-all
sleep 1
curl -s -o /dev/null -w '%{http_code}\n' http://127.0.0.1:18084
```

```text
<id>
<id>
80/tcp -> 127.0.0.1:18084
80/tcp -> 0.0.0.0:18085
80/tcp -> [::]:18085
200
```

## Часть 6. Без сети

```bash
MSYS_NO_PATHCONV=1 docker run --rm --network none alpine:3.20 ip -o addr    # only the loopback interface
```

```text
1: lo    inet 127.0.0.1/8 scope host lo\       valid_lft forever preferred_lft forever
1: lo    inet6 ::1/128 scope host \       valid_lft forever preferred_lft forever
```

## Убрать за собой

```bash
docker rm -f learn-w1 learn-w2 learn-w3 learn-w4 learn-api learn-db learn-local learn-all
docker network rm learn-net learn-front learn-back
```

```text
learn-w1
learn-w2
learn-w3
learn-w4
learn-api
learn-db
learn-local
learn-all
learn-net
learn-front
learn-back
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
