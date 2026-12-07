---
title: "k9s: expert theory"
lang: en
track: kubernetes
kind: library
doc: expert
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# k9s: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

> ⚠️ Check: the reference is compiled from the README of v0.51.0; the interactive actions were not run.

## Key reference

| Key | Action | Where |
|---|---|---|
| `?` | help | everywhere |
| `ctrl-a` | all aliases | everywhere |
| `[`, `]` | command history back and forward | everywhere |
| `ctrl-s` | save to a file | tables |
| `ctrl-w` | wide columns | tables |
| `ctrl-e`, `ctrl-g` | header, breadcrumbs | everywhere |
| `shift-o`, `shift-n`, `shift-a`, `shift-s` | sort by column, name, age, status | tables |
| `c`, `n` | copy name, namespace | tables |
| `space`, `ctrl-space`, `ctrl-\` | mark, range, clear marks | tables |
| `ctrl-d`, `ctrl-k` | delete with confirmation, kill without it | resources |
| `a` | attach | pods |
| `f` / `shift-f` | list port forwards / create one | pods, services |
| `shift-j` | jump to the owner | resources with an owner |
| `u` | use namespace / UsedBy / cordon | `ns` / SA, PVC, Secret, ConfigMap / nodes |
| `r` | restart / drain | Deployment, DaemonSet, StatefulSet / nodes |
| `ctrl-l` | rollback | ReplicaSet |
| `z` | show ReplicaSets | Deployment |
| `t` | trigger a CronJob / timestamps | CronJob / logs |
| `w` | text wrap / warp to namespace | logs / tables |
| `b` | benchmark | services, port forwards |
| `ctrl-r` | refresh | everywhere |
| `:pulses`, `:xray`, `:popeye`, `:sd` | overview, tree, analysis, saved files | commands |

## Configuration parameters

| `config.yaml` key | Default |
|---|---|
| `refreshRate` | 2 seconds (minimum 2) |
| `apiServerTimeout` | 120s |
| `maxConnRetry` | 15 |
| `readOnly` | `false` |
| `noExitOnCtrlC` | `false` |
| `liveViewAutoRefresh` | `false` |
| `ui.enableMouse`, `ui.headless`, `ui.logoless`, `ui.crumbsless`, `ui.splashless` | `false` |

## Internals

k9s is a Kubernetes API client, like `kubectl`: it takes the cluster and user from the kubeconfig, gets lists and subscribes to changes (watch), caching resources in memory. So the tables are "live", on large clusters the first fill takes time, and actions forbidden by RBAC return an API error. For some actions it calls external programs (for example an editor for `e`).

> ⚠️ Check: the details of caching and calling external programs — see the source code; not checked.

## Gotchas

- **`ctrl-k` asks for no confirmation.**
- **`:pod @ctx1` switches the context of the whole k9s**, not just this query.
- **`--readonly` is a client setting:** `kubectl` in the next window can still change the cluster.
- **CPU and memory metrics** appear only if metrics-server is installed in the cluster.
- **Edits through `e`** do not reach Git and will be overwritten by a GitOps controller.

> ⚠️ Check: the dependency of metrics on metrics-server — see the documentation; not checked.

## Trade-offs and alternatives

- **`kubectl`:** reproducible and scriptable.
- **Graphical clients (Lens, Headlamp):** easier with a mouse, heavier.
- **[stern](../stern/overview.en.md):** better for the log stream of many pods.

## Interview questions

<details><summary>1. What is k9s?</summary>

A terminal UI client of the Kubernetes API with live tables and key-driven actions.

→ [basics](basics.en.md#navigation)

</details>

<details><summary>2. Where does k9s get permissions from?</summary>

From the kubeconfig user: the cluster's RBAC rules apply.

→ [advanced](advanced.en.md#read-only)

</details>

<details><summary>3. How to open Deployments in another namespace?</summary>

`:deploy ns-x` ⏎ or pick a namespace via `:ns`.

→ [basics](basics.en.md#navigation)

</details>

<details><summary>4. How to filter pods by a label?</summary>

`/-l app=web` ⏎ or `:pod app=web` ⏎.

→ [basics](basics.en.md#filters)

</details>

<details><summary>5. How does `ctrl-d` differ from `ctrl-k`?</summary>

`ctrl-d` deletes with a confirmation, `ctrl-k` kills at once without a dialog.

→ [advanced](advanced.en.md#bulk-actions)

</details>

<details><summary>6. How to protect yourself from accidental changes?</summary>

`--readonly` or `readOnly: true`; the real protection is RBAC permissions.

→ [advanced](advanced.en.md#read-only)

</details>

<details><summary>7. What do aliases do?</summary>

Give your own names to resources and complex queries (`:pp`).

→ [advanced](advanced.en.md#aliases)

</details>

<details><summary>8. What are plugins for?</summary>

Running external commands (for example stern) with the data of the selected row.

→ [advanced](advanced.en.md#plugins)

</details>

<details><summary>9. Why do the tables refresh by themselves?</summary>

k9s subscribes to resource changes through the API (watch).

→ [expert](expert.en.md#internals)

</details>

<details><summary>10. Why can an edit through `e` disappear?</summary>

A GitOps controller brings the cluster back to the state from Git.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. What does `:pod @ctx1` mean?</summary>

Show the pods of context `ctx1`, switching the whole k9s to it.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [16 · Observability](../../modules/16-observability/overview.en.md)
- [17 · Security](../../modules/17-security/overview.en.md)

## Sources

- [k9s: Key Bindings](https://github.com/derailed/k9s/blob/v0.51.0/README.md#key-bindings)
- [k9s: K9s Configuration](https://github.com/derailed/k9s/blob/v0.51.0/README.md#k9s-configuration)
- [k9s: RBAC](https://github.com/derailed/k9s/blob/v0.51.0/README.md#k9s-rbac-fu)
