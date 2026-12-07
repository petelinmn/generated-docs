---
title: "Quiz: A backup script"
lang: en
track: linux
kind: recipe
doc: quiz
slug: backup-script
part: 2
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# Quiz: A backup script

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `tar -tzf` do?

- A) Encrypts
- B) Lists the archive's files
- C) Extracts
- D) Deletes

<details><summary>Answer</summary>

**B.** `-x` extracts.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why `set -euo pipefail`?

- A) To debug
- B) To compress output
- C) To abort on errors
- D) To speed up

<details><summary>Answer</summary>

**C.** Otherwise an error may pass unnoticed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where must the only copy not be?

- A) Off site
- B) In object storage
- C) On another server
- D) On the same machine

<details><summary>Answer</summary>

**D.** Losing the machine destroys both.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to verify by checksum?

- A) `sha256sum -c`
- B) `gzip -9`
- C) `ls -l`
- D) `du -sh`

<details><summary>Answer</summary>

**A.** It reads a checksum file.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why `trap 'rm -f "$tmp"' EXIT`?

- A) For logging
- B) To remove the temp file on any exit
- C) To delete the backup
- D) To catch Ctrl+C and continue

<details><summary>Answer</summary>

**B.** After `mv` there is nothing to remove.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 No backups for a month with `-mtime +7 -delete` rotation. What happens?

- A) One remains
- B) The script fails
- C) All copies get deleted
- D) Nothing

<details><summary>Answer</summary>

**C.** Rotate by count.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `--link-dest` do?

- A) Compresses
- B) Copies symlinks
- C) Deletes extras
- D) Hard-links unchanged files from the previous snapshot

<details><summary>Answer</summary>

**D.** These are hard links.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why should the upload account be unable to delete?

- A) A compromised server cannot destroy copies
- B) It is faster
- C) To save space
- D) tar requires it

<details><summary>Answer</summary>

**A.** Protection from ransomware.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `tar` says a file changed as it was read. With `set -e`:

- A) The archive is empty
- B) The script aborts: code 1
- C) It continues silently
- D) tar rereads the file

<details><summary>Answer</summary>

**B.** Copy from a snapshot.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does a DB replica give against a mistaken `DELETE`?

- A) The replica rolls back
- B) It blocks the query
- C) Nothing: the change replicates
- D) Full recovery

<details><summary>Answer</summary>

**C.** Backups and point-in-time recovery are needed.
→ [Expert theory](expert.en.md)

</details>
