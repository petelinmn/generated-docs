---
title: "Quiz: tmux"
lang: en
track: linux
kind: library
doc: quiz
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Quiz: tmux

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens to a command in tmux when SSH drops?

- A) It restarts
- B) It keeps running
- C) It gets SIGHUP
- D) It is suspended

<details><summary>Answer</summary>

**B.** The tmux server stays.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to attach to session `work`?

- A) `tmux ls work`
- B) `tmux kill-session -t work`
- C) `tmux attach -t work`
- D) `tmux new -s work`

<details><summary>Answer</summary>

**C.** `new` creates.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `prefix z` do?

- A) Suspends the process
- B) Closes the window
- C) Detaches
- D) Zooms the pane

<details><summary>Answer</summary>

**D.** Press again to restore.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which file configures tmux for a user?

- A) `~/.tmux.conf`
- B) `~/.bashrc`
- C) `/etc/screenrc`
- D) `~/.inputrc`

<details><summary>Answer</summary>

**A.** It is read at server start.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How to send a command to a pane from a script?

- A) `tmux type`
- B) `tmux send-keys … Enter`
- C) `tmux exec`
- D) `echo > tmux`

<details><summary>Answer</summary>

**B.** `Enter` is a separate argument.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to read a pane's content?

- A) `list-panes`
- B) `cat /dev/tmux`
- C) `capture-pane -p`
- D) `show-buffer -a`

<details><summary>Answer</summary>

**C.** `-p` prints to stdout.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to avoid a duplicate session in a script?

- A) Delete all sessions
- B) Restart the server
- C) It is impossible
- D) Check `has-session`

<details><summary>Answer</summary>

**D.** Or use `new -A`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 You raised `history-limit` but an old pane keeps the same history. Why?

- A) The option applies to new panes
- B) Root is needed
- C) The option does not exist
- D) It is for the mouse only

<details><summary>Answer</summary>

**A.** The size is set at creation.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Who owns the pseudo terminal of a program in a pane?

- A) init
- B) The tmux server
- C) sshd
- D) The tmux client

<details><summary>Answer</summary>

**B.** So the client can be closed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does another user's access to your tmux socket give them?

- A) Nothing
- B) Access to the config
- C) Full control of your shells
- D) Read-only screen

<details><summary>Answer</summary>

**C.** Treat the socket like a password.
→ [Expert theory](expert.en.md)

</details>
