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
updated: 2026-12-28
---

# Containers and Docker: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

All commands were run on Docker Engine 29.6 (Docker Desktop, WSL2). Containers in the examples are named with the `learn-` prefix.

## What this module is about

An application that works on a developer's machine often does not start on another: a different language version, a missing library, other file paths. A container solves this: the application starts together with its environment in an isolated process. By the end of the module the reader can:

- explain how a container differs from a virtual machine and from an image;
- run a container in the foreground and in the background, check its state and stop it;
- read the exit code of the process and the logs;
- publish a container port on the host and check that the service answers.

The through example of the track is the web server of an online shop. In this module its role is played by the ready-made `nginx` image; later come its own image, a database and Compose. It helps to know processes and signals from the [Linux track](../../../linux/overview.en.md).

## The model: a container is a process

An **image** is an immutable template: the file system of an application and the start command. A **container** is a process started from an image to which the kernel shows only its part of the system: its own processes, its own file system, its own host name. The isolation is provided by Linux kernel mechanisms (namespaces and control groups — cgroups; more in [module 12](../12-internals/basics.en.md)) and not by a separate operating system.

An analogy: an image is a recipe with prepared ingredients, a container is a dish cooked from it. Many identical dishes are cooked from one recipe and spoiling one does not change the recipe. A virtual machine in this analogy is a separate kitchen with its own stove; a container is a workplace in a shared kitchen.

```mermaid
flowchart TD
  I[image: nginx:1.27-alpine] -->|docker run| C[container: process with its own view]
  C --> N[namespaces: own PIDs, files, hostname]
  C --> G[cgroups: resource limits]
  N --> K[shared Linux kernel]
  G --> K
  K --> H[host or WSL2 VM]
```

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

## A scenario: the shop's web server

The script starts `nginx` in the background, checks the reply, the state, the process with PID 1 and the published port, then stops and removes the container. The image was pulled beforehand (`docker pull nginx:1.27-alpine`) so the output has no download lines:

`shop.sh`:

```bash
#!/usr/bin/env bash
# A web server for the shop: start, check, stop, inspect the exit code, clean up.
set -u
docker rm -f learn-shop >/dev/null 2>&1
docker run -d --name learn-shop -p 18081:80 nginx:1.27-alpine >/dev/null
sleep 2
echo "http: $(curl -s -o /dev/null -w '%{http_code}' http://localhost:18081)"
echo "state: $(docker inspect -f '{{.State.Status}}' learn-shop)"
echo "pid 1 inside: $(docker exec learn-shop sh -c 'cat /proc/1/comm')"
echo "host port: $(docker port learn-shop 80/tcp | head -1)"
docker stop learn-shop >/dev/null
echo "after stop: $(docker inspect -f '{{.State.Status}} exit={{.State.ExitCode}}' learn-shop)"
docker rm learn-shop >/dev/null
echo "left: [$(docker ps -aq --filter name=learn-shop)]"
```

```text
http: 200
state: running
pid 1 inside: nginx
host port: 0.0.0.0:18081
after stop: exited exit=0
left: []
```

### Walkthrough

- `http: 200` — the service in the container answers on host port 18081: `-p 18081:80` binds the host port to port 80 of the container.
- `pid 1 inside: nginx` — the main process of the container has PID 1 in its own namespace: the container lives as long as this process.
- `host port: 0.0.0.0:18081` — `docker port` shows where port 80 is published.
- `after stop: exited exit=0` — `nginx` handled SIGTERM and exited with code 0; in the section on background containers `sleep` did not handle the signal and got SIGKILL (code 137).
- `left: []` — after `docker rm` no container is left; the image stays in the local store.

## When to use containers

Suits: applications and services that must start the same way on different machines; fast disposable environments for tests; several versions of one program side by side. Does not suit, take something else: an application with a graphical interface or a different kernel (a virtual machine is needed), data that must live only inside the container (volumes are needed, [module 04](../04-volumes-and-data/basics.en.md)), strict isolation of untrusted code (the kernel is shared — a virtual machine or a sandbox is needed).

| Criterion | Container | Virtual machine | A process on the host |
|---|---|---|---|
| kernel | shared with the host | own | shared |
| start | fractions of a second | tens of seconds | instant |
| isolation | medium (namespaces) | strong | almost none |
| environment repeatability | high (image) | high (disk image) | low |
| size | tens of megabytes | gigabytes | — |

Orchestrating many containers across several machines is the topic of [Kubernetes](../../../kubernetes/overview.en.md).

## Try it yourself

1. Run `docker run -d --name learn-t3 alpine:3.20 echo done` and look at `docker ps -a`. Why is the container not among the running ones?
2. Start two `nginx` containers with the same `-p 18081:80`. What happens to the second?
3. Stop the container `learn-shop` from the scenario with `docker kill` instead of `docker stop`. How does the exit code differ?

<details>
<summary>Answers</summary>

1. The state is `Exited (0)`: the main process `echo done` finished and a container lives as long as its main process.
2. The second does not start: `Bind for 0.0.0.0:18081 failed: port is already allocated`; the container stays in the `Created` state. A host port belongs to one container.
3. `docker kill` sends SIGKILL at once, with no time for a graceful exit: the exit code is 137 unlike 0 with `docker stop`, which sends SIGTERM first.

</details>

## Common beginner mistakes

- ❌ Treating a container as a small virtual machine → ✅ it is a process on a shared kernel.
- ❌ Storing data inside a container → ✅ volumes (module 04).
- ❌ Forgetting `--rm` in experiments → ✅ otherwise stopped containers pile up (`docker ps -a`).
- ❌ Running `docker run -d` with a command that exits immediately → ✅ a container lives as long as its main process.

## Summary

- A container is a process started from an image with its own view of processes, files and the host name; the kernel is shared with the host.
- A container lives as long as its main process; the exit code of the process becomes the code of the container.
- `docker run -d --name`, `ps`, `exec`, `logs`, `stop`, `rm` cover the lifecycle.
- `-p host:container` publishes a port; a host port belongs to one container.
- Data inside a container disappears together with it.

**Next:** where images come from and how they are built from layers, tags and digests — in [module 02](../02-images-and-registries/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md), [02 · Images and registries](../02-images-and-registries/overview.en.md)
- Before: the [Linux track](../../../linux/overview.en.md)

## Sources

- [docker container run — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/)
- [What is a container? — Docker Docs](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-a-container/)
- [docker container stop — Docker Docs](https://docs.docker.com/reference/cli/docker/container/stop/)
