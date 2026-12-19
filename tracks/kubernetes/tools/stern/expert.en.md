---
title: "stern: expert theory"
lang: en
track: kubernetes
kind: library
doc: expert
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# stern: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). A kind cluster, Kubernetes 1.37.0.

## Flag reference

| Flag | Purpose | Default |
|---|---|---|
| `pod-query` (argument) | a regular expression for the pod name | — (required unless `-l` is given) |
| `-n`, `--namespace` | namespaces (repeated or a list) | the namespace of the context |
| `-A`, `--all-namespaces` | all namespaces | off |
| `-l`, `--selector` | select by labels | — |
| `--field-selector` | select by fields | — |
| `--node` | pods on a node | — |
| `-c`, `--container` | containers (regular expression) | `.*` |
| `-E`, `--exclude-container` | exclude containers | — |
| `--exclude-pod` | exclude pods | — |
| `--init-containers` | include init containers | `true` |
| `--ephemeral-containers` | include ephemeral containers | `true` |
| `--container-state` | container states: `running`, `waiting`, `terminated`, `all` | `all` |
| `--condition` | filter by a pod condition (only with `--tail=0` or `--no-follow`) | — |
| `-i`, `--include` | include lines (regular expression) | — |
| `-e`, `--exclude` | exclude lines | — |
| `-H`, `--highlight` | highlight lines | — |
| `-s`, `--since` | read logs over an interval | `48h` |
| `--tail` | the last N lines | `-1` (all) |
| `-t`, `--timestamps` | timestamps: `default` or `short` | off |
| `--timezone` | the time zone of timestamps | `Local` |
| `--no-follow` | exit after printing | off |
| `-o`, `--output` | `default`, `raw`, `json`, `extjson`, `ppextjson` | `default` |
| `--template`, `-T` | a Go template for the line (text or file) | — |
| `--only-log-lines` | only log lines | off |
| `--color` | `auto`, `always`, `never` | `auto` |
| `--pod-colors`, `--container-colors` | SGR colours | — |
| `-d`, `--diff-container` | different colours for containers | off |
| `--max-log-requests` | the number of concurrent requests | `50` (`5` with `--no-follow`) |
| `--qps`, `--burst` | limiting the request rate to the API | client-go defaults |
| `--context`, `--kubeconfig` | the context and kubeconfig file | from the environment |
| `-p`, `--prompt` | interactive selection by the `app.kubernetes.io/instance` label | off |
| `--stdin` | parse logs from stdin (Kubernetes flags are ignored) | off |
| `--config` | the configuration file | `~/.config/stern/config.yaml` |
| `--completion` | completion code: `bash`, `zsh`, `fish` | — |
| `--pager` | pipe the output into a pager (terminal only) | — |

> ⚠️ Check: `--condition`, `--node`, `--field-selector`, `--container-state`, `--stdin`, `--config`, `-p`, `--pager`, the colours and `-T` — the table was compiled from `stern --help` of this version; the listed flags were not run in the examples.

## Internals

`stern` uses the Kubernetes API: it gets the list of pods through a **watch** (that is how new pods are picked up) and reads the logs of each container with a separate request `GET …/pods/<name>/log?follow=true` — the same as `kubectl logs -f`. So the number of parallel streams is limited by `--max-log-requests`, and the load on the API server grows with the number of containers. Prefixes and colours are added on the client side.

## Gotchas

- **Without `--no-follow` the process does not exit:** in scripts set `--no-follow` or `timeout`.
- **With no matching pods the exit code is `0`:** the output is empty (checked above).
- **The order of lines between pods is not guaranteed:** the streams are independent; to sort by time use `-t` and an external sort.
- **The expression is a substring match:** `api` matches any name that contains `api`.
- **Container state:** by default finished containers are read too (`--container-state all`).
- **Permissions:** `get`, `list`, `watch` on pods and `get` on `pods/log` are needed.

## Trade-offs and alternatives

- **`kubectl logs -l app=web --all-containers`:** no installation, but no following of new pods and no colours.
- **k9s:** interactive logs in the terminal.
- **Centralized collection (Loki, OpenSearch):** search and storage, but infrastructure is needed.

> ⚠️ Check: the full list of RBAC permissions and the behaviour with a large number of pods — see the documentation; not checked.

## Interview questions

<details><summary>1. How is stern better than `kubectl logs`?</summary>

It tails several pods and containers at once by a regular expression, labels the lines and picks up new pods.

→ [basics](basics.en.md#pods-by-name)

</details>

<details><summary>2. What does the argument `stern api` mean?</summary>

A regular expression — a substring of the pod name; all pods whose name contains `api` match.

→ [advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>3. How to select pods by labels?</summary>

`-l app=api`.

→ [basics](basics.en.md#selecting-by-labels)

</details>

<details><summary>4. How to exclude a sidecar container?</summary>

`-E sidecar`; to read only it — `-c sidecar`.

→ [basics](basics.en.md#containers)

</details>

<details><summary>5. How do `-i`/`-e` differ from `-c`/`-E`?</summary>

The first filter log lines, the second filter containers.

→ [advanced](advanced.en.md#line-filters)

</details>

<details><summary>6. Why does stern "hang" in a script?</summary>

By default it follows the log forever; `--no-follow` or `timeout` is needed.

→ [basics](basics.en.md#follow-mode)

</details>

<details><summary>7. What is the exit code if there are no pods?</summary>

`0` with `--no-follow`: an empty result is not an error.

→ [advanced](advanced.en.md#what-happens-when-there-are-no-pods)

</details>

<details><summary>8. How to get parseable output?</summary>

`-o json` (fields `message`, `podName`, …) or `-o raw`, `--only-log-lines`; for your own format — `--template`.

→ [advanced](advanced.en.md#output-formats)

</details>

<details><summary>9. How does stern find new pods?</summary>

Through a watch on pods and a separate log request for each container.

→ [expert](expert.en.md#internals)

</details>

<details><summary>10. What limits the number of concurrent streams?</summary>

`--max-log-requests` (50, and 5 with `--no-follow`).

→ [expert](expert.en.md#flag-reference)

</details>

<details><summary>11. Is the order of lines between pods guaranteed?</summary>

No: the streams are independent; use timestamps and an external sort for order.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>12. Which permissions does stern need?</summary>

`get`/`list`/`watch` on pods and `get` on `pods/log`.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [10 · Namespaces and RBAC](../../modules/10-namespaces-and-rbac/overview.en.md)
- [16 · Observability](../../modules/16-observability/overview.en.md)

## Sources

- [stern: README](https://github.com/stern/stern#readme)
- [Kubernetes: Logging architecture](https://kubernetes.io/docs/concepts/cluster-administration/logging/)
