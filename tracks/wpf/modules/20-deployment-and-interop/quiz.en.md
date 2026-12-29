---
title: "Quiz: Deployment and interop"
lang: en
track: wpf
kind: module
doc: quiz
slug: 20-deployment-and-interop
part: 3
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Deployment and interop

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a framework-dependent application require?

<details><summary>Answer</summary>

An installed .NET Desktop Runtime. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which variant is the largest?

<details><summary>Answer</summary>

Self-contained (about 147 MB in the example). → [Basics](basics.en.md)

</details>

## 3. 🟢 What happens with `PublishTrimmed=true` for WPF?

<details><summary>Answer</summary>

Error `NETSDK1168`. → [Basics](basics.en.md)

</details>

## 4. 🟢 Which RID fits WPF?

- A) `linux-x64`
- B) `win-x64`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 5. 🟢 Where are user settings stored?

<details><summary>Answer</summary>

`%LocalAppData%`. → [Basics](basics.en.md)

</details>

## 6. 🟡 When does the `HWND` appear?

<details><summary>Answer</summary>

By `SourceInitialized`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why did `Application` become ambiguous?

<details><summary>Answer</summary>

The implicit `using System.Windows.Forms`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What cannot be done with a `WindowsFormsHost`?

<details><summary>Answer</summary>

Cover it with WPF content or rotate it. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does "single file" leave next to it by default?

<details><summary>Answer</summary>

Native WPF libraries. → [Basics](basics.en.md)

</details>

## 10. 🔴 Who patches .NET in a self-contained application?

<details><summary>Answer</summary>

The publisher, by republishing. → [Expert](expert.en.md)

</details>

## 11. 🔴 What matters when positioning a window through Win32?

<details><summary>Key points of a good answer</summary>

- Win32 uses physical pixels;
- WPF uses device-independent units;
- scaling may differ per monitor.

</details>
