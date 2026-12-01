---
title: "Дата и время: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Дата и время: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Часовые пояса и переход на летнее время

Локальное время на часах бывает **несуществующим** (стрелки перевели вперёд) и **двусмысленным** (перевели назад). В `Europe/Berlin` в 2026 году 02:30 29 марта не существует, а 02:30 25 октября наступает дважды.

```csharp
public static class Zones
{
    public static DateTimeOffset ToZone(DateTimeOffset instant, string zoneId) =>
        TimeZoneInfo.ConvertTime(instant, TimeZoneInfo.FindSystemTimeZoneById(zoneId));

    public static DateTimeOffset FromLocal(DateTime wallClock, TimeZoneInfo zone)
    {
        var local = DateTime.SpecifyKind(wallClock, DateTimeKind.Unspecified);

        // Skipped hour (spring forward): move past the gap.
        if (zone.IsInvalidTime(local)) local = local.AddHours(1);

        // Repeated hour (fall back): take the earlier instant, which has the larger offset.
        var offset = zone.IsAmbiguousTime(local)
            ? zone.GetAmbiguousTimeOffsets(local).Max()
            : zone.GetUtcOffset(local);

        return new DateTimeOffset(local, offset);
    }
}
```

[Ex03_TimeZones.cs](code/Examples/Ex03_TimeZones.cs)

Что делать в этих случаях — решение предметной области; пример сдвигает вперёд и берёт более ранний момент. Из-за переходов сутки длятся не всегда 24 часа: 29 марта в Берлине — 23 часа.

## Что хранить

| Событие | Что сохранять |
|---|---|
| уже произошло (платёж, лог) | момент в UTC |
| запланировано по местным часам (встреча в 9:00 в Берлине) | локальные дату и время **и идентификатор пояса** |
| дата без времени | `DateOnly` |

Правила поясов меняются. Если сохранить будущую встречу только в UTC, после изменения правил она окажется не в тот час.

## TimeProvider

Код, вызывающий `DateTime.UtcNow`, нельзя проверить без ожидания. Зависимость от `TimeProvider` решает это: в приложении передают `TimeProvider.System`, в тестах — свой наследник (или `FakeTimeProvider` из пакета `Microsoft.Extensions.TimeProvider.Testing`).

```csharp
public sealed class Subscription(TimeProvider clock, TimeSpan length)
{
    private readonly DateTimeOffset _expires = clock.GetUtcNow() + length;

    public bool IsActive => clock.GetUtcNow() < _expires;
}

public static class Elapsed
{
    // Timestamps measure intervals; unlike subtracting UtcNow they do not read the wall clock.
    public static TimeSpan Measure(TimeProvider clock, Action action)
    {
        var start = clock.GetTimestamp();
        action();
        return clock.GetElapsedTime(start);
    }
}
```

[Ex04_TimeProvider.cs](code/Examples/Ex04_TimeProvider.cs)

`TimeProvider` даёт также таймеры (`CreateTimer`), а перегрузки `Task.Delay` и конструктор `PeriodicTimer` принимают его.

## Измерение длительности

Разность двух `UtcNow` ломается, когда системные часы подводят. Используйте `Stopwatch` или `GetTimestamp` + `GetElapsedTime`.

## Лучшие практики

- Внутри системы — UTC, перевод в пояс на границе, для показа.
- Идентификатор пояса храните строкой (`Europe/Berlin`), а не смещение.
- Не сравнивайте `DateTime` разных `Kind`: равенство учитывает только тики.

## Частые ошибки

- ❌ «Добавить сутки» через `AddHours(24)`, когда нужно то же местное время завтра.
- ❌ `/` и `:` в своём формате без культуры: это разделители культуры, а не буквальные символы.

## Связанные материалы

- [Фоновые задачи](../../recipes/background-jobs/overview.ru.md)

## Источники

- [TimeZoneInfo](https://learn.microsoft.com/dotnet/api/system.timezoneinfo)
- [What is TimeProvider](https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview)
