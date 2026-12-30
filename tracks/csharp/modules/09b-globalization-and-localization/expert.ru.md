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
status: draft
updated: 2026-12-29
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

## Подвохи

- `$"{1.5}"` зависит от текущей культуры, интерполяция не инвариантна.
- `decimal.TryParse("12,5", CultureInfo.InvariantCulture, ...)` возвращает `True` и `125`: запятая — разделитель групп. С `NumberStyles.AllowDecimalPoint` — `False`.
- `string.Equals("straße", "strasse", StringComparison.InvariantCulture)` — `False` под ICU.
- `ToTitleCase` не трогает слова целиком из заглавных.
- `RegionInfo` и язык — разные вещи: `ru` не говорит, в какой стране пользователь.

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
