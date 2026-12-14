---
title: "Quiz: files and paths"
lang: en
track: application-security
kind: module
doc: quiz
slug: 07-files-and-paths
part: 2
tags: [security, application-security, path-traversal, file-upload, zip-slip]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: files and paths

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is path traversal?

- A) password guessing
- B) leaving the allowed directory
- C) DNS spoofing
- D) filling the disk

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```python
import posixpath
print(posixpath.join("/srv/files", "/etc/passwd"))
```

<details><summary>Answer</summary>

```text
/etc/passwd
```

An absolute argument discards the previous ones. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Find the error

```csharp
var full = Path.GetFullPath(Path.Combine(root, name));
if (full.StartsWith(root)) return File.OpenRead(full);
```

<details><summary>Answer</summary>

A neighbouring directory such as `files-old` passes. Compare with `root + Path.DirectorySeparatorChar`. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 What can be trusted on upload?

- A) `Content-Type` from the client
- B) the extension
- C) the file name
- D) none of these

<details><summary>Answer</summary>

**D.** The client sets all of them. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does `Path.GetExtension("shell.php.jpg")` return?

<details><summary>Answer</summary>

`.jpg` — only the last extension. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What is zip slip?

<details><summary>Answer</summary>

A `../` entry in an archive that makes a file be written outside the extraction directory. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which limits are needed when unpacking? Choose all

- [ ] A) volume of unpacked data
- [ ] B) number of entries
- [ ] C) nesting
- [ ] D) only the size of the archive itself

<details><summary>Answer</summary>

**A, B, C.** The archive size says nothing about the volume after unpacking. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which headers to set when serving a user file?

<details><summary>Answer</summary>

`Content-Disposition: attachment` and `X-Content-Type-Options: nosniff`. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Does `Path.GetFullPath` resolve symbolic links?

<details><summary>Answer</summary>

No; `ResolveLinkTarget` does that. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `posixpath.basename(r"..\..\boot.ini")` return?

<details><summary>Answer</summary>

The whole string: `\` is not a separator on Linux. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What is TOCTOU as applied to files?

<details><summary>Answer</summary>

The file is replaced between the check and the open. → [Expert theory](expert.en.md)

</details>
