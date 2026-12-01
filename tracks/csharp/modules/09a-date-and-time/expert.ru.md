---
title: "Дата и время: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Дата и время: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`DateTime` — это число тиков (1 тик = 100 нс) и признак `Kind`. `DateTimeOffset` — дата-время плюс смещение; сравнение и равенство идут по моменту в UTC, а `EqualsExact` учитывает и смещение. `DateOnly` — номер дня, `TimeOnly` и `TimeSpan` — тики.

## Справочник

| Операция | API |
|---|---|
| сейчас | `DateTimeOffset.UtcNow`, `TimeProvider.GetUtcNow()` |
| Unix-время | `ToUnixTimeSeconds`, `ToUnixTimeMilliseconds`, `FromUnixTimeSeconds` |
| другой offset | `ToOffset`, `ToUniversalTime` |
| другой пояс | `TimeZoneInfo.ConvertTime`, `FindSystemTimeZoneById` |
| проверки перехода | `IsInvalidTime`, `IsAmbiguousTime`, `GetAmbiguousTimeOffsets`, `IsDaylightSavingTime` |
| дата + время | `DateOnly.ToDateTime(TimeOnly)`, `DateOnly.FromDateTime` |
| интервал суток | `TimeOnly.IsBetween` (начало включено, конец нет; может пересекать полночь) |
| замер | `Stopwatch.GetTimestamp`, `Stopwatch.GetElapsedTime`, `TimeProvider.GetElapsedTime` |

| Формат | Что даёт |
|---|---|
| `O` | round-trip, 7 знаков долей секунды, смещение |
| `R` | RFC1123; значение само не переводится в UTC для `DateTime` |
| `s` | сортируемый, без пояса |
| `d`, `D`, `t`, `T`, `g`, `G` | короткие и длинные формы по культуре |

Идентификаторы поясов: начиная с .NET 6 `FindSystemTimeZoneById` понимает IANA-имена и на Windows, если не включён режим NLS и инвариантный режим глобализации. `TimeZoneInfo.TryConvertIanaIdToWindowsId` переводит идентификатор.

| Спецификатор | Значение |
|---|---|
| `yyyy`, `MM`, `dd` | год, месяц, день |
| `HH` / `hh` + `tt` | часы 0–23 / 1–12 с AM/PM |
| `mm`, `ss`, `fff` | минуты, секунды, доли |
| `zzz`, `K` | смещение; `K` учитывает `Kind` |
| `ddd`, `MMMM` | названия по культуре |

| Ещё API | Назначение |
|---|---|
| `DateTimeStyles.AssumeUniversal` | текст без смещения считать UTC |
| `DateOnly.DayNumber` | разность дат в днях |
| `ISOWeek.GetWeekOfYear`, `GetYear` | номер и год недели по ISO 8601 |
| `TimeZoneInfo.ConvertTimeToUtc` | местное время в UTC |
| `TimeProvider.CreateTimer`, `Task.Delay`, `Task.WaitAsync`, `CancellationTokenSource`, `PeriodicTimer` | таймеры и ожидания с управляемым временем |

## Подвохи

### Равенство DateTime не учитывает Kind

12:00 `Utc` и 12:00 `Local` равны по `==` (есть тест).

### Равенство DateTimeOffset не учитывает offset

`12:00+00:00 == 15:00+03:00` — `true`, `EqualsExact` — `false`.

### Високосный день

`new DateOnly(2000, 2, 29).AddYears(26)` даёт 28 февраля: решите, когда у такого человека день рождения.

### Разделители в формате

`ToString("dd/MM/yyyy")` с культурой `de-DE` даёт `01.03.2026`.

### Исключения, переполнения и недели

```csharp
new DateTimeOffset(DateTime.UtcNow, TimeSpan.FromHours(1));      // ArgumentException
new DateTimeOffset(DateTime.MinValue, TimeSpan.FromHours(1));    // ArgumentOutOfRangeException

var span = TimeSpan.FromMinutes(-90);                            // Hours = -1, Minutes = -30
new TimeOnly(23, 0).AddHours(2);                                 // 01:00, wraps silently
var diff = new TimeOnly(1, 0) - new TimeOnly(23, 0);             // 02:00:00, never negative

ISOWeek.GetWeekOfYear(new DateTime(2027, 1, 1));                 // 53 (of ISO year 2026)
```

Смещение должно соответствовать `Kind`, а момент UTC — помещаться в диапазон. `ConvertTimeToUtc` для несуществующего местного времени тоже бросает `ArgumentException`. Проверено тестами [ReferenceFactsTests](code/Tests/Tests.cs).

### Формат R

`R` у `DateTimeOffset` переводит значение в UTC, а у `DateTime` печатает те же цифры с подписью `GMT`, даже если время местное. `DateOnly.ToString("hh")` бросает `FormatException`.

## Список и собственные пояса

`TimeZoneInfo.Local` — пояс машины, `Utc` — UTC, `GetSystemTimeZones` — все известные системе. `CreateCustomTimeZone` создаёт свой:

