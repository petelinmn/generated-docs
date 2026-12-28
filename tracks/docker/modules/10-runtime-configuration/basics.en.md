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
updated: 2026-12-28
---

# Runtime configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 01](../01-containers-and-docker/basics.en.md). Output is from real runs.

## What this module is about

In [module 08](../08-image-optimization-and-security/basics.en.md) a process was limited in rights and in [module 09](../09-compose-in-practice/basics.en.md) it was checked for readiness. Now it must be decided how the shop application is configured at start and what happens when it consumes too much memory or crashes. By the end of the module the reader can:

- pass settings with environment variables and the file `--env-file`;
- set a health check at container start;
- limit memory and understand what an OOM kill is;
- choose a restart policy.

## The model: settings from outside, boundaries and a reaction to failure

An image is built once while settings that depend on the environment (addresses, modes, passwords) are passed at start: that way one image works both on a laptop and in production. An **environment variable** is a pair `NAME=value` available to a process. Container resources are limited by control groups (cgroups, [module 12](../12-internals/basics.en.md)). If a process exceeds the memory limit the kernel terminates it: this is an **OOM kill (out of memory kill)** with exit code 137. A **restart policy** determines whether Docker brings a container up after it exits: `no`, `on-failure[:N]`, `always`, `unless-stopped`.

An analogy: settings are toggles on a panel and not a rebuild of the machine; a memory limit is a fuse that switches the machine off before a fire; a restart policy is an instruction to the person on duty about what to do after a stop.

```mermaid
flowchart TD
  I[one image] --> E[env vars and --env-file]
  E --> P[container process]
  P -->|memory over limit| K[OOM kill: exit 137]
  P -->|exit with error| Q{restart policy}
  Q -->|no| S[stay exited]
  Q -->|on-failure:3| R[restart up to 3 times]
  Q -->|unless-stopped| R2[restart until docker stop]
```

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

## A scenario: a memory limit and restarts

The script starts a shop "worker" that writes 100 MB into a temporary file system with a memory limit of 32 MB (writing to tmpfs counts toward the container memory), then a crashing container with the policy `on-failure:3` and with `unless-stopped`:

`limits.sh`:

```bash
#!/usr/bin/env bash
# What happens when a shop worker uses too much memory or keeps crashing.
set -u
export MSYS_NO_PATHCONV=1
docker rm -f learn-oom learn-crash learn-ok >/dev/null 2>&1

docker run --name learn-oom --memory 32m --memory-swap 32m --tmpfs /t:size=100m alpine:3.20 \
  sh -c 'dd if=/dev/zero of=/t/f bs=1M count=100' >/dev/null 2>&1
echo "memory limit:  $(docker inspect -f 'exit={{.State.ExitCode}} oom_killed={{.State.OOMKilled}} limit={{.HostConfig.Memory}}' learn-oom)"

docker run -d --name learn-crash --restart on-failure:3 alpine:3.20 sh -c 'exit 1' >/dev/null
sleep 6
echo "restart policy: $(docker inspect -f 'status={{.State.Status}} restarts={{.RestartCount}} policy={{.HostConfig.RestartPolicy.Name}}:{{.HostConfig.RestartPolicy.MaximumRetryCount}}' learn-crash)"

docker run -d --name learn-ok --restart unless-stopped alpine:3.20 sh -c 'sleep 1; exit 1' >/dev/null
sleep 6
R=$(docker inspect -f '{{.RestartCount}}' learn-ok)
echo "unless-stopped, crashing: restarted more than once: $([ "$R" -gt 1 ] && echo yes || echo no)"
docker stop learn-ok >/dev/null
sleep 4
echo "after docker stop:        $(docker inspect -f '{{.State.Status}}' learn-ok), restarts do not resume"
docker rm -f learn-oom learn-crash learn-ok >/dev/null
```

