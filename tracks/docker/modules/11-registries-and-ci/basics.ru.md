---
title: "Реестры и CI: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-03
---

# Реестры и CI: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 02](../02-images-and-registries/basics.ru.md). Вывод — из реальных запусков с локальным реестром `registry:2` на порту 15000.

## Несколько тегов у одного образа

```console
$ docker build -t localhost:15000/learn/app:1.0.0 -t localhost:15000/learn/app:1 -t localhost:15000/learn/app:latest .
$ docker push --all-tags localhost:15000/learn/app
$ curl -s http://localhost:15000/v2/learn/app/tags/list
{"name":"learn/app","tags":["latest","1.0.0","1"]}
$ curl -sI -H "Accept: application/vnd.oci.image.index.v1+json, …" http://localhost:15000/v2/learn/app/manifests/1.0.0   # Docker-Content-Digest
sha256:50b37e2178bb...
1.0.0 and latest: same digest
```

- Один `docker build` может присвоить образу несколько тегов (`-t` несколько раз), а `docker push --all-tags` отправляет все.
- Типичная схема: полная версия (`1.0.0`), мажорная (`1`) и плавающий `latest`; в CI дополнительно — хеш коммита для точной трассировки.
- Реестр хранит теги как указатели на манифест: у `1.0.0` и `latest` совпал дайджест (`Docker-Content-Digest`), потому что это один образ.
- Каталог тегов доступен через HTTP API реестра: `GET /v2/<имя>/tags/list`.

## Правила тегирования

| Тег | Смысл | Изменяемость |
|---|---|---|
| `1.0.0` | точный релиз | не перезаписывать |
| `1`, `1.0` | плавающая мажорная/минорная | обновляется с релизами |
| `latest` | последний релиз по соглашению | плавающий |
| `<sha>` | коммит | неизменяемый |

## Типичные ошибки новичков

- ❌ Развёртывать по `latest` → ✅ точный тег или дайджест.
- ❌ Перезаписывать `1.0.0` другим содержимым → ✅ новый тег на каждый релиз.
- ❌ Забыть отправить все теги → ✅ `--all-tags` или явный `push` каждого.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Образы и реестры](../02-images-and-registries/basics.ru.md)

## Источники

- [docker image push — Docker Docs](https://docs.docker.com/reference/cli/docker/image/push/)
- [Distribution registry — Docker Docs](https://docs.docker.com/registry/)
- [OCI Distribution Specification](https://github.com/opencontainers/distribution-spec/blob/main/spec.md)
