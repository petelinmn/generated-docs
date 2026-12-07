---
title: "tmux: advanced"
lang: en
track: linux
kind: library
doc: advanced
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# tmux: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same commands without an interactive client.

## An environment by script

`/lab/dev.sh`:

```bash
#!/usr/bin/env bash
set -euo pipefail
s=dev
tmux has-session -t "$s" 2>/dev/null && { echo "session exists"; exit 0; }
tmux new-session -d -s "$s" -n app
tmux new-window -t "$s" -n logs
tmux send-keys -t "$s:logs" 'tail -f /var/log/dpkg.log' Enter
tmux select-window -t "$s:app"
echo "created"
```

The script is idempotent: running it again breaks nothing:

```console
$ bash /lab/dev.sh
created
$ bash /lab/dev.sh
session exists
$ tmux list-windows -t dev -F '#{window_name} active=#{window_active}'
app active=1
logs active=0
```

## Configuration

A sample `~/.tmux.conf`; `source-file` applies it without a restart:

```console
$ printf '%s\n' 'set -g prefix C-a' 'unbind C-b' 'bind C-a send-prefix' 'set -g mouse on' 'set -g history-limit 50000' 'set -g base-index 1' > ~/.tmux.conf
$ tmux source-file ~/.tmux.conf
$ tmux show -gv prefix
C-a
$ tmux show -gv history-limit
50000
$ tmux show -gv mouse
on
```

## Copying and history

In copy mode (`prefix [`) you can scroll and search; `prefix ]` pastes the buffer. `set -g mode-keys vi` enables Vim-style keys. The scrollback size is set by `history-limit` and applies to new panes. Pane output to a file: `tmux capture-pane -p -S - > pane.log` or `tmux pipe-pane -o 'cat >> pane.log'`.

> ⚠️ Check: interactive keys, the mouse and `pipe-pane` were not checked here.

## Common mistakes

- **Running tmux inside tmux:** the prefix goes to the outer session (press the prefix twice).
- **Closing instead of detaching:** `exit` in the last pane ends the session.
- **A stale `SSH_AUTH_SOCK`** after reconnecting.
- **Treating tmux as a service:** sessions are gone after a reboot.

## Related materials

- [Expert theory](expert.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [06 · Processes and signals](../../modules/06-processes/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)

## Sources

- [tmux(1)](https://man.openbsd.org/tmux.1)
- [tmux wiki: Getting Started](https://github.com/tmux/tmux/wiki/Getting-Started)
- [tmux wiki: Advanced Use](https://github.com/tmux/tmux/wiki/Advanced-Use)
