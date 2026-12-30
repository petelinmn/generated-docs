---
title: "Квиз: MVCC и VACUUM"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Квиз: MVCC и VACUUM

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `UPDATE` одной строки?

- A) переписывает её на месте
- B) создаёт новую версию
- C) удаляет таблицу из кэша
- D) блокирует всех читателей

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что означает ненулевой `xmax`?

<details><summary>Ответ</summary>

Версию удалила, обновила или заблокировала транзакция с этим номером.

</details>

## 3. 🟢 Почему после `VACUUM` размер не уменьшился?

<details><summary>Ответ</summary>

Место помечено свободным внутри файла и будет переиспользовано.

</details>

## 4. 🟢 Чем `VACUUM FULL` отличается?

<details><summary>Ответ</summary>

Переписывает таблицу и держит исключительную блокировку.

</details>

## 5. 🟡 Что покажет `VACUUM VERBOSE`, пока открыт старый снимок?

<details><summary>Ответ</summary>

`dead but not yet removable` — версии ещё могут быть кому-то видны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное: что мешает HOT?

- [ ] A) изменение индексированного столбца
- [ ] B) нет места на странице
- [ ] C) наличие первичного ключа
- [ ] D) `fillfactor` меньше 100

<details><summary>Ответ</summary>

**A, B.**

</details>

## 7. 🟡 Таблица 10 млн строк. Когда сработает autovacuum по умолчанию?

<details><summary>Ответ</summary>

Примерно после 2 000 050 мёртвых строк.

</details>

## 8. 🟡 Что держит горизонт, кроме транзакций?

<details><summary>Ключевые пункты ответа</summary>

- слоты репликации;
- подготовленные транзакции;
- `hot_standby_feedback`.

</details>

## 9. 🔴 Зачем `lp_flags = 2`?

<details><summary>Ответ</summary>

Перенаправление: индекс указывает на прежний слот, а тот — на живую версию.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что происходит при исчерпании номеров транзакций?

<details><summary>Ответ</summary>

Сервер перестаёт выдавать новые номера, пока заморозка не освободит запас.

</details>
