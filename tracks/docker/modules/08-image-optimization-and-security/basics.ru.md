---
title: "Оптимизация и безопасность образов: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Оптимизация и безопасность образов: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 03](../03-dockerfile/basics.ru.md). Вывод — из реальных запусков.

## О чём этот модуль

[Модуль 07](../07-multi-stage-and-buildkit/basics.ru.md) уменьшил образ, убрав из него инструменты сборки. Но запущенный контейнер по умолчанию остаётся опасным: процесс работает от имени root, а файловая система доступна для записи. Если приложение магазина взломают, злоумышленник получит эти права. К концу модуля читатель умеет:

- выбрать базовый образ с учётом размера и совместимости;
- запускать процесс не от root директивой `USER`;
- сделать файловую систему контейнера только для чтения;
- убрать у процесса лишние привилегии (capabilities).

## Модель: чем меньше прав и инструментов, тем меньше ущерб

Защита контейнера строится по принципу **наименьших привилегий (least privilege)**: процессу даётся только то, что нужно для работы. **root** — пользователь с UID 0, которому разрешено почти всё внутри контейнера. **Capability** — отдельное право ядра (например, менять владельца файла), на которые делится всемогущество root. Чем меньше база образа и привилегий, тем меньше поверхность атаки: нечего запускать и нечем пользоваться. Ограничения не заменяют друг друга, а складываются.

Аналогия: курьеру выдают ключ только от нужной двери и не дают ключей от склада, а склад ещё и запирают на время смены.

```mermaid
flowchart TD
  A[attacker takes over the app process] --> U{runs as root?}
  U -->|no: USER 10001| L1[limited rights]
  U -->|yes| R[full rights in the container]
  L1 --> F{read-only file system?}
  F -->|yes| L2[cannot replace files]
  L2 --> C{capabilities dropped?}
  C -->|yes| L3[cannot change owners, bind low ports, etc.]
```

## Размер базового образа

```console
# base image sizes (docker image inspect .Size)
alpine:3.20: 4 MB
python:3.12-alpine: 18 MB
python:3.12-slim: 43 MB
```

Размер задаёт нижнюю границу итогового образа. `alpine` (musl libc) — самый маленький, `slim` — урезанный Debian (glibc). Выбор — компромисс между размером и совместимостью: бинарные пакеты, собранные под glibc, на Alpine могут не работать.

## Запуск не от root

```dockerfile
FROM alpine:3.20
RUN adduser -D -u 10001 appuser
USER appuser
CMD ["id"]
```

```console
$ docker run --rm alpine:3.20 id   # default: root
uid=0(root) gid=0(root) groups=0(root),0(root),1(bin),2(daemon),3(sys),4(adm),6(disk),10(wheel),11(floppy),20(dialout),26(tape),27(video)
$ docker run --rm learn/nonroot:1  # USER appuser
uid=10001(appuser) gid=10001(appuser) groups=10001(appuser)
```

По умолчанию процесс — root. Инструкция `USER` переключает следующие шаги и запуск на пользователя `appuser`; числовой UID (`10001`) надёжнее имени. Компрометация приложения тогда не даёт root-прав внутри контейнера.

## Файловая система только для чтения

```console
$ docker run --rm --read-only alpine:3.20 sh -c "echo x > /f"
sh: can't create /f: Read-only file system
$ docker run --rm --read-only --tmpfs /tmp alpine:3.20 sh -c "echo x > /tmp/f && echo ok"
ok
```

`--read-only` запрещает запись в корневую ФС; для временных файлов добавляют `--tmpfs` или том ([модуль 04](../04-volumes-and-data/basics.ru.md)). Злоумышленник не сможет подменить файлы приложения.

## Сценарий: один образ с ограничениями и без них

`Dockerfile` создаёт пользователя `appuser` с UID 10001 и переключается на него по числовому UID:

```dockerfile
FROM alpine:3.20
RUN adduser -D -u 10001 appuser
USER 10001
CMD ["id"]
```

Скрипт запускает команды в разных режимах и печатает первую строку ответа каждой:

`harden.sh`:

