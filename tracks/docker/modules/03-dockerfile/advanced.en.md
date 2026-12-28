---
title: "Dockerfile: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Dockerfile: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from real runs.

## .dockerignore

```console
$ docker run --rm learn/ctx ls -A /ctx   # no .dockerignore
Dockerfile
big
keep.txt
$ echo "big/" > .dockerignore; rebuild; ls -A /ctx
.dockerignore
Dockerfile
keep.txt
```

The example `Dockerfile` had `COPY . /ctx`. Without `.dockerignore` the `big/` folder got into the image; after the `big/` line it is excluded from the context. Typical content: `.git`, `node_modules`, `__pycache__`, `.env`, build artifacts. This shrinks the context, speeds up the build and keeps secrets out of the image.

## Exec form and shell form, PID 1

```dockerfile
FROM alpine:3.20
CMD sleep 300 && echo done
```

```dockerfile
FROM alpine:3.20
CMD ["sleep", "300"]
```

```console
$ docker exec learn-shell ps -o pid,args   # shell form with &&
PID COMMAND
 1 /bin/sh -c sleep 300 && echo done
 7 sleep 300
 8 ps -o pid,args
$ docker exec learn-exec ps -o pid,args    # exec form
PID COMMAND
 1 sleep 300
 7 ps -o pid,args
$ docker exec learn-init ps -o pid,args    # exec form with --init
PID COMMAND
 1 <init> -- sleep 300
 7 sleep 300
 8 ps -o pid,args
$ docker stop learn-shell: slow (SIGKILL after the 10 s timeout)
$ docker stop learn-exec: slow (SIGKILL after the 10 s timeout)
$ docker stop learn-init: fast (SIGTERM handled)
```

- In the shell form with `&&` PID 1 is `/bin/sh -c …` and `sleep` is a child process; SIGTERM goes to the shell, not to your program.
- In the exec form PID 1 is your program.
- Even then `sleep` does not react to SIGTERM as PID 1: a PID 1 process has no default signal handlers, so the signal is ignored and Docker waits 10 seconds before SIGKILL.
- With the `--init` flag PID 1 is `docker-init` (`<init>` in the output): it forwards signals to the child and reaps zombies, so the stop is fast.
- Applications that handle SIGTERM themselves (web servers and the like) stop cleanly in the exec form even without `--init`.

## Best practices

- Dependencies in a separate layer before the code; always have a `.dockerignore`.
- The exec form for `ENTRYPOINT` and `CMD`.
- Pin versions of the base image and packages.
- Combine install and cleanup commands in one `RUN`, otherwise the junk stays in the earlier layer.
- Version and source labels — `LABEL`.

## Common mistakes

- ❌ The shell form for the main process → ✅ the exec form so signals reach the program.
- ❌ `RUN apt-get update` as a layer separate from `install` → ✅ one `RUN`, otherwise the cache goes stale.
- ❌ Secrets through `COPY` or `ARG` → ✅ BuildKit build secrets and runtime environment variables.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Stopping a container: [01 · Containers and Docker](../01-containers-and-docker/advanced.en.md)

## Sources

- [.dockerignore — Docker Docs](https://docs.docker.com/build/concepts/context/#dockerignore-files)
- [ENTRYPOINT and CMD forms — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#entrypoint)
- [docker run --init — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#init)
