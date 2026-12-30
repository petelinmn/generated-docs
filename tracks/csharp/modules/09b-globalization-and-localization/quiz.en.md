---
title: "Quiz: Globalization and localization"
lang: en
track: csharp
kind: module
doc: quiz
slug: 09b-globalization-and-localization
part: 1
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-29
---

# Quiz: Globalization and localization

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you save a price to a file?

- A) `price.ToString()`
- B) `price.ToString(CultureInfo.InvariantCulture)`
- C) `price.ToString("C")`
- D) `price.ToString(CultureInfo.CurrentCulture)`

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What chooses the language of resources?

<details><summary>Answer</summary>

`CurrentUICulture`.

</details>

## 3. 🟢 What does `decimal.Parse("1234.5", de)` return?

<details><summary>Answer</summary>

`12345`.

</details>

## 4. 🟢 Which file is read for `de-DE` if there are only the neutral and `ru`?

<details><summary>Answer</summary>

The neutral one.

</details>

## 5. 🟡 What does `"id".ToUpper(CultureInfo.GetCultureInfo("tr-TR"))` print?

<details><summary>Answer</summary>

`İD`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) Keys are compared `Ordinal`.
- [ ] B) .NET knows plural rules.
- [ ] C) `ö` sorts the same everywhere.
- [ ] D) `Normalize()` unifies composed characters.

<details><summary>Answer</summary>

**A, D.**

</details>

## 7. 🟡 Find the bug: `if (cmd.ToLower() == "quit")`.

<details><summary>Answer</summary>

It depends on the culture; use `string.Equals(cmd, "quit", StringComparison.OrdinalIgnoreCase)`.

</details>

## 8. 🟡 What does invariant mode change?

<details><summary>Key points of a good answer</summary>

- ICU is not used;
- specific cultures are not created;
- the image is smaller.

</details>

## 9. 🔴 `decimal.TryParse("12,5", CultureInfo.InvariantCulture, out var x)`?

<details><summary>Answer</summary>

`True`, `x = 125`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Does `CurrentCulture` flow into `Task.Run`?

<details><summary>Answer</summary>

Yes, with the execution context.

</details>
