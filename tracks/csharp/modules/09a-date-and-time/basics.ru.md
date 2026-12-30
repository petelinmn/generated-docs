---
title: "Дата и время: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK, C# 14)"
status: verified
updated: 2026-12-30
---

# Дата и время: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [типы и переменные](../02-types-and-variables/basics.ru.md), [строки и текст](../02a-strings-and-text/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Дата и время кажутся простой темой, пока программа не окажется у пользователей в разных странах. Тогда выясняется, что «сейчас» у всех разное, в марте один час пропадает, а в октябре повторяется, дату `03/04/2026` одни читают как 4 марта, а другие как 3 апреля, а день рождения почему-то сдвигается на сутки. В .NET для этого есть набор типов, каждый из которых отвечает за свою задачу. Модуль объясняет, какой тип выбрать, как считать с датами и как записывать их текстом так, чтобы данные не искажались.

Модуль отвечает на вопросы:

1. **Какой тип выбрать**: момент, календарная дата, время суток или длительность.
2. **Чем `DateTimeOffset` отличается от `DateTime`** и почему `DateTime` легко ошибиться.
3. **Как считать**: разность моментов, части и целая длительность, сдвиг на месяц.
4. **Как записывать и читать даты в тексте** для машин и для людей.
5. **Как получить текущее время** так, чтобы код можно было проверить тестом.

После модуля можно выбирать тип для любой даты в данных, не терять информацию при сохранении и писать тестируемый код, зависящий от времени. Часовые пояса и переход на летнее время разобраны в [продвинутой теории](advanced.ru.md).

## Подготовка

Нужен .NET SDK ([модуль 01](../01-dotnet-platform/basics.ru.md)). Создайте консольный проект (`dotnet new console -o DateDemo`) и добавьте в него три файла из [code/Examples/](code/Examples/): `Ex01_Types.cs`, `Ex02_Formatting.cs` и `Ex04_TimeProvider.cs`. Тесты модуля — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Код ниже показан файлами; в `Program.cs` собираются вызовы, а вывод приведён после каждой части. Если у машины другая региональная настройка, строки `dotnet run` с локализованным выводом (последний пример раздела «Текст») могут отличаться, остальное нет: везде, где важно, формат задан явно.

## Четыре вопроса к любой дате

Аналогия: ответ на вопрос «когда». Фраза «встреча в 15:00» без дня и города не определяет ничего. «Встреча 1 марта в 15:00 по Москве» определяет момент. «Встреча каждый день в 9:00» — расписание, а не момент. «Пять часов» — длительность. Для каждого из четырёх вопросов в .NET свой тип, и их нельзя заменять друг другом без потерь.

```mermaid
flowchart TD
    Q["Что нужно хранить?"] --> A{"Это момент<br/>на мировой шкале?"}
    A -- да --> M["DateTimeOffset<br/>(или DateTime с Kind=Utc)"]
    A -- нет --> B{"Нужна дата<br/>без времени?"}
    B -- да --> D["DateOnly"]
    B -- нет --> C{"Нужно время суток<br/>без даты?"}
    C -- да --> T["TimeOnly"]
    C -- нет --> L{"Это длительность?"}
    L -- да --> S["TimeSpan"]
```

| Что нужно | Тип | Пример |
|---|---|---|
| момент времени (когда это случилось) | `DateTimeOffset` | время создания заказа |
| календарная дата без времени | `DateOnly` | день рождения, срок договора |
| время суток без даты | `TimeOnly` | «открываемся в 9:00» |
| длительность | `TimeSpan` | таймаут, время работы |
| часовой пояс | `TimeZoneInfo` | пояс пользователя |
| дата и время без привязки к поясу, старые API | `DateTime` | значения старых библиотек |

`DateTimeOffset` хранит локальные дату и время **и смещение от UTC**, поэтому однозначно задаёт момент. Смещение — не часовой пояс: `+01:00` не говорит, будет ли летом `+02:00` (поясам посвящена [продвинутая теория](advanced.ru.md)). Файл `Ex01_Types.cs`:

```csharp
// Example: which type to use for a moment, a date, a time of day and a duration.
// Module: csharp/09a-date-and-time (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Types"
namespace Examples;

#region types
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
#endregion
```

Часть `Program.cs`:

