---
title: "Quiz: file systems"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: file systems

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a directory store?

- A) file contents
- B) name-to-inode mappings
- C) all users' permissions

<details><summary>Answer</summary>

**B.** Contents and permissions are described by each file's inode.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens to data after removing one of two hard links?

- A) deleted
- B) kept
- C) emptied

<details><summary>Answer</summary>

**B.** The link count became 1, not 0.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
from pathlib import PurePosixPath

p = PurePosixPath("/var/log/app.tar.gz")
print(p.name, p.suffix, p.parent)
```

<details><summary>Answer</summary>

```text
app.tar.gz .gz /var/log
```

`suffix` is only the last extension.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where is data right after `write`?

<details><summary>Answer</summary>

In the process buffer or kernel cache, not necessarily on disk.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you atomically update a config?

<details><summary>Answer</summary>

Write a temp file alongside, `fsync`, `os.replace`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the weakness: `open(base + "/" + name)` with a user-supplied name

<details><summary>Answer</summary>

Path traversal: `../` escapes `base`. Resolve and check containment.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why a journal when there is `fsck`?

<details><summary>Answer</summary>

Journal recovery is quick instead of scanning the whole disk.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How does a symlink differ from a hard link?

<details><summary>Answer</summary>

It stores a path and can dangle.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why might a directory `fsync` be needed after `os.replace`?

<details><summary>Answer</summary>

So the name change also survives power loss.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

The disk is full but `du` shows little. What do you do?

<details><summary>Key points of a good answer</summary>

- `lsof +L1`: deleted open files.
- `df -i`: inodes.
- Files hidden under a mount point.
- Reserved blocks and snapshots.
- Restart the process or truncate via the descriptor.

→ [Expert](expert.en.md)

</details>
