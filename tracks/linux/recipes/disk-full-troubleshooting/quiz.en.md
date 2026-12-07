---
title: "Quiz: The disk is full"
lang: en
track: linux
kind: recipe
doc: quiz
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# Quiz: The disk is full

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `df` show?

- A) Free memory
- B) File system usage
- C) Directory sizes
- D) Open files

<details><summary>Answer</summary>

**B.** For directories use `du`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to find the largest subdirectories?

- A) `ls -l`
- B) `free -h`
- C) `du -xh --max-depth=1 | sort -rh`
- D) `df -h | sort`

<details><summary>Answer</summary>

**C.** sort's `-h` understands suffixes.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which command shows deleted open files?

- A) `find -deleted`
- B) `df -i`
- C) `du -a`
- D) `lsof +L1`

<details><summary>Answer</summary>

**D.** A link count below 1.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to truncate a file?

- A) `truncate -s 0 file`
- B) `rm file`
- C) `touch file`
- D) `chmod 0 file`

<details><summary>Answer</summary>

**A.** `touch` does not change the content.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `df -h` says 40% but "No space left". What to check?

- A) `lsmod`
- B) `df -i`
- C) `free`
- D) `uptime`

<details><summary>Answer</summary>

**B.** Inodes.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `rotate 3` means:

- A) Rotate at 3 MB
- B) Three attempts
- C) Keep three old copies
- D) Rotate every 3 days

<details><summary>Answer</summary>

**C.** `size` sets the size.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Check a logrotate config without acting:

- A) `logrotate -f`
- B) `logrotate -v`
- C) `logrotate --test-run`
- D) `logrotate -d`

<details><summary>Answer</summary>

**D.** `-f` forces rotation.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The systemd journal uses 4 GB. What to do?

- A) `journalctl --vacuum-size=500M` and set `SystemMaxUse`
- B) `rm -rf /var/log`
- C) Disable journald
- D) `df --clean`

<details><summary>Answer</summary>

**A.** A limit prevents a repeat.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `ls -l` shows 1 GB, `du` shows 0. This is:

- A) A symlink
- B) A sparse file
- C) Corruption
- D) A deleted file

<details><summary>Answer</summary>

**B.** The blocks are not allocated.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 An ordinary user gets "no space" but root can write. Why?

- A) The cache
- B) SELinux
- C) The root block reserve
- D) Root's quota

<details><summary>Answer</summary>

**C.** `tune2fs -m` changes the reserve.
→ [Expert theory](expert.en.md)

</details>
