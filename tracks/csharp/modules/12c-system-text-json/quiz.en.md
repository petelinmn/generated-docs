---
title: "Quiz: System.Text.Json"
lang: en
track: csharp
kind: module
doc: quiz
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Quiz: System.Text.Json

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `JsonSerializer.Serialize(Status.Paid)` give for an enum without settings?

<details><summary>Answer</summary>

A number. Strings need a converter. → [Basics](basics.en.md)

</details>

## 2. 🟢 Without settings, is `{"id":5}` read into property `Id`?

<details><summary>Answer</summary>

No: case matters. The property stays 0. → [Basics](basics.en.md)

</details>

## 3. 🟢 Are fields serialized?

<details><summary>Answer</summary>

Only with `IncludeFields` or `[JsonInclude]`. Only properties take part by default. → [Basics](basics.en.md)

</details>

## 4. 🟢 Find the problem: `new JsonSerializerOptions()` inside a loop.

<details><summary>Answer</summary>

The metadata cache is rebuilt. → [Basics](basics.en.md)

</details>

## 5. 🟡 How do you reject extra fields?

<details><summary>Answer</summary>

`UnmappedMemberHandling = Disallow`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you keep unknown fields?

<details><summary>Answer</summary>

`[JsonExtensionData]`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happens with an unknown discriminator?

<details><summary>Answer</summary>

`JsonException`. An undeclared type cannot be created. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Why `Clone()` a `JsonElement`?

<details><summary>Answer</summary>

To use it after the document is disposed. The element points into the document's buffer. → [Expert](expert.en.md)

</details>

## 9. 🔴 What does Native AOT need?

<details><summary>Answer</summary>

Metadata generation through `JsonSerializerContext`. → [Expert](expert.en.md)

</details>

## 10. 🔴 May options change after the first serialization?

<details><summary>Answer</summary>

No, you get `InvalidOperationException`. Options are frozen. → [Expert](expert.en.md)

</details>
