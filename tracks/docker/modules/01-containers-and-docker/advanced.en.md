---
title: "Containers and Docker: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Containers and Docker: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from real runs on Docker Engine 29.6 (cgroup v2).

## Resource limits

```console
$ docker run --rm --memory=64m alpine:3.20 cat /sys/fs/cgroup/memory.max
67108864
$ docker run --rm --cpus=0.5 alpine:3.20 cat /sys/fs/cgroup/cpu.max
50000 100000
```

`--memory=64m` becomes `memory.max = 67108864` (64 × 1024 × 1024). `--cpus=0.5` is a quota of 50,000 µs per 100,000 µs period. Without limits a container can take all the host memory; when the memory limit is exceeded the kernel kills the process (OOM kill, code 137).

## Exit codes

```console
$ docker run --rm alpine:3.20 nosuchcmd; echo "exit code: $?"
docker: <runtime error>
exit code: 127
```

| Code | Meaning |
|---|---|
| 0 | success |
| 125 | the `docker run` command itself failed (for example a bad flag) |
| 126 | the command was found but cannot be executed |
| 127 | the command was not found |
| 137 | SIGKILL (128 + 9): `docker kill`, a `stop` timeout or OOM |
| 143 | SIGTERM (128 + 15) |

## Restart policies

```console
$ docker run -d --name learn-r --restart on-failure:2 alpine:3.20 sh -c 'exit 1'
$ docker inspect -f 'restarts={{.RestartCount}} status={{.State.Status}}' learn-r
restarts=2 status=exited
```

| Policy | Behavior |
|---|---|
| `no` (default) | do not restart |
| `on-failure[:N]` | restart on a non-zero code, at most N times |
| `always` | always restart, including after the daemon starts |
| `unless-stopped` | like `always`, but not after a manual stop |

## Ephemerality and cleanup

```console
$ docker run --rm alpine:3.20 sh -c 'echo a > /tmp/x; cat /tmp/x'
a
$ docker run --rm alpine:3.20 cat /tmp/x   # a new container starts clean
cat: can't open '/tmp/x': No such file or directory
```

Each container gets its own writable layer on top of the image. It is deleted together with the container. A running container cannot be removed that easily: `docker rm` prints `Error response from daemon: cannot remove container "learn-x": container is running: stop …` — you need `stop` or `rm -f`.

Cleanup: `docker container prune` (stopped containers), `docker ps -aq --filter name=learn-` (list yours). Do not use broad `prune` commands on a shared machine.

## Best practices

- One job per container; configuration through environment variables and volumes.
- Set `--name`, use `--rm` in experiments and set resource limits in production.
- Write logs to stdout/stderr — `docker logs` collects them.
- Read the exit code: it tells how the process ended.

## Common mistakes

- ❌ `docker rm` of a running container → ✅ `docker stop` and then `docker rm`.
- ❌ Expecting `docker stop` to stop a process without a SIGTERM handler instantly → ✅ it waits for the timeout, see [module 03](../03-dockerfile/advanced.en.md).
- ❌ Publishing a port on all interfaces without need → ✅ `-p 127.0.0.1:18081:80`.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Analog: [Kubernetes · Containers](../../../kubernetes/modules/01-containers/overview.en.md)

## Sources

- [Resource constraints — Docker Docs](https://docs.docker.com/engine/containers/resource_constraints/)
- [Start containers automatically — Docker Docs](https://docs.docker.com/engine/containers/start-containers-automatically/)
- [docker container run — exit status](https://docs.docker.com/reference/cli/docker/container/run/#exit-status)
