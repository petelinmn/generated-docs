---
title: "Runtime configuration: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Runtime configuration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from real runs.

## Logs and their rotation

```console
$ docker run -d --name learn-l --log-opt max-size=10k --log-opt max-file=2 alpine:3.20 echo hi
$ docker inspect -f '{{.HostConfig.LogConfig.Type}} {{.HostConfig.LogConfig.Config}}' learn-l
json-file map[max-file:2 max-size:10k]
```

The default driver is `json-file`: logs are written to files on the host and read through `docker logs`. Without `max-size` the file grows without limit and can fill the disk; `max-size` and `max-file` enable rotation. Defaults for the whole daemon can be set in `daemon.json`.

## Limits and changing on the fly

```console
$ docker run --rm --ulimit nofile=256:256 alpine:3.20 sh -c "ulimit -n"
256
$ docker run -d --name learn-u --memory 64m alpine:3.20 sleep 300
$ docker update --memory 128m --memory-swap 128m learn-u
learn-u
$ docker inspect -f '{{.HostConfig.Memory}}' learn-u
134217728
$ docker stats --no-stream --format '{{.Name}} {{.MemUsage}}' learn-u   # "used / limit"
learn-u … / 128MiB
```

- `--ulimit nofile=256:256` limited the number of open files of the process.
- `docker update` changed the memory limit of an already running container (`134217728` = 128 MiB); `--memory-swap` must be changed together with `--memory`.
- `docker stats` shows "used / limit".

## Labels

```console
$ docker run -d --name learn-lab --label tier=web alpine:3.20 sleep 5
$ docker ps --filter label=tier=web --format '{{.Names}} {{.Label "tier"}}'
learn-lab web
```

Labels (`--label`) are arbitrary pairs for search (`--filter label=…`), monitoring and tools (this is how Compose marks its resources).

## Best practices

- One image, configuration at run time.
- Log rotation always on.
- Memory and process limits in production.
- Labels with the service name, version, owner.

## Common mistakes

- ❌ Not limiting logs → ✅ `max-size`/`max-file`.
- ❌ Changing `--memory` without `--memory-swap` → ✅ set them together.
- ❌ Assuming `docker update` changes everything: some parameters are immutable → ✅ see the documentation.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Configure logging drivers — Docker Docs](https://docs.docker.com/engine/logging/configure/)
- [JSON File logging driver — Docker Docs](https://docs.docker.com/engine/logging/drivers/json-file/)
- [docker container update — Docker Docs](https://docs.docker.com/reference/cli/docker/container/update/)
