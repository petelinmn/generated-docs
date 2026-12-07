---
title: "tmux: expert"
lang: en
track: linux
kind: library
doc: expert
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# tmux: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Command reference

| Command | Purpose |
|---|---|
| `new-session -A -s name` | attach or create |
| `attach -d -t name` | attach, detaching others |
| `ls`, `list-windows`, `list-panes -a` | what is running |
| `rename-session`, `rename-window` | rename |
| `kill-session -t`, `kill-server` | terminate |
| `send-keys -t target "…" Enter` | send input |
| `capture-pane -p -S -100` | read the screen and history |
| `set -g`, `setw -g`, `show -g` | server, session, window options |
| `bind`, `unbind`, `list-keys` | keys |
| `display-message -p '#{…}'` | format values |
| `wait-for` | synchronising scripts |

A target is written as `session:window.pane`.

Default bindings from this installation:

```console
$ tmux list-keys -T prefix | grep -E 'prefix +(d|c|z|n|p|x|s|w) ' | awk '{$1=$2=$3=""; print}' | sed 's/^ *//'
c new-window
d detach-client
n next-window
p previous-window
s choose-tree -Zs
w choose-tree -Zw
x confirm-before -p "kill-pane #P? (y/n)" kill-pane
z resize-pane -Z
```

## Internals

tmux consists of a **server** and **clients** talking over a Unix socket (usually in `/tmp/tmux-<uid>/`). The server owns the programs' pseudo terminals, so they get no `SIGHUP` when SSH drops. Inside a pane the `TMUX` variable is set and `TERM` differs from the outer one:

```console
$ tmux send-keys -t work 'echo TMUX=${TMUX:+set} TERM=$TERM' Enter
$ sleep 1
$ tmux capture-pane -t work -p | grep '^TMUX='
TMUX=set TERM=tmux-256color
$ tmux kill-server; tmux ls
no server running on /tmp/tmux-0/default
```

## Gotchas

- **A new environment does not appear in old sessions:** variables are taken when the server starts.
- **systemd may kill the tmux server at logout** (`KillUserProcesses=yes`); `loginctl enable-linger` helps.
- **Colours break** if `default-terminal` does not match the terminal.
- **A shared socket** gives another user full control of your shells.
- **Clients of different sizes** see one window at one size (see `window-size`).

> ⚠️ Check: the systemd logout behaviour, colours and shared sessions are from the documentation and were not checked.

## Alternatives

- **screen** is older, available almost everywhere, with fewer features.
- **Zellij** is friendlier out of the box.
- **nohup / systemd-run** when you only need not to lose a process.
- **Terminal tabs** are handy but do not survive a disconnect.

## Interview questions

<details><summary>1. Why use tmux on a server?</summary>

So programs survive a dropped connection.

→ [basics](basics.en.md#the-first-session)

</details>

<details><summary>2. How to detach and return?</summary>

`prefix d`, then `tmux attach -t name`.

→ [basics](basics.en.md#the-first-session)

</details>

<details><summary>3. How does a window differ from a pane?</summary>

A window is a tab, a pane is part of a window.

→ [basics](basics.en.md#windows-and-panes)

</details>

<details><summary>4. What is the default prefix?</summary>

`Ctrl+b`.

→ [basics](basics.en.md#windows-and-panes)

</details>

<details><summary>5. How to create a session from a script?</summary>

`new-session -d`, then `send-keys`.

→ [advanced](advanced.en.md#an-environment-by-script)

</details>

<details><summary>6. How to apply the config without a restart?</summary>

`tmux source-file ~/.tmux.conf`.

→ [advanced](advanced.en.md#configuration)

</details>

<details><summary>7. How is a command target written?</summary>

`session:window.pane`.

→ [expert](expert.en.md#command-reference)

</details>

<details><summary>8. Why do programs get no `SIGHUP`?</summary>

The tmux server owns their terminal, not SSH.

→ [expert](expert.en.md#internals)

</details>

<details><summary>9. Do sessions survive a reboot?</summary>

No.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why does a pane have an old variable value?</summary>

The server inherited the environment at start.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. What to use for a permanent service?</summary>

systemd.

→ [expert](expert.en.md#alternatives)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [06 · Processes and signals](../../modules/06-processes/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)

## Sources

- [tmux(1)](https://man.openbsd.org/tmux.1)
- [tmux wiki: Getting Started](https://github.com/tmux/tmux/wiki/Getting-Started)
- [tmux wiki: Advanced Use](https://github.com/tmux/tmux/wiki/Advanced-Use)
