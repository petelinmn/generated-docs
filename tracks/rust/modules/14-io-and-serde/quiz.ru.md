---
title: "Квиз: 14 · Ввод-вывод и serde"
lang: ru
track: rust
kind: module
doc: quiz
slug: 14-io-and-serde
part: 2
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-07
---

# Квиз: 14 · Ввод-вывод и serde

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Поле `Option<String>` отсутствует в JSON:

- A) Паника
- B) Будет `None`
- C) Ошибка
- D) Пустая строка

<details><summary>Ответ</summary>

**B.** Особое правило для `Option`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `data["missing"]` у `Value` возвращает:

- A) `None`
- B) Ошибку
- C) `Null`
- D) Паника

<details><summary>Ответ</summary>

**C.** Индексация на чтение не паникует.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Дочерний процесс завершился с кодом 1. `output()?`:

- A) Возвращает `Err`
- B) Паникует
- C) Повторяет запуск
- D) Возвращает `Ok`

<details><summary>Ответ</summary>

**D.** Проверять нужно `status`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `Path::new("reports/a").starts_with("rep")`:

- A) `false`
- B) `true`
- C) Паника
- D) Не компилируется

<details><summary>Ответ</summary>

**A.** Сравниваются компоненты целиком.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что не даст молча проглотить опечатку в конфиге?

- A) `untagged`
- B) `deny_unknown_fields`
- C) `default`
- D) `flatten`

<details><summary>Ответ</summary>

**B.** Лишнее поле станет ошибкой.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `#[serde(tag = "type")]` даёт:

- A) `["Circle",1]`
- B) `{"r":1}`
- C) `{"type":"Circle","r":1}`
- D) `{"Circle":{"r":1}}`

<details><summary>Ответ</summary>

**C.** Внутренняя метка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Поле `&'a str` и строка с `\n` в JSON:

- A) Текст с обратной косой чертой
- B) Копия в куче
- C) Паника
- D) Ошибка разбора

<details><summary>Ответ</summary>

**D.** Нужна память для результата.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что случится с ошибкой записи при drop `BufWriter`?

- A) Теряется
- B) Паника
- C) Возвращается из `main`
- D) Повторяется запись

<details><summary>Ответ</summary>

**A.** Вызывайте `flush` явно.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `serde_json::to_string(&f64::NAN)`:

- A) `0`
- B) `null`
- C) `NaN`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** В JSON нет `NaN`.
→ [Экспертная теория](expert.ru.md)

</details>
