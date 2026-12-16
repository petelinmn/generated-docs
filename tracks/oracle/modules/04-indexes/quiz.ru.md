---
title: "Квиз: индексы"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
status: draft
updated: 2026-12-16
---

# Квиз: индексы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что означает `TABLE ACCESS BY INDEX ROWID`?

- A) Сортировка
- B) Строки читаются по адресам из индекса
- C) Читается вся таблица
- D) Строится индекс

<details><summary>Ответ</summary>

**B.** Индекс дал `ROWID`, по ним берутся строки.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Индекс по `email` и условие `UPPER(email) = …`?

- A) Ошибка запроса
- B) Создаётся новый индекс
- C) Индекс не используется
- D) Используется всегда

<details><summary>Ответ</summary>

**C.** Нужен индекс по выражению.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Получает ли первичный ключ индекс?

- A) Нет
- B) Только по хинту
- C) Только bitmap
- D) Да, автоматически

<details><summary>Ответ</summary>

**D.** Он обеспечивает уникальность.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что замедляют лишние индексы?

- A) Изменение данных
- B) Только чтение
- C) Подключение
- D) Ничего

<details><summary>Ответ</summary>

**A.** Каждый нужно поддерживать.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Индекс `(status, created)`, условие только по `created`. Возможный доступ?

- A) `HASH JOIN`
- B) `INDEX SKIP SCAN`
- C) `INDEX UNIQUE SCAN`
- D) Только ошибка

<details><summary>Ответ</summary>

**B.** Выгоден при малом числе значений `status`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Почему `a IS NULL` читает всю таблицу при индексе по `a`?

- A) Нужен `COMMIT`
- B) `NULL` равен 0
- C) `NULL` в нём не хранятся
- D) Индекс сломан

<details><summary>Ответ</summary>

**C.** Ключ из одних `NULL` не индексируется.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает `ALTER INDEX … INVISIBLE`?

- A) Удаляет
- B) Отключает обновление
- C) Шифрует
- D) Скрывает от оптимизатора, но поддерживает

<details><summary>Ответ</summary>

**D.** Безопасная проверка перед удалением.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `CREATE UNIQUE INDEX … (CASE WHEN deleted IS NULL THEN email END)`?

- A) Уникальность среди неудалённых
- B) Запрет удалений
- C) Уникальность всех email
- D) Ошибку всегда

<details><summary>Ответ</summary>

**A.** `NULL` не участвуют.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Clustering factor примерно равен числу строк. Что это значит?

- A) Индекс bitmap
- B) Чтение диапазона по индексу дорогое
- C) Индекс идеален
- D) Таблица пуста

<details><summary>Ответ</summary>

**B.** Почти каждая строка в другом блоке.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что в плане значит `filter` на шаге индекса?

- A) Индекс не используется
- B) Ошибка статистики
- C) Строки отсеиваются после обхода, диапазон не сужается
- D) Диапазон сужен

<details><summary>Ответ</summary>

**C.** Сужает только `access`.
→ [Экспертная](expert.ru.md)

</details>
