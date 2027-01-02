---
title: "k9s: a terminal UI for the cluster"
lang: en
track: kubernetes
kind: library
doc: overview
slug: k9s
part: 1
levels: [1, 2, 3, 4]
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2027-01-02
---

# k9s: a terminal UI for the cluster

🌐 [Русский](overview.ru.md) · **English**

> Tool: `k9s` — a terminal UI (TUI) for working with a Kubernetes cluster: live resource lists, logs, shell, editing.

## In short

`k9s` reads the same kubeconfig as `kubectl` and shows cluster resources in interactive tables that refresh by themselves. Navigation uses vim-like commands: `:pods`, `:deploy`, `/filter`; actions use keys: `l` (logs), `d` (describe), `y` (YAML), `s` (shell). Version: k9s 0.51.0 (built with `go install`, `k9s version` prints `dev`), kind, Kubernetes 1.37.0.

> ⚠️ Check: the interactive keys and screens were not run here (a real terminal is needed); they are taken from the README of v0.51.0. Only `k9s help` and `k9s info` were run.

## Key ideas

- The `:` command opens a resource view by name, short name or alias.
- `/` filters the table with a regular expression; `/-l` by labels.
- The main actions are single keys; the dangerous ones (`ctrl-d`, `ctrl-k`) change the cluster.
- `--readonly` (or `readOnly: true`) disables modifying commands.
- Settings are YAML files in the configuration directory: `config.yaml`, `aliases.yaml`, `hotkeys.yaml`, `plugins.yaml`.
- Permissions come from your user's RBAC, not from k9s.

## Minimal example

```bash
k9s -n learn-k9s      # open the pods of one namespace
k9s --readonly        # browse without the risk of changing anything
```

Inside: `:deploy` ⏎, pick a row, `d` for describe, `esc` to go back, `:q` to quit.

## When to use and when not

| Situation | Tool |
|---|---|
| Find out what is going on in a cluster | `k9s` |
| A script, CI, repeatable actions | `kubectl` |
| Logs of many pods with filters in a pipeline | [stern](../stern/overview.en.md) |
| Changes in production | declaratively (GitOps), not from a TUI |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | starting, navigation, filters, actions on resources |
| [2. Advanced theory](advanced.en.md) | read-only mode, aliases, hotkeys, plugins |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes tools/k9s level 5` |
| 6. Tests | not created yet — `/learn kubernetes tools/k9s level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [03 · Local cluster and kubectl](../../modules/03-local-cluster-and-kubectl/overview.en.md)
- [21 · Troubleshooting](../../modules/21-troubleshooting/overview.en.md)
- [stern](../stern/overview.en.md)
- [kubectx and kubens](../kubectx-kubens/overview.en.md)
