---
title: "Квиз: 11 · Умные указатели"
lang: ru
track: rust
kind: module
doc: quiz
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Квиз: 11 · Умные указатели

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 После двух `Rc::clone` счётчик равен:

- A) 0
- B) 3
- C) 2
- D) 1

<details><summary>Ответ</summary>

**B.** Исходный плюс два.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `borrow()` при активном `borrow_mut()`:

- A) Не компилируется
- B) Возвращает копию
- C) Паникует
- D) Ждёт

<details><summary>Ответ</summary>

**C.** Проверка во время выполнения.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Два `Rc` ссылаются друг на друга:

- A) Освобождается в конце `main`
- B) Паника
- C) Ошибка компиляции
- D) Память не освобождается

<details><summary>Ответ</summary>

**D.** Счётчики не доходят до нуля.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `Rc` в `thread::spawn`:

- A) Не компилируется
- B) Гонка данных
- C) Паника
- D) Работает

<details><summary>Ответ</summary>

**A.** `Rc` не `Send`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `let _ = Guard;` освобождает значение:

- A) Никогда
- B) Сразу
- C) В конце блока
- D) В конце программы

<details><summary>Ответ</summary>

**B.** `_` не связывает значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `Rc::make_mut` при двух владельцах:

- A) Меняет у обоих
- B) Возвращает `None`
- C) Клонирует значение
- D) Паникует

<details><summary>Ответ</summary>

**C.** Копирование при записи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Размер `Box<dyn Debug>` на 64-битной системе:

- A) 8
- B) 24
- C) 0
- D) 16

<details><summary>Ответ</summary>

**D.** Адрес и таблица методов.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что `Arc<RefCell<T>>` даёт между потоками?

- A) Не компилируется при передаче
- B) Безопасное изменение
- C) Блокировку
- D) Атомарность

<details><summary>Ответ</summary>

**A.** `RefCell` не `Sync`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Когда инициализируется `LazyLock`?

- A) При каждом обращении
- B) При первом обращении
- C) До `main`
- D) При компиляции

<details><summary>Ответ</summary>

**B.** Один раз и лениво.
→ [Экспертная теория](expert.ru.md)

</details>
