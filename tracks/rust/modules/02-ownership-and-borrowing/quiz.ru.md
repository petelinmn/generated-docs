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
updated: 2026-12-08
---

# Квиз: 02 · Владение и заимствование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `let a = vec![1]; let b = a; a.len();`:

- A) Паника
- B) Ошибка компиляции
- C) 1
- D) 0

<details><summary>Ответ</summary>

**B.** `a` перемещён.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `let x = 5; let y = x; x + y`:

- A) 5
- B) Паника
- C) 10
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**C.** `i32` — `Copy`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Лучший параметр для чтения строки:

- A) `String`
- B) `&String`
- C) `&mut String`
- D) `&str`

<details><summary>Ответ</summary>

**D.** Принимает и литералы, и `String`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Порядок освобождения `let a; let b;`:

- A) `b`, затем `a`
- B) `a`, затем `b`
- C) Одновременно
- D) Не определён

<details><summary>Ответ</summary>

**A.** Обратный порядку объявления.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Две `&mut` на `v[0]` и `v[1]`:

- A) Только в release
- B) Не компилируется
- C) Разрешено
- D) Паника

<details><summary>Ответ</summary>

**B.** Индексы компилятор не различает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `let r = &v[0]; println!("{r}"); v.push(1);`:

- A) Паника
- B) Висячая ссылка
- C) Компилируется
- D) Ошибка заимствования

<details><summary>Ответ</summary>

**C.** Заимствование кончилось на последнем использовании.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `mem::take(&mut v)` оставляет в `v`:

- A) Мусор
- B) Старые данные
- C) Ничего, `v` недоступна
- D) Значение по умолчанию

<details><summary>Ответ</summary>

**D.** Нужен `Default`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `for x in v` по `Vec<String>`:

- A) Поглощает вектор
- B) Даёт `&String`
- C) Копирует строки
- D) Даёт `&mut String`

<details><summary>Ответ</summary>

**A.** Нужно `&v`, чтобы сохранить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что **не** предотвращает проверка заимствований?

- A) Гонки данных
- B) Взаимные блокировки
- C) Использование после освобождения
- D) Двойное освобождение

<details><summary>Ответ</summary>

**B.** Это не ошибка памяти.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Создать цикл `Rc` и забыть о нём:

- A) Паника
- B) Неопределённое поведение
- C) Утечка, но не UB
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**C.** Утечки безопасны.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `drop(x)` — это:

- A) Ключевое слово
- B) Прямой вызов деструктора по ссылке
- C) Подсказка сборщику мусора
- D) Функция, забирающая `x` во владение

<details><summary>Ответ</summary>

**D.** Метод `Drop::drop` вызвать напрямую нельзя.
→ [Экспертная теория](expert.ru.md)

</details>
