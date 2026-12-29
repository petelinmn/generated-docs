---
title: "Настройки и развёртывание: базовая теория"
lang: ru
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

# Настройки и развёртывание: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md), [05 · Окна и диалоги](../05-forms-and-dialogs/basics.ru.md) · **Время:** ~45 мин

## О чём этот модуль

**OrderDesk** должен запоминать размер окна и город оператора и устанавливаться на компьютеры, где разработки нет. После модуля можно сохранить настройки в правильное место и получить сборку для раздачи.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка): `Program.cs` остаётся, меняется только `MainForm.cs`.

## Где хранить настройки

Папка установки часто доступна только для чтения. У каждого пользователя есть профиль: `Application.LocalUserAppDataPath` указывает на папку вида `%LOCALAPPDATA%\<компания>\<продукт>\<версия>`. Настройки — обычный JSON.

```mermaid
flowchart LR
    S["start"] --> L["Load: file or defaults"] --> W["work"] --> C["FormClosing: Save"]
```

Как личный шкафчик на работе: общие инструменты в цехе, свои вещи — у себя.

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

- Файла не было — взяты значения по умолчанию.
- При закрытии настройки записаны в JSON.
- Испорченный файл не уронил программу.
- В пути `LocalUserAppDataPath` есть версия: после обновления папка новая, и настройки нужно переносить или строить путь самому.
- Пример пишет во временную папку и удаляет её за собой.

## Публикация

**Публикация** — сборка файлов для запуска на другой машине. **Зависящая от фреймворка** требует установленного .NET Desktop Runtime, **самодостаточная** несёт его с собой.

```bash
dotnet publish -c Release -r win-x64 --no-self-contained
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

Результат лежит в `bin/Release/net10.0-windows/win-x64/publish`.

## Когда использовать

| Вариант | Подходит | Не подходит |
|---|---|---|
| зависящий от фреймворка | управляемые машины с .NET, частые обновления | пользователи, не способные поставить runtime |
| самодостаточный | раздача на любые машины | жёсткие ограничения на размер |

## Попробуйте сами

<details><summary>Убрать <code>try/catch</code> в <code>Load</code>. Что случится с испорченным файлом?</summary>

<code>JsonException</code>: приложение не откроется, пока файл не удалят.

</details>

<details><summary>Сохранить положение окна. Что проверить перед восстановлением?</summary>

Что точка попадает на существующий экран (<code>Screen.AllScreens</code>): монитор могли отключить.

</details>

## Ошибки новичка

- ❌ Писать настройки рядом с `.exe` → ✅ в профиль пользователя.
- ❌ Пароли в JSON → ✅ хранилище учётных данных или вход через провайдера.
- ❌ Проверять только на машине разработчика → ✅ на чистой.

## Итоги

- Настройки — в профиле пользователя.
- Загрузка должна переживать отсутствие и порчу файла.
- `dotnet publish` даёт сборку с runtime или без него.

**Дальше:** многие приложения WinForms написаны годы назад под .NET Framework и зовут Win32. Как с этим жить — [18 · Миграция и интероп](../18-migration-and-interop/basics.ru.md).

## Связанные материалы

- [C#: платформа .NET](../../../csharp/modules/01-dotnet-platform/basics.ru.md)

## Источники

- [Application.LocalUserAppDataPath](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.application.localuserappdatapath)
- [.NET application publishing](https://learn.microsoft.com/en-us/dotnet/core/deploying/)