```bash
#!/usr/bin/env bash
# The same shop image, run with defaults and with restrictions.
set -u
export MSYS_NO_PATHCONV=1
docker build -q -t learn/shop-app:1 ctx >/dev/null
try() { echo "$1: $(docker run --rm "${@:2}" 2>&1 | head -1 | cut -c1-70)"; }
try "default image, id            " alpine:3.20 id -un
try "USER 10001, id               " learn/shop-app:1 id -un
try "root, chown                  " alpine:3.20 sh -c 'touch /f && chown 1:1 /f && echo chown ok'
try "root, cap-drop ALL, chown    " --cap-drop ALL alpine:3.20 sh -c 'touch /f && chown 1:1 /f && echo chown ok'
try "read-only, write /f          " --read-only alpine:3.20 sh -c 'echo x > /f && echo write ok'
try "read-only + tmpfs, write /tmp" --read-only --tmpfs /tmp alpine:3.20 sh -c 'echo x > /tmp/f && echo write ok'
try "nonroot, write /etc          " learn/shop-app:1 sh -c 'echo x > /etc/f && echo write ok'
docker rmi learn/shop-app:1 >/dev/null
```

```text
default image, id            : root
USER 10001, id               : appuser
root, chown                  : chown ok
root, cap-drop ALL, chown    : chown: /f: Operation not permitted
read-only, write /f          : sh: can't create /f: Read-only file system
read-only + tmpfs, write /tmp: write ok
nonroot, write /etc          : sh: can't create /etc/f: Permission denied
```

### Разбор

- Обычный образ работает от `root`, образ с `USER 10001` — от `appuser`.
- Root может сменить владельца файла (`chown ok`), но с `--cap-drop ALL` получает `Operation not permitted`: право `CHOWN` отнято, и root в контейнере уже не всемогущ.
- `--read-only` запрещает запись в корневую файловую систему (`Read-only file system`), а с `--tmpfs /tmp` запись во временную папку работает.
- Непривилегированный пользователь не может писать в `/etc` (`Permission denied`): права на файлы теперь действуют.
- Каждое ограничение закрывает свой путь атаки, поэтому их применяют вместе.

## Когда что использовать

| Мера | Подходит | Не подходит, лучше |
|---|---|---|
| `USER` с числовым UID | любой сервис, которому не нужен root | если нужен порт ниже 1024: выдать нужное право или опубликовать другой порт |
| `--read-only` + `--tmpfs`/том | сервисы, пишущие только в известные папки | приложение, которое пишет по всей файловой системе |
| `--cap-drop ALL` и выдача нужного | почти все сервисы | `--privileged`: отключает защиту целиком |
| `alpine` | минимальный размер | бинарные пакеты под glibc: лучше `slim` |

Сравнение с аналогами: в Kubernetes те же меры задаются полем `securityContext` ([трек Kubernetes](../../../kubernetes/overview.ru.md)); подробнее об угрозах — в [модуле 13](../13-security-deep-dive/basics.ru.md) и в треке [безопасности инфраструктуры](../../../infrastructure-security/overview.ru.md).

## Попробуйте сами

1. Запустите `docker run --rm --user 10001 alpine:3.20 id`. Чем результат отличается от образа с `USER`?
2. Запустите контейнер с `--read-only` и томом, записав файл в том. Получится ли?
3. Почему числовой UID надёжнее имени пользователя?

<details>
<summary>Ответы</summary>

1. `uid=10001 gid=0(root)`: пользователя с таким UID в образе нет, имя не определяется, а группа остаётся `root` (проверено запуском). В образе с `USER` созданы и пользователь, и группа.
2. Да: том подключён вне корневой файловой системы, запись в него работает (проверено: `write ok`).
3. Число не зависит от файла `/etc/passwd` образа и совпадает с владельцем файлов на томах и в Kubernetes, которые проверяют UID.

</details>

## Типичные ошибки новичков

- ❌ Оставлять root в образе → ✅ `USER` с числовым UID.
- ❌ `--privileged` «чтобы заработало» → ✅ найти нужное право (capability) или путь.
- ❌ Брать `python:3.12` там, где хватит `slim`/`alpine` → ✅ измерьте размер.

## Итоги

- Базовый образ задаёт нижнюю границу размера; `alpine` мал, `slim` совместимее.
- По умолчанию процесс работает от root; `USER` с числовым UID снижает ущерб от взлома.
- `--read-only` запрещает запись в корневую файловую систему; временные данные — в `--tmpfs` или том.
- `--cap-drop ALL` отнимает права ядра даже у root; нужные добавляют по одному.
- Меры складываются; `--privileged` отключает защиту целиком.

**Дальше:** запуск нескольких сервисов с проверками готовности, профилями и переопределениями — в [модуле 09](../09-compose-in-practice/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [07 · Многоэтапная сборка и BuildKit](../07-multi-stage-and-buildkit/basics.ru.md)

## Источники

- [Best practices — Docker Docs](https://docs.docker.com/build/building/best-practices/)
- [USER — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#user)
- [docker run --read-only](https://docs.docker.com/reference/cli/docker/container/run/#read-only)
