---
title: "Image optimization and security: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Image optimization and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 03](../03-dockerfile/basics.en.md). Output is from real runs.

## What this module is about

[Module 07](../07-multi-stage-and-buildkit/basics.en.md) made an image smaller by removing build tools from it. But a running container is dangerous by default: the process runs as root and the file system is writable. If the shop application is broken into, the attacker gets these rights. By the end of the module the reader can:

- choose a base image considering size and compatibility;
- run a process not as root with the directive `USER`;
- make the file system of a container read-only;
- take unneeded privileges (capabilities) away from a process.

## The model: the fewer rights and tools, the less damage

Container protection is built on the principle of **least privilege**: a process is given only what it needs to work. **root** is the user with UID 0 who is allowed almost everything inside a container. A **capability** is a separate kernel right (for example to change a file owner) into which the omnipotence of root is divided. The smaller the image base and privileges, the smaller the attack surface: there is nothing to run and nothing to use. The restrictions do not replace each other but add up.

An analogy: a courier is given a key only to the needed door and no keys to the warehouse, and the warehouse is also locked for the shift.

```mermaid
flowchart TD
  A[attacker takes over the app process] --> U{runs as root?}
  U -->|no: USER 10001| L1[limited rights]
  U -->|yes| R[full rights in the container]
  L1 --> F{read-only file system?}
  F -->|yes| L2[cannot replace files]
  L2 --> C{capabilities dropped?}
  C -->|yes| L3[cannot change owners, bind low ports, etc.]
```

## Base image size

```console
# base image sizes (docker image inspect .Size)
alpine:3.20: 4 MB
python:3.12-alpine: 18 MB
python:3.12-slim: 43 MB
```

The size sets the lower bound of the final image. `alpine` (musl libc) is the smallest, `slim` is a trimmed Debian (glibc). The choice is a trade-off between size and compatibility: binary packages built for glibc may not work on Alpine.

## Running as non-root

```dockerfile
FROM alpine:3.20
RUN adduser -D -u 10001 appuser
USER appuser
CMD ["id"]
```

```console
$ docker run --rm alpine:3.20 id   # default: root
uid=0(root) gid=0(root) groups=0(root),0(root),1(bin),2(daemon),3(sys),4(adm),6(disk),10(wheel),11(floppy),20(dialout),26(tape),27(video)
$ docker run --rm learn/nonroot:1  # USER appuser
uid=10001(appuser) gid=10001(appuser) groups=10001(appuser)
```

By default the process is root. The `USER` instruction switches the next steps and the run to the user `appuser`; a numeric UID (`10001`) is more reliable than a name. Then a compromise of the application does not give root rights inside the container.

## A read-only file system

```console
$ docker run --rm --read-only alpine:3.20 sh -c "echo x > /f"
sh: can't create /f: Read-only file system
$ docker run --rm --read-only --tmpfs /tmp alpine:3.20 sh -c "echo x > /tmp/f && echo ok"
ok
```

`--read-only` forbids writing to the root file system; for temporary files add `--tmpfs` or a volume ([module 04](../04-volumes-and-data/basics.en.md)). An attacker cannot replace the application's files.

## A scenario: one image with and without restrictions

The `Dockerfile` creates the user `appuser` with UID 10001 and switches to it by the numeric UID:

```dockerfile
FROM alpine:3.20
RUN adduser -D -u 10001 appuser
USER 10001
CMD ["id"]
```

The script runs commands in different modes and prints the first line of each answer:

`harden.sh`:

```bash
#!/usr/bin/env bash
# The same shop image, run with defaults and with restrictions.
set -u
export MSYS_NO_PATHCONV=1
docker build -q -t learn/shop-app:1 ctx >/dev/null
try() { echo "$1: $(docker run --rm "${@:2}" 2>&1 | head -1 | cut -c1-70)"; }
try "default image, id            " alpine:3.20 id -un
try "USER 10001, id               " learn/shop-app:1 id -un
try "root, chown                  " alpine:3.20 sh -c 'touch /f && chown 1:1 /f && echo chown ok'
try "root, cap-drop ALL, chown    " --cap-drop ALL alpine:3.20 sh -c 'touch /f && chown 1:1 /f && echo chown ok'
try "read-only, write /f          " --read-only alpine:3.20 sh -c 'echo x > /f && echo write ok'
try "read-only + tmpfs, write /tmp" --read-only --tmpfs /tmp alpine:3.20 sh -c 'echo x > /tmp/f && echo write ok'
try "nonroot, write /etc          " learn/shop-app:1 sh -c 'echo x > /etc/f && echo write ok'
docker rmi learn/shop-app:1 >/dev/null
```

