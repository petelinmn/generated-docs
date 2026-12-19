---
title: "stern: basic theory"
lang: en
track: kubernetes
kind: library
doc: basics
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# stern: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

For a first acquaintance. The examples were run with stern 1.35.0 on a kind cluster, Kubernetes 1.37.0. The namespace `learn-stern` contains a Deployment `web` (two replicas, two containers `app` and `sidecar`) and `api` (one replica).

## Installation

`stern` is a single Go binary: GitHub releases, `brew install stern`, `go install github.com/stern/stern@latest`, `krew install stern`. To read cluster logs it needs access through a kubeconfig — the same as `kubectl`.

## Pods by name

The first argument is a regular expression:

```console
$ stern -n learn-stern web --no-follow --tail 2 2>&1 | sort
+ web-<hash>-c4qqh › app
+ web-<hash>-c4qqh › sidecar
+ web-<hash>-qzvpr › app
+ web-<hash>-qzvpr › sidecar
- web-<hash>-c4qqh › app
- web-<hash>-c4qqh › sidecar
- web-<hash>-qzvpr › app
- web-<hash>-qzvpr › sidecar
web-<hash>-c4qqh app INFO request 10 ok
web-<hash>-c4qqh app INFO request 11 ok
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-qzvpr app INFO request 10 ok
web-<hash>-qzvpr app INFO request 11 ok
web-<hash>-qzvpr sidecar sidecar heartbeat
web-<hash>-qzvpr sidecar sidecar heartbeat
```

The last two lines of every container of every `web-…` pod are shown. The line format is `<pod> <container> <message>`. The lines `+ pod › container` and `- pod › container` report attaching and the end of reading (stderr). The order of lines between pods may differ: the streams are read in parallel, so the output in the example is sorted (`sort`).

## Log lines only

`--only-log-lines` removes the pod prefix and the service lines; with `.` all pods are taken:

```console
$ stern -n learn-stern . --no-follow --tail 1 --only-log-lines | sort
api-<hash>-ts7qr app api tick 11
web-<hash>-c4qqh app INFO request 11 ok
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-qzvpr app INFO request 11 ok
web-<hash>-qzvpr sidecar sidecar heartbeat
```

## Selecting by labels

```console
$ stern -n learn-stern -l app=api --no-follow --tail 1 2>&1
+ api-<hash>-ts7qr › app
api-<hash>-ts7qr app api tick 11
- api-<hash>-ts7qr › app
```

## Containers

The `web` pod has two containers. `-c` includes containers by a regular expression, `-E` excludes them:

```console
$ stern -n learn-stern web -c sidecar --no-follow --tail 1 2>/dev/null | sort
web-<hash>-c4qqh sidecar sidecar heartbeat
web-<hash>-qzvpr sidecar sidecar heartbeat
$ stern -n learn-stern web -E sidecar --no-follow --tail 1 2>/dev/null | sort
web-<hash>-c4qqh app INFO request 11 ok
web-<hash>-qzvpr app INFO request 11 ok
```

## Follow mode

Without `--no-follow` stern does not exit: it waits for new lines (here it is stopped via `timeout`; code `124` means a stop by the timer):

```console
$ timeout 5 stern -n learn-stern api --tail 1 --only-log-lines; echo "exit=$?"
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
api-5f4d99fcf4-ts7qr app api tick N
exit=124
```

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Pod](../../modules/04-pods/overview.en.md)
- [21 · Troubleshooting](../../modules/21-troubleshooting/overview.en.md)

## Sources

- [stern: README](https://github.com/stern/stern#readme)
- [Kubernetes: Logging architecture](https://kubernetes.io/docs/concepts/cluster-administration/logging/)
