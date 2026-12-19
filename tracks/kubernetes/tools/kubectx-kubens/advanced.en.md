---
title: "kubectx and kubens: advanced theory"
lang: en
track: kubernetes
kind: library
doc: advanced
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# kubectx and kubens: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

Builds on the [basics](basics.en.md).

## Non-existent values

```console
$ kubectx nope; echo "exit=$?"
exit=1
error: failed to switch context: no context exists with the name: "nope"
```

```console
$ kubens no-such-ns; echo "exit=$?"
exit=1
error: no namespace exists with name "no-such-ns"
$ kubens no-such-ns --force
✔ Active namespace is "no-such-ns"
$ kubens -c
no-such-ns
$ kubens -u
✔ Active namespace is "default".
$ kubens -c
default
```

`kubens` checks that the namespace exists in the cluster; `--force` writes the name without a check — handy when you have no permission to list namespaces, and dangerous with a typo. `kubens -u` returns to `default`.

## Renaming

```console
$ kubectx stage=learn-dev
✔ Context learn-dev renamed to stage.
$ kubectx
kind-learn-k8s-1
learn-prod
stage
$ kubectx learn-dev=stage
✔ Context stage renamed to learn-dev.
```

## Deleting

```console
$ kubectl config set-context tmp --cluster=kind-learn-k8s-1 --user=kind-learn-k8s-1
Context "tmp" created.
$ kubectx -d tmp
✔ Deleted context tmp.
$ kubectx
kind-learn-k8s-1
learn-dev
learn-prod
$ kubectl config get-users -o name 2>/dev/null || kubectl config view -o jsonpath='{.users[*].name}'; echo
kind-learn-k8s-1
```

`kubectx -d` removes only the context entry: the cluster and the user stay in the file.

## Unsetting the current context

```console
$ kubectx -u
✔ Active context unset for kubectl.
$ kubectx -c; echo "exit=$?"
exit=1
error: current-context is not set
$ kubectx learn-dev
✔ Switched to context "learn-dev".
```

After `-u` the `kubectl` commands do not know which cluster to connect to until you pick a context again — a protection against an accidental command.

## The same without kubectx

```console
$ kubectl config use-context learn-dev
Switched to context "learn-dev".
$ kubectl config set-context --current --namespace=learn-ctx-a
Context "learn-dev" modified.
$ kubectl config view --minify -o jsonpath='{.contexts[0].context.namespace}'; echo
learn-ctx-a
```

## Without switching

For a single command you do not need to switch the context:

```console
$ kubectl --context learn-prod config view --minify -o jsonpath='{.contexts[0].name}'; echo
learn-prod
$ kubectx -c
learn-dev
```

The `--context` flag applies to one call and writes nothing.

## Isolating a terminal

Switching changes a shared file. For two terminals to look at different clusters, give each its own file through `KUBECONFIG`:

```console
$ cp "$KUBECONFIG" ./one-off && KUBECONFIG=./one-off kubectx learn-prod && KUBECONFIG=./one-off kubectx -c
learn-prod
✔ Switched to context "learn-prod".
$ kubectx -c
learn-dev
```

The switch in the copy did not touch the main file. `kubectx -s <name>` opens a shell scoped to one context.

> ⚠️ Check: `kubectx -s` and `-r` (a read-only shell) open an interactive shell and were not run here.

## Common mistakes

- **Thinking a switch applies only to this window:** the kubeconfig file changes.
- **Switching inside scripts:** the script depends on the state of the machine; pass `--context` explicitly.
- **A typo with `kubens --force`:** commands go to a non-existent namespace.
- **Deleting a context and thinking the credentials are gone.**

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [10 · Namespaces and RBAC](../../modules/10-namespaces-and-rbac/overview.en.md)

## Sources

- [kubectx: README](https://github.com/ahmetb/kubectx#readme)
- [kubectl config](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_config/)
