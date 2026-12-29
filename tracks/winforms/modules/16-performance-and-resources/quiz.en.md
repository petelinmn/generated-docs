---
title: "Quiz: Performance and resources"
lang: en
track: winforms
kind: module
doc: quiz
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Performance and resources

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What keeps a closed form in memory?

<details><summary>Answer</summary>

A reference, such as a subscription to a static event. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where do you unsubscribe?

<details><summary>Answer</summary>

`FormClosed`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Do you unsubscribe from your own button?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 4. 🟢 Does the handler of a disposed but subscribed form run?

<details><summary>Answer</summary>

Yes. → [Basics](basics.en.md)

</details>

## 5. 🟡 What defers layout recalculation?

<details><summary>Answer</summary>

`SuspendLayout`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Does `Controls.Remove` destroy the control's window?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many USER objects does a process have by default?

<details><summary>Answer</summary>

10,000. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Which tool finds what holds an object?

<details><summary>Answer</summary>

`dotnet-dump` (`gcroot`). → [Expert](expert.en.md)

</details>

## 9. 🔴 What error appears when handles run out?

<details><summary>Answer</summary>

"Error creating window handle". → [Expert](expert.en.md)

</details>

## 10. 🔴 Find the bug: `foreach (Control c in Controls) c.Dispose();`

<details><summary>Answer</summary>

The collection changes during the walk and some controls are skipped. → [Expert](expert.en.md)

</details>
