---
title: "Квиз: type-fest"
lang: ru
track: typescript
kind: library
doc: quiz
slug: type-fest
part: 2
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: type-fest

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Содержит ли type-fest код времени выполнения?

- A) Только в браузере
- B) Нет, только типы
- C) Да, утилиты
- D) Только в Node.js

<details><summary>Ответ</summary>

**B.** Импортируйте через `import type`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `SetOptional<User, "id">`?

- A) Удаляет `id`
- B) Делает `id` обязательным
- C) Делает необязательным только `id`
- D) Делает необязательными все поля

<details><summary>Ответ</summary>

**C.** `Partial` затрагивает все поля.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как проверить равенство типов?

- A) `A == B`
- B) `typeof A === B`
- C) `A extends B`
- D) `IsEqual<A, B>`

<details><summary>Ответ</summary>

**D.** Затем присвойте константу.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт `RequireAtLeastOne`?

- A) Требует хотя бы один из ключей
- B) Удаляет ключи
- C) Делает все ключи обязательными
- D) Объединяет объекты

<details><summary>Ответ</summary>

**A.** Пустой объект не компилируется.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чем `LiteralUnion` лучше `"red" | string`?

- A) Ничем
- B) Сохраняет подсказки литералов
- C) Быстрее
- D) Запрещает другие строки

<details><summary>Ответ</summary>

**B.** Обычное объединение схлопывается в `string`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `Tagged<string, "UserId">`?

- A) Проверяет значение
- B) Добавляет префикс
- C) Номинальный тип, несовместимый с другими метками
- D) Шифрует строку

<details><summary>Ответ</summary>

**C.** Метка только в типе.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `Jsonify<T>` с `Date`?

- A) Оставляет `Date`
- B) Превращает в `number`
- C) Удаляет поле
- D) Превращает в `string`

<details><summary>Ответ</summary>

**D.** Как `JSON.stringify`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что возвращает `Get<Config, "db.port">`?

- A) Тип поля `port` вложенного `db`
- B) Строку `"db.port"`
- C) Значение во время выполнения
- D) `never`

<details><summary>Ответ</summary>

**A.** Тип — на уровне типов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `Jsonify` не заменяет проверку данных?

- A) Он меняет данные
- B) Описывает форму, но не проверяет значения
- C) Он медленный
- D) Он запрещён

<details><summary>Ответ</summary>

**B.** Для проверки — схема.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему важно `import type`?

- A) Включает `strict`
- B) Нужен для `enum`
- C) Не создаёт зависимость в выполнении; обязателен при `verbatimModuleSyntax`
- D) Ускоряет `tsc` вдвое

<details><summary>Ответ</summary>

**C.** Пакет содержит только типы.
→ [Экспертная теория](expert.ru.md)

</details>
