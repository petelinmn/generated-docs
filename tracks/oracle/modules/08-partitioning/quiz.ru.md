---
title: "Квиз: секционирование"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
status: draft
updated: 2026-12-16
---

# Квиз: секционирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое секция?

- A) Схема
- B) Отдельный сегмент части строк таблицы
- C) Копия таблицы
- D) Индекс

<details><summary>Ответ</summary>

**B.** Таблица логически одна.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `INTERVAL`?

- A) Замедляет вставку
- B) Копирует данные
- C) Создаёт новые секции автоматически
- D) Удаляет старые

<details><summary>Ответ</summary>

**C.** По мере прихода значений.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что показывают `Pstart`/`Pstop`?

- A) Время
- B) Число строк
- C) Блокировки
- D) Какие секции читаются

<details><summary>Ответ</summary>

**D.** Отсечение.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какой вид подходит для дат?

- A) Range
- B) Hash
- C) Никакой
- D) Только list

<details><summary>Ответ</summary>

**A.** Диапазоны.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 `TO_CHAR(sold,'YYYY-MM') = …` читает…

- A) две
- B) все секции
- C) одну
- D) ни одной

<details><summary>Ответ</summary>

**B.** Функция над ключом.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 После `DROP PARTITION` без опций глобальный индекс…

- A) удалён
- B) перестроен сам
- C) `UNUSABLE`
- D) `VALID`

<details><summary>Ответ</summary>

**C.** Нужен `UPDATE GLOBAL INDEXES`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Строка с неизвестным значением в list без `DEFAULT`?

- A) Попадёт в первую
- B) Создаст секцию
- C) Пропадёт молча
- D) ORA-14400

<details><summary>Ответ</summary>

**D.** Нет подходящей секции.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает `EXCHANGE`?

- A) Меняет сегменты местами
- B) Копирует строки
- C) Удаляет таблицу
- D) Строит индекс

<details><summary>Ответ</summary>

**A.** Операция над словарём.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что должен включать уникальный локальный индекс?

- A) Ничего
- B) Ключ секционирования
- C) Все столбцы
- D) `ROWID`

<details><summary>Ответ</summary>

**B.** Иначе уникальность не проверить по одной секции.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему для переезда строки нужен `ROW MOVEMENT`?

- A) Нужен откат
- B) Требует DBA
- C) Меняется `ROWID`
- D) Меняется тип

<details><summary>Ответ</summary>

**C.** Физический адрес другой.
→ [Экспертная](expert.ru.md)

</details>
