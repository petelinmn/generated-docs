---
title: "Квиз: планы запросов"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
status: draft
updated: 2026-12-16
---

# Квиз: планы запросов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что значит `IXSCAN`?

- A) Сортировка
- B) Вставка
- C) Обход индекса
- D) Скан коллекции

<details><summary>Ответ</summary>

**C.** Используется индекс.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Хороший признак?

- A) docs в 100 раз больше
- B) `COLLSCAN`
- C) есть `SORT`
- D) keys ≈ docs ≈ returned

<details><summary>Ответ</summary>

**D.** Без лишней работы.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что пишет уровень 2?

- A) Все операции
- B) Только ошибки
- C) Ничего
- D) Только вставки

<details><summary>Ответ</summary>

**A.** Использовать временно.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что показывает `$indexStats`?

- A) Реплики
- B) Использование индексов
- C) Размер диска
- D) Пользователей

<details><summary>Ответ</summary>

**B.** Для чистки.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему 100 документов при индексе по `user`?

- A) Нет `_id`
- B) Из-за сортировки
- C) `city` проверяется после чтения
- D) Индекс сломан

<details><summary>Ответ</summary>

**C.** Нужен составной.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что ускоряет поиск по префиксу строки?

- A) флаг `i`
- B) `$where`
- C) проекция
- D) `^` в regex

<details><summary>Ответ</summary>

**D.** Диапазон по индексу.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где кэш планов?

- A) По форме запроса на сервере
- B) В клиенте
- C) На диске в базе
- D) Не бывает

<details><summary>Ответ</summary>

**A.** Сбрасывается при изменении индексов.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Порог `slowms` по умолчанию?

- A) 0
- B) 100 мс
- C) 1 с
- D) 10 мс

<details><summary>Ответ</summary>

**B.** Настраивается.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что делает оптимизатор при нескольких индексах?

- A) Использует все сразу всегда
- B) Требует hint
- C) Испытывает кандидатов и выбирает
- D) Берёт первый по алфавиту

<details><summary>Ответ</summary>

**C.** И кэширует.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем опасен план на тестовых данных?

- A) Ничем
- B) Удаляет индексы
- C) Ломает explain
- D) Отличается от production

<details><summary>Ответ</summary>

**D.** Распределение другое.
→ [Экспертная](expert.ru.md)

</details>
