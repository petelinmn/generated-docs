---
title: "tmux: basics"
lang: en
track: linux
kind: library
doc: basics
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# tmux: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The commands were run in a container without an interactive client: sessions are created detached (`-d`) and the screen is read with `capture-pane`.

## The first session

```console
$ tmux -V
tmux 3.6
```

Interactively `tmux new -s work` is enough; `prefix d` detaches, `tmux attach -t work` returns. The same with commands here:

```console
$ tmux new-session -d -s work -x 80 -y 24
$ tmux ls | sed 's/(created.*)/(created …)/'
work: 1 windows (created …)
$ tmux send-keys -t work 'cd /tmp && echo hello from tmux' Enter
$ sleep 1
$ tmux capture-pane -t work -p | grep -v '^$' | sed 's/^root@[^#]*#/prompt$/'
prompt$ cd /tmp && echo hello from tmux
hello from tmux
prompt$
```

## Sessions survive disconnects

A program inside a session runs even when no client is attached:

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

## Windows and panes

```console
$ tmux new-window -t work -n logs
$ tmux split-window -t work:logs -h
$ tmux split-window -t work:logs.1 -v
$ tmux list-windows -t work -F '#{window_index} #{window_name} panes=#{window_panes}'
0 bash panes=1
1 logs panes=3
$ tmux list-panes -t work:logs -F '#{pane_index} #{pane_width}x#{pane_height}'
0 40x24
1 39x12
2 39x11
```

The main keys (after the prefix):

| Key | Action |
|---|---|
| `d` | detach |
| `c`, `n`, `p`, `0`–`9` | new window, next, previous, by number |
| `%`, `"` | split with a vertical, horizontal line |
| arrows | move between panes |
| `z` | zoom a pane to the whole window and back |
| `[` | copy and scroll mode (`q` to leave) |
| `s`, `w` | choose a session, a window |
| `?` | list all keys |

## Related materials

- [Advanced theory](advanced.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [06 · Processes and signals](../../modules/06-processes/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)

## Sources

- [tmux(1)](https://man.openbsd.org/tmux.1)
- [tmux wiki: Getting Started](https://github.com/tmux/tmux/wiki/Getting-Started)
- [tmux wiki: Advanced Use](https://github.com/tmux/tmux/wiki/Advanced-Use)
