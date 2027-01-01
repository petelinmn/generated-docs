---
title: "Упражнения: 07 · Компонентная модель"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Упражнения: 07 · Компонентная модель

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Адрес страницы из названия

**Задача:** компонент превращает «Green Tea 100 g» в `green-tea-100-g`, с необязательным пределом длины, и отказывает, если букв нет.

<details>
<summary>Подсказка</summary>


`option<u32>` и `result<string, string>`.


</details>

<details>
<summary>Решение</summary>


`wit/text.wit`:

```wit
package shop:text@1.0.0;

world slugs {
  /// "Green Tea 100 g" -> "green-tea-100-g"
  export slug: func(title: string, max-length: option<u32>) -> result<string, string>;
}
```

`Cargo.toml`:

```toml
[package]
name = "slugs"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wit-bindgen = "0.64.1"
```

`src/lib.rs`:

```rust
wit_bindgen::generate!({ world: "slugs" });

struct Slugs;

impl Guest for Slugs {
    fn slug(title: String, max_length: Option<u32>) -> Result<String, String> {
        let words: Vec<_> = title
            .split(|c: char| !c.is_alphanumeric())
            .filter(|w| !w.is_empty())
            .map(str::to_lowercase)
            .collect();
        if words.is_empty() {
            return Err(format!("no letters in {title:?}"));
        }
        let limit = max_length.map_or(usize::MAX, |n| n as usize);
        let mut slug = String::new();
        for word in words {
            if !slug.is_empty() && slug.chars().count() + 1 + word.chars().count() > limit { break; }
            if !slug.is_empty() { slug.push('-'); }
            slug += &word;
        }
        Ok(slug)
    }
}

export!(Slugs);
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/slugs.wasm .
wasmtime run --invoke 'slug("Green Tea 100 g", none)' slugs.wasm
wasmtime run --invoke 'slug("Green Tea 100 g", some(10))' slugs.wasm
wasmtime run --invoke 'slug("...", none)' slugs.wasm
```

```text
ok("green-tea-100-g")
ok("green-tea")
err("no letters in \"...\"")
```

Слова не режутся посередине. `is_alphanumeric` понимает кириллицу, поэтому русские названия тоже работают.


</details>

## 2. Спроектировать интерфейс

**Задача:** плагин доставки считает цену по адресу и весу. Ответ — несколько способов, у каждого цена и срок; город может не обслуживаться. Напишите WIT.

<details>
<summary>Подсказка</summary>


Список вариантов и `variant` для отказа.


</details>

<details>
<summary>Решение</summary>

```wit
package shop:delivery@1.0.0;

interface quotes {
  record parcel { city: string, postcode: string, grams: u32 }
  record offer { id: string, title: string, price: u32, days: u32 }
  variant refusal { unknown-city, too-heavy(u32) }

  quote: func(parcel: parcel) -> result<list<offer>, refusal>;
}

world delivery { export quotes; }
```

`too-heavy` несёт предел, чтобы магазин мог его показать. Цена — целое число в рублях, как во всём примере.

</details>

## 3. Копия или ресурс

**Задача:** плагин поиска получает каталог из 50 000 товаров на каждый запрос, и ответ занимает секунды. Как изменить интерфейс?

<details>
<summary>Подсказка</summary>


Каталог меняется редко.


</details>

<details>
<summary>Решение</summary>

Сделайте `resource index { constructor(goods: list<item>); search: func(query: string) -> list<u32>; }`. Каталог копируется один раз, запросы передают короткую строку и получают номера. При изменении каталога создаётся новый индекс, старый освобождается.

</details>