```text
default image, id            : root
USER 10001, id               : appuser
root, chown                  : chown ok
root, cap-drop ALL, chown    : chown: /f: Operation not permitted
read-only, write /f          : sh: can't create /f: Read-only file system
read-only + tmpfs, write /tmp: write ok
nonroot, write /etc          : sh: can't create /etc/f: Permission denied
```

### Walkthrough

- The ordinary image runs as `root` and the image with `USER 10001` as `appuser`.
- Root can change a file owner (`chown ok`) but with `--cap-drop ALL` gets `Operation not permitted`: the right `CHOWN` is taken away and root in the container is no longer omnipotent.
- `--read-only` forbids writing to the root file system (`Read-only file system`) and with `--tmpfs /tmp` writing to a temporary folder works.
- An unprivileged user cannot write to `/etc` (`Permission denied`): file permissions now apply.
- Each restriction closes its own attack path so they are applied together.

## When to use what

| Measure | Suits | Does not suit, better |
|---|---|---|
| `USER` with a numeric UID | any service that does not need root | if a port below 1024 is needed: grant the needed right or publish another port |
| `--read-only` + `--tmpfs`/a volume | services that write only to known folders | an application that writes all over the file system |
| `--cap-drop ALL` and granting the needed one | almost all services | `--privileged`: switches the protection off entirely |
| `alpine` | minimal size | binary packages for glibc: `slim` is better |

Comparison with analogues: in Kubernetes the same measures are set by the field `securityContext` ([Kubernetes track](../../../kubernetes/overview.en.md)); more about threats is in [module 13](../13-security-deep-dive/basics.en.md) and in the [infrastructure security](../../../infrastructure-security/overview.en.md) track.

## Try it yourself

1. Run `docker run --rm --user 10001 alpine:3.20 id`. How does the result differ from an image with `USER`?
2. Run a container with `--read-only` and a volume, writing a file into the volume. Will it work?
3. Why is a numeric UID more reliable than a user name?

<details>
<summary>Answers</summary>

1. `uid=10001 gid=0(root)`: there is no user with such a UID in the image, no name is determined and the group stays `root` (checked by running). In the image with `USER` both the user and the group were created.
2. Yes: the volume is attached outside the root file system and writing into it works (checked: `write ok`).
3. A number does not depend on the `/etc/passwd` file of the image and matches the owner of files on volumes and in Kubernetes, which check UIDs.

</details>

## Common beginner mistakes

- ❌ Leaving root in the image → ✅ `USER` with a numeric UID.
- ❌ `--privileged` "to make it work" → ✅ find the needed right (capability) or path.
- ❌ Taking `python:3.12` where `slim`/`alpine` is enough → ✅ measure the size.

## Summary

- The base image sets the lower bound of size; `alpine` is small, `slim` is more compatible.
- By default a process runs as root; `USER` with a numeric UID reduces the damage of a break-in.
- `--read-only` forbids writing to the root file system; temporary data goes to `--tmpfs` or a volume.
- `--cap-drop ALL` takes kernel rights away even from root; needed ones are added one by one.
- The measures add up; `--privileged` switches the protection off entirely.

**Next:** running several services with readiness checks, profiles and overrides — in [module 09](../09-compose-in-practice/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [07 · Multi-stage builds and BuildKit](../07-multi-stage-and-buildkit/basics.en.md)

## Sources

- [Best practices — Docker Docs](https://docs.docker.com/build/building/best-practices/)
- [USER — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#user)
- [docker run --read-only](https://docs.docker.com/reference/cli/docker/container/run/#read-only)
