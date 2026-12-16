---
title: "Квиз: aggregation pipeline"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
status: draft
updated: 2026-12-16
---

# Квиз: aggregation pipeline

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая стадия фильтрует?

- A) `$group`
- B) `$project`
- C) `$unwind`
- D) `$match`

<details><summary>Ответ</summary>

**D.** Как WHERE.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `$group`?

- A) Агрегирует по ключу
- B) Сортирует
- C) Соединяет
- D) Удаляет

<details><summary>Ответ</summary>

**A.** Ключ — `_id`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает `$unwind`?

- A) Считает
- B) Разворачивает массив
- C) Сворачивает документы
- D) Создаёт индекс

<details><summary>Ответ</summary>

**B.** Документ на элемент.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Аналог `$lookup`?

- A) CROSS JOIN
- B) INSERT
- C) LEFT JOIN
- D) UNION

<details><summary>Ответ</summary>

**C.** Несовпавшие остаются с пустым массивом.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Куда ставить `$match`?

- A) В конец всегда
- B) После `$facet`
- C) Не важно
- D) Раньше

<details><summary>Ответ</summary>

**D.** Меньше работы и индекс.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что стало с документом 4 после `$unwind`?

- A) Исчез
- B) Остался с null
- C) Ошибка
- D) Удвоился

<details><summary>Ответ</summary>

**A.** Пустой массив.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что пишет `$merge`?

- A) Ничего
- B) Результат в коллекцию
- C) Лог
- D) Индекс

<details><summary>Ответ</summary>

**B.** Инкрементально.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `$setWindowFields`?

- A) Шардирование
- B) TTL
- C) Оконные функции
- D) Окна в UI

<details><summary>Ответ</summary>

**C.** Накопительные суммы.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Лимит размера результата `$facet`?

- A) 100 ГиБ
- B) Без лимита
- C) 1 МиБ
- D) 16 МиБ на документ

<details><summary>Ответ</summary>

**D.** Это один документ.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему индекс может не использоваться для `$sort` после `$group`?

- A) Документы уже новые
- B) Индексы запрещены
- C) Нужен hint всегда
- D) Только `$out`

<details><summary>Ответ</summary>

**A.** Индекс относится к исходным.
→ [Экспертная](expert.ru.md)

</details>
