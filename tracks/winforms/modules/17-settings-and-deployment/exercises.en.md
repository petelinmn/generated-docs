---
title: "Exercises: Settings and deployment"
lang: en
track: winforms
kind: module
doc: exercises
slug: 17-settings-and-deployment
part: 3
tags: [winforms, configuration, localization, publish, deployment]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Settings and deployment

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 Settings

**Task:** save the window size on close and restore it on start.

**Expected result:**

```text
loaded: 600x400
{"Width":640,"Height":400,"City":"Kazan"}
damaged file gives default width: 600
```

<details><summary>Hint</summary>

`JsonSerializer`, `FormClosing`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 Two languages

**Task:** the "Save" caption in English and Russian from resources.

**Expected result:**

```text
en-US: Save | 1,234.50
ru-RU: Сохранить | 1 234,50
de-DE: Save | 1.234,50
```

<details><summary>Hint</summary>

`ResourceManager`, `CurrentUICulture`.

</details>

<details><summary>Solution</summary>

```csharp
using System.Globalization;
using System.Resources;

namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        var texts = new ResourceManager("OrderDesk.Texts", typeof(MainForm).Assembly);
        var total = 1234.5m;

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Shown += (_, _) =>
        {
            foreach (var name in new[] { "en-US", "ru-RU", "de-DE" })
            {
                var culture = CultureInfo.GetCultureInfo(name);
                CultureInfo.CurrentUICulture = culture; // which strings
                CultureInfo.CurrentCulture = culture;   // how numbers look
                var number = total.ToString("N2").Replace('\u00a0', ' ');
                Console.WriteLine($"{name}: {texts.GetString("Save")} | {number}");
            }
        };
    }
}
```

</details>

## 3. 🔴 Three builds

**Task:** publish the application three ways from the table and compare sizes.

<details><summary>Hint</summary>

`--self-contained`, `PublishSingleFile`, `EnableCompressionInSingleFile`.

</details>

<details><summary>Solution</summary>

Commands and sizes are in [advanced](advanced.en.md). Delete `bin` and `obj` before each publish so builds do not mix.

</details>
