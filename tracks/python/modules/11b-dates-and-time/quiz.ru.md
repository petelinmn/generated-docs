---
title: "Квиз: Даты, время и часовые пояса"
lang: ru
track: python
kind: module
doc: quiz
slug: 11b-dates-and-time
part: 1
tags: [python, datetime, timezones, zoneinfo]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Квиз: Даты, время и часовые пояса

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое наивный `datetime`?

- A) без микросекунд
- B) без сведений о поясе
- C) только дата
- D) всегда UTC

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет `date(2027, 1, 5) - date(2026, 12, 29)`?

<details><summary>Ответ</summary>

```text
7 days, 0:00:00
```

</details>

## 3. 🟢 Почему `ZoneInfo` может не работать на Windows?

<details><summary>Ответ</summary>

Нет системной базы поясов: нужен пакет `tzdata`.

</details>

## 4. 🟢 Что меняет `astimezone`?

<details><summary>Ответ</summary>

Представление, не миг.

</details>

## 5. 🟡 Что выведет разность двух берлинских `12:00` 28 и 29 марта 2026?

<details><summary>Ответ</summary>

`1 day, 0:00:00`, хотя прошло 23 часа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Прошедшие события удобно хранить в UTC.
- [ ] B) `replace(tzinfo=…)` переводит время в пояс.
- [ ] C) Осенью один местный час повторяется.
- [ ] D) Сравнение naive и aware на равенство бросает исключение.

<details><summary>Ответ</summary>

**A, C.** `replace` только приклеивает пояс; `==` возвращает `False`.

</details>

## 7. 🟡 Что хранить для встречи «через полгода в 10:00 по Берлину»?

<details><summary>Ответ</summary>

Местное время и `Europe/Berlin`.

</details>

## 8. 🔴 Что выведет `timedelta(seconds=-1).seconds`?

<details><summary>Ответ</summary>

```text
86399
```

→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найдите ошибку: `elapsed = (datetime.now() - start).seconds`

<details><summary>Ответ</summary>

Теряются дни и микросекунды, часы могут быть переведены. Нужен `time.monotonic()`.

</details>

## 10. 🔴 Как сделать функцию с «сейчас» тестируемой?

<details><summary>Ответ</summary>

Передавать момент аргументом.

</details>