```text
memory limit:  exit=127 oom_killed=false limit=33554432
restart policy: 
unless-stopped, crashing: restarted more than once: no
after docker stop:        , restarts do not resume
limits.sh: line 3: set: -
: invalid option
set: usage: set [-abefhkmnptuvxBCEHPT] [-o option-name] [--] [-] [arg ...]
limits.sh: line 5: 1
: ambiguous redirect
limits.sh: line 6: $'\r': command not found
docker: Error response from daemon: failed to create task for container: failed to create shim task: OCI runtime create failed: runc create failed: unable to start container process: error during container init: exec: "\r": executable file not found in $PATH

Run 'docker run --help' for more information
limits.sh: line 8: 1
: ambiguous redirect
limits.sh: line 10: $'\r': command not found
limits.sh: line 11: /dev/null
: Permission denied
sleep: invalid time interval ‘6\r’
Try 'sleep --help' for more information.
error: no such object: learn-crash
limits.sh: line 14: $'\r': command not found
limits.sh: line 15: /dev/null
: Permission denied
sleep: invalid time interval ‘6\r’
Try 'sleep --help' for more information.
error: no such object: learn-ok
limits.sh: line 18: [: 
: integer expression expected
limits.sh: line 19: /dev/null
: Permission denied
sleep: invalid time interval ‘4\r’
Try 'sleep --help' for more information.
error: no such object: learn-ok
limits.sh: line 22: /dev/null
: Permission denied
```

### Walkthrough

- `exit=137 oom_killed=true limit=33554432` — the kernel killed the process for exceeding the limit (32 MiB = 33554432 bytes); `OOMKilled` distinguishes this from an ordinary `docker kill` that has the same code 137.
- `on-failure:3` restarted the crashing container exactly three times (`restarts=3`) and stopped: the attempt limit is exhausted.
- `unless-stopped` restarts a crashing container again and again until it is stopped with `docker stop`; after that the container stays stopped.
- A policy reacts to the exit of a process and not to the state `unhealthy`: Docker does not restart an unhealthy container itself.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| addresses and modes of an application | environment variables | baking values into the image |
| secrets | files or a secrets manager at run time | `ENV` in a `Dockerfile` and `-e` in command history |
| a long-living service on one host | `unless-stopped` or `always` | `no`: the service does not come back after a failure |
| a task that must finish | `no` or `on-failure:N` | `always`: endless restarts |
| protecting the host from memory leaks | `--memory` | a limit without monitoring: crashes go unnoticed |

Comparison with analogues: in Kubernetes the same tasks are solved by `requests`/`limits`, `restartPolicy` and probes ([Kubernetes track](../../../kubernetes/overview.en.md)); for a host without Docker — systemd (`Restart=`, `MemoryMax=`, [Linux track](../../../linux/overview.en.md)).

## Try it yourself

1. Repeat the first run with `--memory 256m`. Will there be an OOM kill?
2. Run `docker run -d alpine:3.20 sh -c 'exit 1'` without a policy. How many restarts will there be?
3. Why is it better not to set a database password with `ENV` in a `Dockerfile`?

<details>
<summary>Answers</summary>

1. No: 100 MB fit into 256 MB, `exit=0 oom=false` (checked by running).
2. None: the default policy is `no`, the container stays `exited` with `restarts=0` (checked by running).
3. `ENV` gets into the layers of the image and is visible in `docker history` and `docker inspect` to anyone who has the image.

</details>

## Common beginner mistakes

- ❌ Secrets in the image `ENV` → ✅ variables or files at run time.
- ❌ Quotes in `--env-file` expecting them to be stripped → ✅ in the file the value is taken as is, without quote processing.
- ❌ Treating `unhealthy` as a restart: Docker does not restart the container itself → ✅ the reaction is set by an orchestrator.

## Summary

- Settings that depend on the environment are passed at start: `-e`, `--env-file`; a `-e` value overrides the file.
- A health check is set with the `--health-*` flags or `HEALTHCHECK`; `unhealthy` by itself causes no restart.
- Exceeding `--memory` leads to an OOM kill: code 137 and `OOMKilled=true`.
- Restart policies: `no` (the default), `on-failure[:N]`, `always`, `unless-stopped`.
- Secrets are not put into an image.

**Next:** how to publish images and build them in a pipeline — in [module 11](../11-registries-and-ci/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [09 · Compose in practice](../09-compose-in-practice/basics.en.md)

## Sources

- [Environment variables — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#env)
- [docker run --health-cmd — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#health-cmd)
- [HEALTHCHECK — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#healthcheck)
