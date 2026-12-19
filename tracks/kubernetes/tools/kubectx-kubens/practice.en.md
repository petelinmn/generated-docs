---
title: "Practicum: kubectx and kubens"
lang: en
track: kubernetes
kind: library
doc: practice
slug: kubectx-kubens
part: 1
tags: [kubectx, kubens, kubeconfig, context, namespace, practice]
versions: "kubectx 0.11.0, kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: kubectx and kubens

🌐 [Русский](practice.ru.md) · **English**

Here all the material's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed. The whole practicum works with a separate kubeconfig copy in `/tmp/kx`: your `~/.kube/config` does not change, even if something goes wrong.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md). The tools go into the temporary folder `/tmp/kx/bin` (one of the two commands):

```bash
mkdir -p /tmp/kx/bin && cd /tmp/kx
# Linux / WSL
for t in kubectx kubens; do curl -sSL https://github.com/ahmetb/kubectx/releases/download/v0.11.0/${t}_v0.11.0_linux_x86_64.tar.gz | tar -xz -C /tmp/kx/bin $t; done
# Git Bash on Windows
for t in kubectx kubens; do curl -sSL -o $t.zip https://github.com/ahmetb/kubectx/releases/download/v0.11.0/${t}_v0.11.0_windows_x86_64.zip && unzip -o -q $t.zip $t.exe -d /tmp/kx/bin; done
```

```bash
export PATH=/tmp/kx/bin:$PATH                  # only for this terminal
kind get kubeconfig --name learn > config      # a separate kubeconfig with one context
export KUBECONFIG=/tmp/kx/config               # kubectl, kubectx and kubens now use only this file
kubectx --version
kubens --version
kubectx
```

```text
0.11.0
0.11.0
kind-learn
```

Two contexts for the same cluster with different default namespaces:

```bash
kubectl create namespace learn-ctx-a
kubectl create namespace learn-ctx-b
kubectl config set-context learn-dev --cluster=kind-learn --user=kind-learn --namespace=learn-ctx-a
kubectl config set-context learn-prod --cluster=kind-learn --user=kind-learn --namespace=learn-ctx-b
```

```text
namespace/learn-ctx-a created
namespace/learn-ctx-b created
Context "learn-dev" created.
Context "learn-prod" created.
```

## Part 1. Contexts

```bash
kubectx                  # list
kubectx -c               # current
kubectx learn-dev
kubectx -c
kubectx learn-prod
kubectx -                # back to the previous one
kubectx -c
```

```text
kind-learn
learn-dev
learn-prod
kind-learn
✔ Switched to context "learn-dev".
learn-dev
✔ Switched to context "learn-prod".
✔ Switched to context "learn-dev".
learn-dev
```

## Part 2. Namespaces

`kubens` changes the default namespace of the current context:

```bash
kubens | grep learn-ctx
kubens -c
kubectl run probe -n learn-ctx-a --image=busybox:1.37 -- sleep 600
kubectl get pods                     # no -n: the context namespace learn-ctx-a
kubens learn-ctx-b
kubens -c
kubectl get pods
kubens -                             # back to learn-ctx-a
kubens -c
```

```text
learn-ctx-a
learn-ctx-b
learn-ctx-a
pod/probe created
NAME    READY   STATUS              RESTARTS   AGE
probe   0/1     ContainerCreating   0          0s
✔ Active namespace is "learn-ctx-b"
learn-ctx-b
No resources found in learn-ctx-b namespace.
✔ Active namespace is "learn-ctx-a"
learn-ctx-a
```

The `✔ …` messages go to stderr: `> /dev/null` does not hide them, you need `2>&1`.

## Part 3. Values that do not exist

```bash
kubectx nope; echo "exit=$?"
kubens no-such-ns; echo "exit=$?"
kubens no-such-ns --force            # no check, the namespace is simply written
kubens -c
kubectl get pods
kubens -u                            # unset: back to default
kubens -c
kubens learn-ctx-a
```

