---
title: "date-fns: базовая теория"
lang: ru
track: javascript
kind: library
doc: basics
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# date-fns: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Node.js 24.15, date-fns 4.4.0 (ESM), с `TZ=UTC`, если не сказано иное.

## Установка

```console
npm install date-fns
```

## Основные функции

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const d = new Date(2026, 11, 4, 10, 30);          // months are 0-based: 11 is December
console.log(format(d, "yyyy-MM-dd HH:mm"));
console.log(format(addDays(d, 30), "yyyy-MM-dd"));
console.log(differenceInDays(new Date(2026, 11, 25), d));
console.log(isBefore(d, new Date(2027, 0, 1)), isAfter(d, new Date(2027, 0, 1)));
```

```text
2026-12-04 10:30
2027-01-03
20
true false
```

`format(date, "yyyy-MM-dd HH:mm")` форматирует по токенам; `addDays`, `subDays`, `addMonths` и др. возвращают новую дату. В `new Date(год, месяц, день)` месяц считается с нуля.

## Разбор дат

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
console.log(parseISO("2026-12-04T10:30:00Z").toISOString());
console.log(isValid(parseISO("not a date")), String(parseISO("not a date")));
console.log(format(parse("04/12/2026", "dd/MM/yyyy", new Date()), "yyyy-MM-dd"));
console.log(isValid(parse("31/02/2026", "dd/MM/yyyy", new Date())));
```

```text
2026-12-04T10:30:00.000Z
false Invalid Date
2026-12-04
false
```

- `parseISO` разбирает ISO-8601; на неверной строке возвращает `Invalid Date`, проверяйте `isValid`.
- `parse(строка, формат, опорная_дата)` разбирает по токенам; несуществующая дата (31 февраля) даёт `Invalid Date`.

## Токены формата

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
console.warn = () => {};          // date-fns also warns on stderr; keep the output short
const d = new Date(2026, 11, 4);
console.log(format(d, "EEEE, d MMMM yyyy"), "|", format(d, "yy-M-d"), "|", format(d, "QQQ"), "|", format(d, "'week' w"));
try {
  format(d, "YYYY-MM-DD");
} catch (e) {
  console.log(e.name, "-", e.message.split(" for ")[0]);
}
```

```text
Friday, 4 December 2026 | 26-12-4 | Q4 | week 49
RangeError - Use `yyyy` instead of `YYYY` (in `YYYY-MM-DD`)
```

Основные токены: `yyyy` год, `MM` месяц, `dd` день, `HH` часы (0–23), `mm` минуты, `ss` секунды, `EEEE` день недели, `MMMM` название месяца. `YYYY` и `DD` — токены недельного года и дня года: date-fns по умолчанию бросает ошибку при их использовании.

## Сложение и вычитание

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
console.log(format(addMonths(new Date(2026, 0, 31), 1), "yyyy-MM-dd"));      // Jan 31 + 1 month
console.log(format(addMonths(new Date(2028, 0, 31), 1), "yyyy-MM-dd"));      // leap year
console.log(format(subDays(new Date(2026, 2, 1), 1), "yyyy-MM-dd"));

const a = new Date(2026, 11, 4, 23, 0);
const b = new Date(2026, 11, 5, 1, 0);
console.log(differenceInDays(b, a), differenceInCalendarDays(b, a));      // 2 hours apart, different calendar days
```

```text
2026-02-28
2028-02-29
2026-02-28
0 1
```

`addMonths(31 января, 1)` не выходит за пределы месяца — получится конец февраля. Последняя строка показывает разницу между `differenceInDays` (полные сутки) и `differenceInCalendarDays` (смена календарного дня).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Строки, числа, даты, regex](../../modules/08-strings-numbers-dates-regex/overview.ru.md)

## Источники

- [date-fns: документация](https://date-fns.org/docs/Getting-Started)
- [date-fns: format (таблица токенов)](https://date-fns.org/docs/format)
- [date-fns: parseISO](https://date-fns.org/docs/parseISO)
