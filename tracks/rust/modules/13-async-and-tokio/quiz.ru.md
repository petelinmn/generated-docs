---
title: "Квиз: 13 · Async и Tokio"
lang: ru
track: rust
kind: module
doc: quiz
slug: 13-async-and-tokio
part: 2
tags: [rust, async-await, tokio, cancellation]
versions: "Rust 1.100; edition 2024; tokio 1.54"
status: draft
updated: 2026-12-07
---

# Квиз: 13 · Async и Tokio

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Два `sleep` по 100 мс в `join!` займут около:

- A) 0 мс
- B) 100 мс
- C) 200 мс
- D) 50 мс

<details><summary>Ответ</summary>

**B.** Ожидания идут одновременно.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что возвращает `handle.await` у `tokio::spawn`?

- A) `Option<T>`
- B) `()`
- C) `Result<T, JoinError>`
- D) `T`

<details><summary>Ответ</summary>

**C.** Задача могла паниковать или быть отменена.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Сработал `timeout`. Что с вложенным future?

- A) Продолжает в фоне
- B) Приостанавливается до следующего `.await`
- C) Паникует
- D) Уничтожается

<details><summary>Ответ</summary>

**D.** Отмена — это drop.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `drop(handle)` для задачи:

- A) Задача продолжает работать
- B) Задача отменяется
- C) Паника
- D) `main` ждёт её

<details><summary>Ответ</summary>

**A.** Для отмены нужен `abort`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Долгое вычисление внутри async-задачи следует:

- A) Получить `.await`
- B) Уйти в `spawn_blocking` или пул потоков
- C) Обернуться в `async`
- D) Выполняться как есть

<details><summary>Ответ</summary>

**B.** Иначе другие задачи ждут.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что хранит канал `watch`?

- A) Первое значение
- B) Ничего
- C) Только последнее значение
- D) Все значения

<details><summary>Ответ</summary>

**C.** Для состояния, а не событий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Future, вернув `Pending` и не сохранив `Waker`:

- A) Опрашивается по таймеру
- B) Паникует
- C) Не компилируется
- D) Может не быть опрошен снова

<details><summary>Ответ</summary>

**D.** Будить обязан он.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `Rc`, живущий через `.await` внутри `tokio::spawn`:

- A) Ошибка компиляции
- B) Гонка данных
- C) Паника
- D) Работает

<details><summary>Ответ</summary>

**A.** Future не `Send`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Буфер `[u8; 1024]`, используемый после `.await`:

- A) Освобождается
- B) Хранится внутри future
- C) Остаётся на стеке потока
- D) Копируется в `static`

<details><summary>Ответ</summary>

**B.** Он часть состояния автомата.
→ [Экспертная теория](expert.ru.md)

</details>
