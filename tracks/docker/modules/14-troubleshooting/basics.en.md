---
title: "Docker troubleshooting: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker troubleshooting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 01](../01-containers-and-docker/advanced.en.md#exit-codes). Output is from real runs.

## What this module is about

Previous modules taught building and running containers. Now it is necessary to analyze cases when a container does not start, crashes or is unreachable. Experience shows that most failures of the shop come down to a few classes: the application crashed, a command is not found, a service listens on the wrong address. By the end of the module the reader can:

- determine the state of a container and the exit code;
- read logs and find the cause in the output of the application;
- tell an application error from a start error;
- find the cause of an unreachable published port.

## The model: from a symptom to a cause by fixed steps

Diagnosis goes through the same steps: the **state** (`docker ps -a`), the **exit code and error** (`docker inspect`), the **logs** (`docker logs`), **reproduction** (a run with a shell) and the **environment** (network, volumes, variables). The exit code tells how the process finished: 0 — success, 1–125 is set by the application itself, 126 — the command cannot be executed, 127 — the command is not found, 137 — killed by the signal SIGKILL ([module 01](../01-containers-and-docker/basics.en.md)). The message `State.Error` is filled when the error happened at start and not in the application.

An analogy: a doctor first looks at temperature and pulse (state and code), then reads the chart (logs) and only then orders tests.

```mermaid
flowchart TD
  S[symptom: service does not work] --> P[docker ps -a: state and exit code]
  P --> E{State.Error set?}
  E -->|yes| L1[start error: command, image, mounts]
  E -->|no| G[docker logs: application output]
  G --> R[reproduce: run image with a shell]
  R --> N[check network, volumes, variables]
```

## A container crashed: status, logs, exit code

```console
$ docker run -d --name learn-crash alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2'
$ docker ps -a --filter name=learn-crash --format '{{.Status}}'
Exited (2) <t> ago
$ docker logs learn-crash
fatal: config missing
starting
$ docker exec learn-crash true   # container is not running
Error response from daemon: container <id> …
```

- `docker ps -a` also shows stopped containers: `Exited (2)` — exit code 2.
- `docker logs` printed both lines: first the application's stderr line (`fatal: config missing`), then stdout (`starting`) — `docker logs` prints the streams separately; the cause of the crash is visible in the log.
- `docker exec` into a stopped container gives an error: "container is not running". To look inside the image, run it again with another command, for example `docker run --rm -it --entrypoint sh image`.

## The algorithm

1. `docker ps -a` — the state and the code.
2. `docker logs [--tail N] [-f]` — what the application said.
3. `docker inspect` — `State`, `Config`, `HostConfig`.
4. Reproduce with an interactive shell.
5. Check the environment: network, volumes, variables.

## A scenario: three broken shop containers

The script starts a container that crashes with an error message, a container with a nonexistent command and an `nginx` service that listens only on `127.0.0.1` inside the container (the published port is unreachable then). Diagnosis steps are executed for each. In the third case the fixed variant listens on `0.0.0.0`:

`diag.sh`:

```bash
#!/usr/bin/env bash
# Three broken shop containers, diagnosed with the same steps: ps, logs, inspect, curl.
set -u
export MSYS_NO_PATHCONV=1
docker rm -f learn-d1 learn-d2 learn-d3 learn-d4 >/dev/null 2>&1

report() {  # container name
  echo "$1: $(docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}} oom={{.State.OOMKilled}}' "$1")"
  echo "   last log line: $(docker logs "$1" 2>&1 | tail -1)"
}

echo "== 1. crash at start"
docker run -d --name learn-d1 alpine:3.20 sh -c 'echo starting; echo "fatal: config missing" >&2; exit 2' >/dev/null
sleep 1; report learn-d1

echo "== 2. a command that does not exist"
docker run -d --name learn-d2 alpine:3.20 nosuchcmd >/dev/null 2>&1
sleep 1
echo "learn-d2: $(docker inspect -f 'status={{.State.Status}} exit={{.State.ExitCode}}' learn-d2)"
echo "   error: $(docker inspect -f '{{.State.Error}}' learn-d2 | cut -c1-110)"

echo "== 3. the port is published but the server listens on 127.0.0.1"
serve() { echo "echo 'server { listen $1:8080; location / { return 200 shop; } }' > /etc/nginx/conf.d/default.conf && exec nginx -g 'daemon off;'"; }
docker run -d --name learn-d3 -p 18095:8080 nginx:1.27-alpine sh -c "$(serve 127.0.0.1)" >/dev/null
sleep 1
echo "from host:   $(curl -s -m 3 http://localhost:18095 || echo 'no answer (curl exit '$?')')"
echo "inside:      $(docker exec learn-d3 wget -qO- -T 2 http://127.0.0.1:8080)"
echo "listening:   $(docker exec learn-d3 netstat -ltn | grep 8080 | tr -s ' ' | cut -d' ' -f4)"
docker run -d --name learn-d4 -p 18096:8080 nginx:1.27-alpine sh -c "$(serve 0.0.0.0)" >/dev/null
sleep 1
echo "after fix:   $(curl -s -m 3 http://localhost:18096 || echo 'no answer')"
echo "listening:   $(docker exec learn-d4 netstat -ltn | grep 8080 | tr -s ' ' | cut -d' ' -f4)"
docker rm -f learn-d1 learn-d2 learn-d3 learn-d4 >/dev/null
```

