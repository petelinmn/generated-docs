---
title: "Settings and deployment: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 17-settings-and-deployment
part: 3
tags: [winforms, configuration, localization, publish, deployment]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Settings and deployment: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Delivery options

| Way | What it gives |
|---|---|
| an archive or folder | simple, no updates |
| ClickOnce | install and auto-update from a link or a share |
| MSIX | isolation, clean uninstall, the Store |
| MSI (WiX and similar) | corporate rollout with group policy |
| winget | install from a catalog |

## Reference

| MSBuild property | Effect |
|---|---|
| `RuntimeIdentifier` | target platform: `win-x64`, `win-x86`, `win-arm64` |
| `SelfContained` | include the runtime |
| `PublishSingleFile` | one executable |
| `EnableCompressionInSingleFile` | compress; slower start |
| `PublishReadyToRun` | precompile for faster start; bigger |
| `ApplicationIcon` | the `.exe` icon |

| Culture | What it sets |
|---|---|
| `CurrentUICulture` | resource strings |
| `CurrentCulture` | formats of numbers, dates, sorting |
| `DefaultThreadCurrentCulture` | the default for new threads |

## Pitfalls

1. The `LocalUserAppDataPath` path changes with the application version.
2. Set the culture before creating forms: existing texts do not change.
3. Trimming is not supported, and AOT is not meant for WinForms either.
4. `Assembly.Location` is empty in a single-file build: use `AppContext.BaseDirectory`.
5. A self-contained build is not patched by .NET updates on the machine — you ship security fixes yourself.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| own JSON | transparent, testable | migration by hand |
| `Properties.Settings` | Visual Studio designer | XML with a path depending on version and location |
| registry | familiar to administrators | harder to copy and test |

## Code review checklist

- Settings are not written into the install folder.
- No secrets in files.
- Damaged settings are handled.
- Strings are in resources.
- Storage formats do not depend on culture.

## Interview questions

**1. Where do user settings go?**

<details><summary>Answer</summary>

In the user profile (`AppData`).

</details>

**2. How do `CurrentCulture` and `CurrentUICulture` differ?**

<details><summary>Answer</summary>

Formats versus string language.

</details>

**3. What is a satellite assembly?**

<details><summary>Answer</summary>

An assembly with the resources of one language.

</details>

**4. Self-contained or framework-dependent?**

<details><summary>Answer</summary>

The former needs no .NET on the machine but is bigger and updated by you.

</details>

**5. Trick: does a single file reduce size?**

<details><summary>Answer</summary>

No, only with compression.

</details>

**6. Can a WinForms app be trimmed?**

<details><summary>Answer</summary>

No, the SDK errors.

</details>

**7. How do you auto-update?**

<details><summary>Answer</summary>

ClickOnce, MSIX.

</details>

**8. Trick: settings "vanished" after an update. Why?**

<details><summary>Answer</summary>

The path contains the version.

</details>

**9. How do you find the app folder in a single-file build?**

<details><summary>Answer</summary>

`AppContext.BaseDirectory`.

</details>

**10. Why sign the `.exe`?**

<details><summary>Answer</summary>

It proves publisher and integrity and reduces Windows warnings.

</details>

## Cheat sheet

```text
Application.LocalUserAppDataPath + JsonSerializer
Texts.resx / Texts.ru.resx + CurrentUICulture
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

## Related materials

- [01 · First app](../01-first-app/expert.en.md)

## Sources

- [ClickOnce for .NET](https://learn.microsoft.com/en-us/visualstudio/deployment/quickstart-deploy-using-clickonce-folder)
- [MSIX](https://learn.microsoft.com/en-us/windows/msix/overview)
