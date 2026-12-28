---
title: "Практикум: реестры и CI"
lang: ru
track: docker
kind: module
doc: practice
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-28
---

# Практикум: реестры и CI

🌐 **Русский** · [English](practice.en.md)

Теги релиза, публикация в локальный реестр, дайджест, кеш сборки в реестре и удаление манифеста. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Локальный реестр на порту 15000 заменяет настоящий.

```bash
docker pull -q alpine:3.20
docker run -d --name learn-reg -p 15000:5000 -e REGISTRY_STORAGE_DELETE_ENABLED=true registry:2
mkdir -p /tmp/docker11 && cd /tmp/docker11
```

```text
docker.io/library/alpine:3.20
<id>
```

## Часть 1. Теги релиза

```bash
printf 'FROM alpine:3.20\nARG VERSION=dev\nRUN echo "$VERSION" > version\nCMD ["cat", "version"]\n' > Dockerfile
R=localhost:15000/learn/app
docker build -q --build-arg VERSION=1.0.0 -t $R:1.0.0 -t $R:1 -t $R:latest .       # one image, three tags
docker push -q --all-tags $R
curl -s http://localhost:15000/v2/learn/app/tags/list
docker run --rm $R:1.0.0
```

```text
sha256:<id>
localhost:15000/learn/app
{"name":"learn/app","tags":["1.0.0","1","latest"]}
1.0.0
```

## Часть 2. Дайджест

```bash
digest() { curl -sI -H "Accept: application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, application/vnd.docker.distribution.manifest.v2+json, application/vnd.docker.distribution.manifest.list.v2+json" http://localhost:15000/v2/learn/app/manifests/$1 | tr -d '\r' | awk 'tolower($1)=="docker-content-digest:"{print $2}'; }
digest 1.0.0 | cut -c1-19
test "$(digest 1.0.0)" = "$(digest latest)" && echo "1.0.0 and latest: same digest"
```

```text
sha256:cd1b5339ae58
1.0.0 and latest: same digest
```

**Проверка:** один и тот же образ под разными тегами имеет один дайджест.

## Часть 3. Кеш сборки в реестре

Метаданные кеша кладутся в сам образ. На чистой CI-машине локального кеша нет, и `--cache-from` берёт слои из реестра.

```bash
docker build -q --build-arg VERSION=1.0.1 --build-arg BUILDKIT_INLINE_CACHE=1 -t $R:cache .
docker push -q $R:cache
docker build --progress=plain --cache-from $R:cache --build-arg VERSION=1.0.1 -t $R:cache2 . 2>&1 | grep -E 'CACHED|importing cache' | head -4
```

```text
sha256:<id>
localhost:15000/learn/app:cache
#5 importing cache manifest from localhost:15000/learn/app:cache
#6 CACHED
```

## Часть 4. Удаление из реестра

```bash
curl -s -o /dev/null -w '%{http_code}\n' -X DELETE http://localhost:15000/v2/learn/app/manifests/$(digest 1.0.0)   # 202: accepted
curl -s http://localhost:15000/v2/learn/app/tags/list
MSYS_NO_PATHCONV=1 docker exec learn-reg registry garbage-collect /etc/docker/registry/config.yml 2>&1 | tail -2
```

```text
202
{"name":"learn/app","tags":["cache"]}
blob eligible for deletion: sha256:<id>
time="2026-12-28T16:27:28.745053733Z" level=info msg="Deleting blob: /docker/registry/v2/blobs/sha256/cd/<id>" go.version=go1.20.8 instance.id=1fff54b3-439c-...
```

## Убрать за собой

```bash
docker rm -f learn-reg
docker rmi $R:1.0.0 $R:1 $R:latest $R:cache $R:cache2 > /dev/null && echo removed
cd ~ && rm -rf /tmp/docker11
```

```text
learn-reg
removed
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
