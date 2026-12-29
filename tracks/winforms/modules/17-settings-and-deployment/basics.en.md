---
title: "Settings and deployment: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 17-settings-and-deployment
part: 3
tags: [winforms, configuration, localization, publish, deployment]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Settings and deployment: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First app](../01-first-app/basics.en.md), [05 · Forms and dialogs](../05-forms-and-dialogs/basics.en.md) · **Time:** ~45 min

## What this module is about

**OrderDesk** must remember the window size and the operator's city and be installed on computers without development tools. After this module you can save settings in the right place and produce a build to hand out.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes.

## Where settings live

The installation folder is often read-only. Each user has a profile: `Application.LocalUserAppDataPath` points to a folder like `%LOCALAPPDATA%\<company>\<product>\<version>`. Settings are plain JSON.

```mermaid
flowchart LR
    S["start"] --> L["Load: file or defaults"] --> W["work"] --> C["FormClosing: Save"]
```

Like a personal locker at work: shared tools on the floor, your things in your own place.

`MainForm.cs`:

```csharp
using System.Text.Json;

namespace OrderDesk;

public sealed record Settings(int Width, int Height, string City)
{
    public static readonly Settings Default = new(600, 400, "");

    public static Settings Load(string path)
    {
        try
        {
            return File.Exists(path)
                ? JsonSerializer.Deserialize<Settings>(File.ReadAllText(path)) ?? Default
                : Default;
        }
        catch (JsonException)
        {
            return Default; // a damaged file must not stop the application
        }
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(this));
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        // A real application uses Application.LocalUserAppDataPath; the example must not leave files behind.
        var path = Path.Combine(Path.GetTempPath(), "orderdesk-demo", "settings.json");
        if (File.Exists(path)) File.Delete(path);

        var settings = Settings.Load(path);
        ClientSize = new Size(settings.Width, settings.Height);
        Console.WriteLine($"loaded: {settings.Width}x{settings.Height}");

        FormClosing += (_, _) =>
        {
            (settings with { Width = 640, City = "Kazan" }).Save(path);
            Console.WriteLine(File.ReadAllText(path));
            File.WriteAllText(path, "{ broken");
            Console.WriteLine($"damaged file gives default width: {Settings.Load(path).Width}");
            Directory.Delete(Path.GetDirectoryName(path)!, true);
        };
    }
}
```

```text
loaded: 600x400
{"Width":640,"Height":400,"City":"Kazan"}
damaged file gives default width: 600
```

- There was no file, so defaults were used.
- On closing the settings were written as JSON.
- A damaged file did not crash the program.
- The `LocalUserAppDataPath` path contains the version: after an update the folder is new, so migrate settings or build the path yourself.
- The example writes into a temporary folder and removes it.

## Publishing

**Publishing** produces the files to run on another machine. A **framework-dependent** build needs the .NET Desktop Runtime installed, a **self-contained** one carries it.

```bash
dotnet publish -c Release -r win-x64 --no-self-contained
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

The output is in `bin/Release/net10.0-windows/win-x64/publish`.

## When to use

| Option | Fits | Does not fit |
|---|---|---|
| framework-dependent | managed machines with .NET, frequent updates | users who cannot install a runtime |
| self-contained | distribution to any machine | strict size limits |

## Try it yourself

<details><summary>Remove the <code>try/catch</code> in <code>Load</code>. What happens with a damaged file?</summary>

A <code>JsonException</code>: the application will not open until the file is deleted.

</details>

<details><summary>Save the window position. What must be checked before restoring?</summary>

That the point lies on an existing screen (<code>Screen.AllScreens</code>): a monitor may have been unplugged.

</details>

## Beginner mistakes

- ❌ Writing settings next to the `.exe` → ✅ into the user profile.
- ❌ Passwords in JSON → ✅ a credential store or sign-in through a provider.
- ❌ Testing only on the developer machine → ✅ on a clean one.

## Summary

- Settings live in the user profile.
- Loading must survive a missing or damaged file.
- `dotnet publish` produces a build with or without the runtime.

**Next:** many WinForms applications were written years ago for .NET Framework and call Win32. How to live with that — [18 · Migration and interop](../18-migration-and-interop/basics.en.md).

## Related materials

- [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/basics.en.md)

## Sources

- [Application.LocalUserAppDataPath](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.application.localuserappdatapath)
- [.NET application publishing](https://learn.microsoft.com/en-us/dotnet/core/deploying/)
