---
title: "Exercises: Docker security: deep dive"
lang: en
track: docker
kind: module
doc: exercises
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Exercises: Docker security: deep dive

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 NoNewPrivs

**Task:** compare `NoNewPrivs` without the flag and with `--security-opt no-new-privileges`.

**Expected result:** `0` and `1`.

<details><summary>Hint</summary>

`grep NoNewPrivs /proc/self/status`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm alpine:3.20 grep NoNewPrivs /proc/self/status
docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs /proc/self/status
```

</details>

## 2. 🟡 The process limit

**Task:** check that with `--pids-limit 20` spawning 40 processes gives an error.

**Expected result:** a `Resource temporarily unavailable` line.

<details><summary>Hint</summary>

A `sleep 2 &` loop and `wait`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --pids-limit 20 alpine:3.20 sh -c 'for i in $(seq 1 40); do sleep 2 & done; wait' 2>&1 | grep -i "resource temporarily" | head -1
```

</details>

## 3. 🟡 Port 80 as non-root

**Task:** find out whether a process with UID 10001 can listen on port 80 in a container.

**Expected result:** `0` — the lower bound of unprivileged ports; `nc` gets no refusal.

<details><summary>Hint</summary>

Read the sysctl `ip_unprivileged_port_start`.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --user 10001 alpine:3.20 cat /proc/sys/net/ipv4/ip_unprivileged_port_start   # 0
docker run --rm --user 10001 --cap-drop ALL alpine:3.20 sh -c 'nc -l -p 80 -w 1; echo exit=$?'  # nc: timeout, exit=1
```

</details>

## 4. 🔴 Minimal rights

**Task:** start a container with `--user 10001`, `--read-only`, `--cap-drop ALL`, `no-new-privileges` and `--pids-limit 50` and check `NoNewPrivs` and `CapEff`.

**Expected result:** `NoNewPrivs: 1` and `CapEff: 0000000000000000`.

<details><summary>Hint</summary>

Combine the flags in one command.

</details>

<details><summary>Solution</summary>

```bash
docker run --rm --user 10001 --read-only --cap-drop ALL \
  --security-opt no-new-privileges --pids-limit 50 alpine:3.20 \
  sh -c 'grep -E "NoNewPrivs|CapEff" /proc/self/status'
```

</details>
