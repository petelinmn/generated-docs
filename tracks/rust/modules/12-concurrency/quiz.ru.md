---
title: "Квиз: 12 · Многопоточность"
lang: ru
track: rust
kind: module
doc: quiz
slug: 12-concurrency
part: 2
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Квиз: 12 · Многопоточность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что происходит со значением после `tx.send(v)`?

- A) Заимствуется
- B) Перемещено в канал
- C) Копируется
- D) Остаётся доступным

<details><summary>Ответ</summary>

**B.** Владение передаётся.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Для разделяемого счётчика между `spawn`-потоками нужно:

- A) `Box<T>`
- B) `&mut T`
- C) `Arc<Mutex<T>>`
- D) `Rc<RefCell<T>>`

<details><summary>Ответ</summary>

**C.** Владение и блокировка.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `rx.iter()` не завершается. Вероятная причина:

- A) Канал ограничен
- B) Нет `Mutex`
- C) Не вызван `join`
- D) Жив ещё один `tx`

<details><summary>Ответ</summary>

**D.** Приёмник ждёт новых сообщений.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Что делает `lock()` после паники держателя?

- A) Возвращает `Err` с охранником внутри
- B) Ждёт вечно
- C) Паникует сам
- D) Сбрасывает данные

<details><summary>Ответ</summary>

**A.** Отравление можно обойти.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 В edition 2024 охранник из `if let` освобождается:

- A) Только вручную
- B) До блока `else`
- C) Сразу после сопоставления
- D) В конце функции

<details><summary>Ответ</summary>

**B.** В блоке `then` он ещё жив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `Cell` в двух потоках `scope` по ссылке:

- A) Паника
- B) Работает
- C) Не компилируется
- D) Гонка

<details><summary>Ответ</summary>

**C.** `Cell` не `Sync`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Публикация данных флагом требует:

- A) Двух `Relaxed`
- B) Только `Acquire`
- C) Ничего
- D) `Release` и `Acquire`

<details><summary>Ответ</summary>

**D.** Они создают happens-before.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `MutexGuard` можно переместить в другой поток?

- A) Нет
- B) Да
- C) Только через `Arc`
- D) Только в `scope`

<details><summary>Ответ</summary>

**A.** Он не `Send`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `compare_exchange` при несовпадении возвращает:

- A) Паникует
- B) `Err` с текущим значением
- C) `Ok` со старым
- D) `None`

<details><summary>Ответ</summary>

**B.** Значение не меняется.
→ [Экспертная теория](expert.ru.md)

</details>
