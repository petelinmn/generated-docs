---
title: "kubectx and kubens: contexts and namespaces"
lang: en
track: kubernetes
kind: library
doc: overview
slug: kubectx-kubens
part: 1
levels: [1, 2, 3, 4]
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-19
---

# kubectx and kubens: contexts and namespaces

🌐 [Русский](overview.ru.md) · **English**

> Tools: `kubectx` and `kubens` — quick switching of contexts and namespaces in a kubeconfig.

## In short

In `kubectl` a context (cluster, user and namespace) is changed with the long command `kubectl config use-context …`, and the namespace with `kubectl config set-context --current --namespace=…`. `kubectx` and `kubens` do the same with a short command, show the list and remember the previous value (`-`). Both change the **kubeconfig file**, not the terminal session. Version in the examples: kubectx 0.11.0 (built with `go install`, `--version` prints `v0.0.0+unknown`), kind, Kubernetes 1.37.0.

## Key ideas

- `kubectx` is for contexts, `kubens` for the namespaces of the current context.
- With no arguments — a list; `-c` — the current value; `-` — the previous one.
- A switch is written into the kubeconfig and affects every terminal that uses that file.
- `kubectx NEW=OLD` renames, `kubectx -d` deletes a context (the cluster and user entries stay).
- `kubens` refuses a non-existent namespace without `--force`.
- For a single command without switching use `kubectl --context` and `-n`.

## Minimal example

```console
$ kubectl config set-context learn-dev --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1 --namespace=learn-ctx-a
Context "learn-dev" created.
$ kubectl config set-context learn-prod --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1 --namespace=learn-ctx-b
Context "learn-prod" created.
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

## When to use and when not

| Situation | Solution |
|---|---|
| You often switch between clusters | `kubectx` |
| One command against another cluster | `kubectl --context … -n …` |
| A script or CI | explicit `--context`/`-n`, not switching |
| Production must not be mixed up | a separate kubeconfig or a separate shell |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands in order, with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | listing and switching contexts and namespaces |
| [2. Advanced theory](advanced.en.md) | renaming, deleting, a separate shell, safety |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes tools/kubectx-kubens level 5` |
| 6. Tests | not created yet — `/learn kubernetes tools/kubectx-kubens level 6` |

## Related materials

- [03 · Local cluster and kubectl](../../modules/03-local-cluster-and-kubectl/overview.en.md)
- [10 · Namespaces and RBAC](../../modules/10-namespaces-and-rbac/overview.en.md)
- [k9s](../k9s/overview.en.md)
- [stern](../stern/overview.en.md)
