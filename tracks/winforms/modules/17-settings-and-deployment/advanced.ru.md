---
title: "Настройки и развёртывание: продвинутая теория"
lang: ru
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

# Настройки и развёртывание: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Локализация

Строки кладут в файлы ресурсов: `Texts.resx` — язык по умолчанию, `Texts.ru.resx` — русский. Из вторых SDK собирает **сателлитные сборки**. `CurrentUICulture` выбирает строки, `CurrentCulture` — вид чисел и дат.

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

`Texts.resx` такой же, со значением `Save`.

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

- Для `de-DE` перевода нет — взята строка по умолчанию, но числа записаны по-немецки.
- Дизайнер умеет локализовать форму целиком: свойство `Localizable = true` выносит тексты и размеры в `.resx` формы.
- Переводы длиннее оригинала: компоновка на `AutoSize` это переживает.

## Размер публикации

Замерено на пустом проекте WinForms, .NET SDK 10.0.101, `win-x64`, без `.pdb`:

| Параметры | Файлов | Размер |
|---|---|---|
| `--no-self-contained` | 4 | 170 КБ |
| `--no-self-contained -p:PublishSingleFile=true` | 1 | 168 КБ |
| `--self-contained -p:PublishSingleFile=true` | 1 | ~111 МБ |
| `… -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true` | 1 | ~49 МБ |

`-p:PublishTrimmed=true` завершается ошибкой `NETSDK1175`: обрезка неиспользуемого кода для WinForms не поддерживается.

## Лучшие практики

- Задавать `Version`, `Company`, `Product` в `.csproj`.
- Подписывать исполняемый файл сертификатом, иначе Windows предупредит пользователя.
- Писать журнал в профиль пользователя и перехватывать необработанные исключения.
- Проверять установку и обновление на чистой машине.

## Частые ошибки

- ❌ Склеивать фразы из кусков перевода.
- ❌ Сохранять числа в настройки с региональным форматом.
- ❌ Отдавать пользователю только `.exe` из папки `bin` при сборке из нескольких файлов.

## Сравнение с другими треками

Локализация и публикация у WPF устроены так же (`.resx`, `dotnet publish`), различается только разметка.

## Связанные материалы

- [13 · DPI и темы оформления](../13-dpi-and-theming/basics.ru.md)

## Источники

- [Single-file deployment](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview)
- [Trimming incompatibilities](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/incompatibilities)
- [Globalizing Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/advanced/globalizing-windows-forms)
