---
title: "date-fns: продвинутая теория"
lang: ru
track: javascript
kind: library
doc: advanced
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# date-fns: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Node.js 24.15, date-fns 4.4.0.

## Границы периодов

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const d = new Date(2026, 11, 4, 15, 45);       // a Friday
console.log(format(startOfDay(d), "yyyy-MM-dd HH:mm"));
console.log(format(startOfWeek(d), "yyyy-MM-dd EEE"), format(startOfWeek(d, { weekStartsOn: 1 }), "yyyy-MM-dd EEE"));
console.log(format(startOfMonth(d), "yyyy-MM-dd"), format(endOfMonth(d), "yyyy-MM-dd HH:mm"));
```

```text
2026-12-04 00:00
2026-11-29 Sun 2026-11-30 Mon
2026-12-01 2026-12-31 23:59
```

`startOfDay`, `startOfWeek`, `startOfMonth`, `endOfMonth` и им подобные задают границы периодов. Неделя по умолчанию начинается с воскресенья: для понедельника — `{ weekStartsOn: 1 }`.

## Интервалы

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const start = new Date(2026, 11, 1);
const end = new Date(2026, 11, 4);
console.log(eachDayOfInterval({ start, end }).map((d) => format(d, "dd")));
console.log(isWithinInterval(new Date(2026, 11, 2), { start, end }), isWithinInterval(new Date(2026, 11, 9), { start, end }));

const dur = intervalToDuration({ start: new Date(2026, 0, 1), end: new Date(2026, 2, 15, 6) });
console.log(dur);
console.log(formatDuration(dur));
```

```text
[ '01', '02', '03', '04' ]
true false
{ months: 2, days: 14, hours: 6 }
2 months 14 days 6 hours
```

`eachDayOfInterval` перечисляет дни, `isWithinInterval` проверяет вхождение (границы включены), `intervalToDuration` превращает интервал в объект `{ years, months, days, ... }`, а `formatDuration` — в текст.

## Локали

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
import { ru, enUS } from "date-fns/locale";
const d = new Date(2026, 11, 4);
console.log(format(d, "d MMMM yyyy, EEEE", { locale: ru }));
console.log(format(d, "d MMMM yyyy, EEEE", { locale: enUS }));
console.log(formatDistance(new Date(2026, 11, 4), new Date(2026, 11, 1), { addSuffix: true }));
console.log(formatDistance(new Date(2026, 11, 4), new Date(2026, 11, 1), { addSuffix: true, locale: ru }));
```

```text
4 декабря 2026, пятница
4 December 2026, Friday
in 3 days
через 3 дня
```

Локаль подключается из `date-fns/locale` и передаётся опцией `{ locale }` в `format`, `formatDistance` и другие функции.

## Часовые пояса

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
// the same strings, different meaning
const utc = new Date("2026-12-04");            // date-only ISO string: parsed as UTC midnight
const local = parseISO("2026-12-04");          // date-only ISO string: parsed as local midnight
console.log(utc.toISOString(), "|", local.toISOString());
console.log(utc.getDate(), local.getDate());
```

```text
2026-12-04T00:00:00.000Z | 2026-12-04T05:00:00.000Z
3 4
```

Эти строки одинаковы, но смысл разный: `new Date("2026-12-04")` — полночь по UTC, `parseISO("2026-12-04")` — по местному времени. В поясе `America/New_York` первая «уезжает» на предыдущий день. `Date` хранит момент времени (миллисекунды от эпохи), а не пояс: для вычислений в заданном поясе нужны отдельные средства (`Intl.DateTimeFormat` с `timeZone` или пакет `@date-fns/tz`).

> ⚠️ Проверить: пакет `@date-fns/tz` и его API в этом материале не запускались; сверьте с документацией перед использованием.

## Функциональный вариант

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
import { addDays as addDaysFp } from "date-fns/fp";
console.log(format(addDaysFp(3)(new Date(2026, 11, 4)), "yyyy-MM-dd"));
console.log(typeof addDays, typeof addDaysFp);
```

```text
2026-12-07
function function
```

`date-fns/fp` содержит те же функции в «каррированной» форме (аргументы в обратном порядке) — удобно для композиции.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [08 · Строки, числа, даты, regex](../../modules/08-strings-numbers-dates-regex/overview.ru.md)

## Источники

- [date-fns: документация](https://date-fns.org/docs/Getting-Started)
- [date-fns: Time zones](https://github.com/date-fns/tz)
- [MDN: Date](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date)
