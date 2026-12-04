---
title: "Квиз: Commander"
lang: ru
track: javascript
kind: library
doc: quiz
slug: commander
part: 2
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: Commander

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как разобрать только массив аргументов, без `node` и скрипта?

- A) Невозможно
- B) `parse(argv, { from: "user" })`
- C) `parse(argv)`
- D) `parseArgs(argv)`

<details><summary>Ответ</summary>

**B.** По умолчанию ждут полный `process.argv`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чему равно `opts().color` для `.option("--no-color")` без флага?

- A) `undefined`
- B) Ошибка
- C) `true`
- D) `false`

<details><summary>Ответ</summary>

**C.** Флаг `--no-color` делает её `false`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем `<x>` отличается от `[x]` в `argument`?

- A) Ничем
- B) `<x>` — число
- C) `[x]` — массив
- D) `<x>` обязателен, `[x]` нет

<details><summary>Ответ</summary>

**D.** Для остатка — `<x...>` / `[x...]`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой код выхода при неизвестной опции?

- A) `1`
- B) `0`
- C) `2`
- D) Зависит от ОС

<details><summary>Ответ</summary>

**A.** Команда сообщает `commander.unknownOption`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как проверить значение опции собственным правилом?

- A) `try` вокруг `parse`
- B) Парсер, бросающий `InvalidArgumentError`
- C) `validate()`
- D) `catch`

<details><summary>Ответ</summary>

**B.** Ошибка превращается в сообщение пользователю.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что приоритетнее: переменная окружения `env()` или флаг?

- A) Умолчание
- B) Что объявлено позже
- C) Флаг
- D) Окружение

<details><summary>Ответ</summary>

**C.** Порядок: флаг → окружение → умолчание.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что нужно для `async`-действия?

- A) `parse`
- B) `await` внутри `parse`
- C) Ничего
- D) `parseAsync`

<details><summary>Ответ</summary>

**D.** Иначе ошибка останется необработанной.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как собрать повторяющиеся `-c a -c b` в массив?

- A) Парсер `(v, prev) => prev.concat(v)` и значение `[]`
- B) `.array()`
- C) Нельзя
- D) `allowExcessArguments`

<details><summary>Ответ</summary>

**A.** Начальное значение — пустой массив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что делает `exitOverride()`?

- A) Запрещает `--help`
- B) Выбрасывает `CommanderError` вместо выхода
- C) Отключает ошибки
- D) Меняет код выхода на 0

<details><summary>Ответ</summary>

**B.** Удобно для тестов.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему подкоманда не видит опцию родителя в `opts()`?

- A) Нужен `async`
- B) Опции не наследуются никогда
- C) `opts()` — только свои; нужен `optsWithGlobals()`
- D) Это баг

<details><summary>Ответ</summary>

**C.** Родительские опции доступны через `optsWithGlobals()`.
→ [Экспертная теория](expert.ru.md)

</details>
