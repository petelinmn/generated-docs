---
title: "Quiz: SSH hardening"
lang: en
track: linux
kind: recipe
doc: quiz
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# Quiz: SSH hardening

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which setting forbids root login?

- A) `AllowRoot no`
- B) `PermitRootLogin no`
- C) `DenyRoot yes`
- D) `RootLogin off`

<details><summary>Answer</summary>

**B.** The others do not exist.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which key type is sensible today?

- A) RSA 1024
- B) It does not matter
- C) ed25519
- D) DSA

<details><summary>Answer</summary>

**C.** DSA has been removed from OpenSSH.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where are a user's allowed keys on the server?

- A) `~/.ssh/known_hosts`
- B) `/etc/ssh/keys`
- C) `~/.ssh/config`
- D) `~/.ssh/authorized_keys`

<details><summary>Answer</summary>

**D.** `known_hosts` is on the client.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What to do right after editing the config?

- A) `sshd -t`
- B) Reboot
- C) Log out
- D) Delete keys

<details><summary>Answer</summary>

**A.** Otherwise the error shows up at restart.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `00-a.conf` has `MaxAuthTries 3`, `99-b.conf` has `6`. In effect:

- A) An error
- B) 3
- C) 6
- D) 9

<details><summary>Answer</summary>

**B.** The first value.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The `restrict` option in `authorized_keys`:

- A) Requires a password
- B) Limits by time
- C) Disables forwarding, pty and other features
- D) Forbids login

<details><summary>Answer</summary>

**C.** Re-enable what is needed explicitly.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is `AllowGroups` for?

- A) Grant sudo
- B) Create a group
- C) Set umask
- D) Admit only group members

<details><summary>Answer</summary>

**D.** It is an allow list.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The client says the host key changed. What to do?

- A) Find out why and compare the fingerprint
- B) Delete known_hosts and connect
- C) `StrictHostKeyChecking no`
- D) Reinstall the client

<details><summary>Answer</summary>

**A.** It may be an impersonation.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is `PasswordAuthentication no` alone not enough?

- A) It applies to root only
- B) A password may be accepted via keyboard-interactive
- C) It is ignored
- D) A reboot is needed

<details><summary>Answer</summary>

**B.** Disable `KbdInteractiveAuthentication` too.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A safe replacement for agent forwarding through a bastion:

- A) A password
- B) X11 forwarding
- C) `ProxyJump`
- D) Copy the private key to the bastion

<details><summary>Answer</summary>

**C.** The key never leaves your computer.
→ [Expert theory](expert.en.md)

</details>
