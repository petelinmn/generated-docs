---
title: "Deployment and interop: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 20-deployment-and-interop
part: 3
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Deployment and interop: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Installation and updates

| Tool | What it is | Updates |
|---|---|---|
| MSIX | package with identity, clean uninstall | Store or App Installer file |
| ClickOnce | publish to a share or web site | checked at startup |
| MSI (WiX and others) | classic installer | own means |
| xcopy / zip | a folder or one file | manual |

> ⚠️ Проверить: installer tools and their update behavior are described from documentation; none of them was run here.

Sign the package or `exe` with a certificate, otherwise Windows warns about an unknown publisher.

## Moving from .NET Framework

.NET Framework WPF applications move to modern .NET: convert the project to SDK style, replace packages with compatible ones, check third-party controls. `BinaryFormatter` was removed in .NET 9, and in .NET 10 some clipboard methods that relied on it are obsolete.

> ⚠️ Проверить: the migration steps depend on the source project; no migration was performed here.

## Pitfalls

1. `Assembly.Location` is empty in a single-file application.
2. Native WPF libraries stay next to a single-file `exe` by default.
3. Trimming and Native AOT are unsupported for WPF.
4. A self-contained application is not updated together with .NET.
5. `UseWindowsForms` with `UseWPF` creates ambiguous names.
6. An `HwndHost` takes no part in transparency and transforms.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| framework-dependent | small, patched with .NET | requires the runtime |
| self-contained | predictable | 140+ MB, own patching |
| `ReadyToRun` | faster startup | larger binaries |
| MSIX | clean install and removal | packaging restrictions |

## Code review checklist

- The publishing method is recorded in the project or pipeline.
- Nothing is written into the application folder.
- Paths come from `AppContext.BaseDirectory`.
- The handle is used after `SourceInitialized`, hooks are removed.
- P/Invoke signatures are checked against Win32 docs.
- The release is signed.

## Interview questions

**1. Framework-dependent or self-contained?**

<details><summary>Answer</summary>

Depends on whether the runtime is present and who patches it.

</details>

**2. What does `PublishSingleFile` give?**

<details><summary>Answer</summary>

One executable (native libraries need another property).

</details>

**3. Trick: can WPF be shrunk by trimming?**

<details><summary>Answer</summary>

No: build error `NETSDK1168`.

</details>

**4. Where do you get the `HWND`?**

<details><summary>Answer</summary>

`WindowInteropHelper`.

</details>

**5. How do you receive Windows messages?**

<details><summary>Answer</summary>

`HwndSource.AddHook`.

</details>

**6. How do you host a WinForms control?**

<details><summary>Answer</summary>

`WindowsFormsHost`.

</details>

**7. What is airspace?**

<details><summary>Answer</summary>

A region with an `HWND` belongs to it alone.

</details>

**8. MSIX or ClickOnce?**

<details><summary>Answer</summary>

A package with application identity versus simple publishing with update checks.

</details>

**9. What do you check when moving from .NET Framework?**

<details><summary>Answer</summary>

Packages, third-party controls, removed APIs.

</details>

**10. Trick: settings are not saved for a non-admin user.**

<details><summary>Answer</summary>

The application writes into its own folder; use `%LocalAppData%`.

</details>

## Cheat sheet

```text
publish -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
WindowInteropHelper → HwndSource.AddHook
```

## Related materials

- [17 · Performance](../17-performance/advanced.en.md)

## Sources

- [MSIX documentation](https://learn.microsoft.com/en-us/windows/msix/overview)
- [ClickOnce for .NET](https://learn.microsoft.com/en-us/visualstudio/deployment/clickonce-security-and-deployment)
- [BinaryFormatter migration guide](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-migration-guide/)
