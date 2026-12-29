---
title: "Settings and deployment: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 17-settings-and-deployment
part: 3
tags: [winforms, configuration, localization, publish, deployment]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Settings and deployment: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Localization

Strings go into resource files: `Texts.resx` is the default language, `Texts.ru.resx` Russian. The SDK builds **satellite assemblies** from the latter. `CurrentUICulture` picks strings, `CurrentCulture` the look of numbers and dates.

`Texts.ru.resx`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<root>
  <resheader name="resmimetype"><value>text/microsoft-resx</value></resheader>
  <resheader name="version"><value>2.0</value></resheader>
  <resheader name="reader"><value>System.Resources.ResXResourceReader, System.Windows.Forms</value></resheader>
  <resheader name="writer"><value>System.Resources.ResXResourceWriter, System.Windows.Forms</value></resheader>
  <data name="Save" xml:space="preserve"><value>Сохранить</value></data>
</root>
```

`Texts.resx` is the same with the value `Save`.

`MainForm.cs`:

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

```text
en-US: Save | 1,234.50
ru-RU: Сохранить | 1 234,50
de-DE: Save | 1.234,50
```

- There is no `de-DE` translation, so the default string was used, yet numbers are written the German way.
- The designer can localize a whole form: `Localizable = true` moves texts and sizes into the form's `.resx`.
- Translations are longer than the original: an `AutoSize` layout survives that.

## Publish size

Measured on an empty WinForms project, .NET SDK 10.0.101, `win-x64`, without `.pdb`:

| Options | Files | Size |
|---|---|---|
| `--no-self-contained` | 4 | 170 KB |
| `--no-self-contained -p:PublishSingleFile=true` | 1 | 168 KB |
| `--self-contained -p:PublishSingleFile=true` | 1 | ~111 MB |
| `… -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true` | 1 | ~49 MB |

`-p:PublishTrimmed=true` fails with `NETSDK1175`: trimming unused code is not supported for WinForms.

## Best practices

- Set `Version`, `Company`, `Product` in `.csproj`.
- Sign the executable with a certificate, or Windows warns the user.
- Log into the user profile and catch unhandled exceptions.
- Test install and update on a clean machine.

## Common mistakes

- ❌ Gluing sentences from translated pieces.
- ❌ Saving numbers into settings in a regional format.
- ❌ Handing out only the `.exe` from `bin` when the build has several files.

## Comparison with other tracks

Localization and publishing work the same for WPF (`.resx`, `dotnet publish`); only the markup differs.

## Related materials

- [13 · DPI and theming](../13-dpi-and-theming/basics.en.md)

## Sources

- [Single-file deployment](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview)
- [Trimming incompatibilities](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/incompatibilities)
- [Globalizing Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/advanced/globalizing-windows-forms)
