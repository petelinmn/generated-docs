---
title: "Квиз: индексы"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
status: draft
updated: 2026-12-16
---

# Квиз: индексы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что значит `COLLSCAN`?

- A) Читаются все документы
- B) Используется индекс
- C) Коллекция заблокирована
- D) Нет данных

<details><summary>Ответ</summary>

**A.** Индекса нет.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Правило ESR начинается с…

- A) Проекции
- B) Равенства
- C) Диапазона
- D) Сортировки

<details><summary>Ответ</summary>

**B.** Затем сортировка и диапазон.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что такое multikey?

- A) Два индекса
- B) Составной ключ `_id`
- C) Индекс по массиву
- D) Два ключа шардирования

<details><summary>Ответ</summary>

**C.** По записи на элемент.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что удаляет TTL?

- A) Старые индексы
- B) Коллекции
- C) Дубли
- D) Просроченные документы

<details><summary>Ответ</summary>

**D.** По полю-дате.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Покрывающий запрос показывает…

- A) `totalDocsExamined: 0`
- B) `COLLSCAN`
- C) `SORT`
- D) `keys 0`

<details><summary>Ответ</summary>

**A.** Документы не читаются.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Когда используется partial-индекс?

- A) Никогда без sort
- B) Запрос входит в его условие
- C) Всегда
- D) Только с `hint`

<details><summary>Ответ</summary>

**B.** Иначе можно пропустить документы.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему в ERS есть `SORT`?

- A) Ошибка hint
- B) Из-за проекции
- C) После диапазона порядок user не сохраняется
- D) Нет индекса

<details><summary>Ответ</summary>

**C.** Нужно ESR.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что даёт collation strength 2 с unique?

- A) Шифрование
- B) TTL
- C) Сортировку по длине
- D) Уникальность без учёта регистра

<details><summary>Ответ</summary>

**D.** Регистр не различается.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Поможет ли `{a:1,b:1}` сортировке `{a:1,b:-1}`?

- A) Нет без отдельной сортировки
- B) Да
- C) Только с hint
- D) Только unique

<details><summary>Ответ</summary>

**A.** Направления важны.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Два массива в одном составном индексе?

- A) Только partial
- B) Нельзя для одного документа
- C) Можно всегда
- D) Только hashed

<details><summary>Ответ</summary>

**B.** Ограничение multikey.
→ [Экспертная](expert.ru.md)

</details>
