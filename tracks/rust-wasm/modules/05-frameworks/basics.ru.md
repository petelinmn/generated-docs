---
title: "05 · Фреймворки интерфейса: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# 05 · Фреймворки интерфейса: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Web API из Rust](../04-web-apis/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

В прошлом модуле корзина сама искала элементы, вешала обработчики и перерисовывала список. Каждое новое поле добавляло ещё одно место, где легко забыть обновление. К концу модуля читатель умеет:

- хранить состояние в сигналах;
- собрать страницу из компонентов;
- показать список и пустую корзину.

## Модель: таблица с формулами

В ячейке — число, в соседней — формула. Меняется число — пересчитываются только те ячейки, что на него ссылаются. Сигнал — ячейка с числом, замыкание — формула, текст на странице — ячейка, на которую смотрит человек.

```mermaid
flowchart LR
  S["signal count"] --> F["move || count.get() * 450"] --> T["текстовый узел"]
  S --> C["текстовый узел count"]
```

## Подготовка

`Cargo.toml`:

```toml
[package]
name = "shop"
version = "0.1.0"
edition = "2024"

[dependencies]
gloo-net = "0.6"
gloo-storage = "0.3"
leptos = { version = "0.8", features = ["csr"] }
serde = { version = "1", features = ["derive"] }
wasm-bindgen = "0.2.132"
web-sys = "0.3.109"
```

`csr` (client-side rendering) — страница рисуется целиком в браузере. Удобнее всего собирать через Trunk: он следит за файлами и обновляет страницу.

```bash
cargo install trunk
trunk serve
```

Ему нужен `index.html` с пустым `<body>` и проект с одним `src/main.rs`. Без Trunk подходят команды из [модуля 03](../03-wasm-bindgen/basics.ru.md): `cargo build`, затем `wasm-bindgen --target web`.

## Разбор счётчика

Код — в [обзоре](overview.ru.md).

1. `signal(1_u32)` возвращает пару: чтение и запись.
2. `total` — замыкание, а не число. Его вызовут снова, когда изменится `count`.
3. `on:click` — обработчик. Его `Closure` Leptos освободит сам вместе с компонентом.
4. `{count}` и `{total}` в `view!` — места, которые обновляются. Остальной абзац не трогают.

Сигналы копируются (`Copy`), поэтому их легко отдавать в несколько замыканий.

## Корзина

`src/bin/cart.rs`:

```rust
use leptos::prelude::*;

#[derive(Clone, PartialEq)]
struct Line { name: &'static str, price: u32, count: RwSignal<u32> }

/// One line: a part of the page with its own properties.
#[component]
fn Row(line: Line, #[prop(into)] on_remove: Callback<&'static str>) -> impl IntoView {
    view! {
        <li>
            {line.name} " " 
            <button class="more" on:click=move |_| *line.count.write() += 1>{line.count}</button>
            <button class="remove" on:click=move |_| on_remove.run(line.name)>"×"</button>
        </li>
    }
}

#[component]
fn Cart() -> impl IntoView {
    let lines = RwSignal::new(vec![
        Line { name: "sencha", price: 450, count: RwSignal::new(1) },
        Line { name: "oolong", price: 900, count: RwSignal::new(2) },
    ]);
    // Remembers the answer and wakes up those who read it only if the answer is different.
    let total = Memo::new(move |_| lines.read().iter().map(|l| l.price * l.count.get()).sum::<u32>());

    view! {
        <ul>
            <For each=move || lines.get() key=|line| line.name let:line>
                <Row line on_remove=move |name| lines.write().retain(|l| l.name != name) />
            </For>
        </ul>
        <Show when=move || { total.get() > 0 } fallback=|| view! { <p>"The cart is empty"</p> }>
            <p>"Total: " {total}</p>
        </Show>
    }
}

fn main() {
    mount_to_body(Cart);
}
```

```text
Total: 2250
Total: 2700
Total: 1800
The cart is empty
```

- **`#[component]`** превращает функцию в тег. Её аргументы — свойства.
- **`Callback`** — способ сообщить наверх: строка не знает, где лежит список.
- **`For`** сопоставляет строки по `key` и удаляет лишь одну.
- **`Memo`** считает итог один раз, хотя читают его двое: `Show` и абзац.
- **`count: RwSignal<u32>`** внутри строки: щелчок «+1» не трогает весь список.

## Когда использовать

| | Leptos | Yew | Dioxus | React |
|---|---|---|---|---|
| обновление | сигналы, точечно | виртуальный DOM | виртуальный DOM и сигналы | виртуальный DOM |
| запись | `view!` | `html!` | `rsx!` | JSX |
| кроме браузера | сервер | сервер | сервер, десктоп, телефон | всё |
| готовые компоненты | мало | мало | мало | очень много |

**Не подходит:** страница с текстом и одной кнопкой. Сотни килобайт WASM ради кнопки — плохой обмен.

## Попробуйте сами

<details>
<summary>Напишите в счётчике `let total = count.get() * 450;`.</summary>


Число посчитается один раз и застынет на 450. В отладочной сборке будет предупреждение о чтении вне реактивного места.


</details>

<details>
<summary>Уберите `key` и используйте обычный `map` по списку.</summary>


Итог тот же, но при каждом изменении список создаётся заново, и поля ввода в нём теряют фокус.


</details>

## Ошибки новичка

- ❌ `{total.get()}` с намерением обновлять → ✅ `{total}` или `{move || total.get()}`.
- ❌ Номер строки как `key` → ✅ постоянный признак: имя, код.
- ❌ `Effect`, чтобы посчитать итог → ✅ замыкание или `Memo`.
- ❌ Мерить размер отладочной сборки → ✅ `--release`.

## Итоги

- Компонент выполняется один раз, живут только замыкания.
- Сигнал знает своих читателей.
- Вычисленное — `Memo`, список — `For`.

**Дальше:** та же программа вне браузера, с файлами и сетью — [модуль 06](../06-wasi/overview.ru.md).

## Связанные материалы

- [Web API из Rust](../04-web-apis/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [React](../../../react/overview.ru.md)
- [Vue](../../../vue/overview.ru.md)
- [Веб на Rust](../../../rust-web/overview.ru.md)
- [Blazor WebAssembly](../../../blazor/modules/16-webassembly-in-depth/overview.ru.md)

## Источники

- [Leptos Book](https://book.leptos.dev/)
- [Leptos: a basic component](https://book.leptos.dev/view/01_basic_component.html)
- [Trunk](https://github.com/trunk-rs/trunk)
