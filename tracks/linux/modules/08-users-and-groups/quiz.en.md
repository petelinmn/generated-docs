---
title: "Quiz: Users and groups"
lang: en
track: linux
kind: module
doc: quiz
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-03
---

# Quiz: Users and groups

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where are password hashes stored?

- A) `/etc/hosts`
- B) `/etc/shadow`
- C) `/etc/passwd`
- D) `/etc/group`

<details><summary>Answer</summary>

**B.** In `/etc/passwd` the password field is `x`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is root's UID?

- A) 1000
- B) -1
- C) 0
- D) 1

<details><summary>Answer</summary>

**C.** Permissions depend on the UID, not the name.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to correctly add `ann` to group `devs`?

- A) `usermod -G devs ann`
- B) `groupadd ann devs`
- C) Editing `/etc/shadow`
- D) `usermod -aG devs ann`

<details><summary>Answer</summary>

**D.** Without `-a` the group list is replaced.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `userdel` do without `-r`?

- A) Keeps the home directory
- B) Deletes the home directory
- C) Locks the password
- D) Nothing

<details><summary>Answer</summary>

**A.** `-r` removes the directory too.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Which command checks `sudoers`?

- A) `id`
- B) `visudo -c`
- C) `sudo -t`
- D) `cat /etc/sudoers`

<details><summary>Answer</summary>

**B.** A mistake in `sudoers` can leave you without `sudo`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `sudo -n` do?

- A) Enables logging
- B) Changes the user
- C) Does not ask for a password, fails if needed
- D) Runs as root without checks

<details><summary>Answer</summary>

**C.** Useful in scripts.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `NOPASSWD:` mean in a rule?

- A) The user has no password
- B) The rule is disabled
- C) Root's password is not needed
- D) The command runs without a password

<details><summary>Answer</summary>

**D.** Use only for narrow rules.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `useradd -r` mean?

- A) A system user
- B) Recursive creation
- C) Read-only
- D) Remote login

<details><summary>Answer</summary>

**A.** A UID below `UID_MIN`, usually `nologin`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 How does `su -` differ from `su`?

- A) Calls `sudo`
- B) Starts a login shell in a clean environment
- C) No difference
- D) Works without a password

<details><summary>Answer</summary>

**B.** It also moves to the home directory.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why is `getent passwd name` more reliable than `grep /etc/passwd`?

- A) Works without root
- B) Reads `/etc/shadow`
- C) Uses all sources from `nsswitch.conf`
- D) Faster

<details><summary>Answer</summary>

**C.** The user may be in LDAP, not the local file.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What happens after `usermod -G devs ann` if `ann` was in `sudo`?

- A) Nothing
- B) `devs` is added, `sudo` stays
- C) The command fails
- D) She leaves `sudo`

<details><summary>Answer</summary>

**D.** Without `-a` the list is replaced.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What is sudo-rs?

- A) A Rust implementation of sudo, the default on Ubuntu 26.04
- B) A read-only sudo mode
- C) A separate package without `sudoers`
- D) A replacement for `su`

<details><summary>Answer</summary>

**A.** The rules are the same, message texts may differ.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Is `nologin` protection against login?

- A) Only on SSH
- B) No, it is just a shell; `su -s` bypasses it
- C) Yes, completely
- D) Only for root

<details><summary>Answer</summary>

**B.** Permissions, locking and SSH settings are needed too.
→ [Expert theory](expert.en.md)

</details>
