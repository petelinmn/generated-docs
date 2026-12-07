---
title: "Exercises: hadolint"
lang: en
track: docker
kind: library
doc: exercises
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# Exercises: hadolint

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Fix the CMD form

**Task:** fix the file so `--check` stays quiet.

**Expected result:** no findings.

<details><summary>Hint</summary>

JSON form.

</details>

<details><summary>Solution</summary>

```dockerfile
FROM alpine:3.22
CMD ["echo", "hello"]
```

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, no warnings found.
exit=0
```

</details>

## 2. Instruction casing

**Task:** explain the finding.

**Expected result:** a casing rule.

<details><summary>Hint</summary>

keep instructions consistent.

</details>

<details><summary>Solution</summary>

```dockerfile
FROM alpine:3.22
run echo hi
```

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, 1 warning has been found!
WARNING: ConsistentInstructionCasing - https://docs.docker.com/go/dockerfile/rule/consistent-instruction-casing/
exit=1
```

</details>

## 3. A secret in ENV

**Task:** see what the check says about a token in `ENV`.

**Expected result:** a secret warning.

<details><summary>Hint</summary>

pass it with `--mount=type=secret`.

</details>

<details><summary>Solution</summary>

```dockerfile
FROM alpine:3.22
ENV API_TOKEN=demo
```

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, 1 warning has been found!
WARNING: SecretsUsedInArgOrEnv - https://docs.docker.com/go/dockerfile/rule/secrets-used-in-arg-or-env/
exit=1
```

</details>
