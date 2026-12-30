---
title: "Глобализация и локализация: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 09b-globalization-and-localization
part: 1
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Глобализация и локализация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [строки](../02a-strings-and-text/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Магазин показывает цены немцам и русским, а сохраняет их в файл. На ноутбуке разработчика всё работает, на сервере с другими настройками `1234.5` превращается в `12345`. К концу модуля читатель выбирает культуру осознанно и переводит интерфейс.

## Подготовка

.NET SDK 11. Код — в [code/Examples](code/Examples/), тесты: `dotnet test` в папке `code/`.

## Модель: две разные аудитории

```mermaid
flowchart LR
  V["decimal 1234.5"] -->|culture of the reader| H["1.234,50 for people"]
  V -->|InvariantCulture| M["1234.5 for files and APIs"]
```

Значение одно, записей две. Ошибки возникают, когда их путают.

## Форматирование и разбор

[code/Examples/Ex01_Formatting.cs](code/Examples/Ex01_Formatting.cs):

```csharp
public static class Prices
{
    // For people: the caller says whose culture to use.
    public static string ForDisplay(decimal price, CultureInfo culture) => price.ToString("N2", culture);

    // For files, APIs and databases: always the invariant culture.
    public static string ForStorage(decimal price) => price.ToString(CultureInfo.InvariantCulture);

    public static decimal FromStorage(string text) =>
        decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
}
```

Цена 1234.5 и дата 9 марта 2026 года форматами `N2`, `C`, `d`, `D`:

```text
en-US: 1,234.50 | $1,234.50 | 3/9/2026 | Monday, March 9, 2026
de-DE: 1.234,50 | 1.234,50 € | 09.03.2026 | Montag, 9. März 2026
ru-RU: 1 234,50 | 1 234,50 ₽ | 09.03.2026 | понедельник, 9 марта 2026 г.
```

Разделитель тысяч в `ru-RU` — неразрывный пробел (U+00A0), а не обычный: сравнение с литералом `"1 234,50"` не совпадёт. Данные культур берутся из библиотеки ICU и могут меняться между версиями ОС, поэтому не проверяйте в тестах чужие форматы целиком без нужды.

Ловушка разбора: `decimal.Parse("1234.5", de)` возвращает `12345` — точка в `de-DE` разделяет группы разрядов, и исключения нет.

## Ресурсы

Тексты лежат в `Messages.resx` (нейтральный, английский) и `Messages.ru.resx`. Из них сборка получает основную DLL и вспомогательную (satellite) `ru/Examples.resources.dll`.

[code/Examples/Ex03_Resources.cs](code/Examples/Ex03_Resources.cs):

```csharp
public static class Messages
{
    private static readonly ResourceManager Resources = new("Examples.Messages", typeof(Messages).Assembly);

    // Text language comes from uiCulture, number formatting from formatCulture.
    public static string OrderTotal(decimal total, CultureInfo uiCulture, CultureInfo formatCulture) =>
        string.Format(formatCulture, Resources.GetString("OrderTotal", uiCulture)!, total);

    public static string Greeting(CultureInfo uiCulture) => Resources.GetString("Greeting", uiCulture)!;
}
```

```text
Сумма заказа: 1 234,50 ₽      // ru-RU
Order total: 1.234,50 €       // de-DE: no German file, neutral text, German numbers
```

Поиск идёт от точной культуры к родительской: `ru-RU` → `ru` → нейтральные ресурсы. Фраза хранится целиком с плейсхолдером: порядок слов в языках разный.

## Когда что использовать

| Задача | Что взять |
|---|---|
| показать пользователю | `CurrentCulture` или явная культура запроса |
| сохранить, передать, залогировать машиночитаемо | `InvariantCulture`, даты — ISO 8601 |
| выбрать язык текста | `CurrentUICulture` и ресурсы |
| ASP.NET Core | middleware `UseRequestLocalization` и `IStringLocalizer` |

## Попробуйте сами

<details>
<summary>Уберите культуру из <code>decimal.Parse</code> в <code>FromStorage</code> и задайте <code>CurrentCulture</code> = <code>de-DE</code>.</summary>

Тест на чтение `1234.5` упадёт: получится 12345.

</details>

<details>
<summary>Удалите ключ из <code>Messages.ru.resx</code>.</summary>

Для русской культуры вернётся английский текст из нейтрального файла.

</details>

## Ошибки новичка

- ❌ `Parse`/`ToString` без культуры для данных.
- ❌ Склеивать фразу из переведённых кусков.
- ❌ Путать `CurrentCulture` и `CurrentUICulture`.

## Итоги

- Всегда ясно, для кого строка: для человека или машины.
- Ресурсы находятся по цепочке родительских культур.
- Ошибка культуры часто молчалива.

**Дальше:** сравнение и сортировка строк — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Дата и время](../09a-date-and-time/basics.ru.md)

## Источники

- [Globalization and localization](https://learn.microsoft.com/dotnet/core/extensions/globalization-and-localization)
- [Create satellite assemblies](https://learn.microsoft.com/dotnet/core/extensions/create-satellite-assemblies)
