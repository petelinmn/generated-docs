---
title: "04 · Коллекции и строки: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 04 · Коллекции и строки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## entry

```rust
use std::collections::BTreeMap;

fn main() {
    let text = "to be or not to be";
    let mut counts: BTreeMap<&str, u32> = BTreeMap::new();
    for word in text.split_whitespace() {
        *counts.entry(word).or_insert(0) += 1; // one lookup, no double search
    }
    println!("{counts:?}");

    let mut groups: BTreeMap<usize, Vec<&str>> = BTreeMap::new();
    for word in text.split_whitespace() {
        groups.entry(word.len()).or_default().push(word);
    }
    println!("{groups:?}");
}
```

```text
{"be": 2, "not": 1, "or": 1, "to": 2}
{2: ["to", "be", "or", "to", "be"], 3: ["not"]}
```

## Сортировка и поиск

```rust
fn main() {
    let mut people = vec![("Ann", 30), ("Bob", 25), ("Cid", 30)];
    people.sort_by_key(|p| p.1); // stable
    println!("{people:?}");
    people.sort_by(|a, b| b.1.cmp(&a.1).then_with(|| a.0.cmp(b.0)));
    println!("{people:?}");

    let mut n = vec![3, 1, 4, 1, 5, 9, 2, 6];
    n.sort_unstable();
    n.dedup(); // removes consecutive duplicates only
    println!("{n:?} {:?} {:?}", n.binary_search(&4), n.binary_search(&7));
    n.retain(|x| x % 2 == 1);
    println!("{n:?}");

    let mut floats = [2.0, 0.5, 1.0];
    floats.sort_by(f64::total_cmp); // f64 is not Ord
    println!("{floats:?}");
}
```

```text
[("Bob", 25), ("Ann", 30), ("Cid", 30)]
[("Ann", 30), ("Cid", 30), ("Bob", 25)]
[1, 2, 3, 4, 5, 6, 9] Ok(3) Err(6)
[1, 3, 5, 9]
[0.5, 1.0, 2.0]
```

`binary_search` требует отсортированного среза и при неудаче возвращает позицию для вставки.

## Части среза

```rust
fn main() {
    let mut v: Vec<i32> = (1..=7).collect();
    println!("{:?}", v.chunks(3).collect::<Vec<_>>());
    println!(
        "{:?}",
        v.windows(3)
            .map(|w| w.iter().sum::<i32>())
            .collect::<Vec<_>>()
    );

    let removed: Vec<i32> = v.drain(1..3).collect();
    println!("{removed:?} {v:?}");
    let tail = v.split_off(3);
    println!("{v:?} {tail:?}");
    println!("{}", ["a", "b"].join("-"));
}
```

```text
[[1, 2, 3], [4, 5, 6], [7]]
[6, 9, 12, 15, 18]
[2, 3] [1, 4, 5, 6, 7]
[1, 4, 5] [6, 7]
a-b
```

## Ёмкость

```rust
fn main() {
    let mut v: Vec<u32> = Vec::new();
    let mut last = v.capacity();
    print!("{last}");
    for i in 0..100 {
        v.push(i);
        if v.capacity() != last {
            last = v.capacity();
            print!(" -> {last}");
        }
    }
    println!();

    v.clear();
    println!("len {} capacity {}", v.len(), v.capacity());
    v.shrink_to_fit();
    println!("capacity {}", v.capacity());
    println!("{}", Vec::<u32>::with_capacity(100).capacity());
}
```

```text
0 -> 4 -> 8 -> 16 -> 32 -> 64 -> 128
len 0 capacity 128
capacity 0
100
```

Конкретный рост ёмкости — деталь реализации. Если размер известен, `with_capacity` убирает повторные выделения.

## Очереди и кучи

```rust
use std::cmp::Reverse;
use std::collections::{BinaryHeap, VecDeque};

fn main() {
    let mut queue = VecDeque::from([1, 2, 3]);
    queue.push_back(4);
    queue.push_front(0);
    println!("{:?} {queue:?}", queue.pop_front());

    let mut max = BinaryHeap::from([2, 9, 4]);
    println!("{:?} {:?}", max.pop(), max.peek());

    let mut min: BinaryHeap<_> = [2, 9, 4].into_iter().map(Reverse).collect();
    println!("{:?}", min.pop());
}
```

```text
Some(0) [1, 2, 3, 4]
Some(9) Some(4)
Some(Reverse(2))
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
