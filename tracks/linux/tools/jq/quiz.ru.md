---
title: "Квиз: jq"
lang: ru
track: linux
kind: library
doc: quiz
slug: jq
part: 1
tags: [jq, json, data-processing]
versions: "jq (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Квиз: jq

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выведет `jq '.shop'` для `{"shop":"demo"}`?

- A) `null`
- B) `"demo"`
- C) `demo`
- D) `{"shop":"demo"}`

<details><summary>Ответ</summary>

**B.** Без `-r` строки в кавычках.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как получить длину массива?

- A) `.size`
- B) `len`
- C) `length`
- D) `count()`

<details><summary>Ответ</summary>

**C.** `.orders | length`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `|`?

- A) Логическое «или»
- B) Конкатенация строк
- C) Объединение массивов
- D) Передаёт результат следующему фильтру

<details><summary>Ответ</summary>

**D.** «Или» — `or`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `.orders[-1]` — это:

- A) Последний элемент
- B) Ошибка
- C) Первый
- D) Все, кроме первого

<details><summary>Ответ</summary>

**A.** Отрицательные индексы считаются с конца.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что вернёт `false // "d"`?

- A) Ошибку
- B) `"d"`
- C) `false`
- D) `null`

<details><summary>Ответ</summary>

**B.** `//` заменяет и `false`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как передать число из переменной?

- A) `"$N"` в программе
- B) `--num`
- C) `--argjson n "$N"`
- D) `--arg n "$N"`

<details><summary>Ответ</summary>

**C.** `--arg` дал бы строку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `-s`?

- A) Сортировать ключи
- B) Тихий режим
- C) Строки без кавычек
- D) Собрать все входы в один массив

<details><summary>Ответ</summary>

**D.** Ключи сортирует `-S`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `-e`?

- A) Код возврата зависит от результата
- B) Выполняет выражение из файла
- C) Экранирует
- D) Подавляет ошибки

<details><summary>Ответ</summary>

**A.** Для `false` и `null` код 1.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `.id + 0` меняет большое целое?

- A) Из-за локали
- B) Арифметика идёт в двойной точности
- C) Это ошибка парсера
- D) `+` — конкатенация

<details><summary>Ответ</summary>

**B.** Идентификаторы храните строками.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как посчитать по большому потоку без загрузки в память?

- A) `group_by`
- B) `sort_by`
- C) `reduce inputs` с `-n`
- D) `-s` и `add`

<details><summary>Ответ</summary>

**C.** `-s` читает всё.
→ [Экспертная теория](expert.ru.md)

</details>
