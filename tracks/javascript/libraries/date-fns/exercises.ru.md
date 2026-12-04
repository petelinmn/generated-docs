---
title: "Упражнения: date-fns"
lang: ru
track: javascript
kind: library
doc: exercises
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Упражнения: date-fns

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Через 30 дней

**Задача:** для даты 4 декабря 2026 выведите дату через 30 дней в формате `yyyy-MM-dd` и признак того, что она раньше 1 января 2027.

**Ожидаемый результат:** `2027-01-03 false`.

<details><summary>Подсказка</summary>

`addDays`, `format`, `isBefore`.

</details>

<details><summary>Решение</summary>

```js
import { addDays, format, isBefore } from "date-fns";

const start = new Date(2026, 11, 4);
const later = addDays(start, 30);
console.log(format(later, "yyyy-MM-dd"), isBefore(later, new Date(2027, 0, 1)));
```

```text
2027-01-03 false
```

</details>

## 2. 🟡 Безопасный разбор

**Задача:** напишите `toDate(text)`: принимает `dd/MM/yyyy`, возвращает строку `yyyy-MM-dd` или `null` для неверной даты; проверьте `04/12/2026`, `31/02/2026` и `abc`.

**Ожидаемый результат:** `2026-12-04`, `null`, `null`.

<details><summary>Подсказка</summary>

`parse` с опорной датой и `isValid`.

</details>

<details><summary>Решение</summary>

```js
import { format, isValid, parse } from "date-fns";

function toDate(text) {
  const d = parse(text, "dd/MM/yyyy", new Date(0));
  return isValid(d) ? format(d, "yyyy-MM-dd") : null;
}

console.log(toDate("04/12/2026"), toDate("31/02/2026"), toDate("abc"));
```

```text
2026-12-04 null null
```

</details>

## 3. 🔴 Рабочие дни

**Задача:** посчитайте число рабочих дней (пн–пт) в декабре 2026: перечислите дни месяца, отфильтруйте выходные и выведите число и первую пятницу.

**Ожидаемый результат:** `23 2026-12-04`.

<details><summary>Подсказка</summary>

`eachDayOfInterval`, `isWeekend`, `getDay`.

</details>

<details><summary>Решение</summary>

```js
import { eachDayOfInterval, endOfMonth, format, getDay, isWeekend, startOfMonth } from "date-fns";

const month = new Date(2026, 11, 1);
const days = eachDayOfInterval({ start: startOfMonth(month), end: endOfMonth(month) });
const working = days.filter((d) => !isWeekend(d));
const firstFriday = days.find((d) => getDay(d) === 5);
console.log(working.length, format(firstFriday, "yyyy-MM-dd"));
```

```text
23 2026-12-04
```

</details>
