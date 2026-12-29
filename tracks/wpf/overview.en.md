---
title: "WPF"
lang: en
track: wpf
kind: track
doc: overview
slug: wpf
tags: [wpf, xaml, desktop, dotnet, csharp]
versions: ".NET 10"
default_level: 4
status: draft
updated: 2026-12-29
---

# WPF

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

WPF (Windows Presentation Foundation) is a .NET library for Windows desktop applications. The interface is described declaratively in the XAML markup language, and the logic is written in C#. Elements are measured in device-independent units (1/96 of an inch) and rendered through DirectX, so a window looks the same at different display scales. Data binding, styles and templates separate the look from the logic. WPF runs only on Windows and is open source.

## Environment

| What | Tool |
|---|---|
| SDK | .NET 10 SDK (LTS) on Windows 10 or 11 |
| Create a project | `dotnet new wpf -n OrderDesk` |
| Run | `dotnet run` in the project folder |
| Editor | Visual Studio (has a XAML designer), Rider or VS Code |
| Tests | xUnit v3; WPF elements are created on an STA thread |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## How to read this track

Read the modules in order: each `basics` builds on the previous ones. The running example is **OrderDesk**, a desktop application for an online store operator: a list of orders, an order card, an edit form.

C# basics are required: [classes and properties](../csharp/modules/04-oop-basics/overview.en.md), [events and lambdas](../csharp/modules/09-delegates-events-lambdas/overview.en.md), [async/await](../csharp/modules/10-async-await/overview.en.md). Creating one project with the command from the table above is enough: the examples replace individual files in it.

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · First application](modules/01-first-app/overview.en.md) — `Application`, `Window`, lifecycle, UI thread
- [02 · XAML](modules/02-xaml/overview.en.md) — objects and properties in markup, namespaces, markup extensions
- [03 · Layout](modules/03-layout/overview.en.md) — panels, alignment, the Measure and Arrange passes
- [04 · Controls and content](modules/04-controls-and-content/overview.en.md) — content model, common controls
- [05 · Data binding](modules/05-data-binding/overview.en.md) — `Binding`, `INotifyPropertyChanged`, converters
- [06 · MVVM and commands](modules/06-mvvm-and-commands/overview.en.md) — view model, `ICommand`

### Part 2. Advanced topics

- [07 · Dependency properties](modules/07-dependency-properties/overview.en.md) — value precedence, inheritance, attached properties
- [08 · Events and input](modules/08-routed-events-and-input/overview.en.md) — routed events, keyboard, mouse, focus
- [09 · Resources, styles, triggers](modules/09-resources-styles-triggers/overview.en.md) — resource dictionaries, themes, Fluent
- [10 · Templates](modules/10-templates/overview.en.md) — `ControlTemplate`, `DataTemplate`
- [11 · Lists and collections](modules/11-items-and-collections/overview.en.md) — `ItemsControl`, `CollectionView`, virtualization
- [12 · Validation](modules/12-validation/overview.en.md) — validation rules, `INotifyDataErrorInfo`
- [13 · Threading and async](modules/13-threading-and-async/overview.en.md) — `Dispatcher`, cancellation, progress
- [14 · Windows, navigation, dialogs](modules/14-windows-navigation-dialogs/overview.en.md) — modal windows, `Page` and `Frame`

### Part 3. Expert topics

- [15 · Custom controls](modules/15-custom-controls/overview.en.md) — `UserControl` and custom control, themes
- [16 · Graphics and animation](modules/16-graphics-and-animation/overview.en.md) — shapes, transforms, storyboards
- [17 · Performance](modules/17-performance/overview.en.md) — profiling, memory leaks, rendering
- [18 · Testing](modules/18-testing/overview.en.md) — view models, STA tests, UI Automation
- [19 · Application architecture](modules/19-application-architecture/overview.en.md) — Generic Host, DI, CommunityToolkit.Mvvm
- [20 · Deployment and interop](modules/20-deployment-and-interop/overview.en.md) — publish, MSIX, WinForms and Win32

## Related tracks

- [C# / .NET](../csharp/overview.en.md) — the language and platform
- [Blazor](../blazor/overview.en.md) — C# interface in the browser
- [Windows Forms](../winforms/overview.en.md) — the other .NET desktop library: forms and events
- [Software design](../software-design/overview.en.md) — patterns, including MVVM and Command
- [Glossary](glossary.en.md) — short explanations of the track's concepts

## Sources

- [WPF documentation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/)
- [What's new in WPF for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net100)
- [dotnet/wpf](https://github.com/dotnet/wpf)
