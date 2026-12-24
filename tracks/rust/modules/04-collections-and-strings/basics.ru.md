---
title: "04 · Коллекции и строки: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 04 · Коллекции и строки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Структуры из [модуля 03](../03-structs-enums-and-patterns/basics.ru.md) хранят фиксированный набор полей, а программы чаще работают с наборами произвольного размера и с текстом. Модуль показывает три основные коллекции: вектор `Vec`, строки `String` и `&str`, словарь `HashMap`. Главное отличие от многих языков — строка всегда в UTF-8, и обращаться к символу по индексу нельзя. К концу модуля читатель умеет:

- создавать и менять `Vec`, безопасно читать элементы через `get`;
- различать `String` и `&str` и собирать строки;
- объяснять, почему строка не индексируется и как обходить символы и байты;
- использовать `HashMap`, `HashSet`, `BTreeMap` и метод `entry`.

## Модель: резиновая полка, текст и картотека

**Вектор `Vec<T>`** — динамический массив: куча памяти с запасом, длина растёт при `push`. Аналогия: резиновая полка, на которую можно ставить всё новые книги. **`String`** — владеющая изменяемая строка в куче; **`&str`** — срез строки, ссылка на чужие байты (литерал `"hello"` или часть `String`). Оба хранят текст в **UTF-8**: один символ занимает от 1 до 4 байтов, поэтому `s[0]` не имеет смысла, а обход делают через `chars()` или `char_indices()`. **`HashMap<K, V>`** — словарь «ключ → значение» с поиском за примерно постоянное время и без определённого порядка; **`BTreeMap`** хранит ключи отсортированными.

```mermaid
flowchart LR
  V["Vec&lt;i32&gt;: ptr, len, cap"] --> H1[("heap buffer")]
  S["String: ptr, len, cap"] --> H2[("heap bytes UTF-8")]
  R["&str: ptr, len"] -.->|"slice of"| H2
  M["HashMap&lt;K, V&gt;"] -->|"entry(key)"| SL["slot: find or create"]
```

## Vec

```rust
fn main() {
    let mut v = vec![10, 20, 30];
    v.push(40);
    v.insert(1, 15);
    println!("{v:?} len {}", v.len());

    println!("{} {:?} {:?}", v[0], v.get(1), v.get(100));
    println!("{:?} {:?}", v.pop(), v.remove(0));
    println!("{v:?} {}", v.contains(&20));
}
```

```text
[10, 15, 20, 30, 40] len 5
10 Some(15) None
Some(40) 10
[15, 20, 30] true
```

Индекс за границей вызывает панику, а `get` возвращает `Option`:

```rust
fn main() {
    let v = vec![1, 2, 3];
    let i = v.len() + 2;
    println!("{}", v[i]);
}
```

```text

thread 'main' panicked at main.rs:4:21:
index out of bounds: the len is 3 but the index is 5
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

## String и str

```rust
fn main() {
    let literal: &str = "hello"; // a slice into the program's data
    let mut owned: String = literal.to_string(); // a growable heap buffer
    owned.push(',');
    owned.push_str(" world");

    let name = "Ann";
    let joined = owned.clone() + " and " + name; // `+` consumes the left side
    let formatted = format!("{owned} from {name}");
    println!("{joined}");
    println!("{formatted}");
    println!("{:?}", owned.split(", ").collect::<Vec<_>>());
    println!(
        "{} {}",
        owned.to_uppercase(),
        owned.replace("world", "Rust")
    );
    println!("[{}] {:?}", "  x ".trim(), "k=v".split_once('='));
}
```

```text
hello, world and Ann
hello, world from Ann
["hello", "world"]
HELLO, WORLD hello, Rust
[x] Some(("k", "v"))
```

## UTF-8

```rust
fn main() {
    let word = String::from("héllo");
    let first = word[0];
    println!("{first}");
}
```

```text
error[E0277]: the type `str` cannot be indexed by `{integer}`
   --> main.rs:3:22
    |
  3 |     let first = word[0];
    |                      ^ string indices are ranges of `usize`
    |
    = help: the trait `SliceIndex<str>` is not implemented for `{integer}`
    = note: you can use `.chars().nth()` or `.bytes().nth()`
            for more information, see chapter 8 in The Book: <https://doc.rust-lang.org/book/ch08-02-strings.html#indexing-into-strings>
