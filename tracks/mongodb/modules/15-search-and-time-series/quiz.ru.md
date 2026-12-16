---
title: "Квиз: поиск и временные ряды"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
status: draft
updated: 2026-12-16
---

# Квиз: поиск и временные ряды

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что обязательно для time series?

- A) `expireAfterSeconds`
- B) `_id` вручную
- C) `timeField`
- D) `metaField`

<details><summary>Ответ</summary>

**C.** Время измерения.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что объединяют в корзины?

- A) Все коллекции
- B) Индексы
- C) Пользователей
- D) Точки одного источника за период

<details><summary>Ответ</summary>

**D.** И сжимают.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какой индекс для `$text`?

- A) text
- B) hashed
- C) TTL
- D) 2dsphere

<details><summary>Ответ</summary>

**A.** Один на коллекцию.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как исключить слово в `$search`?

- A) `~`
- B) `-слово`
- C) `!слово`
- D) `not:`

<details><summary>Ответ</summary>

**B.** Минус.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает `weights`?

- A) Задаёт TTL
- B) Шардирует
- C) Меняет значимость полей
- D) Ускоряет запись

<details><summary>Ответ</summary>

**C.** Заголовок важнее.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как искать фразу?

- A) Через `+`
- B) Regex всегда
- C) Нельзя
- D) В кавычках

<details><summary>Ответ</summary>

**D.** `"replica sets"`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где работает `$vectorSearch`?

- A) Где есть mongot (Atlas)
- B) В любом mongod
- C) Только в mongosh
- D) В драйвере

<details><summary>Ответ</summary>

**A.** Отдельный процесс.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему высокая кардинальность `metaField` плоха?

- A) Нет TTL
- B) Много мелких корзин
- C) Ошибка вставки
- D) Нет индексов

<details><summary>Ответ</summary>

**B.** Теряется сжатие.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Где может стоять `$text` в конвейере?

- A) После `$group`
- B) Только в конце
- C) В первой стадии `$match`
- D) Где угодно

<details><summary>Ответ</summary>

**C.** Ограничение сервера.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что не умеет встроенный text-поиск?

- A) Фразы
- B) Веса
- C) Исключения
- D) Опечатки и автодополнение

<details><summary>Ответ</summary>

**D.** Это Atlas Search.
→ [Экспертная](expert.ru.md)

</details>
