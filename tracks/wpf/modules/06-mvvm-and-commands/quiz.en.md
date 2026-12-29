---
title: "Quiz: MVVM and commands"
lang: en
track: wpf
kind: module
doc: quiz
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: MVVM and commands

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What must a view model not know?

- A) order properties
- B) window elements
- C) commands

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 `CanExecute` returned `false`. What happens to the button?

<details><summary>Answer</summary>

It is disabled. → [Basics](basics.en.md)

</details>

## 3. 🟢 The condition changed but the button is still disabled. Why?

<details><summary>Answer</summary>

`CanExecuteChanged` was not raised. → [Basics](basics.en.md)

</details>

## 4. 🟢 Select the parts of MVVM

- [ ] A) Model
- [ ] B) View
- [ ] C) Controller
- [ ] D) ViewModel

<details><summary>Answer</summary>

**A, B, D.** → [Basics](basics.en.md)

</details>

## 5. 🟢 Find the bug

```csharp
public RelayCommand AddCommand => new(_ => Add());
```

<details><summary>Answer</summary>

Each call creates a new command: notifications go to the wrong one. Use `{ get; }`. → [Basics](basics.en.md)

</details>

## 6. 🟡 What is on `<Button Command="ApplicationCommands.New" />`?

<details><summary>Answer</summary>

Nothing: only a `MenuItem` takes the command text. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Who decides whether `ApplicationCommands.Copy` is available in a text box?

<details><summary>Answer</summary>

The `CommandBinding` of the `TextBox`: whether there is a selection. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is mandatory in an asynchronous command?

- A) protection against re-entry and error handling
- B) `Thread.Sleep`
- C) `.Result`

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why does `MessageBox.Show` in a view model hurt tests?

<details><summary>Answer</summary>

The test stops on a modal window. Use a service. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Can `ICommand.Execute` return a `Task`?

<details><summary>Answer</summary>

No, only `void`. → [Expert](expert.en.md)

</details>

## 11. 🔴 What stays in the view?

<details><summary>Key points of a good answer</summary>

- focus, scrolling, animation;
- mouse gesture handling that does not change application state.

</details>
