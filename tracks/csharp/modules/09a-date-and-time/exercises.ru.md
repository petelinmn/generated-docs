---
title: "Упражнения: дата и время"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Упражнения: дата и время

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 Рабочие дни

**Задача:** посчитайте дни с понедельника по пятницу в интервале `[from, to)`.

<details><summary>Подсказка</summary>

Идите по датам через `AddDays(1)` и проверяйте `DayOfWeek`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 1: count Monday-Friday days in [from, to).
public static class WorkCalendar
{
    public static int Workdays(DateOnly from, DateOnly to)
    {
        var count = 0;
        for (var day = from; day < to; day = day.AddDays(1))
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) count++;
        return count;
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 2. 🔴 Следующий запуск

**Задача:** найдите следующий момент ежедневного запуска в заданное местное время, с учётом перевода часов.

<details><summary>Подсказка</summary>

Перебирайте даты в поясе и проверяйте `IsInvalidTime` и `IsAmbiguousTime`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 2: the next daily run at a local time of day, as an instant.
public static class Schedule
{
    public static DateTimeOffset Next(DateTimeOffset now, TimeOnly at, TimeZoneInfo zone)
    {
        var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        while (true)
        {
            var local = date.ToDateTime(at);
            if (zone.IsInvalidTime(local)) local = local.AddHours(1);
            var offset = zone.IsAmbiguousTime(local)
                ? zone.GetAmbiguousTimeOffsets(local).Max()
                : zone.GetUtcOffset(local);
            var run = new DateTimeOffset(local, offset);
            if (run > now) return run;
            date = date.AddDays(1);
        }
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 3. 🟡 Значение со сроком жизни

**Задача:** кэш одного значения с TTL, проверяемый без ожидания.

<details><summary>Подсказка</summary>

Храните момент истечения и берите «сейчас» из `TimeProvider`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 3: a value that expires, testable through TimeProvider.
public sealed class Expiring<T>(TimeProvider clock, TimeSpan ttl, Func<T> load)
{
    private T? _value;
    private DateTimeOffset _until = DateTimeOffset.MinValue;

    public T Value
    {
        get
        {
            var now = clock.GetUtcNow();
            if (now >= _until) (_value, _until) = (load(), now + ttl);
            return _value!;
        }
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

Пример не потокобезопасен.

</details>
