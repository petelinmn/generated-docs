---
title: "Глобализация и локализация: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 09b-globalization-and-localization
part: 1
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Глобализация и локализация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Начиная с .NET 5 культурные операции на всех платформах идут через ICU (на Windows раньше использовался NLS). `Ordinal` ICU не использует: это сравнение кодовых единиц UTF-16, и оно намного быстрее.

`CultureInfo.CurrentCulture` хранится в контексте выполнения и переходит через `await` и в `Task.Run`:

```csharp
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
await Task.Delay(10);
await Task.Run(() => Console.WriteLine($"{CultureInfo.CurrentCulture.Name} {1.5}"));  // de-DE 1,5
```

Для всего процесса есть `CultureInfo.DefaultThreadCurrentCulture`.

## Справочник

| Нужно | API |
|---|---|
| инвариантная интерполяция | `string.Create(CultureInfo.InvariantCulture, $"...")`, `FormattableString.Invariant` |
| поиск и сравнение с опциями | `CompareInfo`, `CompareOptions` |
| «item2 < item10» | `CompareOptions.NumericOrdering` |
| регистр слов | `TextInfo.ToTitleCase` |
| страна: валюта, метрика | `RegionInfo` |
| свои настройки формата | `Clone()` и изменить `NumberFormat` |
| направление письма | `TextInfo.IsRightToLeft` |

```text
new RegionInfo("de-DE"): DE EUR € True
ToTitleCase("red teapot USB"): Red Teapot USB
```

### Режимы сравнения строк

| `StringComparison` | Когда |
|---|---|
| `Ordinal`, `OrdinalIgnoreCase` | ключи, идентификаторы, пути, протоколы: сравнение кодовых единиц |
| `CurrentCulture`, `CurrentCultureIgnoreCase` | тексты, которые видит пользователь, по правилам его культуры |
| `InvariantCulture`, `InvariantCultureIgnoreCase` | лингвистическое сравнение, не зависящее от пользователя; нужно редко |

### Стандартные форматы

Для машинного обмена дат подходят `o` и `s`: они не зависят от культуры.

| Формат даты | `9 March 2026 14:05:07 UTC`, `InvariantCulture` |
|---|---|
| `d` | `03/09/2026` |
| `D` | `Monday, 09 March 2026` |
| `g` | `03/09/2026 14:05` |
| `s` | `2026-03-09T14:05:07` |
| `o` | `2026-03-09T14:05:07.0000000Z` |
| `u` | `2026-03-09 14:05:07Z` |
| `R` | `Mon, 09 Mar 2026 14:05:07 GMT` |

| Формат числа | `0.5m`, `de-DE` |
|---|---|
| `N2` | `0,50` |
| `C2` | `0,50 €` |
| `P1` | `50,0 %` |
| `F2` | `0,50` |
| `G` | `0,5` |

Разбор с точным форматом — `DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None)`; набор допустимых знаков числа задаёт `NumberStyles`.

### Объекты культур

| Член | Что даёт |
|---|---|
| `CultureInfo.GetCultureInfo(name)` | кешированный объект только для чтения (`IsReadOnly == True`); изменить формат можно после `Clone()` |
| `new CultureInfo(name)` | новый изменяемый объект (`IsReadOnly == False`) |
| `Parent` | родительская культура: `ru-RU` → `ru` → инвариантная с пустым `Name` |
| `EnglishName`, `NativeName` | `Russian (Russia)`, `русский (Россия)` |

Свой формат подключается через `IFormatProvider` и `ICustomFormatter`:

```csharp
using System.Globalization;

Console.WriteLine(string.Format(new Mask(), "{0:mask}", "4111111111111111"));   // ****1111

class Mask : IFormatProvider, ICustomFormatter
{
    public object? GetFormat(Type? type) => type == typeof(ICustomFormatter) ? this : null;

    public string Format(string? format, object? arg, IFormatProvider? provider) =>
        format == "mask" && arg is string s ? "****" + s[^4..] : arg?.ToString() ?? "";
}
```

