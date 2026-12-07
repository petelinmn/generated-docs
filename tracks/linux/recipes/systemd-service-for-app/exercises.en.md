---
title: "Exercises: A systemd service for an application"
lang: en
track: linux
kind: recipe
doc: exercises
slug: systemd-service-for-app
part: 2
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# Exercises: A systemd service for an application

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. PID and user

**Task:** print the user of the service's main process.

**Expected result:** a user other than `root`.

<details><summary>Hint</summary>

`systemctl show -p MainPID --value`.

</details>

<details><summary>Solution</summary>

```console
$ ps -o user= -p $(systemctl show hello -p MainPID --value)
61895
```

</details>

## 2. Raise a limit

**Task:** add a drop-in with `MemoryMax=300M` and check the value.

**Expected result:** 314572800 bytes.

<details><summary>Hint</summary>

a file in `hello.service.d`.

</details>

<details><summary>Solution</summary>

```console
$ printf '%s\n' '[Service]' 'MemoryMax=300M' > /etc/systemd/system/hello.service.d/mem.conf
$ systemctl daemon-reload
$ systemctl show hello -p MemoryMax
MemoryMax=314572800
```

</details>

## 3. Check autostart

**Task:** disable and re-enable autostart, showing the state.

**Expected result:** `disabled`, then `enabled`.

<details><summary>Hint</summary>

`is-enabled`.

</details>

<details><summary>Solution</summary>

```console
$ systemctl disable hello 2>/dev/null; systemctl is-enabled hello
disabled
$ systemctl enable hello 2>/dev/null; systemctl is-enabled hello
enabled
```

</details>