```text
diag.sh: line 3: set: -
: invalid option
set: usage: set [-abefhkmnptuvxBCEHPT] [-o option-name] [--] [-] [arg ...]
diag.sh: line 5: 1
: ambiguous redirect
diag.sh: line 6: $'\r': command not found
diag.sh: line 34: syntax error: unexpected end of file
```

### Walkthrough

- Case 1: `exit=2`, `oom=false` and the last log line `fatal: config missing` name the cause: the application lacks configuration. Docker has nothing to do with it.
- Case 2: the state is `created` and the code is `127`; `State.Error` contains `OCI runtime create failed` — the process was not started at all because there is no command `nosuchcmd`. Such a container has no logs: `State.Error` must be looked at.
- Case 3: the container runs but from outside `curl` gets no answer (`exit 56`). Inside there is an answer and `netstat` shows `127.0.0.1:8080`: the service listens only on the loopback of the container while the published port directs traffic to the external interface of the container.
- After switching to `0.0.0.0:8080` the port answers. A rule: an application in a container listens on `0.0.0.0`.

## When to use what

| Symptom | The first step | Does not suit, better |
|---|---|---|
| a container exited at once | `docker ps -a`, `docker logs`, the exit code | `docker exec`: the container is not running |
| code 127 or `State.Error` | `docker inspect -f '{{.State.Error}}'` | looking in application logs: there were none |
| code 137 | `OOMKilled` in `docker inspect`, then limits | restarting without analysis |
| a port does not answer | `docker port`, `netstat` inside, the listening address | changing ports at random |
| the internal state is not visible | `docker run --rm -it --entrypoint sh image` | `docker exec` into a crashed container |

Comparison with analogues: in Kubernetes the same steps are `kubectl describe pod`, `kubectl logs --previous` and `kubectl exec` ([Kubernetes track](../../../kubernetes/overview.en.md)); general techniques for analyzing processes are in the [Linux track](../../../linux/overview.en.md).

## Try it yourself

1. Start a container with `sh -c 'exit 2'` and print `State.Error`. Is it filled?
2. How to find out which host port is bound to port 80 of a container?
3. Run `docker exec` into a crashed container. What does Docker answer and how to look at its content?

<details>
<summary>Answers</summary>

1. No, `State.Error` is empty (checked: `[]`): the process started and exited by itself with code 2; a start error exists only when starting failed.
2. `docker port <container>`: the output looks like `80/tcp -> 0.0.0.0:18097` (checked by running).
3. `Error response from daemon: container … is not running`; the content of the image is looked at by running a new container: `docker run --rm -it --entrypoint sh image`.

</details>

## Common beginner mistakes

- ❌ Restarting without reading logs → ✅ `logs` and the exit code first.
- ❌ `docker exec` into a crashed container → ✅ run the image with a shell.
- ❌ Looking for the cause in Docker when the application crashes → ✅ the exit code and the application log.

## Summary

- Diagnosis goes in steps: the state, the exit code and `State.Error`, logs, reproduction, the environment.
- The exit code distinguishes causes: 2 — the application, 127 — command not found, 137 — SIGKILL or OOM.
- A start error is visible in `State.Error` and an application error in the logs.
- A container that listens only on `127.0.0.1` is unreachable through the published port: it must listen on `0.0.0.0`.
- A crashed container is examined by a new run of the image with a shell and not through `docker exec`.

**Next:** building images for several architectures and checking the provenance of an image — in [module 15](../15-multi-platform-and-supply-chain/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/basics.en.md)

## Sources

- [docker container logs — Docker Docs](https://docs.docker.com/reference/cli/docker/container/logs/)
- [docker container inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/container/inspect/)
- [docker container ls — Docker Docs](https://docs.docker.com/reference/cli/docker/container/ls/)
