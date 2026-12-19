---
title: "kubectx and kubens: basic theory"
lang: en
track: kubernetes
kind: library
doc: basics
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubectx and kubens: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

For a first acquaintance. The examples were run with a copy of a kubeconfig so as not to change the working configuration; the contexts `learn-dev` and `learn-prod` pointing to one kind cluster were created in it.

## Installation

These are two binaries from one repository: GitHub releases, `brew install kubectx` (installs both), `kubectl krew install ctx ns` (the commands `kubectl ctx` and `kubectl ns`). If `fzf` is installed, running without arguments opens an interactive picker.

> ⚠️ Check: the interactive mode with `fzf` and installation through krew were not run here.

## Preparing contexts

```console
$ kubectl config set-context learn-dev --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1 --namespace=learn-ctx-a
Context "learn-dev" created.
$ kubectl config set-context learn-prod --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1 --namespace=learn-ctx-b
Context "learn-prod" created.
```

## Listing and switching

```console
$ kubectx
kind-learn-k8s-1
learn-dev
learn-prod
$ kubectx -c
kind-learn-k8s-1
```

```console
$ kubectx learn-dev
✔ Switched to context "learn-dev".
$ kubectx -c
learn-dev
$ kubectx learn-prod
✔ Switched to context "learn-prod".
$ kubectx -
✔ Switched to context "learn-dev".
$ kubectx -c
learn-dev
```

`kubectx -` returns to the previous context.

## Namespaces

`kubens` changes the namespace **in the current context**:

```console
$ kubens | grep learn
learn-ctx-a
learn-ctx-b
```

```console
$ kubens -c
learn-ctx-a
$ kubens learn-ctx-b
✔ Active namespace is "learn-ctx-b"
$ kubens -c
learn-ctx-b
$ kubens -
✔ Active namespace is "learn-ctx-a"
$ kubens -c
learn-ctx-a
```

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Local cluster and kubectl](../../modules/03-local-cluster-and-kubectl/overview.en.md)

## Sources

- [kubectx: README](https://github.com/ahmetb/kubectx#readme)
- [Kubernetes: Organizing cluster access using kubeconfig](https://kubernetes.io/docs/concepts/configuration/organize-cluster-access-kubeconfig/)