## Подвохи

- `$"{1.5}"` зависит от текущей культуры, интерполяция не инвариантна.
- `decimal.TryParse("12,5", CultureInfo.InvariantCulture, ...)` возвращает `True` и `125`: запятая — разделитель групп. С `NumberStyles.AllowDecimalPoint` — `False`.
- `string.Equals("straße", "strasse", StringComparison.InvariantCulture)` — `False` под ICU.
- `ToTitleCase` не трогает слова целиком из заглавных.
- `RegionInfo` и язык — разные вещи: `ru` не говорит, в какой стране пользователь.
- В пользовательском формате даты `/` и `:` — не символы, а разделители культуры: `date.ToString("dd/MM/yyyy", de)` даёт `09.03.2026`. Буквальный знак берут в кавычки: `"dd'/'MM"` даёт `09/03`.
- Лингвистическое сравнение игнорирует часть символов: `"abc".StartsWith("\0", StringComparison.InvariantCulture)` — `True`, хотя `"abc".IndexOf("\0", StringComparison.Ordinal)` возвращает `-1`.

## Компромиссы и альтернативы

`.resx` типобезопасен и встроен, но перевод требует сборки. Переводы в базе или JSON меняются без релиза, но их проверку и кеширование пишете вы.

## Code review

Плохо:

```csharp
var line = name + ";" + price + ";" + DateTime.Now.ToShortDateString();
if (ext.ToUpper() == ".JPG") { /* ... */ }
```

Замечания: формат зависит от машины, десятичная запятая сломает CSV-потребителя; `ToUpper` зависит от культуры и выделяет память.

Лучше:

```csharp
var line = string.Create(CultureInfo.InvariantCulture, $"{name};{price};{date:yyyy-MM-dd}");
if (ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase)) { /* ... */ }
```

## Чек-лист code review

- Есть ли культура у каждого `Parse` и `ToString` данных?
- Задан ли `StringComparison`?
- Не склеены ли переводимые фразы?
- Учтено ли множественное число?
- Есть ли тест под «неудобной» культурой?

## Вопросы с собеседований

**1. `CurrentCulture` и `CurrentUICulture`?**

<details><summary>Ответ</summary>

Форматы и язык ресурсов соответственно.

</details>

**2. Когда `InvariantCulture`?**

<details><summary>Ответ</summary>

Для данных, которые читает программа.

</details>

**3. `Ordinal` или `InvariantCulture` для ключей?**

<details><summary>Ответ</summary>

`Ordinal`: предсказуемо и быстро.

</details>

**4. Что такое проблема турецкой I?**

<details><summary>Ответ</summary>

Заглавная от `i` — `İ`, сравнения по регистру расходятся.

</details>

**5. Как ищутся ресурсы?**

<details><summary>Ответ</summary>

Культура, родитель, нейтральные.

</details>

**6. Что такое satellite assembly?**

<details><summary>Ответ</summary>

DLL только с ресурсами одной культуры.

</details>

**7. Что ломает invariant-режим?**

<details><summary>Ответ</summary>

Создание культур и культурные правила.

</details>

**8. Переходит ли культура через `await`?**

<details><summary>Ответ</summary>

Да.

</details>

**9. Почему не склеивать фразы?**

<details><summary>Ответ</summary>

Порядок слов и формы зависят от языка.

</details>

**10. Где брать часовой пояс пользователя?**

<details><summary>Ответ</summary>

Не из культуры: это отдельная настройка.

</details>

## Шпаргалка

- Данные — invariant.
- Ключи — ordinal.
- Людям — культура пользователя.

## Связанные материалы

- [ASP.NET Core](../14-aspnet-core-minimal-api/expert.ru.md)

## Источники

- [.NET globalization and ICU](https://learn.microsoft.com/dotnet/core/extensions/globalization-icu)
- [CultureInfo](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo)
