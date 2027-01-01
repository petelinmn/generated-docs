---
title: "04 · Web API"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 04-web-apis
part: 1
levels: [1, 2, 3, 4]
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# 04 · Web API

🌐 **Русский** · [English](overview.en.md)

> `web-sys` — весь браузер в виде функций Rust: элементы, события, запросы, хранилище.

## Коротко

Модуль показывает, как из Rust находить элементы, слушать события, ждать `fetch` и не потерять при этом замыкание.

## Ключевые идеи

- `web-sys` — API браузера, `js-sys` — сам JavaScript (`Date`, `Promise`, `Array`).
- Каждый тип `web-sys` включают в `features`.
- `dyn_into` проверяет тип элемента.
- Обработчик — `Closure`; пока он нужен, его нельзя удалять.
- `JsFuture` превращает `Promise` в `.await`.

## Минимальный пример

`src/lib.rs`:

```rust
mod cart;
mod frames;
mod load;

use wasm_bindgen::prelude::*;
use web_sys::{Document, HtmlElement, HtmlInputElement};

fn document() -> Document {
    web_sys::window().and_then(|w| w.document()).expect("the code runs in a page")
}

/// Finds an element and checks its type.
fn find<T: JsCast>(selector: &str) -> Result<T, JsValue> {
    let element = document().query_selector(selector)?
        .ok_or_else(|| JsValue::from(format!("no element {selector}")))?;
    element.dyn_into::<T>().map_err(|_| format!("{selector} has another type").into())
}

#[wasm_bindgen(start)] // called by init()
fn start() -> Result<(), JsValue> {
    let count: HtmlInputElement = find("#count")?;
    let total: HtmlElement = find("#total")?;

    let show = {
        let count = count.clone(); // one more reference to the same element
        move || total.set_inner_text(&format!("{} ₽", 450 * count.value_as_number() as u32))
    };
    show();

    let listener = Closure::<dyn FnMut()>::new(show);
    count.add_event_listener_with_callback("input", listener.as_ref().unchecked_ref())?;
    listener.forget(); // the page needs it until it is closed
    web_sys::console::log_1(&"ready".into());
    Ok(())
}
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<input id="count" type="number" value="3"> <output id="total"></output>
<ul id="cart"></ul>
<button id="load">Load</button> <p id="state"></p>
<script type="module">
  import init from './pkg/page.js'
  await init()
</script>
```

```text
ready
1350 ₽
4500 ₽
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| немного действий рядом с расчётом | `web-sys` |
| целый интерфейс | [фреймворк](../../overview.ru.md#дорожная-карта) |
| страница уже на JavaScript | отдать из Rust только данные |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | web-sys и js-sys, элементы страницы, события |
| [2. Продвинутая теория](advanced.ru.md) | fetch и promises, хранилище, таймеры |
| [3. Экспертная теория](expert.ru.md) | время жизни замыканий, кадры, цена вызовов, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 04-web-apis level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 04-web-apis level 6` |

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Фреймворки интерфейса](../05-frameworks/overview.ru.md)
- [Рендеринг в браузере](../../../web-platform/modules/09-browser-rendering/overview.ru.md)
- [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)
