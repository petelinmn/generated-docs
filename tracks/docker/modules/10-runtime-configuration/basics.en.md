---
title: "Runtime configuration: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Runtime configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-containers-and-docker/basics.en.md). Output is from real runs.

## Environment variables

The `app.env` file:

```text
A=1
B=two
# comment
C=three words
```

```console
$ docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B|$C"'
1|override|three words
$ docker run --rm -e A alpine:3.20 sh -c 'echo "A=[$A]"'   # -e NAME copies from the host shell
A=[fromhost]
```

- `--env-file` reads `NAME=value` lines; `#` comments are skipped, the value runs to the end of the line (spaces are kept).
- `-e NAME=value` overrode the value from the file (`B=override`).
- `-e NAME` without a value takes it from the environment of the shell where `docker` runs.

## A health check at start

```console
$ docker run -d --name learn-h --health-cmd 'test -f /ready' --health-interval 1s --health-retries 2 \
    alpine:3.20 sh -c 'sleep 3; touch /ready; sleep 300'
$ docker inspect -f '{{.State.Health.Status}}' learn-h   # after 2 s
unhealthy
$ docker inspect -f '{{.State.Health.Status}}' learn-h   # after 7 s
healthy
```

Docker runs the command inside the container every `--health-interval`; after `--health-retries` consecutive failures the status is `unhealthy`, on success — `healthy`. In our run after 2 s the `/ready` file did not exist yet, the check failed twice and the status was `unhealthy`; once the file appeared the status became `healthy`. In a Dockerfile the `HEALTHCHECK` instruction does the same ([module 03](../03-dockerfile/expert.en.md#reference)).

## Common beginner mistakes

- ❌ Secrets in the image `ENV` → ✅ variables or files at run time.
- ❌ Quotes in `--env-file` expecting them to be stripped → ✅ in the file the value is taken as is, without quote processing.
- ❌ Treating `unhealthy` as a restart: Docker does not restart the container itself → ✅ the reaction is set by an orchestrator.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [09 · Compose in practice](../09-compose-in-practice/basics.en.md)

## Sources

- [Environment variables — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#env)
- [docker run --health-cmd — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#health-cmd)
- [HEALTHCHECK — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#healthcheck)
