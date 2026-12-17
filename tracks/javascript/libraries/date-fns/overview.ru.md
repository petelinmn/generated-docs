---
title: "date-fns"
lang: ru
track: javascript
kind: library
doc: overview
slug: date-fns
part: 2
levels: [1, 2, 3, 4, 5]
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-17
---

# date-fns

🌐 **Русский** · [English](overview.en.md)

> date-fns — набор небольших чистых функций для работы с датами в JavaScript: форматирование, разбор, арифметика, сравнение, интервалы.

## Коротко

Встроенный `Date` изменяем, считает месяцы с нуля и по-разному трактует строки. date-fns добавляет функции над обычными `Date`: каждая возвращает новое значение и подключается отдельно, поэтому в сборку попадает только нужное.

## Ключевые идеи

- Функции чистые: `addDays(d, 1)` возвращает новый `Date`.
- `format`/`parse` используют токены (`yyyy-MM-dd HH:mm`); `YYYY` и `DD` — ошибка.
- `parseISO` + `isValid` вместо `new Date(строка)`.
- `differenceInDays` и `differenceInCalendarDays` считают по-разному.
- Локали подключаются из `date-fns/locale`.
- Часовые пояса — отдельная тема: `Date` хранит момент времени, а не пояс.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Арифметика и форматирование дат в приложении | date-fns |
| Только отображение с поясом | `Intl.DateTimeFormat` |
| Новый API дат языка | `Temporal` (когда доступен в вашей среде) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | форматирование и разбор, сложение и вычитание, сравнение, разницы |
| [2. Продвинутая теория](advanced.ru.md) | границы периодов, интервалы, локали, часовые пояса и подвохи `Date` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript date-fns level 6` |

## Связанные материалы

- [02 · Типы и значения](../../modules/02-types-and-values/overview.ru.md)
- [08 · Строки, числа, даты, регулярные выражения](../../modules/08-strings-numbers-dates-regex/overview.ru.md)
