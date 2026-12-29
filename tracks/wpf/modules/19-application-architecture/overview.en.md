---
title: "Application architecture"
lang: en
track: wpf
kind: module
doc: overview
slug: 19-application-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Application architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A large application is assembled from view models and services: a container creates objects, the Toolkit writes repetitive code, a messenger connects parts.

## Key ideas

- The composition root in `App`.
- Constructor dependencies.
- Toolkit attributes.
- A messenger.
- View model navigation.
- Global error handlers.

## Minimal example

```csharp
[ObservableProperty]
public partial string Text { get; set; }
```

## When to use and when not

- ✅ Many screens and services.
- ❌ A one-window utility.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Generic Host, DI, CommunityToolkit.Mvvm |
| [2. Advanced](advanced.en.md) | messaging, navigation, logging, errors |
| [3. Expert](expert.en.md) | composition, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 19-application-architecture level 5` |
| 6. Tests | not generated yet — `/learn wpf 19-application-architecture level 6` |

## Related materials

- Prerequisites: [06 · MVVM and commands](../06-mvvm-and-commands/overview.en.md)
- Next: [20 · Deployment and interop](../20-deployment-and-interop/overview.en.md)