```text
error: failed to switch context: no context exists with the name: "nope"
exit=1
error: no namespace exists with name "no-such-ns"
exit=1
✔ Active namespace is "no-such-ns"
no-such-ns
No resources found in no-such-ns namespace.
✔ Active namespace is "default".
default
✔ Active namespace is "learn-ctx-a"
```

With `--force` a typo stays invisible: `kubectl` just shows an empty namespace.

## Part 4. Renaming, deleting, unsetting

```bash
kubectx stage=learn-dev              # new=old
kubectx
kubectx learn-dev=stage
kubectl config set-context tmp --cluster=kind-learn --user=kind-learn
kubectx -d tmp
kubectx
kubectl config get-users             # the user stays: -d deletes only the context
```

```text
✔ Context learn-dev renamed to stage.
kind-learn
learn-prod
stage
✔ Context stage renamed to learn-dev.
Context "tmp" created.
✔ Deleted context tmp.
kind-learn
learn-dev
learn-prod
NAME
kind-learn
```

Without a current context `kubectl` goes to `localhost:8080`:

```bash
kubectx -u
kubectx -c; echo "exit=$?"
kubectl get pods 2>&1 | tail -1
kubectx learn-dev
```

```text
✔ Active context unset for kubectl.
error: current-context is not set
exit=1
Unable to connect to the server: dial tcp [::1]:8080: connectex: No connection could be made because the target machine actively refused it.
✔ Switched to context "learn-dev".
```

On Linux the last line looks like `… dial tcp 127.0.0.1:8080: connect: connection refused`.

## Part 5. The same without kubectx and without switching

```bash
kubens -c
kubectl config use-context learn-prod
kubectl config set-context --current --namespace=learn-ctx-a
kubectl config view --minify -o jsonpath='{.contexts[0].context.namespace}'; echo
kubectl config set-context --current --namespace=learn-ctx-b   # put it back
kubectx learn-dev
kubectl --context learn-prod get pods            # one command in another context
kubectl -n learn-ctx-a get pods --no-headers     # one command in another namespace
kubectx -c
```

```text
learn-ctx-a
Switched to context "learn-prod".
Context "learn-prod" modified.
learn-ctx-a
Context "learn-prod" modified.
✔ Switched to context "learn-dev".
No resources found in learn-ctx-b namespace.
probe   1/1   Running   0     12s
learn-dev
```

`kubens` changes the namespace of the current context only, and a context's name says nothing about the cluster — look at the columns:

```bash
kubens default
kubectl config get-contexts
kubectx learn-prod 2>&1 && kubens -c
kubectx learn-dev
```

```text
✔ Active namespace is "default"
CURRENT   NAME         CLUSTER      AUTHINFO     NAMESPACE
          kind-learn   kind-learn   kind-learn
*         learn-dev    kind-learn   kind-learn   default
          learn-prod   kind-learn   kind-learn   learn-ctx-b
✔ Switched to context "learn-prod".
learn-ctx-b
✔ Switched to context "learn-dev".
```

## Part 6. Isolating a terminal

The chosen context is stored in the file and shared by every terminal with the same `KUBECONFIG`. A copy of the file gives an independent choice:

```bash
cp "$KUBECONFIG" ./one-off
KUBECONFIG=./one-off kubectx learn-prod && KUBECONFIG=./one-off kubectx -c
kubectx -c                                       # the main file is unchanged
grep current-context config one-off
```

```text
✔ Switched to context "learn-prod".
learn-prod
learn-dev
config:current-context: learn-dev
one-off:current-context: learn-prod
```

The copy holds the same credentials as the original file: keep and delete it just as carefully.

## Cleaning up

```bash
kubectl --context kind-learn delete namespace learn-ctx-a learn-ctx-b
unset KUBECONFIG                                 # back to ~/.kube/config
cd ~ && rm -rf /tmp/kx                           # the tools, config and one-off
kubectl config current-context                   # your usual context, untouched
```

```text
namespace "learn-ctx-a" deleted
namespace "learn-ctx-b" deleted
kind-learn
```

A new terminal also brings back the old `PATH`.

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- kubeconfig and contexts: [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md)