```csharp
public static class CustomZones
{
    // A fixed zone without daylight saving: independent of the machine's zone database.
    public static TimeZoneInfo Fixed(string id, int hours) =>
        TimeZoneInfo.CreateCustomTimeZone(id, TimeSpan.FromHours(hours), id, id);

    public static IReadOnlyList<string> IdsWithOffset(TimeSpan baseOffset) =>
        [.. TimeZoneInfo.GetSystemTimeZones().Where(z => z.BaseUtcOffset == baseOffset).Select(z => z.Id)];
}
```

[Ex05_Other.cs](code/Examples/Ex05_Other.cs)

Набор системных поясов зависит от машины, поэтому не рассчитывайте на конкретный список. Свой пояс из этой перегрузки не имеет перехода на летнее время и удобен в тестах. На сервере `Local` — это пояс сервера, а не пользователя.

## Строгий разбор и DateTimeStyles

`ParseExact` принимает список допустимых форматов:

```csharp
public static class Parsing
{
    // Several accepted formats; text without an offset is treated as UTC.
    public static DateTimeOffset ParseUtc(string text) => DateTimeOffset.ParseExact(
        text,
        ["yyyy-MM-dd'T'HH:mm:ssK", "dd.MM.yyyy HH:mm"],
        CultureInfo.InvariantCulture,
        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

    public static DateTime RoundTrip(string text) =>
        DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    // Relabels the value; the clock reading does not change.
    public static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
```

[Ex05_Other.cs](code/Examples/Ex05_Other.cs)

`AssumeUniversal` действует на текст без смещения, `AdjustToUniversal` переводит результат в UTC, `RoundtripKind` сохраняет `Kind`. `SpecifyKind` только меняет метку и не пересчитывает время: применяйте его, когда точно знаете, в каком поясе записано значение.

## Календарные вычисления

Конец месяца и дни до конца года:

```csharp
public static class CalendarFacts
{
    public static DateOnly EndOfMonth(DateOnly date) =>
        new(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));

    public static int DaysLeftInYear(DateOnly date) =>
        (DateTime.IsLeapYear(date.Year) ? 366 : 365) - date.DayOfYear;
}
```

[Ex05_Other.cs](code/Examples/Ex05_Other.cs)

Не зашивайте 28 или 365: `DaysInMonth` и `IsLeapYear` учитывают високосные годы.

## Компромиссы и альтернативы

Библиотека NodaTime даёт отдельные типы для момента, локального времени и пояса, и ошибки их смешивания не компилируются. Цена — зависимость и преобразования на границах. Для большинства приложений хватает `DateTimeOffset`, `DateOnly` и `TimeZoneInfo`.

## Вопросы с собеседований

**1. `DateTime` или `DateTimeOffset`?**

<details><summary>Ответ</summary>

Для момента — `DateTimeOffset`: он однозначен.

</details>

**2. Подвох: хранит ли `DateTimeOffset` часовой пояс?**

<details><summary>Ответ</summary>

Нет, только смещение.

</details>

**3. Как хранить будущую встречу?**

<details><summary>Ответ</summary>

Локальные дату-время и идентификатор пояса.

</details>

**4. Всегда ли в сутках 24 часа?**

<details><summary>Ответ</summary>

Нет: при переходах бывает другая длина.

</details>

**5. `Days` против `TotalDays`?**

<details><summary>Ответ</summary>

Часть против всей длительности.

</details>

**6. Как тестировать код, зависящий от времени?**

<details><summary>Ответ</summary>

Внедрять `TimeProvider`.

</details>

**7. Чем измерять длительность?**

<details><summary>Ответ</summary>

Метками таймера: `Stopwatch`, а не разностью системного времени.

</details>

**8. Когда `a.AddMonths(1).AddMonths(-1) != a`?**

<details><summary>Ответ</summary>

Когда результат обрезается до конца короткого месяца.

</details>

**9. Что делать с несуществующим местным временем?**

<details><summary>Ответ</summary>

Определить правило предметной области: сдвинуть или отклонить.

</details>

**10. Почему нужна `InvariantCulture`?**

<details><summary>Ответ</summary>

Чтобы текст не зависел от настроек машины.

</details>

## Шпаргалка

- Момент — `DateTimeOffset`, дата — `DateOnly`, время суток — `TimeOnly`.
- Машинный текст — `O` + invariant.
- Будущее по местным часам — с поясом.
- Время в коде — через `TimeProvider`.

## Связанные материалы

- [Тестирование](../16-testing-unit/overview.ru.md)

## Источники

- [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)
- [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)
- [Custom date and time format strings](https://learn.microsoft.com/dotnet/standard/base-types/custom-date-and-time-format-strings)
- [TimeZoneInfo.CreateCustomTimeZone](https://learn.microsoft.com/dotnet/api/system.timezoneinfo.createcustomtimezone)
- [DateTimeStyles](https://learn.microsoft.com/dotnet/api/system.globalization.datetimestyles)
