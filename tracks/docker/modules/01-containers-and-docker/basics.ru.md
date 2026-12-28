---
title: "Контейнеры и Docker: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Контейнеры и Docker: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Все команды выполнялись на Docker Engine 29.6 (Docker Desktop, WSL2). Контейнеры в примерах называются с префиксом `learn-`.

## О чём этот модуль

Приложение, которое работает на машине разработчика, часто не запускается на другой: не та версия языка, не хватает библиотеки, другой путь к файлам. Контейнер решает эту задачу: приложение запускается вместе со своим окружением в изолированном процессе. К концу модуля читатель умеет:

- объяснить, чем контейнер отличается от виртуальной машины и от образа;
- запускать контейнер на переднем плане и в фоне, проверять его состояние и останавливать;
- читать код завершения процесса и логи;
- опубликовать порт контейнера на хосте и проверить, что сервис отвечает.

Сквозной пример трека — веб-сервер интернет-магазина. В этом модуле его роль играет готовый образ `nginx`, дальше появятся свой образ, база данных и Compose. Предварительно полезно знать процессы и сигналы из [трека Linux](../../../linux/overview.ru.md).

## Модель: контейнер — это процесс

**Образ (image)** — неизменяемый шаблон: файловая система приложения и команда запуска. **Контейнер (container)** — запущенный по образу процесс, которому ядро показывает только его часть системы: свои процессы, свою файловую систему, своё имя хоста. Изоляцию обеспечивают механизмы ядра Linux (пространства имён — namespaces — и группы управления ресурсами — cgroups; подробнее в [модуле 12](../12-internals/basics.ru.md)), а не отдельная операционная система.

Аналогия: образ — рецепт и набор заготовок, контейнер — блюдо, приготовленное по нему. Из одного рецепта готовят много одинаковых блюд, и порча одного не меняет рецепт. Виртуальная машина в этой аналогии — отдельная кухня со своей плитой; контейнер — рабочее место на общей кухне.

```mermaid
flowchart TD
  I[image: nginx:1.27-alpine] -->|docker run| C[container: process with its own view]
  C --> N[namespaces: own PIDs, files, hostname]
  C --> G[cgroups: resource limits]
  N --> K[shared Linux kernel]
  G --> K
  K --> H[host or WSL2 VM]
```

## Первый запуск

```console
$ docker run --rm alpine:3.20 echo "hello from a container"
hello from a container
$ docker run --rm alpine:3.20 sh -c 'exit 3'; echo "exit code: $?"
exit code: 3
$ docker run --rm -e GREETING=hi alpine:3.20 sh -c 'echo $GREETING'
hi
```

- Образ (`alpine:3.20`) — шаблон; после него идёт команда, которая заменяет команду по умолчанию.
- Код выхода команды становится кодом выхода `docker run`.
- `-e ИМЯ=значение` передаёт переменную окружения; `--rm` удаляет контейнер после выхода.

## Что видит процесс внутри

```console
$ docker run --rm alpine:3.20 ps
PID USER TIME COMMAND
 1 root 0:00 ps
$ docker run --rm alpine:3.20 cat /etc/os-release | head -2
NAME="Alpine Linux"
ID=alpine
$ docker run --rm --hostname demo alpine:3.20 hostname
demo
# kernel is shared with the host:
Linux
```

Внутри виден только свой процесс (PID 1), своя файловая система (Alpine, а не ваша ОС) и своё имя хоста. Ядро при этом общее: `uname -s` печатает `Linux`, даже если Docker Desktop запущен на Windows (контейнеры работают в лёгкой Linux-VM на WSL2).

## Фоновые контейнеры и жизненный цикл

```console
$ docker run -d --name learn-sleep alpine:3.20 sleep 300
<container id>
$ docker ps --filter name=learn-sleep --format '{{.Names}} {{.Image}}'
learn-sleep alpine:3.20
$ docker exec learn-sleep echo "inside"
inside
$ docker inspect -f '{{.State.Status}}' learn-sleep
running
$ docker stop -t 1 learn-sleep
learn-sleep
$ docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-sleep
exited exit=137
$ docker rm learn-sleep
learn-sleep
$ docker ps -a --filter name=learn-sleep --format '{{.Names}}'   # empty
```

| Команда | Что делает |
|---|---|
| `docker run` | создаёт и запускает контейнер |
| `-d` | в фоне (detached) |
| `--name` | своё имя вместо случайного |
| `docker ps` / `ps -a` | работающие / все контейнеры |
| `docker exec` | запускает ещё одну команду в работающем контейнере |
| `docker logs` | выводит stdout и stderr главного процесса |
| `docker stop` | SIGTERM, через таймаут (по умолчанию 10 с) SIGKILL |
| `docker rm` | удаляет остановленный контейнер |

Код `137` = 128 + 9: процесс убит сигналом SIGKILL. `sleep` как PID 1 не обрабатывает SIGTERM, поэтому Docker дождался таймаута (здесь `-t 1`) и убил его. Подробнее — в [модуле 03](../03-dockerfile/advanced.ru.md).

## Публикация портов

```console
$ docker run -d --name learn-web -p 18081:80 nginx:1.27-alpine
<container id>
$ curl -s -o /dev/null -w '%{http_code}\n' http://localhost:18081
200
$ docker logs learn-web | tail -1  # last line, request log
<ip> - - [<time>] "GET / HTTP/1.1" 200 615 "-" "curl/8.19.0" "-"
```

`-p 18081:80` связывает порт 18081 хоста с портом 80 контейнера. Без `-p` порт доступен только изнутри сети Docker. Выбирайте свободные порты хоста.

