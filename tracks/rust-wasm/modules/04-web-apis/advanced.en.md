---
title: "04 · Web APIs: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# 04 · Web APIs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A request to a server

`src/load.rs`:

```rust
use serde::Deserialize;
use wasm_bindgen::prelude::*;
use wasm_bindgen_futures::JsFuture;
use web_sys::{HtmlElement, Response};

#[derive(Deserialize)]
struct Tea { name: String, price: u32 }

async fn teas(url: &str) -> Result<Vec<Tea>, JsValue> {
    let window = web_sys::window().unwrap();
    let response: Response = JsFuture::from(window.fetch_with_str(url)).await?.dyn_into()?;
    if !response.ok() { // fetch fails only without an answer: 404 is an answer
        return Err(format!("{url}: {}", response.status()).into());
    }
    let text = JsFuture::from(response.text()?).await?.as_string().unwrap_or_default();
    serde_json::from_str(&text).map_err(|e| e.to_string().into())
}

/// For JavaScript it is an async function: it returns a promise.
#[wasm_bindgen]
pub async fn load(url: String) -> Result<u32, JsValue> {
    let state: HtmlElement = super::find("#state")?;
    state.set_inner_text("loading…");
    let teas = teas(&url).await.inspect_err(|_| state.set_inner_text("failed"))?;
    state.set_inner_text(&teas.iter().map(|t| &*t.name).collect::<Vec<_>>().join(", "));
    Ok(teas.iter().map(|t| t.price).sum())
}
```

`load.html`:

```html
<!doctype html>
<meta charset="utf-8">
<input id="count" type="number" value="3"> <output id="total"></output>
<p id="state"></p>
<script type="module">
  import init, { load } from './pkg/page.js'
  await init()
  const promise = load('teas.json')
  console.log(document.querySelector('#state').innerText, promise instanceof Promise)
  console.log(await promise, document.querySelector('#state').innerText)
  await load('index.html').catch((e) => console.log(e))
</script>
```

```text
ready
 true
1350 sencha, oolong
expected value at line 1 column 1
```

- For JavaScript `load` is an ordinary asynchronous function. The first line of the output is empty: an `async fn` begins to work not at the moment of the call but at the next step of the queue.
- `fetch` answers with an error only if there is no answer. 404 is an answer, it is checked separately.
- The parsing error reached `catch` as a string. Giving a `JsError` is more convenient.
- `inspect_err` shows the failure on the page and lets the error go on.

`gloo-net` does the same in fewer lines; it is needed in the next module.

## A list, one event and storage

`src/cart.rs`:

```rust
use std::{cell::RefCell, rc::Rc};
use wasm_bindgen::prelude::*;
use web_sys::{Element, Event};

/// Draws the cart and remembers it between visits.
#[wasm_bindgen]
pub fn show_cart(names: Vec<String>) -> Result<(), JsValue> {
    let list: Element = super::find("#cart")?;
    let storage = web_sys::window().unwrap().local_storage()?.ok_or("no storage")?;

    let saved = storage.get_item("cart")?;
    let names = saved.and_then(|text| serde_json::from_str(&text).ok()).unwrap_or(names);
    let names = Rc::new(RefCell::new(names)); // shared by the handler and the drawing

    draw(&list, &names.borrow())?;
    // One listener for the whole list instead of one for every button.
    let on_click = Closure::<dyn FnMut(Event)>::new({
        let list = list.clone();
        move |event: Event| {
            let Some(target) = event.target().and_then(|t| t.dyn_into::<Element>().ok()) else { return };
            let Some(index) = target.get_attribute("data-remove").and_then(|i| i.parse::<usize>().ok()) else { return };
            names.borrow_mut().remove(index);
            let text = serde_json::to_string(&*names.borrow()).unwrap();
            storage.set_item("cart", &text).unwrap();
            draw(&list, &names.borrow()).unwrap();
        }
    });
    list.add_event_listener_with_callback("click", on_click.as_ref().unchecked_ref())?;
    on_click.forget();
    Ok(())
}

fn draw(list: &Element, names: &[String]) -> Result<(), JsValue> {
    list.set_text_content(None);
    for (i, name) in names.iter().enumerate() {
        let item = super::document().create_element("li")?;
        item.set_text_content(Some(name)); // text, not HTML: a name cannot bring a script
        let button = super::document().create_element("button")?;
        button.set_attribute("data-remove", &i.to_string())?;
        button.set_text_content(Some("×"));
        item.append_child(&button)?;
        list.append_child(&item)?;
    }
    Ok(())
}
```

```text
ready
at first: sencha×
<b>oolong</b>×
puer×
after a click: <b>oolong</b>×
puer×
ready
after a reload: <b>oolong</b>×
puer×
```

**One handler for the whole list.** Buttons are created and disappear, and their parent listens: the number of a line lies in `data-remove`. There is no need to make a `Closure` for every button or to free them.

**State.** The handler and the drawing share an `Rc<RefCell<Vec<String>>>`. The borrow is short: first change, then draw.

**Safety.** The name `<b>oolong</b>` is shown as text. `set_inner_html` would turn it into markup, and someone else's script into your own.

**Storage.** `local_storage` keeps strings and survives a reload. The list after it is the same.

## Do not wait in the main thread

`block_on` is impossible in a browser: there is one thread, and if it waits, the answer cannot come. The whole chain is `async`, and `wasm_bindgen_futures::spawn_local` starts it when the caller cannot wait:

```rust
wasm_bindgen_futures::spawn_local(async {
    if let Err(e) = load("teas.json".into()).await { web_sys::console::error_1(&e); }
});
```

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a `RefCell` is busy during an `.await` | a panic at the next event | let it go before waiting |
| `ok()` is not checked | parsing an error page | check the status |
| `forget()` in a function called many times | a leak | keep the `Closure` |
| `thread::sleep` | a panic | `setTimeout`, `gloo-timers` |

## Related materials

- [wasm-bindgen](../03-wasm-bindgen/overview.en.md)
- [UI frameworks](../05-frameworks/overview.en.md)
- [Rendering in a browser](../../../web-platform/modules/09-browser-rendering/overview.en.md)
- [Futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md)

## Sources

- [wasm-bindgen-futures](https://docs.rs/wasm-bindgen-futures/latest/wasm_bindgen_futures/)
- [Guide: using fetch](https://wasm-bindgen.github.io/wasm-bindgen/examples/fetch.html)
- [gloo](https://docs.rs/gloo/latest/gloo/)
