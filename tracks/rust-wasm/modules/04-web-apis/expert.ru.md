---
title: "04 · Web API: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# 04 · Web API: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Замыкание, которое зовёт само себя

Анимация просит у браузера следующий кадр изнутри кадра. Замыкание должно держать само себя, а потом суметь себя отпустить:

`src/frames.rs`:

```rust
use std::{cell::RefCell, rc::Rc};
use wasm_bindgen::prelude::*;

/// Calls `step` before every frame until it returns false.
pub fn every_frame(mut step: impl FnMut(f64) -> bool + 'static) -> Result<(), JsValue> {
    // The closure has to hold itself to ask for the next frame.
    let holder = Rc::new(RefCell::new(None::<Closure<dyn FnMut(f64)>>));
    let inner = holder.clone();
    *holder.borrow_mut() = Some(Closure::new(move |time| {
        if step(time) {
            request(inner.borrow().as_ref().unwrap());
        } else {
            drop(inner.borrow_mut().take()); // breaks the circle: the memory is freed
        }
    }));
    request(holder.borrow().as_ref().unwrap());
    Ok(())
}

fn request(closure: &Closure<dyn FnMut(f64)>) {
    web_sys::window().unwrap().request_animation_frame(closure.as_ref().unchecked_ref()).unwrap();
}

struct Noisy;
impl Drop for Noisy {
    fn drop(&mut self) { web_sys::console::log_1(&"the closure is freed".into()); }
}

#[wasm_bindgen]
pub fn count_frames(limit: u32) -> Result<(), JsValue> {
    let (mut frames, noisy) = (0, Noisy);
    every_frame(move |_| {
        let _ = &noisy;
        frames += 1;
        if frames == limit { web_sys::console::log_1(&format!("{frames} frames").into()); }
        frames < limit
    })
}
```

```text
ready
10 frames
the closure is freed
```

- `Rc<RefCell<Option<Closure>>>` — кольцо: замыкание хранит ссылку на ячейку, в которой лежит само.
- Пока кольцо замкнуто, память не освободится. `take()` его разрывает — деструктор сработал.
- Время кадра приходит аргументом. Рисуют по нему, а не по числу кадров: у экранов разная частота.

## Цена обращения к DOM

Каждый вызов `web-sys` — переход в JavaScript и обратно, а строка ещё и перекодируется. Сам переход стоит наносекунды, заметны строки и перестройка страницы.

| Приём | Что экономит |
|---|---|
| собрать `DocumentFragment`, вставить раз | перестройки |
| сравнить со старым текстом до записи | лишнюю запись |
| `wasm_bindgen::intern("class")` | перекодирование частых строк |
| читать размеры до записи | принудительную раскладку |
| `ImageData` из `&[u8]` для холста | тысячи вызовов рисования |

## Иерархия типов

`HtmlInputElement` превращается в `HtmlElement`, `Element`, `Node`, `EventTarget`, `Object`, `JsValue` через `Deref` и `AsRef`. Вниз — `dyn_into` (с проверкой), `dyn_ref` (по ссылке), `unchecked_into` (без проверки).

`instanceof` обманывает для элементов из `iframe`: у него свои классы.

## Чего нет в web-sys

Новые и нестабильные API включаются флагом `--cfg=web_sys_unstable_apis` в `RUSTFLAGS`. Если функции нет совсем, её описывают сами через `#[wasm_bindgen] extern "C"`.

## Подвохи

- **`removeEventListener`** требует ту же самую функцию: нужен тот же `Closure`.
- **`FnMut` нельзя войти дважды**: событие, вызванное изнутри обработчика (`click()`, `focus()`), даст «closure invoked recursively».
- **Паника в обработчике** не остановит страницу: следующие события придут в испорченное состояние.
- **`window()` в Web Worker** — `None`: там `WorkerGlobalScope`.
- **`set_onclick`** заменяет прежний обработчик, `add_event_listener` — добавляет.
- **`value_as_number` пустого поля** — NaN, а `NaN as u32` — 0.

## Вопросы с собеседований

<details>
<summary>Чем `web-sys` отличается от `js-sys`?</summary>


API браузера против самого языка.


</details>

<details>
<summary>Зачем столько `features`?</summary>


Чтобы не компилировать тысячи типов.


</details>

<details>
<summary>Есть ли у WASM прямой доступ к DOM?</summary>


Нет, через функции JavaScript.


</details>

<details>
<summary>Что будет, если `Closure` удалён?</summary>


Вызов бросит исключение.


</details>

<details>
<summary>Когда `forget()` уместен?</summary>


Для одного обработчика на всю жизнь страницы.


</details>

<details>
<summary>Как превратить `Promise` в future?</summary>


`JsFuture::from(promise).await`.


</details>

<details>
<summary>Почему нельзя `block_on`?</summary>


Единственный поток ждал бы сам себя.


</details>

<details>
<summary>Чем `dyn_into` лучше `unchecked_into`?</summary>


Проверяет тип при выполнении.


</details>

<details>
<summary>Как обработать клики по тысяче кнопок?</summary>


Один обработчик на родителе.


</details>

<details>
<summary>Зачем `spawn_local`?</summary>


Запустить асинхронную работу, не дожидаясь.


</details>

## Чек-лист code review

- У каждого `Closure` понятен владелец.
- Данные пользователя — через `set_text_content`.
- Статус ответа проверен.
- `RefCell` не занят на `.await` и во время чужих вызовов.
- Обращения к DOM собраны вместе.
- В `features` нет лишнего.

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Фреймворки интерфейса](../05-frameworks/overview.ru.md)
- [Рендеринг в браузере](../../../web-platform/modules/09-browser-rendering/overview.ru.md)
- [Future и исполнитель](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)

## Источники

- [Guide: requestAnimationFrame](https://wasm-bindgen.github.io/wasm-bindgen/examples/request-animation-frame.html)
- [JsCast](https://docs.rs/wasm-bindgen/latest/wasm_bindgen/trait.JsCast.html)
- [Unstable APIs](https://wasm-bindgen.github.io/wasm-bindgen/web-sys/unstable-apis.html)