## Сценарий: веб-сервер магазина

Скрипт запускает `nginx` в фоне, проверяет ответ, состояние, процесс с PID 1 и опубликованный порт, затем останавливает и удаляет контейнер. Образ скачан заранее (`docker pull nginx:1.27-alpine`), поэтому вывод не содержит строк загрузки:

`shop.sh`:

```bash
#!/usr/bin/env bash
# A web server for the shop: start, check, stop, inspect the exit code, clean up.
set -u
docker rm -f learn-shop >/dev/null 2>&1
docker run -d --name learn-shop -p 18081:80 nginx:1.27-alpine >/dev/null
sleep 2
echo "http: $(curl -s -o /dev/null -w '%{http_code}' http://localhost:18081)"
echo "state: $(docker inspect -f '{{.State.Status}}' learn-shop)"
echo "pid 1 inside: $(docker exec learn-shop sh -c 'cat /proc/1/comm')"
echo "host port: $(docker port learn-shop 80/tcp | head -1)"
docker stop learn-shop >/dev/null
echo "after stop: $(docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-shop)"
docker rm learn-shop >/dev/null
echo "left: [$(docker ps -aq --filter name=learn-shop)]"
```

```text
http: 200
state: running
pid 1 inside: nginx
host port: 0.0.0.0:18081
after stop: exited exit=0
left: []
```

### Разбор

- `http: 200` — сервис в контейнере отвечает на порту 18081 хоста: `-p 18081:80` связывает порт хоста с портом 80 контейнера.
- `pid 1 inside: nginx` — главный процесс контейнера имеет PID 1 в своём пространстве имён: контейнер живёт, пока жив этот процесс.
- `host port: 0.0.0.0:18081` — `docker port` показывает, куда опубликован порт 80.
- `after stop: exited exit=0` — `nginx` обработал SIGTERM и вышел с кодом 0; в разделе о фоновых контейнерах `sleep` не обрабатывал сигнал и получил SIGKILL (код 137).
- `left: []` — после `docker rm` контейнера не осталось; образ остаётся в локальном хранилище.

## Когда использовать контейнеры

Подходит: приложения и сервисы, которые нужно одинаково запускать на разных машинах; быстрые одноразовые окружения для тестов; несколько версий одной программы рядом. Не подходит, лучше взять другое: приложение с графическим интерфейсом или другим ядром (нужна виртуальная машина), данные, которые должны жить только внутри контейнера (нужны тома, [модуль 04](../04-volumes-and-data/basics.ru.md)), жёсткая изоляция недоверенного кода (ядро общее — нужна виртуальная машина или песочница).

| Критерий | Контейнер | Виртуальная машина | Процесс на хосте |
|---|---|---|---|
| ядро | общее с хостом | своё | общее |
| старт | доли секунды | десятки секунд | мгновенно |
| изоляция | средняя (namespaces) | сильная | почти нет |
| повторяемость окружения | высокая (образ) | высокая (образ диска) | низкая |
| размер | десятки мегабайт | гигабайты | — |

Оркестрация множества контейнеров на нескольких машинах — тема [Kubernetes](../../../kubernetes/overview.ru.md).

## Попробуйте сами

1. Запустите `docker run -d --name learn-t3 alpine:3.20 echo done` и посмотрите `docker ps -a`. Почему контейнера нет среди работающих?
2. Запустите два `nginx` с одним и тем же `-p 18081:80`. Что произойдёт со вторым?
3. Остановите контейнер `learn-shop` из сценария командой `docker kill` вместо `docker stop`. Чем отличается код выхода?

<details>
<summary>Ответы</summary>

1. Состояние `Exited (0)`: главный процесс `echo done` завершился, а контейнер живёт, пока жив его главный процесс.
2. Второй не стартует: `Bind for 0.0.0.0:18081 failed: port is already allocated`; контейнер остаётся в состоянии `Created`. Порт хоста принадлежит одному контейнеру.
3. `docker kill` посылает SIGKILL сразу, без времени на корректное завершение: код выхода 137, в отличие от 0 при `docker stop`, который сначала посылает SIGTERM.

</details>

## Типичные ошибки новичков

- ❌ Считать контейнер маленькой виртуальной машиной → ✅ это процесс на общем ядре.
- ❌ Сохранять данные внутри контейнера → ✅ тома (модуль 04).
- ❌ Забывать `--rm` в экспериментах → ✅ иначе остаются остановленные контейнеры (`docker ps -a`).
- ❌ Запускать `docker run -d` с командой, которая сразу завершается → ✅ контейнер живёт, пока жив главный процесс.

## Итоги

- Контейнер — процесс, запущенный из образа, с собственным видом на процессы, файлы и имя хоста; ядро общее с хостом.
- Контейнер живёт, пока жив главный процесс; код выхода процесса становится кодом контейнера.
- `docker run -d --name`, `ps`, `exec`, `logs`, `stop`, `rm` покрывают жизненный цикл.
- `-p хост:контейнер` публикует порт; порт хоста принадлежит одному контейнеру.
- Данные внутри контейнера исчезают вместе с ним.

**Дальше:** откуда берутся образы и как они устроены из слоёв, тегов и дайджестов — в [модуле 02](../02-images-and-registries/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [02 · Образы и реестры](../02-images-and-registries/overview.ru.md)
- Раньше: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [docker container run — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/)
- [What is a container? — Docker Docs](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-a-container/)
- [docker container stop — Docker Docs](https://docs.docker.com/reference/cli/docker/container/stop/)
