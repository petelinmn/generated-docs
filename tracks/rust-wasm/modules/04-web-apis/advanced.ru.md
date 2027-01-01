---
title: "04 · Web API: продвинутая теория"
lang: ru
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

# 04 · Web API: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Запрос к серверу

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

- Для JavaScript `load` — обычная асинхронная функция. Первая строка вывода пуста: `async fn` начинает работу не в момент вызова, а на следующем шаге очереди.
- `fetch` отвечает ошибкой, только если ответа нет. 404 — это ответ, его проверяют отдельно.
- Ошибка разбора дошла до `catch` как строка. Удобнее отдавать `JsError`.
- `inspect_err` показывает неудачу на странице и пропускает ошибку дальше.

`gloo-net` делает то же короче; он понадобится в следующем модуле.

## Список, одно событие и хранилище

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

**Один обработчик на весь список.** Кнопки создаются и исчезают, а слушает их родитель: номер строки лежит в `data-remove`. Не нужно ни заводить `Closure` на каждую кнопку, ни освобождать их.

**Состояние.** Обработчик и рисование делят `Rc<RefCell<Vec<String>>>`. Заём короткий: сначала изменить, потом рисовать.

**Безопасность.** Имя `<b>oolong</b>` показано как текст. `set_inner_html` превратил бы его в разметку, а чужой скрипт — в свой.

**Хранилище.** `local_storage` хранит строки, переживает перезагрузку. Список после неё остался прежним.

## Не ждать в рабочем потоке

`block_on` в браузере невозможен: поток один, и если он ждёт, ответ прийти не может. Вся цепочка — `async`, а запускает её `wasm_bindgen_futures::spawn_local`, когда вызвавший не может ждать:

```rust
wasm_bindgen_futures::spawn_local(async {
    if let Err(e) = load("teas.json".into()).await { web_sys::console::error_1(&e); }
});
```

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `RefCell` занят во время `.await` | паника при следующем событии | отпустить до ожидания |
| не проверен `ok()` | разбор страницы ошибки | проверять статус |
| `forget()` в функции, которую зовут много раз | утечка | хранить `Closure` |
| `thread::sleep` | паника | `setTimeout`, `gloo-timers` |

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Фреймворки интерфейса](../05-frameworks/overview.ru.md)
- [Рендеринг в браузере](../../../web-platform/modules/09-browser-rendering/overview.ru.md)
- [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)

## Источники

- [wasm-bindgen-futures](https://docs.rs/wasm-bindgen-futures/latest/wasm_bindgen_futures/)
- [Guide: using fetch](https://wasm-bindgen.github.io/wasm-bindgen/examples/fetch.html)
- [gloo](https://docs.rs/gloo/latest/gloo/)
