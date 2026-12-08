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
updated: 2026-12-08
---

# Квиз: 14 · Ввод-вывод и serde

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `fs::write` в существующий файл:

- A) Создаёт копию
- B) Заменяет содержимое
- C) Дописывает
- D) Возвращает ошибку

<details><summary>Ответ</summary>

**B.** Для дозаписи нужен `append`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Поле `Option<String>` отсутствует в JSON:

- A) Пустая строка
- B) Паника
- C) Будет `None`
- D) Ошибка

<details><summary>Ответ</summary>

**C.** Особое правило для `Option`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `data["missing"]` у `Value` возвращает:

- A) Паника
- B) `None`
- C) Ошибку
- D) `Null`

<details><summary>Ответ</summary>

**D.** Индексация на чтение не паникует.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Дочерний процесс завершился с кодом 1. `output()?`:

- A) Возвращает `Ok`
- B) Возвращает `Err`
- C) Паникует
- D) Повторяет запуск

<details><summary>Ответ</summary>

**A.** Проверять нужно `status`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `Path::new("reports/a").starts_with("rep")`:

- A) Не компилируется
- B) `false`
- C) `true`
- D) Паника

<details><summary>Ответ</summary>

**B.** Сравниваются компоненты целиком.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что не даст молча проглотить опечатку в конфиге?

- A) `flatten`
- B) `untagged`
- C) `deny_unknown_fields`
- D) `default`

<details><summary>Ответ</summary>

**C.** Лишнее поле станет ошибкой.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `#[serde(tag = "type")]` даёт:

- A) `{"Circle":{"r":1}}`
- B) `["Circle",1]`
- C) `{"r":1}`
- D) `{"type":"Circle","r":1}`

<details><summary>Ответ</summary>

**D.** Внутренняя метка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Поле `&'a str` и строка с `\n` в JSON:

- A) Ошибка разбора
- B) Текст с обратной косой чертой
- C) Копия в куче
- D) Паника

<details><summary>Ответ</summary>

**A.** Нужна память для результата.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что случится с ошибкой записи при drop `BufWriter`?

- A) Повторяется запись
- B) Теряется
- C) Паника
- D) Возвращается из `main`

<details><summary>Ответ</summary>

**B.** Вызывайте `flush` явно.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `serde_json::to_string(&f64::NAN)`:

- A) Ошибка
- B) `0`
- C) `null`
- D) `NaN`

<details><summary>Ответ</summary>

**C.** В JSON нет `NaN`.
→ [Экспертная теория](expert.ru.md)

</details>
