---
title: "Exercises: kubectx and kubens"
lang: en
track: kubernetes
kind: library
doc: exercises
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Exercises: kubectx and kubens

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 There and back

**Task:** switch to `learn-prod` and return with one command.

**Expected result:** the previous context becomes current again.

<details><summary>Hint</summary>

`kubectx -`.

</details>

<details><summary>Solution</summary>

```console
$ kubectx learn-dev
✔ Switched to context "learn-dev".
$ kubectx learn-prod
✔ Switched to context "learn-prod".
$ kubectx -
✔ Switched to context "learn-dev".
$ kubectx -c
learn-dev
```

</details>

## 2. 🟡 Checking without switching

**Task:** find the namespace of the `learn-prod` context without switching.

**Expected result:** `learn-ctx-b`, the current context unchanged.

<details><summary>Hint</summary>

`kubectl config view --minify --context`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl config view --minify --context learn-prod -o jsonpath='{.contexts[0].context.namespace}'; echo
learn-ctx-b
$ kubectx -c
learn-dev
```

</details>

## 3. 🔴 An isolated terminal

**Task:** make a copy of the kubeconfig and switch the namespace only in it.

**Expected result:** the value in the main file stays.

<details><summary>Hint</summary>

`KUBECONFIG=./copy kubens …`.

</details>

<details><summary>Solution</summary>

```console
$ cp "$KUBECONFIG" ./copy
$ KUBECONFIG=./copy kubens learn-ctx-b
✔ Active namespace is "learn-ctx-b"
$ KUBECONFIG=./copy kubens -c
learn-ctx-b
$ kubens -c
learn-ctx-a
```

</details>
