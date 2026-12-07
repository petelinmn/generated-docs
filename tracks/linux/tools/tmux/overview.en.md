---
title: "tmux"
lang: en
track: linux
kind: library
doc: overview
slug: tmux
part: 1
levels: [1, 2, 3, 4]
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# tmux

🌐 [Русский](overview.ru.md) · **English**

> Tool: tmux — several terminals in one window and sessions that survive disconnects.

## In short

**tmux** is a terminal multiplexer. It keeps your shells on the server in a background process: the SSH connection drops, the programs keep running, and you attach to the same session again. A session holds windows (tabs) and panes (screen splits). It is controlled with a prefix key (`Ctrl+b` by default) or `tmux …` commands, which lets you build a working environment with a script.

## Key ideas

- The hierarchy: server → session → window → pane.
- Detach with `prefix d`, come back with `tmux attach -t name`.
- Commands and keys do the same things.
- `send-keys` and `capture-pane` allow automation.
- Settings live in `~/.tmux.conf`.

## Minimal example

```console
$ tmux new-session -d -s long 'for i in 1 2 3 4 5 6; do date +%s >> /lab/beat; sleep 1; done; sleep 60'
$ sleep 3; wc -l < /lab/beat
3
$ sleep 3; wc -l < /lab/beat
6
$ tmux has-session -t long && echo "still running, no client attached"
still running, no client attached
$ tmux list-clients | wc -l
0
```

## When to use and when not

| Task | Is tmux a fit |
|---|---|
| A long command over SSH | yes |
| Several logs on one screen | yes |
| A service that must always run | no — systemd |
| Locally in an IDE with tabs | usually not needed |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | sessions, windows, panes, detaching |
| [2. Advanced theory](advanced.en.md) | scripting, configuration, copying, shared sessions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux tmux level 5` |
| 6. Tests | not created yet — `/learn linux tmux level 6` |

## Related materials

- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [06 · Processes and signals](../../modules/06-processes/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
