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
status: verified
updated: 2026-12-30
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

**B.** A program reads the file, so the invariant culture is needed. A and D take the machine culture, and another machine reads the number differently; C adds a currency sign and applies the culture format.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What chooses the language of resources?

<details><summary>Answer</summary>

`CurrentUICulture`: `ResourceManager` picks the resource file by it. `CurrentCulture` governs formats only.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `decimal.Parse("1234.5", de)` return?

<details><summary>Answer</summary>

`12345`: in `de-DE` a dot separates digit groups. There is no exception, so the error goes unnoticed.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which file is read for `de-DE` if there are only the neutral and `ru`?

<details><summary>Answer</summary>

The neutral one: lookup goes `de-DE` → `de` → neutral resources; the `ru` file is not on that chain.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `"id".ToUpper(CultureInfo.GetCultureInfo("tr-TR"))` print?

<details><summary>Answer</summary>

`İD`: in Turkish the capital of `i` is the dotted `İ`. That is why keys are not upper-cased with the user culture.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) Keys are compared `Ordinal`.
- [ ] B) .NET knows plural rules.
- [ ] C) `ö` sorts the same everywhere.
- [ ] D) `Normalize()` unifies composed characters.

<details><summary>Answer</summary>

**A, D.** B is wrong: .NET has no built-in plural rules. C is wrong: in Swedish `ö` follows `z`, in German it sits next to `o`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug: `if (cmd.ToLower() == "quit")`.

<details><summary>Answer</summary>

`ToLower()` depends on the culture: in `tr-TR` a capital `I` becomes `ı`, and `"QUIT"` does not match. Use `string.Equals(cmd, "quit", StringComparison.OrdinalIgnoreCase)`; it also creates no new string.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does invariant mode change?

<details><summary>Key points of a good answer</summary>

- ICU is not used;
- specific cultures are not created: `GetCultureInfo("en-US")` throws `CultureNotFoundException`;
- the container image is smaller.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 `decimal.TryParse("12,5", CultureInfo.InvariantCulture, out var x)`?

<details><summary>Answer</summary>

`True`, `x = 125`: group separators are allowed by default, and in the invariant culture that is a comma. Pass `NumberStyles.AllowDecimalPoint` to reject such input.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Does `CurrentCulture` flow into `Task.Run`?

<details><summary>Answer</summary>

Yes: the culture is kept in the execution context, which is passed to the task.
→ [Expert](expert.en.md)

</details>