```csharp
using Examples;

var moscow = new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.FromHours(3));
var utc = new DateTimeOffset(2026, 3, 1, 9, 0, 0, TimeSpan.Zero);
Console.WriteLine($"same instant: {Moments.SameInstant(moscow, utc)}, same offset: {moscow.Offset == utc.Offset}");
Console.WriteLine($"age before birthday: {Moments.AgeInYears(new DateOnly(1990, 6, 15), new DateOnly(2026, 6, 14))}");
Console.WriteLine($"age on birthday: {Moments.AgeInYears(new DateOnly(1990, 6, 15), new DateOnly(2026, 6, 15))}");
Console.WriteLine($"night shift: 23:30 {Moments.IsNightShift(new TimeOnly(23, 30))}, 03:00 {Moments.IsNightShift(new TimeOnly(3, 0))}, 12:00 {Moments.IsNightShift(new TimeOnly(12, 0))}");
```

```text
same instant: True, same offset: False
age before birthday: 35
age on birthday: 36
night shift: 23:30 True, 03:00 True, 12:00 False
```

Разбор:

- `same instant: True, same offset: False`: 12:00 с поясом `+03:00` и 09:00 с `+00:00` записаны по-разному, но это один и тот же момент, и сравнение `==` его узнаёт. `DateTimeOffset` сравнивает моменты, а не записи.
- Возраст считается через `DateOnly`: день рождения 15 июня, значит 14 июня человеку ещё 35, а 15 июня уже 36. Если хранить день рождения как `DateTime` с временем, перевод в другой часовой пояс может сдвинуть дату на сутки; у `DateOnly` времени и пояса нет, поэтому сдвигать нечему.
- Интервал `TimeOnly.IsBetween` умеет пересекать полночь: смена с 22:00 до 06:00 включает и 23:30, и 03:00, и не включает полдень.

## DateTime и его поле Kind

`DateTime` — старейший тип, и в нём спрятана ловушка: он хранит число и признак `Kind` (`Utc`, `Local` или `Unspecified`), который легко потерять. Значения с разным `Kind` сравниваются как простые числа:

```csharp
var asLocal = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Local);
var asUtc = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
Console.WriteLine($"kinds: {asLocal.Kind}, {asUtc.Kind}; equal: {asLocal == asUtc}");
```

```text
kinds: Local, Utc; equal: True
```

Два значения, которые на деле могут отличаться на несколько часов, оказались «равны»: сравнение игнорирует `Kind`. `DateTimeOffset` хранит смещение рядом со значением и от такой ошибки защищает. Поэтому для моментов берите `DateTimeOffset`, а `DateTime` оставляйте для API, которые его требуют.

## Арифметика

- Все типы неизменяемы: `date.AddDays(1)` возвращает новое значение, а исходное остаётся прежним.
- Разность двух моментов — `TimeSpan`.
- У `TimeSpan` есть части (`Days`, `Hours`) и полная длительность (`TotalDays`, `TotalHours`). Это разные вещи.
- `AddMonths` обрезает до конца месяца.

```csharp
var length = TimeSpan.FromHours(36);
Console.WriteLine($"Days {length.Days}, Hours {length.Hours}, TotalDays {length.TotalDays}, TotalHours {length.TotalHours}");
var d = new DateOnly(2026, 1, 31);
Console.WriteLine($"{d.AddMonths(1):yyyy-MM-dd}, back: {d.AddMonths(1).AddMonths(-1):yyyy-MM-dd}");
var from = new DateTimeOffset(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);
var to = new DateTimeOffset(2026, 3, 2, 22, 0, 0, TimeSpan.Zero);
Console.WriteLine(to - from);
```

```text
Days 1, Hours 12, TotalDays 1.5, TotalHours 36
2026-02-28, back: 2026-01-28
1.12:00:00
```

Разбор:

- 36 часов — это `1` день и `12` часов (части), но `TotalDays` равно `1.5`, а `TotalHours` — `36` (вся длительность). Для «сколько всего часов» берут `Total...`; `Hours` вернёт только остаток от дней.
- 31 января плюс месяц — 28 февраля (месяц короче), а минус месяц возвращает уже 28 января. Сдвиг на месяц необратим: операция не помнит, что исходным было 31-е.
- Разность моментов `to - from` — `TimeSpan` `1.12:00:00` (формат `дни.часы:минуты:секунды`).

## Текст: для машин и для людей

Дата в тексте встречается в двух ролях, и для них нужны разные правила.

- **Для машин** (API, файлы, логи, базы) используют формат `O` (round-trip, ISO 8601) и `CultureInfo.InvariantCulture`: он однозначен и не зависит от настроек компьютера.
- **Для людей** используют культуру пользователя: «воскресенье, 1 марта 2026 г.» или «Sunday, March 1, 2026».

Файл `Ex02_Formatting.cs`:

