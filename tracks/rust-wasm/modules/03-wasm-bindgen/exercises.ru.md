---
title: "Упражнения: 03 · wasm-bindgen"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · wasm-bindgen

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Поиск по каталогу

**Задача:** текст каталога передают один раз, затем ищут по части названия и виду чая. Неверная строка — исключение с её текстом.

<details>
<summary>Подсказка</summary>


Каталог — структура, вид чая — перечисление.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "ex03"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
#[derive(Clone, Copy, PartialEq)]
pub enum Tea { Green, Black }

/// A search index: the text is given once, then only short queries cross the border.
#[wasm_bindgen]
pub struct Catalog { goods: Vec<(String, Tea)> }

#[wasm_bindgen]
impl Catalog {
    #[wasm_bindgen(constructor)]
    pub fn new(text: &str) -> Result<Catalog, JsError> {
        let goods = text.lines().map(|line| {
            let (name, kind) = line.split_once(';').ok_or_else(|| JsError::new(&format!("bad line: {line}")))?;
            let kind = match kind {
                "green" => Tea::Green,
                "black" => Tea::Black,
                _ => return Err(JsError::new(&format!("unknown kind: {kind}"))),
            };
            Ok((name.to_lowercase(), kind))
        }).collect::<Result<_, JsError>>()?;
        Ok(Self { goods })
    }

    pub fn search(&self, part: &str, kind: Option<Tea>) -> Vec<String> {
        let part = part.to_lowercase();
        self.goods.iter()
            .filter(|(name, k)| name.contains(&part) && kind.is_none_or(|kind| kind == *k))
            .map(|(name, _)| name.clone())
            .collect()
    }
}
```

`main.mjs`:

```js
import { Catalog, Tea } from './pkg/ex03.js'

const catalog = new Catalog('Sencha;green\nGyokuro;green\nAssam;black')
console.log(catalog.search('S'), catalog.search('s', Tea.Green), catalog.search('', Tea.Black))
try { new Catalog('Milk') } catch (e) { console.log(e.message) }
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/ex03.wasm
node main.mjs
```

```text
[ 'sencha', 'assam' ] [ 'sencha' ] [ 'assam' ]
bad line: Milk
```

Перечисление без данных стало объектом с числами. Через границу идут только короткие запросы и найденное, каталог остаётся внутри.


</details>

## 2. Уменьшить границу

**Задача:** интерфейс вызывает `cart.price(i)` и `cart.name(i)` для каждой из тысячи строк. Почему медленно и что сделать?

<details>
<summary>Подсказка</summary>


Сколько строк перекодируется за одно обновление?


</details>

<details>
<summary>Решение</summary>

Две тысячи вызовов и тысяча перекодированных строк на каждое обновление. Отдайте готовое одним вызовом: `rows(): Vec<Row>` — тысяча номерков, тоже дорого; лучше объект через `serde-wasm-bindgen` или цены одним `Vec<u32>`, а имена, которые не меняются, — один раз при загрузке.

</details>

## 3. Найти ошибку

**Задача:** после одной ошибки сети корзина перестаёт отвечать: «recursive use of an object». Почему?

```rust
#[wasm_bindgen]
extern "C" { fn refresh_price(name: &str) -> u32; } // may throw

pub fn refresh(&mut self) {
    for (name, price, _) in &mut self.lines { *price = refresh_price(name); }
}
```

<details>
<summary>Подсказка</summary>


Кто снимет отметку «занято», если функция прервана?


</details>

<details>
<summary>Решение</summary>

Исключение прошло сквозь `refresh`, и код, который снимает отметку `&mut`, не выполнился. Корзина навсегда занята.

Исправление: `#[wasm_bindgen(catch)]` и `-> Result<u32, JsValue>`, а `refresh` возвращает `Result` через `?`.

</details>
