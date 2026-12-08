---
title: "02 · Владение и заимствование: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 02 · Владение и заимствование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Сводка правил

| Действие | Что происходит с источником |
|---|---|
| `let b = a;` (не `Copy`) | перемещён |
| `let b = a;` (`Copy`) | остаётся |
| `&a` | заимствован разделяемо: читать можно, менять нельзя |
| `&mut a` | заимствован исключительно: доступен только через ссылку |
| `a.clone()` | остаётся, создана копия |
| возврат из функции | перемещение вызывающему |

Разделяемая ссылка `&T` — это `Copy`, а `&mut T` перемещается. «Изменяемая» ссылка точнее называется исключительной: некоторые типы позволяют менять данные и через `&T` (внутренняя изменяемость: `Cell`, `RefCell`, `Mutex`).

## Повторное и двухфазное заимствование

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    v.push(v.len()); // allowed: len() finishes before the mutable borrow is used
    println!("{v:?}");

    let mut n = 5;
    let r = &mut n;
    let again = &mut *r; // a reborrow: r is frozen while `again` is used
    *again += 1;
    *r += 1;
    println!("{n}");
}
```

```text
[1, 2, 3, 3]
7
```

Передавая `&mut` в функцию, компилятор перезаимствует её, поэтому исходная ссылка остаётся доступной после вызова.

## Что гарантирует модель

- Нет обращения к освобождённой памяти и двойного освобождения в безопасном коде.
- Нет гонок данных: исключительный доступ и разделяемый не совмещаются.
- **Не** гарантируется отсутствие утечек: `mem::forget`, циклы `Rc` и `Box::leak` безопасны.
- **Не** гарантируется отсутствие взаимных блокировок и логических ошибок.
- Порядок освобождения: переменные — в обратном порядке объявления, поля структуры — в порядке объявления.
- `drop(value)` — обычная функция, принимающая значение во владение.
- Тип не может быть одновременно `Copy` и `Drop`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что делает присваивание `String`?</summary>

Перемещает владение.

→ [основы](basics.ru.md#перемещение-и-копирование)

</details>

<details><summary>2. Когда значение освобождается?</summary>

Когда владелец выходит из области видимости.

→ [основы](basics.ru.md#освобождение)

</details>

<details><summary>3. Сколько может быть `&mut`?</summary>

Одна, и без `&` одновременно.

→ [основы](basics.ru.md#правила-ссылок)

</details>

<details><summary>4. Почему нельзя `push`, держа ссылку на элемент?</summary>

Вектор может переехать.

→ [основы](basics.ru.md#правила-ссылок)

</details>

<details><summary>5. Что хранит срез?</summary>

Адрес и длину.

→ [основы](basics.ru.md#срезы)

</details>

<details><summary>6. Как получить две `&mut` на части массива?</summary>

`split_at_mut`.

→ [продвинутая](advanced.ru.md#две-части-одного-значения)

</details>

<details><summary>7. Что делает `Option::take`?</summary>

Забирает значение, оставляя `None`.

→ [продвинутая](advanced.ru.md#забрать-значение-из-ссылки)

</details>

<details><summary>8. Можно ли использовать структуру после перемещения поля?</summary>

Остальные поля — да, целиком — нет.

→ [продвинутая](advanced.ru.md#частичное-перемещение)

</details>

<details><summary>9. Является ли `&mut T` `Copy`?</summary>

Нет.

→ [эксперт](expert.ru.md#сводка-правил)

</details>

<details><summary>10. Гарантирует ли Rust отсутствие утечек?</summary>

Нет.

→ [эксперт](expert.ru.md#что-гарантирует-модель)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы и Cargo](../../modules/01-basics-and-cargo/overview.ru.md)
- [Срезы и общая память в Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md)
- [Память и GC в .NET](../../../csharp/modules/12-memory-and-gc/overview.ru.md)

## Источники

- [The Book: ownership](https://doc.rust-lang.org/book/ch04-00-understanding-ownership.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
- [std::marker::Copy](https://doc.rust-lang.org/std/marker/trait.Copy.html)
- [std::mem](https://doc.rust-lang.org/std/mem/index.html)
- [slice::split_at_mut](https://doc.rust-lang.org/std/primitive.slice.html#method.split_at_mut)
- [Rustonomicon: references](https://doc.rust-lang.org/nomicon/references.html)
