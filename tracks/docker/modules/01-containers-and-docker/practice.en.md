---
title: "Practicum: containers and Docker"
lang: en
track: docker
kind: module
doc: practice
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Practicum: containers and Docker

🌐 [Русский](practice.ru.md) · **English**

All commands of the module are here in order: from checking Docker to removing what was created. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

A running Docker is needed (Docker Desktop on Windows and macOS) and `curl`. Containers are named with the `learn-` prefix, port 18081 must be free.

```bash
docker version --format 'client {{.Client.Version}}, server {{.Server.Version}}'   # both lines must have a version
docker pull -q alpine:3.20                                                       # the images of the module
docker pull -q nginx:1.27-alpine
```

```text
client 29.1.2, server 29.1.2
docker.io/library/alpine:3.20
docker.io/library/nginx:1.27-alpine
```

**Check:** the server answers with a version number. The error `failed to connect` means Docker is not running.

## Part 1. The first run

`docker run` creates a container from an image, runs the command and returns its exit code.

```bash
docker run --rm alpine:3.20 echo "hello from a container"           # --rm removes the container afterwards
docker run --rm alpine:3.20 sh -c 'exit 3'; echo "exit code: $?"    # the exit code of the process
docker run --rm -e GREETING=hi alpine:3.20 sh -c 'echo $GREETING'    # -e passes an environment variable
```

```text
hello from a container
exit code: 3
hi
```

## Part 2. What is visible inside

```bash
docker run --rm alpine:3.20 ps                                                  # only its own processes
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 head -2 /etc/os-release          # its own file system
docker run --rm --hostname demo alpine:3.20 hostname                            # its own host name
docker run --rm alpine:3.20 uname -s                                            # the kernel is shared: Linux
```

```text
PID   USER     TIME  COMMAND
    1 root      0:00 ps
NAME="Alpine Linux"
ID=alpine
demo
Linux
```

**Check:** inside there is one process with PID 1, the distribution is Alpine and the kernel is Linux on any host OS.

## Part 3. A background container and its lifecycle

```bash
docker run -d --name learn-sleep alpine:3.20 sleep 300                  # -d: in the background
docker ps --filter name=learn-sleep --format '{{.Names}} {{.Image}}'
docker exec learn-sleep echo inside                                     # one more command in the running container
docker stop -t 1 learn-sleep                                            # SIGTERM, then SIGKILL after 1 s
docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-sleep
docker rm learn-sleep
```

```text
<id>
learn-sleep alpine:3.20
inside
learn-sleep
exited exit=137
learn-sleep
```

**Check:** code 137 = 128 + 9: `sleep` as PID 1 did not handle SIGTERM and Docker sent SIGKILL.

## Part 4. Publishing a port and logs

```bash
docker run -d --name learn-web -p 18081:80 nginx:1.27-alpine            # host port 18081 -> container port 80
sleep 2
curl -s -o /dev/null -w '%{http_code}\n' http://localhost:18081         # expect 200
docker port learn-web                                                   # where the port is published
docker logs --tail 1 learn-web                                          # the request is in the log
docker stop learn-web
docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-web # nginx handles SIGTERM: 0
```

```text
<id>
200
80/tcp -> 0.0.0.0:18081
80/tcp -> [::]:18081
172.17.0.1 - - [28/Dec/2026:16:18:31 +0000] "GET / HTTP/1.1" 200 615 "-" "curl/8.14.1" "-"
learn-web
exited exit=0
```

**Check:** the answer is 200. The error `port is already allocated` means the port is taken: pick another one.

## Cleaning up

```bash
docker rm -f learn-web learn-sleep 2>/dev/null
docker ps -a --filter name=learn- --format '{{.Names}}' | grep -E 'learn-(web|sleep)' || echo "nothing left"
```

```text
learn-web
nothing left
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
