---
title: "Quiz: SSH"
lang: en
track: linux
kind: module
doc: quiz
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-03
---

# Quiz: SSH

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is copied to the server for key login?

- A) `known_hosts`
- B) The public key (`.pub`)
- C) The private key
- D) Both

<details><summary>Answer</summary>

**B.** It goes into `~/.ssh/authorized_keys`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What mode does a private key need?

- A) `755`
- B) `777`
- C) `600`
- D) `644`

<details><summary>Answer</summary>

**C.** Otherwise `UNPROTECTED PRIVATE KEY FILE`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does code 255 from `ssh` mean?

- A) The remote command returned 255 only
- B) Success
- C) A command timeout
- D) An error of `ssh` itself

<details><summary>Answer</summary>

**D.** Otherwise the remote command's code is returned.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `Host web` in `~/.ssh/config` give?

- A) An alias with settings: `ssh web`
- B) A new DNS name
- C) A host key
- D) A tunnel

<details><summary>Answer</summary>

**A.** Check with `ssh -G web`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `ssh -L 18091:127.0.0.1:18090 web` do?

- A) Copies a port
- B) Local 18091 leads to the server's 127.0.0.1:18090
- C) Opens 18091 on the server
- D) Starts a SOCKS proxy

<details><summary>Answer</summary>

**B.** `127.0.0.1` is as seen from the server.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do `rsync proj/ dst` and `rsync proj dst` differ?

- A) The first deletes extras
- B) The second compresses
- C) The contents versus the directory itself
- D) No difference

<details><summary>Answer</summary>

**C.** We got `copy2/proj/...`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What to do before `rsync --delete`?

- A) Reboot the server
- B) Delete `known_hosts`
- C) Nothing
- D) Run with `--dry-run`

<details><summary>Answer</summary>

**D.** `--dry-run` showed `deleting a.txt`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How does `sshd -t` differ from `sshd -T`?

- A) `-t` checks syntax, `-T` prints resulting values
- B) No difference
- C) `-T` restarts
- D) `-t` is a test port

<details><summary>Answer</summary>

**A.** Both are useful before `reload`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does password login return after `PasswordAuthentication no`?

- A) A timeout
- B) `Permission denied (publickey)`
- C) Success
- D) A new password prompt

<details><summary>Answer</summary>

**B.** The server offers only `publickey`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why did `grep server ~/.ssh/known_hosts` return 0 matches?

- A) The file is empty
- B) Root is needed
- C) Names are hashed; use `ssh-keygen -F`
- D) The key was not saved

<details><summary>Answer</summary>

**C.** `HashKnownHosts yes` on Ubuntu.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why does `ssh` in a `while read` loop break the loop?

- A) It closes the terminal
- B) It kills the shell
- C) It changes `IFS`
- D) It reads stdin; `-n` is needed

<details><summary>Answer</summary>

**D.** Our script under `bash -s` stopped the same way.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Does `StrictHostKeyChecking=accept-new` help with a changed key?

- A) No, a changed key is still rejected
- B) Yes, accepts any
- C) Only for ed25519
- D) Only with `-v`

<details><summary>Answer</summary>

**A.** Only new hosts are accepted.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What happens if `sshd` is restarted with a configuration error?

- A) Nothing
- B) The server is left without SSH
- C) The error is ignored
- D) The old configuration applies

<details><summary>Answer</summary>

**B.** `sshd -t` returned 255 on `maybe`.
→ [Expert theory](expert.en.md)

</details>
