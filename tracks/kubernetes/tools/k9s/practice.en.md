---
title: "Practicum: k9s: a terminal UI for the cluster"
lang: en
track: kubernetes
kind: library
doc: practice
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Practicum: k9s: a terminal UI for the cluster

🌐 [Русский](practice.ru.md) · **English**

The learning namespace holds a working application and a broken one. The broken one has to be found and fixed without leaving k9s. Every step is checked with `kubectl` in a second terminal.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

k9s is installed on the computer and adds nothing to the cluster.

```bash
winget install Derailed.k9s                                  # Windows
brew install derailed/k9s/k9s                                # macOS, Linux
k9s version
```

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-k9s-try
kubectl -n learn-k9s-try create deployment web --image=nginx:1.29 --replicas=2
kubectl -n learn-k9s-try create deployment broken --image=nginx:1.29-no-such-tag
kubectl -n learn-k9s-try rollout status deployment/web --timeout=120s | tail -1
```

```text
Switched to context "kind-learn".
namespace/learn-k9s-try created
deployment.apps/web created
deployment.apps/broken created
deployment "web" successfully rolled out
```

## Part 1. Start and navigation

```bash
k9s -n learn-k9s-try --context kind-learn
```

1. Type `:deploy` and `Enter` for the list of Deployments. 2. Press `Enter` on `web` to open its pods. 3. `Esc` goes back. 4. `?` shows the keys of the current screen. 5. `:q` closes the program.

The second terminal shows the same data:

```bash
kubectl -n learn-k9s-try get deployments
```

```text
NAME     READY   UP-TO-DATE   AVAILABLE   AGE
broken   0/1     1            0           <age>
web      2/2     2            2           <age>
```

## Part 2. What is broken

1. Type `:pod`: the `broken-…` row is coloured and `READY` is `0/1`. 2. Press `d` (describe) on it and scroll down to `Events`. 3. Go back with `Esc`.

```bash
sleep 8
kubectl -n learn-k9s-try get pods
kubectl -n learn-k9s-try describe pod -l app=broken | grep -o 'nginx:1.29-no-such-tag: not found' | head -1
```

```text
NAME                      READY   STATUS         RESTARTS   AGE
broken-<hash>   0/1     ErrImagePull   0          <age>
web-<hash>      1/1     Running        0          <age>
web-<hash>      1/1     Running        0          <age>
nginx:1.29-no-such-tag: not found
```

**Check:** the reason is in the events: there is no image with this tag.

## Part 3. The fix

1. Type `:deploy`, go to `broken` and press `i` (set image). 2. Enter `nginx:1.29` and confirm. This command does the same:

```bash
kubectl -n learn-k9s-try set image deployment/broken nginx=nginx:1.29
kubectl -n learn-k9s-try rollout status deployment/broken --timeout=60s | tail -1
kubectl -n learn-k9s-try get pods
```

```text
deployment.apps/broken image updated
deployment "broken" successfully rolled out
NAME                      READY   STATUS        RESTARTS   AGE
broken-<hash>   1/1     Running       0          <age>
broken-<hash>   0/1     Terminating   0          <age>
web-<hash>      1/1     Running       0          <age>
web-<hash>      1/1     Running       0          <age>
```

## Part 4. Logs and a shell

On a `web-…` pod: `l` for logs, `s` for a shell in the container (leave with `exit`), `y` for YAML.

```bash
kubectl -n learn-k9s-try logs deploy/web --tail=2 | cut -d' ' -f3-
kubectl -n learn-k9s-try exec deploy/web -- nginx -v
```

```text
Found 2 pods, using pod/web-<hash>
[notice] 1#1: start worker process 52
[notice] 1#1: start worker process 53
nginx version: nginx/1.29.8
```

## Part 5. Scale and delete

1. In `:deploy` press `s` (scale) on `web` and set 3. 2. In `:pod` delete one pod with `Ctrl+D`. The Deployment creates a new one at once:

```bash
kubectl -n learn-k9s-try scale deployment/web --replicas=3
kubectl -n learn-k9s-try rollout status deployment/web --timeout=60s | tail -1
kubectl -n learn-k9s-try delete "$(kubectl -n learn-k9s-try get pod -l app=web -o name | head -1)" >/dev/null
kubectl -n learn-k9s-try get pods -l app=web --no-headers | wc -l
```

```text
deployment.apps/web scaled
deployment "web" successfully rolled out
3
```

**Check:** there are three pods again.

## Part 6. The safe mode

For someone else's or a production cluster k9s is started with `--readonly`: the keys that change and delete are off.

```bash
k9s --readonly --context kind-learn -A
```

> ⚠️ Verify: the k9s keys and screens follow the project documentation; only the `kubectl` commands were run.

## Cleaning up

```bash
kubectl delete namespace learn-k9s-try
```

```text
namespace "learn-k9s-try" deleted
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
