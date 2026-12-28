---
title: "Практикум: образы и реестры"
lang: ru
track: docker
kind: module
doc: practice
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-28
---

# Практикум: образы и реестры

🌐 **Русский** · [English](practice.en.md)

Слои и теги образа, свой локальный реестр, `commit`, дайджесты и перенос образа файлом. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны запущенный Docker и `curl`, порт 15000 должен быть свободен.

```bash
docker pull -q alpine:3.20
docker pull -q alpine:3.22
docker pull -q registry:2
mkdir -p /tmp/docker02 && cd /tmp/docker02
```

```text
docker.io/library/alpine:3.20
docker.io/library/alpine:3.22
docker.io/library/registry:2
```

## Часть 1. Слои и история образа

```bash
docker image inspect alpine:3.20 --format 'layers={{len .RootFS.Layers}} os={{.Os}} arch={{.Architecture}}'
docker history alpine:3.20 --format '{{.Size}}  {{.CreatedBy}}' | cut -c1-70    # the newest step is on top
```

```text
layers=1 os=linux arch=amd64
0B  CMD ["/bin/sh"]
8.47MB  ADD alpine-minirootfs-3.20.10-x86_64.tar.gz …
```

## Часть 2. Теги: несколько имён одного образа

```bash
docker tag alpine:3.20 learn/alpine:custom                                   # a second name, no copy
docker image ls learn/alpine --format '{{.Repository}}:{{.Tag}}'
test "$(docker image inspect -f '{{.Id}}' alpine:3.20)" = "$(docker image inspect -f '{{.Id}}' learn/alpine:custom)" && echo "same image id"
```

```text
learn/alpine:custom
same image id
```

## Часть 3. Свой реестр

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2                      # a registry in a container
sleep 2
docker tag alpine:3.20 localhost:15000/learn/alpine:1                        # the registry address is part of the name
docker push -q localhost:15000/learn/alpine:1
curl -s http://localhost:15000/v2/_catalog                                   # repositories of the registry
curl -s http://localhost:15000/v2/learn/alpine/tags/list
```

```text
<id>
localhost:15000/learn/alpine:1
{"repositories":["learn/alpine"]}
{"name":"learn/alpine","tags":["1"]}
```

**Проверка:** в каталоге есть `learn/alpine` с тегом `1`.

## Часть 4. Тег двигается, дайджест — нет

```bash
docker image inspect -f '{{index .RepoDigests 0}}' alpine:3.20 | cut -d@ -f2 > digest.txt   # the digest of 3.20
docker tag alpine:3.22 localhost:15000/learn/alpine:1                        # the same tag, other content
docker push -q localhost:15000/learn/alpine:1
docker run --rm localhost:15000/learn/alpine:1 sh -c 'cat $(echo /etc/alpine-release)'     # the tag now gives 3.22
docker run --rm alpine@$(cat digest.txt) sh -c 'cat $(echo /etc/alpine-release)'           # the digest still gives 3.20
```

```text
localhost:15000/learn/alpine:1
3.22.8
3.20.10
```

**Проверка:** один и тот же тег дал новую версию, дайджест — прежнюю.

## Часть 5. Образ из контейнера

```bash
docker run --name learn-commit alpine:3.20 sh -c 'echo data > note.txt'      # change the file system
docker diff learn-commit                                                     # A = added
docker commit learn-commit learn/committed:1                                 # freeze it as a new layer
docker image inspect learn/committed:1 --format 'layers={{len .RootFS.Layers}}'
```

```text
A /note.txt
sha256:<id>
layers=2
```

`commit` годится для разбора проблем; воспроизводимые образы собирают из Dockerfile.

## Часть 6. Перенос без реестра

```bash
docker save -o alpine.tar learn/alpine:custom                                # image -> file
docker rmi learn/alpine:custom                                               # removes the name only
docker load -i alpine.tar                                                    # file -> image
ls -lh alpine.tar | awk '{print $5}'
```

```text
Untagged: learn/alpine:custom
Loaded image: learn/alpine:custom
7.5M
```

## Убрать за собой

```bash
docker rm -f learn-reg learn-commit
docker rmi learn/alpine:custom learn/committed:1 localhost:15000/learn/alpine:1
cd ~ && rm -rf /tmp/docker02
```

```text
learn-reg
learn-commit
Untagged: learn/alpine:custom
Untagged: learn/committed:1
Deleted: sha256:<id>
Untagged: localhost:15000/learn/alpine:1
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
