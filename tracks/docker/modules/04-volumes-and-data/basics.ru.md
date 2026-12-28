---
title: "Тома и данные: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 04-volumes-and-data
part: 1
tags: [docker,volumes,bind-mount,tmpfs,persistence,storage]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Тома и данные: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 01](../01-containers-and-docker/advanced.ru.md#эфемерность-и-чистка). Вывод — из реальных запусков. Путь `$PWD/work4` в примерах — папка на хосте; на Windows в Git Bash использован путь вида `C:/…`.

## О чём этот модуль

[Модуль 01](../01-containers-and-docker/basics.ru.md) показал, что контейнер живёт, пока жив его процесс, а [модуль 03](../03-dockerfile/basics.ru.md) — что образ состоит из неизменяемых слоёв. Магазин, однако, должен хранить заказы дольше жизни контейнера. К концу модуля читатель умеет:

- объяснить, куда пишет контейнер по умолчанию и почему эти данные пропадают;
- сохранить данные в именованном томе и подключить его к другому контейнеру;
- подключить папку хоста (bind mount) и сделать её доступной только для чтения;
- выбрать между томом, bind mount и tmpfs.

## Модель: контейнер пишет сверху образа

Образ неизменяем, поэтому Docker добавляет к контейнеру тонкий **записываемый слой (writable layer)**: всё, что процесс пишет, попадает туда и удаляется вместе с контейнером. Чтобы данные пережили контейнер, их записывают в место вне этого слоя. Есть три варианта. **Том (volume)** — хранилище, которым управляет Docker, со своим именем и жизнью. **Bind mount** — папка хоста, подключённая внутрь контейнера. **tmpfs** — файловая система в оперативной памяти.

Аналогия: записываемый слой — салфетка на столе в кафе, её убирают вместе со столом. Том — сейф у администратора: любой стол можно подключить к нему по имени. Bind mount — ваша собственная папка, которую вынесли на стол.

```mermaid
flowchart TD
  C[container process] -->|default| W[writable layer: removed with the container]
  C -->|-v name:/path| V[(volume managed by Docker)]
  C -->|-v /host/path:/path| B[(host folder: bind mount)]
  C -->|--tmpfs /path| M[(memory: gone on stop)]
```

## Именованный том

```console
$ docker volume create learn-vol
learn-vol
$ docker run --rm -v learn-vol:/data alpine:3.20 sh -c "echo saved > /data/note.txt"
$ docker run --rm -v learn-vol:/data alpine:3.20 cat /data/note.txt   # a new container, same data
saved
$ docker volume ls --filter name=learn- --format '{{.Name}} {{.Driver}}'
learn-vol local
$ docker volume rm learn-vol
learn-vol
```

`-v имя:/путь` подключает том `имя` в `/путь`. Если тома нет, Docker создаёт его сам. Драйвер `local` хранит данные на диске хоста (в Docker Desktop — внутри Linux-VM). Контейнеры были удалены (`--rm`), а данные остались.

## Bind mount

```console
$ docker run --rm -v "$PWD/work4:/data" alpine:3.20 cat /data/host.txt   # bind mount
from host
$ docker run --rm -v "$PWD/work4:/data" alpine:3.20 sh -c "echo from container > /data/c.txt"; cat work4/c.txt
from container
$ docker run --rm -v "$PWD/work4:/data:ro" alpine:3.20 sh -c "echo x > /data/n.txt"   # read-only
sh: can't create /data/n.txt: Read-only file system
```

Bind mount подключает конкретную папку хоста: изменения видны с обеих сторон сразу. Суффикс `:ro` делает монтирование только для чтения. Источник-путь отличается от имени тома наличием слеша: `./work4` или `/abs/path` — папка, а `work4` — том.

## tmpfs

```console
$ docker run --rm --tmpfs /scratch alpine:3.20 sh -c "mount | grep /scratch | cut -d" " -f1,3,5"
tmpfs /scratch tmpfs
```

`--tmpfs` монтирует файловую систему в памяти: данные не попадают на диск и исчезают при остановке контейнера.

## Что выбрать

| Тип | Где данные | Переживает контейнер | Типичное применение |
|---|---|---|---|
| Том | под управлением Docker | да | базы данных, загрузки |
| Bind mount | папка хоста | да (это файлы хоста) | код при разработке, конфигурация |
| tmpfs | память | нет | временные данные |

## Сценарий: где живут заказы

Скрипт трижды записывает заказ из контейнера: в записываемый слой, в именованный том и в папку хоста. После удаления контейнера он проверяет, остались ли данные. На Windows в Git Bash путь хоста получают через `pwd -W`, а `MSYS_NO_PATHCONV=1` отключает преобразование путей внутри контейнера:

`data.sh`:

```bash
#!/usr/bin/env bash
# Where do the shop's orders survive? Container layer, named volume, bind mount.
set -u
export MSYS_NO_PATHCONV=1
HOST=$(pwd -W 2>/dev/null || pwd)/work
rm -rf work && mkdir work
docker volume rm learn-orders >/dev/null 2>&1

echo "--- container layer"
docker run --name learn-layer alpine:3.20 sh -c 'echo "order-1" > /orders.txt'
docker rm learn-layer >/dev/null
docker run --rm alpine:3.20 sh -c 'cat /orders.txt 2>&1 || true'

echo "--- named volume"
docker run --rm -v learn-orders:/data alpine:3.20 sh -c 'echo "order-1" > /data/orders.txt'
docker run --rm -v learn-orders:/data alpine:3.20 cat /data/orders.txt

echo "--- bind mount"
echo "price-list" > work/prices.txt
docker run --rm -v "$HOST:/data" alpine:3.20 sh -c 'cat /data/prices.txt; echo "order-2" > /data/c.txt'
echo "on the host: $(cat work/c.txt)"
docker run --rm -v "$HOST:/data:ro" alpine:3.20 sh -c 'echo x > /data/n.txt' 2>&1 || true

docker volume rm learn-orders >/dev/null
rm -rf work
```

```text
--- container layer
cat: can't open '/orders.txt': No such file or directory
--- named volume
order-1
--- bind mount
price-list
on the host: order-2
sh: can't create /data/n.txt: Read-only file system
```

### Разбор

- Блок `container layer`: после `docker rm` файла `/orders.txt` в новом контейнере нет (`No such file or directory`): запись попала в записываемый слой, и слой удалён вместе с контейнером.
- Блок `named volume`: второй контейнер читает `order-1`: том пережил первый контейнер. Том подключается по имени, а не по пути.
- Блок `bind mount`: контейнер прочитал `price-list` из папки хоста и записал `order-2`, который хост видит сразу (`on the host: order-2`).
- С суффиксом `:ro` запись отвергнута: `Read-only file system`. Так подключают код и конфигурацию, которые контейнер не должен менять.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| база данных, загрузки пользователей | том | записываемый слой: данные пропадут |
| код в разработке, конфигурация с хоста | bind mount (`:ro`, если запись не нужна) | том: файлы не видны с хоста |
| временные данные, секреты в памяти | tmpfs | том: данные останутся на диске |
| данные нужны на нескольких серверах | сетевое хранилище или управляемая БД | локальный том: он привязан к одному хосту |

Сравнение с аналогами: в Kubernetes та же задача решается `PersistentVolume` и `PersistentVolumeClaim` ([трек Kubernetes](../../../kubernetes/overview.ru.md)); для баз данных часто берут управляемый сервис вместо тома.

## Попробуйте сами

1. Запустите `docker run --rm -v learn-auto:/d alpine:3.20 true` для несуществующего тома. Создаст ли Docker его сам?
2. Подключите один том к работающему контейнеру и ко второму. Видит ли первый файл, записанный вторым?
3. Запишите файл в `--tmpfs /s` и посмотрите `ls /s` в том же контейнере и в новом.

<details>
<summary>Ответы</summary>

1. Да: `docker volume ls` покажет `learn-auto`. Удалить том нужно вручную: `docker volume rm learn-auto`.
2. Да: проверено запуском, первый контейнер прочитал `shared`. Том можно подключать к нескольким контейнерам, но одновременную запись в один файл они должны согласовывать сами.
3. В том же контейнере файл `a` виден, новый контейнер получает пустой `/s`: tmpfs живёт в памяти и исчезает при остановке.

</details>

## Типичные ошибки новичков

- ❌ Писать данные в слой контейнера → ✅ том.
- ❌ Путать имя тома и путь: `-v data:/x` — том, `-v ./data:/x` или `-v $PWD/data:/x` — папка → ✅ следите за форматом.
- ❌ Монтировать код без `:ro`, когда запись не нужна → ✅ `:ro`.

## Итоги

- По умолчанию контейнер пишет в записываемый слой, который удаляется вместе с ним.
- Том — хранилище под управлением Docker: переживает контейнеры и подключается по имени.
- Bind mount подключает папку хоста; изменения видны с обеих сторон, а `:ro` запрещает запись.
- tmpfs хранит данные только в памяти.
- Источник отличается по формату: `name:/path` — том, `/abs/path:/path` или `./dir:/path` — папка.

**Дальше:** контейнеры в одной системе должны находить друг друга и общаться, — в [модуле 05](../05-networking/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md), [05 · Сети](../05-networking/overview.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/advanced.ru.md#эфемерность-и-чистка)

## Источники

- [Volumes — Docker Docs](https://docs.docker.com/engine/storage/volumes/)
- [Bind mounts — Docker Docs](https://docs.docker.com/engine/storage/bind-mounts/)
- [tmpfs mounts — Docker Docs](https://docs.docker.com/engine/storage/tmpfs/)
