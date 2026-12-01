---
title: "Дата и время: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Дата и время: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [типы и переменные](../02-types-and-variables/basics.ru.md) · **Время:** ~1,5 ч

## Какой тип брать

| Что нужно | Тип |
|---|---|
| момент времени (когда это случилось) | `DateTimeOffset` |
| календарная дата без времени (день рождения) | `DateOnly` |
| время суток без даты (открываемся в 9:00) | `TimeOnly` |
| длительность | `TimeSpan` |
| часовой пояс | `TimeZoneInfo` |
| дата и время без привязки к поясу, старые API | `DateTime` |

`DateTimeOffset` хранит локальные дату и время **и смещение от UTC**, поэтому однозначно задаёт момент. `DateTime` хранит только признак `Kind` (`Utc`, `Local`, `Unspecified`), и о нём легко забыть.

`DateTimeOffset` — это не часовой пояс: `+01:00` не говорит, будет ли летом `+02:00`.

```csharp
public static class Moments
{
    // The same instant written with two offsets compares as equal.
    public static bool SameInstant(DateTimeOffset a, DateTimeOffset b) => a == b;

    public static int AgeInYears(DateOnly birth, DateOnly today)
    {
        var age = today.Year - birth.Year;
        return birth.AddYears(age) > today ? age - 1 : age;
    }

    // TimeOnly ranges may cross midnight.
    public static bool IsNightShift(TimeOnly now) => now.IsBetween(new TimeOnly(22, 0), new TimeOnly(6, 0));
}
```

[Ex01_Types.cs](code/Examples/Ex01_Types.cs)

## Арифметика

- Все типы неизменяемы: `date.AddDays(1)` возвращает новое значение.
- Разность двух моментов — `TimeSpan`.
- `TimeSpan.Days`/`Hours` — это **части** длительности, `TotalDays`/`TotalHours` — вся длительность. Для 36 часов `Days` равно 1, `Hours` — 12, `TotalDays` — 1,5.
- `AddMonths` обрезает до конца месяца: 31 января + 1 месяц − 1 месяц даёт 28 января.

## Текст

Для машин (API, файлы, логи) — формат `O` и `CultureInfo.InvariantCulture`. Для людей — культура пользователя.

```csharp
public static class Iso
{
    public static string Write(DateTimeOffset value) => value.ToString("O", CultureInfo.InvariantCulture);

    // ParseExact rejects anything that is not exactly the agreed format.
    public static bool TryRead(string text, out DateTimeOffset value) =>
        DateTimeOffset.TryParseExact(text, "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
}
```

[Ex02_Formatting.cs](code/Examples/Ex02_Formatting.cs)

## Ошибки новичка

- ❌ `DateTime.Now` для хранения → ✅ `DateTimeOffset.UtcNow`.
- ❌ `Parse` без культуры: результат зависит от настроек машины.
- ❌ День рождения как `DateTime`: смена пояса может сдвинуть дату.

## Связанные материалы

- [Типы и переменные](../02-types-and-variables/overview.ru.md)

## Источники

- [Choose between DateTime, DateOnly, DateTimeOffset, TimeSpan, TimeOnly, and TimeZoneInfo](https://learn.microsoft.com/dotnet/standard/datetime/choosing-between-datetime)
- [Standard date and time format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-date-and-time-format-strings)
