---
title: "Quiz: Application architecture"
lang: en
track: winforms
kind: module
doc: quiz
slug: 14-application-architecture
part: 3
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Application architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 In MVP, who decides what to do on a click?

<details><summary>Answer</summary>

The presenter. → [Basics](basics.en.md)

</details>

## 2. 🟢 What must a presenter not know?

<details><summary>Answer</summary>

The form's concrete controls. → [Basics](basics.en.md)

</details>

## 3. 🟢 Why the `IOrderView` interface?

<details><summary>Answer</summary>

To substitute the form, for example in a test. → [Basics](basics.en.md)

</details>

## 4. 🟢 Where are dependencies passed?

<details><summary>Answer</summary>

In the constructor. → [Basics](basics.en.md)

</details>

## 5. 🟡 What connects a view model to a form?

<details><summary>Answer</summary>

Bindings and commands. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you get new dialogs from a container?

<details><summary>Answer</summary>

Through a factory. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which package gives the Generic Host?

<details><summary>Answer</summary>

`Microsoft.Extensions.Hosting`. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What happens to a transient `IDisposable` form resolved from the root?

<details><summary>Answer</summary>

The container keeps it until it is disposed. → [Expert](expert.en.md)

</details>

## 9. 🔴 What is a Supervising Controller?

<details><summary>Answer</summary>

Simple display by binding, complex by the presenter. → [Expert](expert.en.md)

</details>

## 10. 🔴 Why is subscribing to a singleton's event dangerous?

<details><summary>Answer</summary>

It leaks the form. → [Expert](expert.en.md)

</details>
