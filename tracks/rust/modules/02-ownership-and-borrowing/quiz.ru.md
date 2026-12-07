---
title: "Квиз: 02 · Владение и заимствование"
lang: ru
track: rust
kind: module
doc: quiz
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Квиз: 02 · Владение и заимствование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `let x = 5; let y = x; x + y`:

- A) Паника
- B) 10
- C) Ошибка компиляции
- D) 5

<details><summary>Ответ</summary>

**B.** `i32` — `Copy`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Лучший параметр для чтения строки:

- A) `&String`
- B) `&mut String`
- C) `&str`
- D) `String`

<details><summary>Ответ</summary>

**C.** Принимает и литералы, и `String`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Порядок освобождения `let a; let b;`:

- A) `a`, затем `b`
- B) Одновременно
- C) Не определён
- D) `b`, затем `a`

<details><summary>Ответ</summary>

**D.** Обратный порядку объявления.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Две `&mut` на `v[0]` и `v[1]`:

- A) Не компилируется
- B) Разрешено
- C) Паника
- D) Только в release

<details><summary>Ответ</summary>

**A.** Индексы компилятор не различает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `let r = &v[0]; println!("{r}"); v.push(1);`:

- A) Висячая ссылка
- B) Компилируется
- C) Ошибка заимствования
- D) Паника

<details><summary>Ответ</summary>

**B.** Заимствование кончилось на последнем использовании.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `mem::take(&mut v)` оставляет в `v`:

- A) Старые данные
- B) Ничего, `v` недоступна
- C) Значение по умолчанию
- D) Мусор

<details><summary>Ответ</summary>

**C.** Нужен `Default`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `for x in v` по `Vec<String>`:

- A) Даёт `&String`
- B) Копирует строки
- C) Даёт `&mut String`
- D) Поглощает вектор

<details><summary>Ответ</summary>

**D.** Нужно `&v`, чтобы сохранить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что **не** предотвращает проверка заимствований?

- A) Взаимные блокировки
- B) Использование после освобождения
- C) Двойное освобождение
- D) Гонки данных

<details><summary>Ответ</summary>

**A.** Это не ошибка памяти.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Создать цикл `Rc` и забыть о нём:

- A) Неопределённое поведение
- B) Утечка, но не UB
- C) Ошибка компиляции
- D) Паника

<details><summary>Ответ</summary>

**B.** Утечки безопасны.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `drop(x)` — это:

- A) Прямой вызов деструктора по ссылке
- B) Подсказка сборщику мусора
- C) Функция, забирающая `x` во владение
- D) Ключевое слово

<details><summary>Ответ</summary>

**C.** Метод `Drop::drop` вызвать напрямую нельзя.
→ [Экспертная теория](expert.ru.md)

</details>
