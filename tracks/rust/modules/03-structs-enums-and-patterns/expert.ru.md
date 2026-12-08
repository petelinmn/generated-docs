---
title: "03 · Структуры, перечисления, шаблоны: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 03-structs-enums-and-patterns
part: 1
tags: [rust, struct, enum, pattern-matching, option]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 03 · Структуры, перечисления, шаблоны: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Размер перечислений

```rust
use std::mem::size_of;

enum Message {
    Quit,
    Move { x: i32, y: i32 },
    Write(String),
}

fn main() {
    println!(
        "String {} Message {}",
        size_of::<String>(),
        size_of::<Message>()
    );
    println!(
        "&u8 {} Option<&u8> {}",
        size_of::<&u8>(),
        size_of::<Option<&u8>>()
    );
    println!(
        "u32 {} Option<u32> {}",
        size_of::<u32>(),
        size_of::<Option<u32>>()
    );
}
```

```text
String 24 Message 24
&u8 8 Option<&u8> 8
u32 4 Option<u32> 8
```

Перечисление занимает столько, сколько нужно самому большому варианту, плюс метку, если её некуда спрятать. `Option<&T>` не больше `&T`: недопустимое нулевое значение кодирует `None` (niche optimization). Гарантировано это для ссылок, `Box`, указателей на функции, `NonNull` и `NonZero`-чисел; остальные раскладки не обещаны.

## Дискриминанты

```rust
#[derive(Debug, Clone, Copy)]
enum Status {
    Ok = 200,
    NotFound = 404,
}

impl TryFrom<u16> for Status {
    type Error = u16;

    fn try_from(code: u16) -> Result<Self, u16> {
        match code {
            200 => Ok(Status::Ok),
            404 => Ok(Status::NotFound),
            other => Err(other),
        }
    }
}

fn main() {
    println!("{}", Status::NotFound as u16);
    println!("{:?} {:?}", Status::try_from(200), Status::try_from(500));
}
```

```text
404
Ok(Ok) Err(500)
```

Обратного преобразования из числа язык не даёт: напишите `TryFrom` или используйте крейт с derive-макросом.

## Рекурсивные типы

```rust
enum List {
    Node(i32, Box<List>), // Box gives the recursive variant a known size
    End,
}

fn sum(list: &List) -> i32 {
    match list {
        List::Node(v, next) => v + sum(next),
        List::End => 0,
    }
}

fn main() {
    use List::{End, Node};
    let list = Node(1, Box::new(Node(2, Box::new(End))));
    println!("{}", sum(&list));
}
```

```text
3
```

## Справочник по шаблонам

| Шаблон | Значение |
|---|---|
| `_` | любое значение, без привязки |
| `x` | привязать |
| `1 \| 2` | любой из вариантов |
| `1..=5` | диапазон |
| `..` | остальные поля или элементы |
| `n @ 1..=5` | проверить и привязать |
| `(a, b)`, `S { x, .. }` | разбор составного значения |
| `ref x`, `mut x` | способ привязки |
| `if условие` | дополнительная проверка (guard) |

Ветвь с guard не учитывается при проверке исчерпываемости. Атрибут `#[non_exhaustive]` на публичном `enum` заставляет другие крейты оставлять ветвь `_`, чтобы новые варианты не ломали их код.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем `self` отличается от `&self`?</summary>

Метод забирает значение.

→ [основы](basics.ru.md#структуры-и-методы)

</details>

<details><summary>2. Зачем newtype?</summary>

Отдельный тип без накладных расходов.

→ [основы](basics.ru.md#кортежные-структуры)

</details>

<details><summary>3. Что значит исчерпывающий `match`?</summary>

Все варианты обработаны.

→ [основы](basics.ru.md#перечисления-с-данными)

</details>

<details><summary>4. Чем `Option` лучше `null`?</summary>

Отсутствие видно в типе и требует обработки.

→ [основы](basics.ru.md#option)

</details>

<details><summary>5. Что делает `@`?</summary>

Привязывает значение, прошедшее шаблон.

→ [продвинутая](advanced.ru.md#шаблоны)

</details>

<details><summary>6. `map` против `and_then`?</summary>

`and_then` для функций, возвращающих `Option`.

→ [продвинутая](advanced.ru.md#комбинаторы-option)

</details>

<details><summary>7. Когда `expect` уместен?</summary>

Когда отсутствие — ошибка программы.

→ [продвинутая](advanced.ru.md#unwrap-и-expect)

</details>

<details><summary>8. Почему `Option<&T>` не больше `&T`?</summary>

`None` кодируется нулевым адресом.

→ [эксперт](expert.ru.md#размер-перечислений)

</details>

<details><summary>9. Можно ли `500 as Status`?</summary>

Нет, нужно своё преобразование.

→ [эксперт](expert.ru.md#дискриминанты)

</details>

<details><summary>10. Зачем `Box` в рекурсивном типе?</summary>

Чтобы размер был конечным.

→ [эксперт](expert.ru.md#рекурсивные-типы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [Структуры и методы в Go](../../../golang/modules/03-functions-structs-methods/overview.ru.md)

## Источники

- [The Book: structs](https://doc.rust-lang.org/book/ch05-00-structs.html)
- [The Book: enums and pattern matching](https://doc.rust-lang.org/book/ch06-00-enums.html)
- [Reference: patterns](https://doc.rust-lang.org/reference/patterns.html)
- [std::option](https://doc.rust-lang.org/std/option/)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [Reference: non_exhaustive](https://doc.rust-lang.org/reference/attributes/type_system.html#the-non_exhaustive-attribute)
