---
title: "Quiz: files and streams"
lang: en
track: csharp
kind: module
doc: quiz
slug: 12b-files-and-streams
part: 2
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Quiz: files and streams

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you read a 5 GB log?

<details><summary>Answer</summary>

Line by line: `File.ReadLinesAsync`. `ReadAllText` would need all the memory at once. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Read` returning 0 mean?

<details><summary>Answer</summary>

End of stream (for a non-empty buffer). It is the end signal, not an error. → [Basics](basics.en.md)

</details>

## 3. 🟢 Find the bug: `stream.Read(buffer, 0, 100); Process(buffer);`

<details><summary>Answer</summary>

Fewer than 100 bytes may have been read. → [Basics](basics.en.md)

</details>

## 4. 🟢 Why is reading empty after writing to a `MemoryStream`?

<details><summary>Answer</summary>

The position is at the end. Reading starts at the current position. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `Path.Combine("uploads", "/tmp/x")` return?

<details><summary>Answer</summary>

`/tmp/x`: an absolute part drops the earlier ones. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why a temporary file next to the target?

<details><summary>Answer</summary>

So replacement is a rename within one volume. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 When can you read a `GZipStream` result?

<details><summary>Answer</summary>

After disposing it. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does `CreateNew` do with an existing file?

<details><summary>Answer</summary>

Throws `IOException`. It guarantees the file is new. → [Expert](expert.en.md)

</details>

## 9. 🔴 Does `Flush()` guarantee survival of a power cut?

<details><summary>Answer</summary>

No. The data may still be in the OS cache. → [Expert](expert.en.md)

</details>

## 10. 🔴 `File.Delete` of a missing file in an existing folder?

<details><summary>Answer</summary>

Nothing happens. A missing file is not an error. → [Expert](expert.en.md)

</details>
