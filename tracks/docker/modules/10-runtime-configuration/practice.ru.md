---
title: "Практикум: настройка контейнера при запуске"
lang: ru
track: docker
kind: module
doc: practice
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Практикум: настройка контейнера при запуске

🌐 **Русский** · [English](practice.en.md)

Переменные окружения и `--env-file`, проверка здоровья, логи и их ротация, лимиты и метки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

```bash
docker pull -q alpine:3.20
mkdir -p /tmp/docker10 && cd /tmp/docker10
```

```text
docker.io/library/alpine:3.20
```

## Часть 1. Переменные окружения

```bash
printf 'A=1\nB=2\nC=three words\n' > app.env
docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B|$C"'     # -e beats the file
A=fromhost docker run --rm -e A alpine:3.20 sh -c 'echo "A=[$A]"'                        # -e NAME copies from the shell
```

```text
1|override|three words
A=[fromhost]
```

## Часть 2. Проверка здоровья

```bash
docker run -d --name learn-h --health-cmd 'test -f ready' --health-interval 1s --health-retries 2 alpine:3.20 sh -c 'sleep 4; touch ready; sleep 300'
sleep 3
docker inspect -f '{{.State.Health.Status}}' learn-h        # the file is not there yet
sleep 4
docker inspect -f '{{.State.Health.Status}}' learn-h
```

```text
<id>
unhealthy
healthy
```

**Проверка:** сначала `unhealthy` (или `starting`), затем `healthy`. Docker сам не перезапускает нездоровый контейнер.

## Часть 3. Логи и ротация

```bash
docker run -d --name learn-log --log-opt max-size=10k --log-opt max-file=2 alpine:3.20 sh -c 'seq 1 5000; echo err >&2; sleep 300'
sleep 1
docker logs --tail 3 learn-log
docker logs learn-log 2>/dev/null | head -1                 # the oldest lines were rotated away
docker inspect -f '{{.HostConfig.LogConfig.Type}} {{json .HostConfig.LogConfig.Config}}' learn-log
```

```text
<id>
4998
4999
5000
4840
json-file {"max-file":"2","max-size":"10k"}
```

## Часть 4. Лимиты и изменение на ходу

```bash
docker run -d --name learn-lim --memory 64m --cpus 0.5 alpine:3.20 sleep 300
docker inspect -f 'memory={{.HostConfig.Memory}} nanocpus={{.HostConfig.NanoCpus}}' learn-lim
docker update --memory 128m --memory-swap 128m learn-lim
docker inspect -f 'memory={{.HostConfig.Memory}}' learn-lim
docker stats --no-stream --format '{{.Name}} {{.MemUsage}}' learn-lim
```

```text
<id>
memory=67108864 nanocpus=500000000
learn-lim
memory=134217728
learn-lim 348KiB / 128MiB
```

## Часть 5. Метки

```bash
docker run -d --name learn-lab --label course=docker --label tier=web alpine:3.20 sleep 300
docker ps --filter label=course=docker --format '{{.Names}} {{.Label "tier"}}'
```

```text
<id>
learn-lab web
```

## Убрать за собой

```bash
docker rm -f learn-h learn-log learn-lim learn-lab
cd ~ && rm -rf /tmp/docker10
```

```text
learn-h
learn-log
learn-lim
learn-lab
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
