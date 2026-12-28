---
title: "Practicum: runtime configuration"
lang: en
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

# Practicum: runtime configuration

🌐 [Русский](practice.ru.md) · **English**

Environment variables and `--env-file`, health checks, logs and their rotation, limits and labels. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

```bash
docker pull -q alpine:3.20
mkdir -p /tmp/docker10 && cd /tmp/docker10
```

```text
docker.io/library/alpine:3.20
```

## Part 1. Environment variables

```bash
printf 'A=1\nB=2\nC=three words\n' > app.env
docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B|$C"'     # -e beats the file
A=fromhost docker run --rm -e A alpine:3.20 sh -c 'echo "A=[$A]"'                        # -e NAME copies from the shell
```

```text
1|override|three words
A=[fromhost]
```

## Part 2. A health check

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

**Check:** first `unhealthy` (or `starting`), then `healthy`. Docker does not restart an unhealthy container by itself.

## Part 3. Logs and rotation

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

## Part 4. Limits and changing on the fly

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

## Part 5. Labels

```bash
docker run -d --name learn-lab --label course=docker --label tier=web alpine:3.20 sleep 300
docker ps --filter label=course=docker --format '{{.Names}} {{.Label "tier"}}'
```

```text
<id>
learn-lab web
```

## Cleaning up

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

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
