---
title: "04 · Web API: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# 04 · Web API: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [wasm-bindgen](../03-wasm-bindgen/overview.ru.md), [DOM](../../../web-platform/modules/01-how-a-page-works/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

До сих пор страница звала Rust. Теперь наоборот: Rust сам следит за полем и пишет цену. К концу модуля читатель умеет:

- найти элемент и проверить его тип;
- повесить обработчик, который не исчезнет;
- включить в `Cargo.toml` ровно то, что нужно.

## Модель: пульт с подписанными кнопками

Браузер — большой пульт. `web-sys` — наклейки на его кнопки: у каждой имя и типы. Нажатие всё равно идёт через JavaScript, своего доступа к странице у WASM нет.

```mermaid
flowchart LR
  R["Rust"] --> W["web-sys: типы"] --> J["вызов JavaScript"] --> D["DOM"]
  D -->|"событие"| C["Closure"] --> R
```

## Подготовка

`Cargo.toml`:

```toml
[package]
name = "page"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
js-sys = "0.3.109"
serde = { version = "1", features = ["derive"] }
serde_json = "1"
wasm-bindgen = "0.2.132"
wasm-bindgen-futures = "0.4.82"

[dependencies.web-sys]
version = "0.3.109"
features = [ # only what is listed here gets into the crate
  "console", "Document", "Element", "Event", "HtmlElement", "HtmlInputElement",
  "Node", "Response", "Storage", "Window",
]
```

Список `features` длинный, потому что API браузера огромен. Забыли тип — компилятор скажет, что его нет, а в документации `web-sys` у каждой функции указано, что включить.

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target web --out-dir pkg target/wasm32-unknown-unknown/release/page.wasm
```

## Разбор

Код — в [обзоре](overview.ru.md); строки `mod` относятся к следующим примерам модуля.

1. `#[wasm_bindgen(start)]` — функция, которую `init()` вызовет сам.
2. `find::<HtmlInputElement>` ищет по селектору. `query_selector` возвращает `Result<Option<Element>>`: селектор мог быть неверным, а элемента может не быть.
3. `dyn_into` проверяет, что это действительно поле ввода. Так в Rust выглядит `instanceof`.
4. `count.clone()` копирует ссылку на элемент, а не сам элемент.
5. `Closure::new` заворачивает замыкание Rust в функцию JavaScript.
6. `forget()` оставляет её жить навсегда.

Последнее — самое важное. Без `forget` переменная `listener` исчезла бы в конце `start`, а страница держала бы функцию, за которой уже ничего нет.

## Если замыкание удалили

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
extern "C" {
    #[wasm_bindgen(js_name = setTimeout)]
    fn set_timeout(work: &Closure<dyn FnMut()>, ms: u32);
    #[wasm_bindgen(js_namespace = console)]
    fn log(text: &str);
}

#[wasm_bindgen]
pub fn lost() {
    let work = Closure::new(|| log("never printed"));
    set_timeout(&work, 10);
} // `work` is dropped here, and the timer fires later

#[wasm_bindgen]
pub fn kept() {
    set_timeout(&Closure::once(|| log("kept")), 10); // also dropped too early
    let work = Closure::once_into_js(|| log("printed")); // frees itself after the call
    later(&work, 10);
}

#[wasm_bindgen]
extern "C" {
    #[wasm_bindgen(js_name = setTimeout)]
    fn later(work: &JsValue, ms: u32);
}
```

`main.mjs`:

```js
import { lost, kept } from './pkg/dropped.js'

process.on('uncaughtException', (e) => console.log('Error:', e.message))
lost()
setTimeout(kept, 50)
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/dropped.wasm
node main.mjs
```

```text
Error: closure invoked recursively or after being dropped
Error: closure invoked recursively or after being dropped
printed
```

`once_into_js` подходит для одноразового: освободится после вызова.

| Обработчик нужен | Как |
|---|---|
| всю жизнь страницы | `forget()` |
| пока жив объект | хранить `Closure` в его поле |
| один раз | `Closure::once_into_js` |

## Когда использовать

| | `web-sys` | JavaScript | Leptos и др. |
|---|---|---|---|
| объём кода | большой | малый | малый |
| типы | проверены | TypeScript | проверены |
| вес | зависит от `features` | ноль | сотни КБ |

**Не подходит:** переписать готовую страницу. Каждое обращение к DOM всё равно идёт через JavaScript, быстрее не станет.

## Попробуйте сами

<details>
<summary>Удалите в HTML элемент `#total`.</summary>


`find` вернёт ошибку, `init()` отклонит `Promise`, в консоли будет «no element #total».


</details>

<details>
<summary>Замените `HtmlInputElement` на `HtmlElement`.</summary>


Не соберётся: у `HtmlElement` нет `value_as_number`.


</details>

## Ошибки новичка

- ❌ `unwrap()` на каждом шаге → ✅ `?` и понятная ошибка.
- ❌ Забыть `forget` → ✅ решить, кто владеет `Closure`.
- ❌ `set_inner_html` с данными пользователя → ✅ `set_text_content`.
- ❌ `unchecked_into` наугад → ✅ `dyn_into`.

## Итоги

- `web-sys` повторяет API браузера, включается по частям.
- Типы элементов проверяют `dyn_into`.
- Обработчик живёт, пока жив `Closure`.

**Дальше:** тот же интерфейс без ручной работы с элементами — [модуль 05](../05-frameworks/overview.ru.md).

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Фреймворки интерфейса](../05-frameworks/overview.ru.md)
- [Рендеринг в браузере](../../../web-platform/modules/09-browser-rendering/overview.ru.md)
- [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)

## Источники

- [web-sys](https://docs.rs/web-sys/latest/web_sys/)
- [Guide: web-sys](https://wasm-bindgen.github.io/wasm-bindgen/web-sys/index.html)
- [Closure](https://docs.rs/wasm-bindgen/latest/wasm_bindgen/closure/type.Closure.html)
