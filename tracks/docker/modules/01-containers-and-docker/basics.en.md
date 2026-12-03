---
title: "Containers and Docker: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Containers and Docker: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

All commands were run on Docker Engine 29.6 (Docker Desktop, WSL2). Containers in the examples are named with the `learn-` prefix.

## First run

```console
$ docker run --rm alpine:3.20 echo "hello from a container"
hello from a container
$ docker run --rm alpine:3.20 sh -c 'exit 3'; echo "exit code: $?"
exit code: 3
$ docker run --rm -e GREETING=hi alpine:3.20 sh -c 'echo $GREETING'
hi
```

- The image (`alpine:3.20`) is the template; the command after it replaces the default command.
- The command's exit code becomes the exit code of `docker run`.
- `-e NAME=value` passes an environment variable; `--rm` removes the container after it exits.

## What the process sees inside

```console
$ docker run --rm alpine:3.20 ps
PID USER TIME COMMAND
 1 root 0:00 ps
$ docker run --rm alpine:3.20 cat /etc/os-release | head -2
NAME="Alpine Linux"
ID=alpine
$ docker run --rm --hostname demo alpine:3.20 hostname
demo
# kernel is shared with the host:
Linux
```

Inside, only its own process (PID 1), its own file system (Alpine, not your OS) and its own host name are visible. The kernel is shared: `uname -s` prints `Linux` even when Docker Desktop runs on Windows (containers run in a lightweight Linux VM on WSL2).

## Background containers and the lifecycle

```console
$ docker run -d --name learn-sleep alpine:3.20 sleep 300
<container id>
$ docker ps --filter name=learn-sleep --format '{{.Names}} {{.Image}}'
learn-sleep alpine:3.20
$ docker exec learn-sleep echo "inside"
inside
$ docker inspect -f '{{.State.Status}}' learn-sleep
running
$ docker stop -t 1 learn-sleep
learn-sleep
$ docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-sleep
exited exit=137
$ docker rm learn-sleep
learn-sleep
$ docker ps -a --filter name=learn-sleep --format '{{.Names}}'   # empty
```

| Command | What it does |
|---|---|
| `docker run` | creates and starts a container |
| `-d` | in the background (detached) |
| `--name` | your own name instead of a random one |
| `docker ps` / `ps -a` | running / all containers |
| `docker exec` | runs one more command in a running container |
| `docker logs` | prints stdout and stderr of the main process |
| `docker stop` | SIGTERM, then SIGKILL after the timeout (10 s by default) |
| `docker rm` | removes a stopped container |

Code `137` = 128 + 9: the process was killed by SIGKILL. As PID 1, `sleep` does not handle SIGTERM, so Docker waited for the timeout (here `-t 1`) and killed it. More in [module 03](../03-dockerfile/advanced.en.md).

## Publishing ports

```console
$ docker run -d --name learn-web -p 18081:80 nginx:1.27-alpine
<container id>
$ curl -s -o /dev/null -w '%{http_code}\n' http://localhost:18081
200
$ docker logs learn-web | tail -1  # last line, request log
<ip> - - [<time>] "GET / HTTP/1.1" 200 615 "-" "curl/8.19.0" "-"
```

`-p 18081:80` binds port 18081 of the host to port 80 of the container. Without `-p` the port is reachable only from inside the Docker network. Choose free host ports.

## Common beginner mistakes

- ❌ Treating a container as a small virtual machine → ✅ it is a process on a shared kernel.
- ❌ Storing data inside a container → ✅ volumes (module 04).
- ❌ Forgetting `--rm` in experiments → ✅ otherwise stopped containers pile up (`docker ps -a`).
- ❌ Running `docker run -d` with a command that exits immediately → ✅ a container lives as long as its main process.

## Related materials

- Next: [advanced theory](advanced.en.md), [02 · Images and registries](../02-images-and-registries/overview.en.md)
- Before: the [Linux track](../../../linux/overview.en.md)

## Sources

- [docker container run — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/)
- [What is a container? — Docker Docs](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-a-container/)
- [docker container stop — Docker Docs](https://docs.docker.com/reference/cli/docker/container/stop/)
