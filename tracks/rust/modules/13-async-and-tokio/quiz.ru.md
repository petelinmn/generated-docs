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
updated: 2026-12-08
---

# Квиз: 13 · Async и Tokio

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Future создан, но `.await` не вызван. Что с его телом?

- A) Выполнится в другом потоке
- B) Не выполнится
- C) Выполнится сразу
- D) Выполнится в конце `main`

<details><summary>Ответ</summary>

**B.** Future ленив.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Два `sleep` по 100 мс в `join!` займут около:

- A) 50 мс
- B) 0 мс
- C) 100 мс
- D) 200 мс

<details><summary>Ответ</summary>

**C.** Ожидания идут одновременно.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что возвращает `handle.await` у `tokio::spawn`?

- A) `T`
- B) `Option<T>`
- C) `()`
- D) `Result<T, JoinError>`

<details><summary>Ответ</summary>

**D.** Задача могла паниковать или быть отменена.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Сработал `timeout`. Что с вложенным future?

- A) Уничтожается
- B) Продолжает в фоне
- C) Приостанавливается до следующего `.await`
- D) Паникует

<details><summary>Ответ</summary>

**A.** Отмена — это drop.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `drop(handle)` для задачи:

- A) `main` ждёт её
- B) Задача продолжает работать
- C) Задача отменяется
- D) Паника

<details><summary>Ответ</summary>

**B.** Для отмены нужен `abort`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Долгое вычисление внутри async-задачи следует:

- A) Выполняться как есть
- B) Получить `.await`
- C) Уйти в `spawn_blocking` или пул потоков
- D) Обернуться в `async`

<details><summary>Ответ</summary>

**C.** Иначе другие задачи ждут.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что хранит канал `watch`?

- A) Все значения
- B) Первое значение
- C) Ничего
- D) Только последнее значение

<details><summary>Ответ</summary>

**D.** Для состояния, а не событий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Future, вернув `Pending` и не сохранив `Waker`:

- A) Может не быть опрошен снова
- B) Опрашивается по таймеру
- C) Паникует
- D) Не компилируется

<details><summary>Ответ</summary>

**A.** Будить обязан он.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `Rc`, живущий через `.await` внутри `tokio::spawn`:

- A) Работает
- B) Ошибка компиляции
- C) Гонка данных
- D) Паника

<details><summary>Ответ</summary>

**B.** Future не `Send`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Буфер `[u8; 1024]`, используемый после `.await`:

- A) Копируется в `static`
- B) Освобождается
- C) Хранится внутри future
- D) Остаётся на стеке потока

<details><summary>Ответ</summary>

**C.** Он часть состояния автомата.
→ [Экспертная теория](expert.ru.md)

</details>
