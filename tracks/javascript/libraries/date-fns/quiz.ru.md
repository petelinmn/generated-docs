---
title: "Квиз: date-fns"
lang: ru
track: javascript
kind: library
doc: quiz
slug: date-fns
part: 2
tags: [date-fns,dates,datetime,nodejs]
versions: "date-fns 4.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: date-fns

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой номер у декабря в `new Date(2026, ?, 4)`?

- A) 1
- B) 11
- C) 12
- D) 10

<details><summary>Ответ</summary>

**B.** Месяцы в `Date` считаются с нуля.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт `parseISO("not a date")`?

- A) Бросит ошибку
- B) Текущую дату
- C) `Invalid Date`
- D) `null`

<details><summary>Ответ</summary>

**C.** Проверяйте `isValid`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Изменяет ли `addDays(d, 1)` исходный `d`?

- A) Да
- B) Только в строгом режиме
- C) Зависит от пояса
- D) Нет, возвращает новый `Date`

<details><summary>Ответ</summary>

**D.** Функции date-fns чистые.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой токен месяца в `format`?

- A) `MM`
- B) `mm`
- C) `M` — минуты
- D) `mo`

<details><summary>Ответ</summary>

**A.** `mm` — минуты.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чему равно `differenceInCalendarDays` для 23:00 и 01:00 следующего дня?

- A) −1
- B) 1
- C) 0
- D) 2

<details><summary>Ответ</summary>

**B.** `differenceInDays` дал бы 0.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 С какого дня по умолчанию начинается неделя в `startOfWeek`?

- A) Суббота
- B) Зависит от ОС
- C) Воскресенье
- D) Понедельник

<details><summary>Ответ</summary>

**C.** Меняется `{ weekStartsOn: 1 }`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `addMonths(new Date(2026, 0, 31), 1)`?

- A) 3 марта
- B) Бросает ошибку
- C) 31 февраля
- D) Возвращает 28 февраля

<details><summary>Ответ</summary>

**D.** День ограничивается длиной месяца.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как получить русские названия месяцев?

- A) `{ locale: ru }` из `date-fns/locale`
- B) `format.ru()`
- C) `setLocale("ru")`
- D) Нельзя

<details><summary>Ответ</summary>

**A.** Локаль — опция функции.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `new Date("2026-12-04")` и `parseISO("2026-12-04")` могут давать разные даты?

- A) Зависит от версии Node.js
- B) Первая — UTC-полночь, вторая — локальная
- C) Это баг
- D) Разные календари

<details><summary>Ответ</summary>

**B.** Видно в поясах западнее UTC.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `format(d, "YYYY-MM-DD")` бросает ошибку?

- A) Нужна локаль
- B) Дата неверна
- C) `YYYY`/`DD` — недельный год и день года
- D) Дефисы запрещены

<details><summary>Ответ</summary>

**C.** Нужны `yyyy` и `dd`.
→ [Экспертная теория](expert.ru.md)

</details>
