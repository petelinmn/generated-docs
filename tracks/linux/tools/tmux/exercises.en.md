---
title: "Exercises: tmux"
lang: en
track: linux
kind: library
doc: exercises
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Exercises: tmux

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A session with two windows

**Task:** create a detached session `ex1` with windows `edit` and `test`.

**Expected result:** two window names.

<details><summary>Hint</summary>

`-n` names a window.

</details>

<details><summary>Solution</summary>

```console
$ tmux new-session -d -s ex1 -n edit
$ tmux new-window -t ex1 -n test
$ tmux list-windows -t ex1 -F '#{window_name}'
edit
test
```

</details>

## 2. Read the result

**Task:** run `expr 6 \* 7` in a pane and find the answer on the screen.

**Expected result:** the line `42`.

<details><summary>Hint</summary>

`capture-pane -p`.

</details>

<details><summary>Solution</summary>

```console
$ tmux send-keys -t ex1:test 'expr 6 \* 7' Enter
$ sleep 1
$ tmux capture-pane -t ex1:test -p | grep -x 42
42
```

</details>

## 3. Attach or create

**Task:** write a check that creates session `ex3` only if absent.

**Expected result:** `ex3` listed once.

<details><summary>Hint</summary>

`has-session` and `||`.

</details>

<details><summary>Solution</summary>

```console
$ tmux has-session -t ex3 2>/dev/null || tmux new-session -d -s ex3
$ tmux has-session -t ex3 2>/dev/null || tmux new-session -d -s ex3
$ tmux ls -F '#{session_name}' | grep -c ex3
1
$ tmux kill-server
```

</details>
