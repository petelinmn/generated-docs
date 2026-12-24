---
title: "09 · Времена жизни: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 09 · Времена жизни: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Модуль [02](../02-ownership-and-borrowing/basics.ru.md) ввёл заимствование: ссылка не должна пережить владельца. Пока ссылки жили внутри одной функции, компилятор справлялся сам. Как только функция возвращает ссылку или структура её хранит, нужно сказать, откуда она взята. Для этого служат времена жизни (lifetimes). К концу модуля читатель умеет:

- понять и исправить ошибку `E0106: missing lifetime specifier`;
- читать и писать сигнатуры вида `fn longest<'a>(a: &'a str, b: &'a str) -> &'a str`;
- понимать, когда достаточно правил пропуска (elision);
- объявлять структуры, которые хранят ссылки.

## Модель: срок годности ссылки

**Время жизни (lifetime)** — участок кода, на котором ссылка действительна. Аналогия: срок годности продукта на упаковке. Блюдо из двух продуктов годно до срока того, что испортится раньше. Аннотации `'a` не продлевают жизнь значений, а только **описывают связь**: «результат связан с этими аргументами». Проверку выполняет **проверщик заимствований (borrow checker)**: он смотрит на сигнатуру функции у вызывающего, не заглядывая в тело.

```mermaid
flowchart LR
  A["first: lives long"] --> L["longest&lt;'a&gt;"]
  B["second: lives short"] --> L
  L -->|"'a = the shorter one"| R["result"]
  R -->|"use after second dropped"| E["error E0597"]
```

## Откуда берётся вопрос

```rust
fn longest(a: &str, b: &str) -> &str {
    if a.len() >= b.len() { a } else { b }
}

fn main() {
    println!("{}", longest("ab", "c"));
}
```

```text
error[E0106]: missing lifetime specifier
 --> main.rs:1:33
  |
1 | fn longest(a: &str, b: &str) -> &str {
  |               ----     ----     ^ expected named lifetime parameter
  |
  = help: this function's return type contains a borrowed value, but the signature does not say whether it is borrowed from `a` or `b`
help: consider introducing a named lifetime parameter
  |
1 | fn longest<'a>(a: &'a str, b: &'a str) -> &'a str {
  |           ++++     ++          ++          ++
```

Компилятор проверяет функцию по сигнатуре, не заглядывая в тело вызываемой. Из сигнатуры должно быть ясно, откуда взята возвращаемая ссылка.

## Аннотация

```rust
// The result lives no longer than both arguments.
fn longest<'a>(a: &'a str, b: &'a str) -> &'a str {
    if a.len() >= b.len() { a } else { b }
}

fn main() {
    let first = String::from("borrowing");
    let second = String::from("rules");
    println!("{}", longest(&first, &second));
}
```

```text
borrowing
```

```rust
fn longest<'a>(a: &'a str, b: &'a str) -> &'a str {
    if a.len() >= b.len() { a } else { b }
}

fn main() {
    let first = String::from("long string");
    let result;
    {
        let second = String::from("short");
        result = longest(&first, &second);
    }
    println!("{result}");
}
```

```text
error[E0597]: `second` does not live long enough
  --> main.rs:10:34
   |
 9 |         let second = String::from("short");
   |             ------ binding `second` declared here
10 |         result = longest(&first, &second);
   |                                  ^^^^^^^ borrowed value does not live long enough
11 |     }
   |     - `second` dropped here while still borrowed
12 |     println!("{result}");
   |                ------ borrow later used here
```

`'a` становится общей частью времён жизни обоих аргументов, то есть более короткой из них.

## Разные источники

```rust
// Only `text` is related to the result: the pattern may die earlier.
fn find<'t>(text: &'t str, pattern: &str) -> Option<&'t str> {
    let at = text.find(pattern)?;
    Some(&text[at..])
}

fn main() {
    let text = String::from("hello world");
    let tail;
    {
        let pattern = String::from("wor");
        tail = find(&text, &pattern);
    }
    println!("{tail:?}");
}
```

```text
Some("world")
```

## Опускание

```rust
struct Config {
    name: String,
}

impl Config {
    // Elided: the result borrows from &self, not from `_prefix`.
    fn name_or(&self, _prefix: &str) -> &str {
        &self.name
    }
}

fn first_word(s: &str) -> &str {
    s.split(' ').next().unwrap_or(s)
}

fn main() {
    let c = Config { name: "api".into() };
    println!("{} {}", c.name_or("x"), first_word("one two"));
}
```

```text
api one
```

| Правило | Что подставляется |
|---|---|
| 1 | у каждой опущенной ссылки во входах свой параметр |
| 2 | если входное время жизни одно, оно идёт в результат |
| 3 | если есть `&self`, в результат идёт его время жизни |

Если правила не определяют результат, нужна явная аннотация.

## Сценарий: структура, которая хранит ссылку

Итератор по словам не копирует текст, а хранит ссылку на него. Поэтому у структуры есть параметр времени жизни.

