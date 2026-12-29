---
title: "Windows Forms"
lang: en
track: winforms
kind: track
doc: overview
slug: winforms
tags: [winforms, dotnet, desktop, windows, gui]
versions: ".NET 10"
default_level: 4
status: draft
updated: 2026-12-29
---

# Windows Forms

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Windows Forms (WinForms) is a .NET library for Windows desktop applications. A window (a form) and the controls on it are ordinary C# objects: properties define the look, events report what the user does. Most controls wrap standard Windows controls, so an application looks and behaves like the system. Windows are usually assembled with the mouse in the Visual Studio visual designer. WinForms runs on Windows only and is open source.

## Environment

| What | Tool |
|---|---|
| SDK | .NET 10 SDK (LTS) on Windows 10 or 11 |
| Create a project | `dotnet new winforms -n OrderDesk` |
| Run | `dotnet run` in the project folder |
| Editor | Visual Studio (has a form designer) or Rider; VS Code has no designer |
| Tests | xUnit v3; controls are created on an STA thread |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## How to read the track

Modules go in order: each `basics` builds on the previous ones. The running example is **OrderDesk**, a desktop application of an online store operator: an order list, an order card, an edit form.

C# basics are required: [classes and properties](../csharp/modules/04-oop-basics/overview.en.md), [events and lambdas](../csharp/modules/09-delegates-events-lambdas/overview.en.md), [async/await](../csharp/modules/10-async-await/overview.en.md). The examples build forms in code, without the designer: this way a whole example fits into one file that can be copied and run.

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · First app](modules/01-first-app/overview.en.md) — `Program.Main`, `Form`, the message loop, form lifecycle
- [02 · Controls and events](modules/02-controls-and-events/overview.en.md) — basic controls, handlers, the designer and `Designer.cs`
- [03 · Layout](modules/03-layout/overview.en.md) — `Anchor`, `Dock`, table panels, scaling
- [04 · Lists and input](modules/04-lists-and-input/overview.en.md) — `ListView`, `TreeView`, `ComboBox`, input boxes, keyboard and focus
- [05 · Forms and dialogs](modules/05-forms-and-dialogs/overview.en.md) — modal forms, `DialogResult`, system dialogs
- [06 · Data binding](modules/06-data-binding/overview.en.md) — `BindingSource`, `BindingList<T>`, `INotifyPropertyChanged`

### Part 2. Advanced topics

- [07 · DataGridView](modules/07-datagridview/overview.en.md) — columns, editing, formatting, virtual mode
- [08 · Validation](modules/08-validation/overview.en.md) — `Validating`, `ErrorProvider`
- [09 · Menus and toolbars](modules/09-menus-and-toolbars/overview.en.md) — `MenuStrip`, `ToolStrip`, shortcuts, commands
- [10 · Threading and async](modules/10-threading-and-async/overview.en.md) — `Invoke`, `InvokeAsync`, cancellation, progress
- [11 · Custom controls](modules/11-custom-controls/overview.en.md) — `UserControl`, inheriting controls, properties and the designer
- [12 · GDI+ drawing](modules/12-drawing/overview.en.md) — `Paint`, `Graphics`, double buffering
- [13 · DPI and theming](modules/13-dpi-and-theming/overview.en.md) — DPI modes, dark mode

### Part 3. Expert topics

- [14 · Application architecture](modules/14-application-architecture/overview.en.md) — MVP and MVVM, DI, Generic Host
- [15 · Testing](modules/15-testing/overview.en.md) — presenter and STA control tests, UI Automation
- [16 · Performance and resources](modules/16-performance-and-resources/overview.en.md) — `IDisposable`, GDI leaks, responsiveness
- [17 · Settings and deployment](modules/17-settings-and-deployment/overview.en.md) — configuration, localization, publish
- [18 · Migration and interop](modules/18-migration-and-interop/overview.en.md) — moving from .NET Framework, Win32, WPF inside WinForms

## Related tracks

- [C# / .NET](../csharp/overview.en.md) — the language and platform
- [WPF](../wpf/overview.en.md) — the other .NET desktop library: XAML, binding and templates
- [Software design](../software-design/overview.en.md) — patterns, including MVP and Observer
- [Glossary](glossary.en.md) — short explanations of the track terms

## Sources

- [Windows Forms documentation](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/)
- [What's new in Windows Forms for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net100)
- [dotnet/winforms](https://github.com/dotnet/winforms)