```csharp
// Example: machine-readable text is round-trip format plus invariant culture.
// Module: csharp/09a-date-and-time (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Format"
using System.Globalization;

namespace Examples;

#region format
public static class Iso
{
    public static string Write(DateTimeOffset value) => value.ToString("O", CultureInfo.InvariantCulture);

    // ParseExact rejects anything that is not exactly the agreed format.
    public static bool TryRead(string text, out DateTimeOffset value) =>
        DateTimeOffset.TryParseExact(text, "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
}
#endregion
```

```csharp
using System.Globalization;
using Examples;

var moscow = new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.FromHours(3));
Console.WriteLine(Iso.Write(moscow));
Console.WriteLine(Iso.TryRead("2026-03-01T12:00:00.0000000+03:00", out var parsed) + " " + parsed.ToString("O", CultureInfo.InvariantCulture));
Console.WriteLine(Iso.TryRead("01.03.2026 12:00", out _));
Console.WriteLine(DateTime.Parse("03/04/2026", new CultureInfo("en-US")).ToString("yyyy-MM-dd"));
Console.WriteLine(DateTime.Parse("03/04/2026", new CultureInfo("ru-RU")).ToString("yyyy-MM-dd"));
Console.WriteLine(new DateTime(2026, 3, 1).ToString("D", new CultureInfo("ru-RU")));
Console.WriteLine(new DateTime(2026, 3, 1).ToString("D", new CultureInfo("en-US")));
```

```text
2026-03-01T12:00:00.0000000+03:00
True 2026-03-01T12:00:00.0000000+03:00
False
2026-03-04
2026-04-03
воскресенье, 1 марта 2026 г.
Sunday, March 1, 2026
```

Разбор:

- `Iso.Write` даёт `2026-03-01T12:00:00.0000000+03:00`: дата, время и смещение в одной однозначной строке. `Iso.TryRead` читает её обратно и получает тот же момент.
- `ParseExact` отвергает всё, что не совпадает с договорённым форматом: `01.03.2026 12:00` дал `False`. Строгость нужна: «примерно подходящий» текст принимать опаснее, чем отклонить.
- Одна и та же строка `03/04/2026` с культурой `en-US` читается как 4 марта (`2026-03-04`), а с `ru-RU` как 3 апреля (`2026-04-03`). `Parse` без явной культуры использует настройки машины, и данные на разных серверах читаются по-разному. Для машинных данных культуру всегда задают явно.
- Вывод для человека (`D` — длинная дата) зависит от культуры: на русском название дня и месяца по-русски, на английском по-английски.

## Текущее время и TimeProvider

Как получить «сейчас»: `DateTimeOffset.UtcNow` возвращает текущий момент в UTC (смещение `00:00:00`). Прямой вызов в коде усложняет тесты: результат зависит от того, когда тест запущен. Начиная с .NET 8 есть абстракция `TimeProvider`: класс получает часы через конструктор, в рабочем коде это `TimeProvider.System`, а в тесте — управляемые часы. Файл `Ex04_TimeProvider.cs`:

```csharp
// Example: depend on TimeProvider so that time can be controlled in tests.
// Module: csharp/09a-date-and-time (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Clock"
namespace Examples;

#region provider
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
#endregion
```

```csharp
using Examples;

var clock = new ManualClock(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
var sub = new Subscription(clock, TimeSpan.FromDays(30));
Console.WriteLine($"day 0: {sub.IsActive}");
clock.Now = clock.Now.AddDays(31);
Console.WriteLine($"day 31: {sub.IsActive}");
Console.WriteLine($"UtcNow offset: {DateTimeOffset.UtcNow.Offset}");

sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;

    public override DateTimeOffset GetUtcNow() => Now;
}
```

```text
day 0: True
day 31: False
UtcNow offset: 00:00:00
```

Подписка на 30 дней активна в первый день и неактивна на 31-й: тест управляет временем, не дожидаясь и не подменяя системные часы. Класс `ManualClock` — наследник `TimeProvider` с переопределённым `GetUtcNow`. Для измерения интервалов метод `Elapsed.Measure` берёт отметки времени (`GetTimestamp`/`GetElapsedTime`): они не зависят от перевода часов, в отличие от вычитания двух `UtcNow`. Готовые управляемые часы для тестов есть в пакете `Microsoft.Extensions.TimeProvider.Testing` (`FakeTimeProvider`).

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Время создания записи, событие в журнале | `DateTimeOffset.UtcNow` через `TimeProvider` |
| День рождения, дата договора, срок «до даты» | `DateOnly` |
| Расписание работы («с 9:00 до 18:00») | `TimeOnly` |
| Таймаут, длительность операции | `TimeSpan` |
| Обмен между системами (JSON, база, API) | формат `O` + `InvariantCulture` |
| Показ пользователю | форматирование по его культуре |
| Старый API требует `DateTime` | `DateTime` с явным `Kind` (лучше `Utc`) |