```

Один символ может занимать несколько байт, поэтому «n-й символ» нельзя получить мгновенно:

```rust
fn main() {
    let word = "héllo";
    println!("bytes {} chars {}", word.len(), word.chars().count());
    println!("{:?}", word.chars().nth(1));
    println!("{:?}", word.as_bytes());
    for (at, c) in word.char_indices() {
        print!("{at}:{c} ");
    }
    println!();
    println!("{:?} {:?}", word.get(0..2), word.get(0..3));
    println!("{}", word.chars().rev().collect::<String>());
}
```

```text
bytes 6 chars 5
Some('é')
[104, 195, 169, 108, 108, 111]
0:h 1:é 3:l 4:l 5:o 
None Some("hé")
olléh
```

```rust
fn main() {
    let word = "héllo";
    println!("{}", &word[0..2]); // byte 2 is inside 'é'
}
```

```text

thread 'main' panicked at main.rs:3:25:
end byte index 2 is not a char boundary; it is inside 'é' (bytes 1..3 of string)
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

Видимый символ может состоять из нескольких `char` (например, буква и отдельный знак ударения); для таких границ нужен крейт вроде `unicode-segmentation`.

> ⚠️ Проверить: 

## HashMap и HashSet

```rust
use std::collections::{BTreeMap, HashMap, HashSet};

fn main() {
    let mut ages = HashMap::new();
    ages.insert("Ann", 30);
    ages.insert("Bob", 25);
    println!("{:?} {:?}", ages.get("Ann"), ages.get("Eve"));
    println!("{:?}", ages.insert("Ann", 31)); // returns the old value
    println!("{} {}", ages.len(), ages.contains_key("Bob"));

    // HashMap has no defined order; BTreeMap keeps keys sorted.
    let sorted: BTreeMap<_, _> = ages.into_iter().collect();
    println!("{sorted:?}");

    let a: HashSet<i32> = [1, 2, 3].into();
    let b: HashSet<i32> = [2, 3, 4].into();
    let mut both: Vec<_> = a.intersection(&b).collect();
    both.sort();
    println!("{both:?}");
}
```

```text
Some(30) None
Some(30)
2 true
{"Ann": 31, "Bob": 25}
[2, 3]
```

## Сценарий: частоты слов и группировка

Типичная задача для `HashMap`: посчитать, сколько раз встречается каждое слово, и сгруппировать слова по длине. Приём — метод `entry`, который находит ячейку или создаёт её за один поиск.

```rust
use std::collections::HashMap;

fn main() {
    let text = "the quick brown fox jumps over the lazy dog the end";

    // entry() finds or creates the slot, so there is one lookup per word.
    let mut counts: HashMap<&str, usize> = HashMap::new();
    for word in text.split_whitespace() {
        *counts.entry(word).or_insert(0) += 1;
    }

    // HashMap order is unspecified: sort for a stable report.
    let mut report: Vec<(&str, usize)> = counts.into_iter().collect();
    report.sort_by(|a, b| b.1.cmp(&a.1).then(a.0.cmp(b.0)));
    for (word, n) in report.iter().take(3) {
        println!("{word}: {n}");
    }

    // Grouping words by length.
    let mut by_len: HashMap<usize, Vec<&str>> = HashMap::new();
    for word in text.split_whitespace() {
        by_len.entry(word.len()).or_default().push(word);
    }
    let mut lens: Vec<_> = by_len.keys().copied().collect();
    lens.sort();
    println!("lengths: {lens:?}, five-letter: {:?}", by_len[&5]);
}
```

```text
the: 3
brown: 1
dog: 1
lengths: [3, 4, 5], five-letter: ["quick", "brown", "jumps"]
```

