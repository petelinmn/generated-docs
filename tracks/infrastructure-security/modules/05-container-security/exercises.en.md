---
title: "Exercises: container security"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 05-container-security
part: 1
tags: [container-security, linux-capabilities, seccomp, namespaces, rootless, no-new-privs, dockerfile, image-scanning, non-root]
status: draft
updated: 2026-12-15
---

# Exercises: container security

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Capabilities

Decode the mask `00000000a80425fb` and find `cap_net_raw` in the list.

<details><summary>Hint</summary>

`capsh --decode`.

</details>

<details><summary>Solution</summary>

The list contains `cap_net_raw`; why would a container need it (ping, for instance)? If not needed — drop it.

</details>

## 2. Linter

Fix the bad Dockerfile so the linter reports no findings.

<details><summary>Hint</summary>

Pin the image, remove curl|sh and ENV, add USER.

</details>

<details><summary>Solution</summary>

`FROM python:3.13-slim@sha256:<64 hex>`; `COPY` instead of `ADD`; pass the secret at run time; `USER 10001`.

</details>

## 3. Rule

Add a check for `--privileged` in `RUN` lines to the linter.

<details><summary>Hint</summary>

A regular expression.

</details>

<details><summary>Solution</summary>

`if ins == 'RUN' and '--privileged' in arg: out.append('privileged')`.

</details>

## 4. Escape

List three run settings that ease escaping a container.

<details><summary>Hint</summary>

Modes and mounts.

</details>

<details><summary>Solution</summary>

`--privileged`, mounting the Docker socket, `--pid=host`/`--network=host`; also write access to host mounts.

</details>
