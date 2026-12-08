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
updated: 2026-12-08
---

# Квиз: 11 · Умные указатели

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кто владеет значением в `Box`?

- A) Никто
- B) Сам `Box`
- C) Все, у кого есть ссылка
- D) Сборщик мусора

<details><summary>Ответ</summary>

**B.** Один владелец.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 После двух `Rc::clone` счётчик равен:

- A) 1
- B) 0
- C) 3
- D) 2

<details><summary>Ответ</summary>

**C.** Исходный плюс два.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `borrow()` при активном `borrow_mut()`:

- A) Ждёт
- B) Не компилируется
- C) Возвращает копию
- D) Паникует

<details><summary>Ответ</summary>

**D.** Проверка во время выполнения.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Два `Rc` ссылаются друг на друга:

- A) Память не освобождается
- B) Освобождается в конце `main`
- C) Паника
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Счётчики не доходят до нуля.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `Rc` в `thread::spawn`:

- A) Работает
- B) Не компилируется
- C) Гонка данных
- D) Паника

<details><summary>Ответ</summary>

**B.** `Rc` не `Send`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `let _ = Guard;` освобождает значение:

- A) В конце программы
- B) Никогда
- C) Сразу
- D) В конце блока

<details><summary>Ответ</summary>

**C.** `_` не связывает значение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `Rc::make_mut` при двух владельцах:

- A) Паникует
- B) Меняет у обоих
- C) Возвращает `None`
- D) Клонирует значение

<details><summary>Ответ</summary>

**D.** Копирование при записи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Размер `Box<dyn Debug>` на 64-битной системе:

- A) 16
- B) 8
- C) 24
- D) 0

<details><summary>Ответ</summary>

**A.** Адрес и таблица методов.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что `Arc<RefCell<T>>` даёт между потоками?

- A) Атомарность
- B) Не компилируется при передаче
- C) Безопасное изменение
- D) Блокировку

<details><summary>Ответ</summary>

**B.** `RefCell` не `Sync`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Когда инициализируется `LazyLock`?

- A) При компиляции
- B) При каждом обращении
- C) При первом обращении
- D) До `main`

<details><summary>Ответ</summary>

**C.** Один раз и лениво.
→ [Экспертная теория](expert.ru.md)

</details>
