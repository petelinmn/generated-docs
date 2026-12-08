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
updated: 2026-12-08
---

# Квиз: 12 · Многопоточность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему `thread::spawn(|| println!("{v:?}"))` не компилируется для локального `v`?

- A) Нужен `async`
- B) Поток может пережить `v`
- C) `Vec` не `Send`
- D) `println!` запрещён в потоке

<details><summary>Ответ</summary>

**B.** Нужен `move` или `scope`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что происходит со значением после `tx.send(v)`?

- A) Остаётся доступным
- B) Заимствуется
- C) Перемещено в канал
- D) Копируется

<details><summary>Ответ</summary>

**C.** Владение передаётся.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Для разделяемого счётчика между `spawn`-потоками нужно:

- A) `Rc<RefCell<T>>`
- B) `Box<T>`
- C) `&mut T`
- D) `Arc<Mutex<T>>`

<details><summary>Ответ</summary>

**D.** Владение и блокировка.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `rx.iter()` не завершается. Вероятная причина:

- A) Жив ещё один `tx`
- B) Канал ограничен
- C) Нет `Mutex`
- D) Не вызван `join`

<details><summary>Ответ</summary>

**A.** Приёмник ждёт новых сообщений.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что делает `lock()` после паники держателя?

- A) Сбрасывает данные
- B) Возвращает `Err` с охранником внутри
- C) Ждёт вечно
- D) Паникует сам

<details><summary>Ответ</summary>

**B.** Отравление можно обойти.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 В edition 2024 охранник из `if let` освобождается:

- A) В конце функции
- B) Только вручную
- C) До блока `else`
- D) Сразу после сопоставления

<details><summary>Ответ</summary>

**C.** В блоке `then` он ещё жив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `Cell` в двух потоках `scope` по ссылке:

- A) Гонка
- B) Паника
- C) Работает
- D) Не компилируется

<details><summary>Ответ</summary>

**D.** `Cell` не `Sync`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Публикация данных флагом требует:

- A) `Release` и `Acquire`
- B) Двух `Relaxed`
- C) Только `Acquire`
- D) Ничего

<details><summary>Ответ</summary>

**A.** Они создают happens-before.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `MutexGuard` можно переместить в другой поток?

- A) Только в `scope`
- B) Нет
- C) Да
- D) Только через `Arc`

<details><summary>Ответ</summary>

**B.** Он не `Send`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `compare_exchange` при несовпадении возвращает:

- A) `None`
- B) Паникует
- C) `Err` с текущим значением
- D) `Ok` со старым

<details><summary>Ответ</summary>

**C.** Значение не меняется.
→ [Экспертная теория](expert.ru.md)

</details>
