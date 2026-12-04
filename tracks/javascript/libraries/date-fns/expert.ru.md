---
title: "date-fns: экспертная теория"
lang: ru
track: javascript
kind: library
doc: expert
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# date-fns: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Node.js 24.15, date-fns 4.4.0.

## Справочник

| Группа | Функции |
|---|---|
| Форматирование и разбор | `format`, `formatDistance`, `formatDuration`, `parse`, `parseISO`, `isValid` |
| Сложение/вычитание | `addDays`, `addWeeks`, `addMonths`, `addYears`, `addHours`, `addMinutes`, `subDays` и др. |
| Сравнение | `isBefore`, `isAfter`, `isEqual`, `isSameDay`, `isWithinInterval`, `compareAsc`, `compareDesc` |
| Разница | `differenceInDays`, `differenceInCalendarDays`, `differenceInHours`, `differenceInMonths`, `intervalToDuration` |
| Границы | `startOf*` / `endOf*` (`Day`, `Week`, `Month`, `Year`) |
| Интервалы | `eachDayOfInterval`, `eachWeekOfInterval`, `eachMonthOfInterval` |
| Геттеры | `getDay`, `getWeek`, `getDaysInMonth`, `isLeapYear`, `isWeekend` |
| Локали и fp | `date-fns/locale`, `date-fns/fp` |

> ⚠️ Проверить: этот список даёт обзор по группам и не заменяет полного перечня функций date-fns — сверьте с разделом «Функции» в документации.

## Внутреннее устройство

Каждая функция — отдельный модуль с чистой реализацией над `Date`; общей «обёртки» нет. Поэтому сборщик отбрасывает неиспользуемые функции (tree-shaking), а результатом всегда служит новый объект `Date`.

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const d = new Date(2026, 11, 4);
const e = addDays(d, 1);
console.log(d === e, format(d, "dd"), format(e, "dd"));

const m = new Date(2026, 11, 4);
m.setDate(m.getDate() + 1);          // the native Date mutates
console.log(format(m, "dd"));
```

```text
false 04 05
05
```

## Подвохи

- **`Date` изменяем**, а date-fns — нет; смешивание `setDate` и `addDays` приводит к путанице.
- **`new Date("2026-12-04")` и `parseISO`** дают разные моменты в поясах, отличных от UTC.
- **Недопустимая дата** (`new Date("x")`) молча не падает, пока вы не вызовете `format`:

```js
import { format, parseISO, parse, isValid, addDays, addMonths, subDays, differenceInDays, differenceInCalendarDays, isBefore, isAfter, startOfDay, startOfWeek, startOfMonth, endOfMonth, eachDayOfInterval, isWithinInterval, intervalToDuration, formatDuration, formatDistance } from "date-fns";
const bad = new Date("x");
console.log(isValid(bad));
try {
  format(bad, "yyyy");
} catch (e) {
  console.log(e.name, "-", e.message);
}
console.log(isValid(new Date(2026, 1, 31)), format(new Date(2026, 1, 31), "yyyy-MM-dd"));   // JS Date rolls Feb 31 over
```

```text
false
RangeError - Invalid time value
true 2026-03-03
```

- **JavaScript «перекатывает» несуществующие даты**: `new Date(2026, 1, 31)` — это 3 марта, а не ошибка; `parse` строго отбрасывает такую строку.
- **`differenceInDays` усечён вниз**: проверьте, нужен ли вам календарный вариант.
- **Токены `YYYY`/`DD`** запрещены по умолчанию, чтобы не получить год недели вместо года.
- **Летнее время**: «день» — не всегда 24 часа; `addDays` работает по календарю, а не прибавляет 24 часа.

## Компромиссы и альтернативы

- **Luxon**, **Day.js**, **Moment** — объектные API; Moment устарел и находится в режиме поддержки.
- **`Temporal`** — новый встроенный API с типами для дат, времени и поясов; по мере появления в средах станет основным выбором.
- **`Intl.DateTimeFormat`** — встроенное форматирование с локалью и поясом без зависимостей.

## Вопросы с собеседований

<details><summary>1. Почему месяцы в `new Date(2026, 11, 4)` считают с нуля?</summary>

Так устроен встроенный `Date`: месяц 0–11. `11` — декабрь; это частая причина ошибок, а `parseISO("2026-12-04")` избавляет от неё.

→ [basics](basics.ru.md#основные-функции)

</details>

<details><summary>2. Чем `parseISO` отличается от `new Date(строка)`?</summary>

Строка только с датой в `new Date` разбирается как UTC-полночь, в `parseISO` — как локальная; поэтому дата может «сдвинуться» на день.

→ [advanced](advanced.ru.md#часовые-пояса)

</details>

<details><summary>3. Что вернёт `parseISO` для неверной строки?</summary>

`Invalid Date`; проверяйте `isValid`. Функции форматирования на нём бросают `RangeError`.

→ [basics](basics.ru.md#разбор-дат)

</details>

<details><summary>4. Чем `differenceInDays` отличается от `differenceInCalendarDays`?</summary>

Первая считает полные 24-часовые промежутки, вторая — смену календарных дней: 23:00 и 01:00 следующего дня — 0 против 1.

→ [basics](basics.ru.md#сравнение-и-разница)

</details>

<details><summary>5. Что даст `addMonths(31 января, 1)`?</summary>

Последний день февраля (28 или 29): день месяца ограничивается длиной месяца.

→ [basics](basics.ru.md#сложение-и-вычитание)

</details>

<details><summary>6. Почему `format(d, "YYYY-MM-DD")` бросает ошибку?</summary>

`YYYY` и `DD` — токены недельного года и дня года; в date-fns их использование по ошибке запрещено: нужны `yyyy` и `dd`.

→ [advanced](advanced.ru.md#токены-формата)

</details>

<details><summary>7. Мутируют ли функции date-fns исходную дату?</summary>

Нет: каждая возвращает новый `Date` (в отличие от `setDate` и других методов `Date`).

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>8. С какого дня начинается неделя в `startOfWeek`?</summary>

По умолчанию с воскресенья; для понедельника — `{ weekStartsOn: 1 }` (или локаль).

→ [advanced](advanced.ru.md#границы-периодов)

</details>

<details><summary>9. Как получить русские названия месяцев?</summary>

`import { ru } from "date-fns/locale"` и опция `{ locale: ru }` в `format`, `formatDistance`.

→ [advanced](advanced.ru.md#локали)

</details>

<details><summary>10. Почему date-fns удобен для tree-shaking?</summary>

Каждая функция — отдельный экспорт: сборщик включает только используемые, в отличие от монолитного объекта.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Строки, числа, даты, regex](../../modules/08-strings-numbers-dates-regex/overview.ru.md)

## Источники

- [date-fns: документация](https://date-fns.org/docs/Getting-Started)
- [date-fns: format](https://date-fns.org/docs/format)
- [MDN: Date](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date)
- [MDN: Intl.DateTimeFormat](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl/DateTimeFormat)