### Разбор

- `counts.entry(word).or_insert(0)` возвращает изменяемую ссылку на счётчик; `*... += 1` увеличивает его. Без `entry` пришлось бы сначала искать ключ, потом вставлять, то есть два поиска.
- Ключи `&str` ссылаются на исходный `text`: копировать строки не нужно, а компилятор следит, чтобы `text` жил дольше карты ([модуль 02](../02-ownership-and-borrowing/basics.ru.md)).
- Порядок обхода `HashMap` не определён, поэтому для отчёта пары собираются в `Vec` и сортируются: сначала по убыванию частоты, затем по слову (`the: 3` — единственное слово с тройкой, остальные идут по алфавиту).
- `or_default()` создаёт пустой `Vec` для нового ключа; `by_len[&5]` читает значение по ключу (паникует, если ключа нет, поэтому надёжнее `get`).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| упорядоченный набор переменной длины | `Vec<T>` | массив `[T; N]` (длина известна заранее) |
| поиск по ключу, порядок не важен | `HashMap` | перебор `Vec` |
| нужен порядок ключей | `BTreeMap` | `HashMap` с сортировкой каждый раз |
| уникальные значения | `HashSet` | `Vec` с проверкой `contains` |
| параметр функции — текст | `&str` | `String` (забирает владение) |
| N-й символ строки | `chars().nth(n)` | индексирование `s[n]` |

Сравнение с аналогами: `Vec` соответствует `List<T>` в [C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md) и срезу с `append` в [Go](../../../golang/modules/02-slices-maps-strings/basics.ru.md), но заимствование не позволяет менять вектор, пока есть ссылки на его элементы. Строки Go также в UTF-8, но индексируются байтами; в Rust это запрещено. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что вернёт `v.get(100)` для вектора из трёх элементов и чем это отличается от `v[100]`?
2. Сколько байтов и сколько символов в `"héllo"`?
3. Что выведет `by_len.entry(5).or_default().push("x")` для пустой карты `HashMap<usize, Vec<&str>>`, затем `by_len.len()`?

<details>
<summary>Ответы</summary>

1. `None`; индекс `v[100]` вызывает панику `index out of bounds: the len is 3 but the index is 100`, а `get` возвращает `Option` и оставляет решение вызывающему.
2. 6 байтов и 5 символов: `é` занимает два байта в UTF-8 (`[104, 195, 169, 108, 108, 111]`), поэтому `len()` и `chars().count()` различаются.
3. `1`: `entry(5)` создаёт ключ `5` и пустой `Vec`, `or_default()` возвращает на него изменяемую ссылку, и `push` кладёт значение; карта содержит одну запись.

</details>

## Итоги

- `Vec<T>` растёт при `push`; элемент читают через `get` (`Option`), индекс за пределами вызывает панику.
- `String` владеет текстом в куче, `&str` — ссылка на текст; оба в UTF-8, поэтому строку не индексируют, а обходят `chars()` и `char_indices()`.
- Срез строки по границам байтов, не совпадающим с границами символов, вызывает панику; безопасный вариант — `get(range)`.
- `HashMap` не гарантирует порядок, `BTreeMap` хранит ключи отсортированными; `entry(key).or_insert(..)` ищет и вставляет одним поиском.
- Параметры функций с текстом объявляют как `&str`: так принимаются и `String`, и литералы.

**Дальше:** как сообщать о сбоях — `Result`, оператор `?` и пользовательские ошибки — в [модуле 05](../05-error-handling/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [Срезы, словари, строки в Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md)
- [Коллекции в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [std::collections](https://doc.rust-lang.org/std/collections/)
- [std::vec::Vec](https://doc.rust-lang.org/std/vec/struct.Vec.html)
- [std::string::String](https://doc.rust-lang.org/std/string/struct.String.html)
- [std::collections::HashMap](https://doc.rust-lang.org/std/collections/struct.HashMap.html)
- [The Book: strings](https://doc.rust-lang.org/book/ch08-02-strings.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
