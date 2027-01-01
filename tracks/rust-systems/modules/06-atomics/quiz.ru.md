---
title: "Квиз: 06 · Атомики"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# Квиз: 06 · Атомики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему `n.store(n.load() + 1)` теряет прибавления?

- A) `store` медленный
- B) между чтением и записью успевает другой поток
- C) не хватает памяти
- D) нужен `SeqCst`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Какая операция прибавляет неделимо?

- A) `swap`
- B) `fetch_add`
- C) `load`
- D) `store`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Поток положил данные и поднял флаг. Какие порядки нужны?

- A) `Relaxed` у обоих
- B) `Release` на записи, `Acquire` на чтении
- C) `Acquire` на записи, `Release` на чтении
- D) любые

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Хватит ли `Relaxed` счётчику посещений, который печатают в конце?

<details>
<summary>Ответ</summary>


Да: он ничего не сообщает о других данных. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Нужно менять остаток и сумму вместе. Что взять?

- A) два атомика
- B) `Mutex`
- C) `Cell`
- D) `SeqCst`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что вернёт `compare_exchange(5, 4, …)`, если там 3?

- A) `Ok(3)`
- B) `Err(3)`, ничего не записав
- C) запишет 4
- D) паника

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему замок ждёт через `load`, а не повторяя `swap`?

<details>
<summary>Ответ</summary>


`swap` — запись: она перегоняет строку кэша между ядрами и мешает владельцу. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Зачем `park` в круге?

- A) ради скорости
- B) поток может проснуться без причины
- C) требует компилятор
- D) для `Drop`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Какой порядок у освобождения замка?

- A) `Relaxed`
- B) `Acquire`
- C) `Release`
- D) не важен

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Каждый поднимает свой флаг и смотрит на чужой. Почему мало `Release`/`Acquire`?

<details>
<summary>Ответ</summary>


Оба могут прочитать раньше, чем их запись видна другому. Нужен единый порядок, `SeqCst`. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Ошибка в порядке не видна на Intel. Почему опасна?

- A) не опасна
- B) переставляет и компилятор, а ARM — ещё и процессор
- C) Intel медленнее
- D) из-за Miri

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Чем `loom` сильнее обычного теста с потоками?

<details>
<summary>Ответ</summary>


Перебирает все допустимые порядки, а не тот, что случился. → [Экспертная теория](expert.ru.md)


</details>
