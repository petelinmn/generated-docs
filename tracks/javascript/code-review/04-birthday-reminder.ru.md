---
title: "04 · Напоминания о датах"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 04-birthday-reminder
part: 1
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 04 · Напоминания о датах 🟢

🌐 **Русский** · [English](04-birthday-reminder.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис напоминаний. Требования:

- Дата события приходит строкой `"YYYY-MM-DD"` — это календарный день, без времени и часового пояса.
- `addDays(date, n)` возвращает **новую** строку того же формата.
- `isDue(date, today)` — `true`, если день события сегодня или раньше.
- Результат не зависит от часового пояса сервера.

## Код

`birthday-reminder.js`:

```javascript
export function addDays(date, days) {
  const result = new Date(date)
  result.setDate(result.getDate() + days)
  return `${result.getFullYear()}-${result.getMonth()}-${result.getDate()}`
}

export function isDue(date, today) {
  return new Date(date) == new Date(today) || new Date(date) < new Date(today)
}

export function parseId(text) {
  const id = parseInt(text)
  if (id == NaN) {
    throw new Error('bad id')
  }
  return id
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строки 2 и 3 · важно · смешаны UTC и местное время**

Строка `"YYYY-MM-DD"` разбирается как полночь **UTC**, а `getDate`/`setDate` читают **местное** время. К западу от Гринвича это уже предыдущий день. Работай целиком в UTC: `setUTCDate`, `getUTCDate`.

**Комментарий к PR:** «Дата разбирается в UTC, а читается как местная»

</details>

<details><summary>Проблема 2</summary>

**Строка 4 · блокер · месяц на единицу меньше**

`getMonth` возвращает 0–11, и нет ведущих нулей: вместо `2026-03-16` получается `2026-2-16`. Проще всего `toISOString().slice(0, 10)`.

**Комментарий к PR:** «Блокер: `getMonth` с нуля, дата неверна»

</details>

<details><summary>Проблема 3</summary>

**Строка 8 · блокер · сегодняшнее событие не срабатывает**

`==` сравнивает объекты по ссылке, два `new Date` всегда разные. Строки формата `YYYY-MM-DD` можно сравнивать напрямую: `date <= today`.

**Комментарий к PR:** «Блокер: в день события напоминания не будет»

</details>

<details><summary>Проблема 4</summary>

**Строка 12 · важно · `parseInt` принимает мусор**

`parseInt('12abc')` — `12`. Для идентификатора используй `Number` и `Number.isInteger`.

**Комментарий к PR:** «`'12abc'` проходит как 12»

</details>

<details><summary>Проблема 5</summary>

**Строка 13 · важно · сравнение с `NaN` всегда ложно**

`NaN` не равен ничему, даже себе. Ошибка не выбрасывается никогда. Нужен `Number.isNaN` или проверка `Number.isInteger`.

**Комментарий к PR:** «`== NaN` не срабатывает никогда»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** Выход за конец месяца (`31 + 1`) — не ошибка: `Date` сам переносит лишние дни в следующий месяц и год.

</details>

<details><summary>Замечания вне счёта</summary>

`Temporal.PlainDate` описывает календарный день без пояса напрямую — спроси, поддерживает ли его целевая среда. Формат входных строк не проверяется.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/birthday-reminder.js](code/fixed/birthday-reminder.js), [code/tests/birthday-reminder.test.js](code/tests/birthday-reminder.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/birthday-reminder.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Строки, числа, даты, регулярные выражения](../modules/08-strings-numbers-dates-regex/overview.ru.md)
- [Типы и значения](../modules/02-types-and-values/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Date: date time string format](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date#date_time_string_format)
- [Number.isNaN](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Number/isNaN)

</details>
