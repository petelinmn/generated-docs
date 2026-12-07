---
title: "Упражнения: 09 · Времена жизни"
lang: ru
track: rust
kind: module
doc: exercises
slug: 09-lifetimes
part: 2
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Упражнения: 09 · Времена жизни

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Общий префикс

**Задача:** верните общий начальный фрагмент двух строк без копирования.

**Ожидаемый результат:** `inter`.

<details><summary>Подсказка</summary>

Результат связан только с первой строкой.

</details>

<details><summary>Решение</summary>

```rust
fn common_prefix<'a>(a: &'a str, b: &str) -> &'a str {
    let end = a
        .char_indices()
        .zip(b.chars())
        .take_while(|((_, x), y)| x == y)
        .map(|((i, x), _)| i + x.len_utf8())
        .last()
        .unwrap_or(0);
    &a[..end]
}

fn main() {
    println!("{}", common_prefix("internet", "interval"));
}
```

```text
inter
```

</details>

## 2. Поля записи

**Задача:** разберите строку `k=v;k=v` в структуры, ссылающиеся на исходный текст.

**Ожидаемый результат:** Два поля.

<details><summary>Подсказка</summary>

`struct Field<'a>` и `split_once`.

</details>

<details><summary>Решение</summary>

```rust
#[derive(Debug)]
struct Field<'a> {
    key: &'a str,
    value: &'a str,
}

fn parse(line: &str) -> Vec<Field<'_>> {
    line.split(';')
        .filter_map(|part| part.split_once('='))
        .map(|(key, value)| Field { key, value })
        .collect()
}

fn main() {
    let line = String::from("a=1;b=2");
    for f in parse(&line) {
        println!("{}:{}", f.key, f.value);
    }
}
```

```text
a:1
b:2
```

</details>

## 3. Владеть вместо заимствовать

**Задача:** сделайте кэш, который переживает строки, из которых заполнен.

**Ожидаемый результат:** `["a", "b"]`.

<details><summary>Подсказка</summary>

Храните `String`, а не `&str`.

</details>

<details><summary>Решение</summary>

```rust
#[derive(Default)]
struct Cache {
    keys: Vec<String>,
}

impl Cache {
    fn add(&mut self, key: &str) {
        self.keys.push(key.to_owned());
    }
}

fn main() {
    let mut cache = Cache::default();
    for name in ["a", "b"] {
        let temporary = name.to_string();
        cache.add(&temporary);
    }
    println!("{:?}", cache.keys);
}
```

```text
["a", "b"]
```

</details>
