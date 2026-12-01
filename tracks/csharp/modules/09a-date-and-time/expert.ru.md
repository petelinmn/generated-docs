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
status: draft
updated: 2026-12-01
---

# Дата и время: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`DateTime` — это число тиков (1 тик = 100 нс) и два бита `Kind` в одном 64-битном значении. `DateTimeOffset` — дата-время плюс смещение; сравнение и равенство идут по моменту в UTC, а `EqualsExact` учитывает и смещение. `DateOnly` — номер дня, `TimeOnly` и `TimeSpan` — тики.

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

Идентификаторы поясов: начиная с .NET 6 `FindSystemTimeZoneById` понимает IANA-имена и на Windows при работе с ICU.

## Подвохи

### Равенство DateTime не учитывает Kind

12:00 `Utc` и 12:00 `Local` равны по `==` (есть тест).

### Равенство DateTimeOffset не учитывает offset

`12:00+00:00 == 15:00+03:00` — `true`, `EqualsExact` — `false`.

### Високосный день

`new DateOnly(2000, 2, 29).AddYears(26)` даёт 28 февраля: решите, когда у такого человека день рождения.

### Разделители в формате

`ToString("dd/MM/yyyy")` с культурой `de-DE` даёт `01.03.2026`.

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

Монотонными метками: `Stopwatch`.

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