```rust
struct Words<'a> {
    rest: &'a str,
}

impl<'a> Words<'a> {
    fn new(text: &'a str) -> Self {
        Words { rest: text }
    }
}

impl<'a> Iterator for Words<'a> {
    // Items borrow from the original text, not from the iterator.
    type Item = &'a str;

    fn next(&mut self) -> Option<&'a str> {
        let trimmed = self.rest.trim_start();
        if trimmed.is_empty() {
            return None;
        }
        let end = trimmed.find(' ').unwrap_or(trimmed.len());
        let (word, tail) = trimmed.split_at(end);
        self.rest = tail;
        Some(word)
    }
}

fn main() {
    let text = String::from("lifetimes name borrows");
    let mut words = Words::new(&text);
    let first = words.next().unwrap();
    let second = words.next().unwrap();
    // `first` outlives the iterator state: it points into `text`.
    drop(words);
    println!("{first} {second}");
}
```

```text
lifetimes name
```

Структура, которая переживает текст, не компилируется:

```rust
struct Words<'a> {
    rest: &'a str,
}

fn main() {
    let words;
    {
        let text = String::from("a b");
        words = Words { rest: &text };
    }
    println!("{}", words.rest);
}
```

```text
error[E0597]: `text` does not live long enough
  --> main.rs:9:31
   |
 8 |         let text = String::from("a b");
   |             ---- binding `text` declared here
 9 |         words = Words { rest: &text };
   |                               ^^^^^ borrowed value does not live long enough
10 |     }
   |     - `text` dropped here while still borrowed
11 |     println!("{}", words.rest);
   |                    ---------- borrow later used here

For more information about this error, try `rustc --explain E0597`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

### Разбор

- `Words<'a>` объявляет: значение не живёт дольше строки, на которую указывает `rest`. `impl<'a>` повторяет параметр, как и для обобщений.
- `type Item = &'a str` — слова ссылаются на исходный `text`, а не на итератор. Поэтому `first` и `second` остаются верными после `drop(words)`.
- Во втором примере `text` умирает на закрывающей скобке, а `words.rest` используется позже: компилятор показывает, где значение освобождено (`dropped here while still borrowed`) и где заимствование используется потом.

## Когда что использовать

| Ситуация | Что делать |
|---|---|
| функция получает одну ссылку и возвращает ссылку | пропуск (elision): аннотации не нужны |
| метод с `&self` возвращает ссылку | пропуск: результат связан с `self` |
| функция получает несколько ссылок, результат — одна из них | явное `'a` на связанных параметрах |
| структура хранит ссылку | параметр `<'a>` у структуры и `impl<'a>` |
| структура должна жить независимо от источника | владеющий тип (`String`, `Vec`), а не ссылка |

Сравнение с аналогами: В [C#](../../../csharp/modules/12a-span-and-memory/overview.ru.md) за безопасность ссылок отвечает сборщик мусора, а `Span<T>` ограничен стеком. В C/C++ ссылка, пережившая данные, — неопределённое поведение, а в Rust — ошибка компиляции. Платой становятся аннотации в сигнатурах. Если время жизни мешает, часто проще хранить владеющее значение (`String`) и платить копированием. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему в `fn first_word(s: &str) -> &str` аннотации не нужны, а в `longest` нужны?
2. Что случится, если в `find<'t>(text: &'t str, pattern: &str)` дать и `pattern` время жизни `'t`?
3. Как исправить структуру `struct Words<'a> { rest: &'a str }`, если нужно, чтобы она не зависела от строки-источника?

<details>
<summary>Ответы</summary>

1. В `first_word` одна входная ссылка, и правило 2 передаёт её время жизни результату. В `longest` две входные ссылки, результат мог бы указывать на любую, и правила не могут выбрать.
2. Код продолжит работать, но ограничение станет строже: `pattern` обязан жить так же долго, как `text`, и вызов с временным `pattern` из внутреннего блока перестанет компилироваться. Лишняя связь вредна: аннотируют только действительные зависимости.
3. Хранить владеющий тип: `struct Words { rest: String }`. Тогда параметр времени жизни не нужен, но текст копируется.

</details>

## Итоги

- Время жизни описывает, как долго ссылка действительна; аннотация `'a` лишь связывает результат с аргументами и не продлевает жизнь значений.
- Ошибка `E0106` означает: компилятор не может определить, откуда взята возвращаемая ссылка; её лечат явным `'a`.
- Результат с `'a` живёт не дольше самого короткого из связанных аргументов; нарушение ловит `E0597`.
- Три правила пропуска покрывают большинство функций и методов; аннотации нужны, когда они неоднозначны.
- Структура, хранящая ссылку, получает параметр `<'a>`; если связь не нужна, используют владеющий тип.

**Дальше:** как замыкания захватывают окружение и как итераторы строят конвейеры без копирования — в [модуле 10](../10-closures-and-iterators/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
