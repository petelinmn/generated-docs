---
title: "Exercises: k9s"
lang: en
track: kubernetes
kind: library
doc: exercises
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Exercises: k9s

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 Describe a pod

**Task:** in k9s open the pods of `learn-k9s` and describe any of them.

**Expected result:** in k9s: `:pod learn-k9s` ⏎, `d`. Below is the verified `kubectl` equivalent.

<details><summary>Hint</summary>

the `:pod` command takes a namespace.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-k9s describe deploy web | grep -E '^(Name|Replicas|Selector):'
Name:                   web
Selector:               app=web
Replicas:               2 desired | 2 updated | 2 total | 2 available | 0 unavailable
```

</details>

## 2. 🟡 Restarting a Deployment

**Task:** restart `web` from the `:deploy` view.

**Expected result:** in k9s: `:deploy` ⏎, select `web`, `r`. The equivalent is below.

<details><summary>Hint</summary>

the `r` key restarts.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-k9s rollout restart deploy/web
deployment.apps/web restarted
$ kubectl -n learn-k9s rollout status deploy/web --timeout=180s
deployment "web" successfully rolled out
```

</details>

## 3. 🔴 Cleanup

**Task:** delete the example namespace.

**Expected result:** in k9s: `:ns` ⏎, select `learn-k9s`, `ctrl-d`. The equivalent is below.

<details><summary>Hint</summary>

`ctrl-d` asks for confirmation.

</details>

<details><summary>Solution</summary>

```console
$ kubectl delete ns learn-k9s --wait=true
namespace "learn-k9s" deleted
```

</details>
