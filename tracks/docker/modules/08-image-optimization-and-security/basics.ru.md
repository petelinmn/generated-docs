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
updated: 2026-12-03
---

# Оптимизация и безопасность образов: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 03](../03-dockerfile/basics.ru.md). Вывод — из реальных запусков.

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

## Типичные ошибки новичков

- ❌ Оставлять root в образе → ✅ `USER` с числовым UID.
- ❌ `--privileged` «чтобы заработало» → ✅ найти нужное право (capability) или путь.
- ❌ Брать `python:3.12` там, где хватит `slim`/`alpine` → ✅ измерьте размер.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [07 · Многоэтапная сборка и BuildKit](../07-multi-stage-and-buildkit/basics.ru.md)

## Источники

- [Best practices — Docker Docs](https://docs.docker.com/build/building/best-practices/)
- [USER — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#user)
- [docker run --read-only](https://docs.docker.com/reference/cli/docker/container/run/#read-only)
