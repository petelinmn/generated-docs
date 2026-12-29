---
title: "Settings and deployment"
lang: en
track: winforms
kind: module
doc: overview
slug: 17-settings-and-deployment
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, configuration, localization, publish, deployment]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Settings and deployment

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

User settings live in the user's profile, not next to the program. Texts for different languages live in `.resx` files. The application is published with `dotnet publish`: depending on an installed .NET or self-contained.

## Key ideas

- `Application.LocalUserAppDataPath` is the place for settings.
- A damaged settings file must not block startup.
- `CurrentUICulture` picks strings, `CurrentCulture` formats.
- One file does not mean small.
- Trimming is not supported for WinForms.

## Minimal example

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

## When to use and when not

- ✅ A self-contained build when machines lack .NET.
- ❌ Secrets in a settings file.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | where settings live, publishing |
| [2. Advanced](advanced.en.md) | localization with resx, publish options and sizes |
| [3. Expert](expert.en.md) | delivery options, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 17-settings-and-deployment level 5` |
| 6. Tests | not generated yet — `/learn winforms 17-settings-and-deployment level 6` |

## Related materials

- Prerequisites: [01 · First app](../01-first-app/overview.en.md), [13 · DPI and theming](../13-dpi-and-theming/overview.en.md)
- Next: [18 · Migration and interop](../18-migration-and-interop/overview.en.md)
