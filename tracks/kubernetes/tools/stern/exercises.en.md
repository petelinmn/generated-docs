---
title: "Exercises: stern"
lang: en
track: kubernetes
kind: library
doc: exercises
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Exercises: stern

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 Logs of one application

**Task:** show the last line of every container of the `api` pod.

**Expected result:** one line `api tick N` with a prefix.

<details><summary>Hint</summary>

`--no-follow --tail 1`.

</details>

<details><summary>Solution</summary>

```console
$ stern -n learn-stern api --no-follow --tail 1 2>/dev/null
api-<hash>-wjn67 app api tick 1
```

</details>

## 2. 🟡 Errors only

**Task:** print the `ERROR` lines of the `app` container of the `web` pods, without sidecar lines and without prefixes.

**Expected result:** only `ERROR request … failed` lines.

<details><summary>Hint</summary>

`-c app -i ERROR --only-log-lines`.

</details>

<details><summary>Solution</summary>

```console
$ stern -n learn-stern web -c app -i ERROR --no-follow --tail 6 --only-log-lines | sort | head -3
web-59fd559978-c4qqh app ERROR request 45 failed
web-59fd559978-c4qqh app ERROR request 48 failed
web-59fd559978-qzvpr app ERROR request 45 failed
```

</details>

## 3. 🟡 JSON for a script

**Task:** get the message and the container name of the `api` pod in one line through a template.

**Expected result:** a line like `app: api tick N`.

<details><summary>Hint</summary>

`--template` with `{{.ContainerName}}` and `{{.Message}}`.

</details>

<details><summary>Solution</summary>

```console
$ stern -n learn-stern api --no-follow --tail 1 --template '{{.ContainerName}}: {{.Message}}{{"\n"}}'
app: api tick 1
+ api-5f4d99fcf4-wjn67 › app
- api-5f4d99fcf4-wjn67 › app
```

</details>

## 4. 🔴 Cleanup

**Task:** delete the `learn-stern` namespace and make sure stern finds no pods.

**Expected result:** stern exits with no output.

<details><summary>Hint</summary>

`kubectl delete ns`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl delete ns learn-stern --wait=true
namespace "learn-stern" deleted
$ stern -n learn-stern api --no-follow; echo "exit=$?"
exit=0
```

</details>
