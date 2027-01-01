---
title: "Упражнения: 04 · Web API"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · Web API

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Подписка, которая убирает за собой

**Задача:** напишите `Watcher`: считает изменения поля, а после `free()` обработчик снимается. Без `forget`.

<details>
<summary>Подсказка</summary>


Положите элемент, имя события и `Closure` в одну структуру с `Drop`.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "ex04"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"
web-sys = { version = "0.3.109", features = ["EventTarget", "HtmlInputElement"] }
```

`src/lib.rs`:

```rust
use std::{cell::Cell, rc::Rc};
use wasm_bindgen::prelude::*;
use web_sys::{EventTarget, HtmlInputElement};

/// A subscription: leaves together with the value, no `forget`.
struct Listener {
    target: EventTarget,
    name: &'static str,
    work: Closure<dyn FnMut()>,
}

impl Listener {
    fn new(target: &EventTarget, name: &'static str, work: impl FnMut() + 'static) -> Result<Self, JsValue> {
        let work = Closure::new(work);
        target.add_event_listener_with_callback(name, work.as_ref().unchecked_ref())?;
        Ok(Self { target: target.clone(), name, work })
    }
}

impl Drop for Listener {
    fn drop(&mut self) {
        let _ = self.target.remove_event_listener_with_callback(self.name, self.work.as_ref().unchecked_ref());
    }
}

/// Counts changes of the field until JavaScript calls `free()`.
#[wasm_bindgen]
pub struct Watcher { changes: Rc<Cell<u32>>, _listener: Listener }

#[wasm_bindgen]
impl Watcher {
    #[wasm_bindgen(constructor)]
    pub fn new(field: HtmlInputElement) -> Result<Watcher, JsValue> {
        let changes = Rc::new(Cell::new(0));
        let inner = changes.clone();
        let listener = Listener::new(&field, "input", move || inner.set(inner.get() + 1))?;
        Ok(Self { changes, _listener: listener })
    }

    #[wasm_bindgen(getter)]
    pub fn changes(&self) -> u32 { self.changes.get() }
}
```

`index.html`:

```html
<!doctype html>
<input id="field">
<script type="module">
  import init, { Watcher } from './pkg/ex04.js'
  await init()
  const field = document.querySelector('#field')
  const type = (text) => { field.value = text; field.dispatchEvent(new Event('input')) }

  const watcher = new Watcher(field)
  type('s'); type('se')
  console.log('changes:', watcher.changes)
  watcher.free()
  type('sen') // the handler is gone: no error, no work
  console.log('quiet after free')
</script>
```

```text
changes: 2
quiet after free
```

Поле `_listener` начинается с подчёркивания: его не читают, но оно держит подписку. В `gloo-events` такой тип готов: `EventListener`.


</details>

## 2. Поиск по мере ввода

**Задача:** на каждую букву уходит запрос, и ответ на «се» иногда приходит после ответа на «сенча». Как исправить?

<details>
<summary>Подсказка</summary>


Две беды: лишние запросы и порядок ответов.


</details>

<details>
<summary>Решение</summary>

Лишние запросы — пауза: при каждом событии отменить прежний таймер и завести новый на 200 мс (`gloo_timers::callback::Timeout` отменяется в `Drop`).

Порядок — номер запроса: увеличить счётчик перед отправкой, а после ответа сравнить. Не совпал — ответ устарел, выбросить. Ещё лучше прервать сам запрос через `AbortController`.

</details>

## 3. Найти утечку

**Задача:** окно с товаром открывают и закрывают сто раз, и память растёт. Где ошибка?

```rust
pub fn open_dialog() {
    let close = Closure::<dyn FnMut()>::new(|| hide());
    button().add_event_listener_with_callback("click", close.as_ref().unchecked_ref()).unwrap();
    close.forget();
}
```

<details>
<summary>Подсказка</summary>


Сколько обработчиков у кнопки после третьего открытия?


</details>

<details>
<summary>Решение</summary>

Каждое открытие навсегда оставляет замыкание, и кнопка зовёт их все. Либо повесить один раз при запуске, либо хранить `Closure` в структуре окна и снимать в `Drop`.

</details>
