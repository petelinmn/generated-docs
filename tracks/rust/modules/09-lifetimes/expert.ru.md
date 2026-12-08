---
title: "09 · Времена жизни: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 09 · Времена жизни: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Несколько параметров

```rust
struct Context<'s>(&'s str);

struct Reader<'c, 's: 'c> {
    context: &'c Context<'s>, // 's outlives 'c
}

impl<'c, 's> Reader<'c, 's> {
    fn text(&self) -> &'s str {
        self.context.0
    }
}

fn main() {
    let source = String::from("source");
    let text;
    {
        let context = Context(&source);
        let reader = Reader { context: &context };
        text = reader.text(); // outlives both `context` and `reader`
    }
    println!("{text}");
}
```

```text
source
```

`'s: 'c` читается «`'s` переживает `'c`».

## Вариантность

Более долгую ссылку можно использовать там, где нужна короткая: `&'a T` ковариантна по `'a`. Но `&mut T` инвариантна по `T`:

```rust
fn add<'a>(list: &mut Vec<&'a str>, item: &'a str) {
    list.push(item);
}

fn main() {
    let mut list: Vec<&'static str> = vec!["forever"];
    {
        let short = String::from("temporary");
        add(&mut list, &short);
    }
    println!("{list:?}");
}
```

```text
error[E0597]: `short` does not live long enough
  --> main.rs:9:24
   |
 6 |     let mut list: Vec<&'static str> = vec!["forever"];
   |                   ----------------- type annotation requires that `short` is borrowed for `'static`
 7 |     {
 8 |         let short = String::from("temporary");
   |             ----- binding `short` declared here
 9 |         add(&mut list, &short);
   |                        ^^^^^^ borrowed value does not live long enough
10 |     }
   |     - `short` dropped here while still borrowed
```

Иначе в список вечных строк можно было бы положить временную.

| Тип | По параметру |
|---|---|
| `&'a T` | ковариантен по `'a` и `T` |
| `&'a mut T` | ковариантен по `'a`, инвариантен по `T` |
| `Box<T>`, `Vec<T>` | ковариантны |
| `Cell<T>`, `*mut T` | инвариантны |
| `fn(T)` | контравариантен по аргументу |

> ⚠️ Проверить: 

## Границы высшего порядка

```rust
// `for<'x>`: the closure must work with a borrow of any lifetime.
fn apply<F>(f: F) -> usize
where
    F: for<'x> Fn(&'x str) -> &'x str,
{
    let local = String::from("  padded  ");
    f(&local).len()
}

fn trim(s: &str) -> &str {
    s.trim()
}

fn main() {
    println!("{}", apply(trim));
}
```

```text
6
```

Обычно `for<>` пишется неявно: `Fn(&str) -> &str` означает то же самое.

## Когда проверка не справляется

- Самоссылающуюся структуру (поле ссылается на другое поле той же структуры) обычными ссылками не выразить: используют индексы, `Rc` или `Pin` с `unsafe`.
- Некоторые корректные программы отвергаются, например условный возврат заимствования из `&mut` с последующим повторным использованием.
- Графы и деревья с обратными ссылками обычно строят на индексах в `Vec` или на `Rc`/`Weak`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Продлевает ли аннотация жизнь значения?</summary>

Нет, только описывает связи.

→ [основы](basics.ru.md#откуда-берётся-вопрос)

</details>

<details><summary>2. Что значит один `'a` у двух аргументов?</summary>

Результат ограничен более коротким.

→ [основы](basics.ru.md#аннотация)

</details>

<details><summary>3. Когда результату достаётся время жизни `self`?</summary>

Когда есть `&self` и аннотация опущена.

→ [основы](basics.ru.md#опускание)

</details>

<details><summary>4. Зачем писать `&'a str` в методе парсера?</summary>

Не держать заимствование самого парсера.

→ [продвинутая](advanced.ru.md#структуры-со-ссылками)

</details>

<details><summary>5. `T: 'static` значит, что значение вечно?</summary>

Нет, что в нём нет коротких ссылок.

→ [продвинутая](advanced.ru.md#static)

</details>

<details><summary>6. Почему `thread::spawn` требует `'static`?</summary>

Поток может пережить функцию.

→ [продвинутая](advanced.ru.md#потоки)

</details>

<details><summary>7. Что значит `'s: 'c`?</summary>

`'s` переживает `'c`.

→ [эксперт](expert.ru.md#несколько-параметров)

</details>

<details><summary>8. Почему `&mut T` инвариантна?</summary>

Иначе можно записать более короткую ссылку.

→ [эксперт](expert.ru.md#вариантность)

</details>

<details><summary>9. Что такое `for<'x>`?</summary>

Для любого времени жизни.

→ [эксперт](expert.ru.md#границы-высшего-порядка)

</details>

<details><summary>10. Как делают графы?</summary>

Индексами или `Rc`/`Weak`.

→ [эксперт](expert.ru.md#когда-проверка-не-справляется)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [Span и Memory в C#](../../../csharp/modules/12a-span-and-memory/overview.ru.md)

## Источники

- [The Book: lifetimes](https://doc.rust-lang.org/book/ch10-03-lifetime-syntax.html)
- [Reference: lifetime elision](https://doc.rust-lang.org/reference/lifetime-elision.html)
- [Reference: subtyping and variance](https://doc.rust-lang.org/reference/subtyping.html)
- [Reference: higher-ranked trait bounds](https://doc.rust-lang.org/reference/trait-bounds.html#higher-ranked-trait-bounds)
- [Edition Guide: RPIT capture rules](https://doc.rust-lang.org/edition-guide/rust-2024/rpit-lifetime-capture.html)
- [std::thread::scope](https://doc.rust-lang.org/std/thread/fn.scope.html)
