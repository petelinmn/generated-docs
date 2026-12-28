---
title: "Practicum: container security in depth"
lang: en
track: docker
kind: module
doc: practice
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Practicum: container security in depth

🌐 [Русский](practice.ru.md) · **English**

`no-new-privileges`, seccomp, the process limit, unprivileged ports and secrets in an image. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

```bash
docker pull -q alpine:3.20
```

```text
docker.io/library/alpine:3.20
```

## Part 1. no-new-privileges and seccomp

```bash
docker run --rm alpine:3.20 grep NoNewPrivs proc/self/status
docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs proc/self/status
docker run --rm alpine:3.20 grep Seccomp: proc/self/status                                        # 2 = filtering is on
```

```text
NoNewPrivs:	0
NoNewPrivs:	1
Seccomp:	2
```

## Part 2. The process limit

```bash
docker run --rm --pids-limit 20 alpine:3.20 sh -c 'for i in $(seq 1 40); do sleep 2 & done; wait' 2>&1 | grep -c -i "resource temporarily"   # forks are refused
```

```text
1
```

## Part 3. Non-root and ports below 1024

```bash
MSYS_NO_PATHCONV=1 docker run --rm alpine:3.20 cat /proc/sys/net/ipv4/ip_unprivileged_port_start   # 0: any port is allowed
docker run --rm --user 10001 alpine:3.20 sh -c 'timeout 1 nc -l -p 80; echo "exit $?"'             # listening works
docker run --rm --user 10001 --sysctl net.ipv4.ip_unprivileged_port_start=1024 alpine:3.20 sh -c 'timeout 1 nc -l -p 80; echo "exit $?"'
```

```text
0
exit 143
punt!
Terminated
nc: bind: Permission denied
exit 1
```

**Check:** `exit 143` means `nc` listened until `timeout` stopped it; `Permission denied` means a port below 1024 is refused without the capability.

## Part 4. What switches protection off

⚠️ Проверить: these commands remove the protection of the host and were not run here. They are listed so that such options are recognised in review; run them in a disposable virtual machine only.

```bash
docker run --rm --security-opt seccomp=unconfined alpine:3.20 grep Seccomp: proc/self/status     # no system call filter
docker run --rm --privileged alpine:3.20 grep CapEff proc/self/status                            # every capability
docker run --rm -v /var/run/docker.sock:/var/run/docker.sock:ro alpine:3.20 true                 # :ro does not protect the API
```

## Part 5. Secrets in an image

```bash
mkdir -p /tmp/docker13 && cd /tmp/docker13
printf 'FROM alpine:3.20\nENV TOKEN=abc123\nRUN echo secret > s && rm s\n' > Dockerfile
docker build -q -t learn/leak:1 .
docker history --no-trunc --format '{{.CreatedBy}}' learn/leak:1 | grep -E 'TOKEN|secret'         # visible to anyone with the image
```

```text
sha256:<id>
RUN /bin/sh -c echo secret > s && rm s # buildkit
ENV TOKEN=abc123
```

**Check:** both the `ENV` value and the command with the secret can be read from the image history.

## Cleaning up

```bash
docker rmi learn/leak:1 > /dev/null && echo removed
cd ~ && rm -rf /tmp/docker13
```

```text
removed
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