| Критерий | `DateTimeOffset` | `DateTime` | `DateOnly` / `TimeOnly` |
|---|---|---|---|
| Определяет момент | да (смещение внутри) | нет, зависит от `Kind` | нет, это календарные значения |
| Защита от путаницы поясов | да | слабая | не нужна |
| Хранит дату без времени | нет | нет (всегда есть время) | да |
| Сравнение разных поясов | по моменту | игнорирует `Kind` | не применимо |
| Для чего | события, метки времени | старые API | дни рождения, расписания |

Аналоги в других языках: в [Python](../../../python/overview.ru.md) `datetime` бывает «наивным» (без пояса) и «осведомлённым» — та же развилка, что `DateTime` и `DateTimeOffset`; в Java пакет `java.time` разделяет `Instant`, `LocalDate`, `LocalTime`, `Duration` почти так же, как .NET.

## Попробуйте сами

<details>
<summary>1. Что вернёт <code>Moments.AgeInYears</code> для рождения 29 февраля 2000 и «сегодня» 28 февраля 2026?</summary>

`26`. `birth.AddYears(26)` для 29 февраля в невисокосном 2026 году даёт 28 февраля, это не позже «сегодня», поэтому возраст не уменьшается (результат запуска). Так 29-февральники «взрослеют» 28 февраля.

</details>

<details>
<summary>2. Что вернёт <code>Iso.TryRead("2026-03-01T12:00:00", ...)</code> — строку без смещения, — и что вернёт запись с <code>Z</code> на конце?</summary>

Для строки без смещения `False`: формат `O` требует смещение, `ParseExact` строг. Запись `2026-03-01T12:00:00.0000000Z` читается (`True`), смещение равно `00:00:00`: буква `Z` означает UTC.

</details>

<details>
<summary>3. Что произойдёт, если в тесте подписки не сдвигать часы?</summary>

`IsActive` останется `True`: `ManualClock` возвращает ровно то время, которое в нём задано. Время «идёт» только тогда, когда тест его двигает.

</details>

## Типичные ошибки новичков

- ❌ `DateTime.Now` для хранения → ✅ `DateTimeOffset.UtcNow`: локальное время неоднозначно.
- ❌ `Parse` без культуры → ✅ `ParseExact` с `InvariantCulture` для машинных данных.
- ❌ День рождения как `DateTime` → ✅ `DateOnly`: сдвиг пояса не меняет дату.
- ❌ `Hours` вместо `TotalHours` для длительности → ✅ части — остаток от дней.
- ❌ Прямое `UtcNow` в бизнес-логике → ✅ `TimeProvider` через конструктор.
- ❌ Сравнивать `DateTime` разных `Kind` → ✅ приводить к одному типу момента.

## Итоги

- Для каждого вопроса «когда» свой тип: момент — `DateTimeOffset`, дата — `DateOnly`, время суток — `TimeOnly`, длительность — `TimeSpan`.
- `DateTimeOffset` хранит смещение и однозначно задаёт момент; `DateTime` зависит от `Kind`, который легко потерять.
- Типы неизменяемы; `AddMonths` обрезает до конца месяца; части `TimeSpan` — это остаток, а полная длительность — `Total...`.
- Машинный текст — формат `O` и `InvariantCulture`; для людей — культура пользователя.
- `TimeProvider` делает код, зависящий от времени, тестируемым.

**Дальше:** смещение `+03:00` — ещё не часовой пояс. Как перевести время между поясами и что происходит при переходе на летнее время — в [продвинутой теории](advanced.ru.md); за ней по дорожной карте идёт [10 · Async/await](../10-async-await/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — часовые пояса, переход на летнее время, `TimeProvider`
- До этого: [02 · Типы и переменные](../02-types-and-variables/basics.ru.md), [02a · Строки и текст](../02a-strings-and-text/basics.ru.md)
- Следующий модуль: [10 · Async/await](../10-async-await/basics.ru.md)
- [Python](../../../python/overview.ru.md)

## Источники

- [Choose between DateTime, DateOnly, DateTimeOffset, TimeSpan, TimeOnly, and TimeZoneInfo](https://learn.microsoft.com/dotnet/standard/datetime/choosing-between-datetime)
- [Standard date and time format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-date-and-time-format-strings)
- [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)
