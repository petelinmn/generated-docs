---
title: "Quiz: Security"
lang: en
track: powershell
kind: module
doc: quiz
slug: 09-security
part: 3
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Quiz: Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `"$secure"` print?

<details><summary>Answer</summary>

The type name.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Can the password be got from `PSCredential`?

<details><summary>Answer</summary>

Yes.

</details>

## 3. 🟢 What did the injection input print?

<details><summary>Answer</summary>

`INJECTED`.

</details>

## 4. 🟢 What did the same input do as a parameter?

<details><summary>Answer</summary>

Stayed text.

</details>

## 5. 🟡 What does `SupportsShouldProcess` give?

<details><summary>Answer</summary>

`-WhatIf` and `-Confirm`.

</details>

## 6. 🟡 Did the `-WhatIf` call delete the file?

<details><summary>Answer</summary>

No.

</details>

## 7. 🟡 Where not to keep a password?

<details><summary>Answer</summary>

In a script and git.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: `irm url | iex`

<details><summary>Answer</summary>

Runs unknown code.

</details>

## 9. 🔴 Does `Export-Clixml` protect a secret on Linux?

<details><summary>Answer</summary>

No.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design a cleanup script

<details><summary>Answer</summary>

Least privilege, `-WhatIf`, a log, no secrets.

</details>
