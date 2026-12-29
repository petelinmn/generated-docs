---
title: "Deployment and interop: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 20-deployment-and-interop
part: 3
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Deployment and interop: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First app](../01-first-app/basics.en.md), [19 · Application architecture](../19-application-architecture/basics.en.md) · **Time:** ~40 min

## What this module is about

**OrderDesk** works on the developer's machine. Operators' computers may lack .NET, and nobody wants to copy a hundred files. You have to choose the form in which to ship the application.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation). WPF runs on Windows only, so the runtime identifier is `win-x64`, `win-x86` or `win-arm64`.

## Publishing

`dotnet publish` puts into a folder everything needed to run. Two independent choices: whether to take the runtime along, and how many files there are.

```mermaid
flowchart TD
    A{"Is .NET Desktop Runtime<br>installed on the target?"} -->|yes| F["framework-dependent<br>small"]
    A -->|no or unknown| S["self-contained<br>large"]
    S --> O["optionally single file"]
```

```powershell
dotnet publish -c Release --self-contained false -o out
dotnet publish -c Release -r win-x64 --self-contained -o out
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o out
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o out
```

For an empty one-window application the result was:

| Variant | Files | Folder size |
|---|---|---|
| framework-dependent | 5 | 0.18 MB |
| self-contained | 400 | 147 MB |
| self-contained, single file | 7 | 140 MB |
| …+ native libraries inside | 2 (`exe` + `pdb`) | 140 MB |

- The framework-dependent version is tiny but requires the .NET Desktop Runtime of the right version.
- "Single file" without `IncludeNativeLibrariesForSelfExtract` leaves five native WPF libraries next to it.
- With that property they are inside the `exe` and extracted at startup.

Trimming cannot be used to shrink the size: the SDK refuses to build.

```text
error NETSDK1168: WPF is not supported or recommended with trimming enabled.
```

## When to use

| Situation | Variant |
|---|---|
| managed machines, an administrator installs .NET | framework-dependent |
| unknown machines | self-contained |
| a portable tool | single file |
| installation and updates needed | MSIX or ClickOnce (expert level) |

A self-contained application does not receive .NET security updates by itself: it has to be republished.

## Try it yourself

<details><summary>What does a user without .NET see with a framework-dependent publish?</summary>

A dialog suggesting to install the .NET Desktop Runtime; the application does not start.

</details>

<details><summary>Why is <code>Assembly.Location</code> empty in a single-file application?</summary>

Assemblies are loaded from memory, there is no file on disk. Use `AppContext.BaseDirectory` for the application folder.

</details>

## Beginner mistakes

- ❌ Copying `bin\Debug` → ✅ `dotnet publish -c Release`.
- ❌ Enabling trimming → ✅ unsupported.
- ❌ Writing settings next to the `exe` in Program Files → ✅ into `%LocalAppData%`.

## Summary

- Two choices: the runtime and the number of files.
- Self-contained is larger but needs no .NET installation.
- Trimming is unsupported for WPF.

**Next:** the track is complete; revisit weak spots with the quizzes and return to the [track overview](../../overview.en.md).

## Related materials

- [Windows Forms: migration and interop](../../../winforms/modules/18-migration-and-interop/basics.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [.NET application publishing](https://learn.microsoft.com/en-us/dotnet/core/deploying/)
- [Single-file deployment](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview)
- [Trimming incompatibilities](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/incompatibilities)
