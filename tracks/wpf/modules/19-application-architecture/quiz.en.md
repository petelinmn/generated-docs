---
title: "Quiz: Application architecture"
lang: en
track: wpf
kind: module
doc: quiz
slug: 19-application-architecture
part: 3
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Application architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is the object graph assembled?

<details><summary>Answer</summary>

In the composition root (`App`). → [Basics](basics.en.md)

</details>

## 2. 🟢 What is removed from `App.xaml` with DI?

<details><summary>Answer</summary>

`StartupUri`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What is the command for a `[RelayCommand]` method `LoadAsync`?

<details><summary>Answer</summary>

`LoadCommand`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `[NotifyCanExecuteChangedFor]` do?

<details><summary>Answer</summary>

Re-queries a command when the property changes. → [Basics](basics.en.md)

</details>

## 5. 🟢 How does a view model get a repository?

<details><summary>Answer</summary>

Through the constructor. → [Basics](basics.en.md)

</details>

## 6. 🟡 Does `WeakReferenceMessenger` retain a recipient?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What lifetime does a dialog window have?

<details><summary>Answer</summary>

`Transient`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 On which thread does a message recipient run?

<details><summary>Answer</summary>

On the sender's thread. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 What happens to an error in `async void OnStartup` without `try/catch`?

<details><summary>Answer</summary>

The app crashes, no window appears. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does a recipient created late receive?

<details><summary>Answer</summary>

None of the past messages. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you open a screen from a view model without knowing views?

<details><summary>Key points of a good answer</summary>

- a navigation service sets the "current view model";
- an implicit `DataTemplate` picks the view.

</details>
