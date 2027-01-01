---
title: "Упражнения: 05 · Фреймворки интерфейса"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Фреймворки интерфейса

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Сигнал с памятью

**Задача:** сделайте тёмную тему, которая переживает перезагрузку. Хранилище — в отдельной функции, чтобы применить её и к другим настройкам.

<details>
<summary>Подсказка</summary>


Начальное значение — из `LocalStorage`, запись — в `Effect`.


</details>

<details>
<summary>Решение</summary>


`src/bin/ex1.rs`:

```rust
use gloo_storage::{LocalStorage, Storage};
use leptos::prelude::*;

/// A signal that remembers its value between visits.
fn stored(key: &'static str, default: bool) -> RwSignal<bool> {
    let value = RwSignal::new(LocalStorage::get(key).unwrap_or(default));
    Effect::new(move |_| LocalStorage::set(key, value.get()).expect("the storage is available"));
    value
}

#[component]
fn Theme() -> impl IntoView {
    let dark = stored("dark", false);
    view! {
        <main class:dark=dark>
            <button on:click=move |_| *dark.write() ^= true>
                {move || if dark.get() { "Dark" } else { "Light" }}
            </button>
        </main>
    }
}

fn main() {
    mount_to_body(Theme);
}
```

```text
Light
Dark
after a reload: Dark
dark
```

Здесь `Effect` на месте: он связывает сигнал с внешним миром. `class:dark=dark` включает класс по сигналу.


</details>

## 2. Найти лишнюю работу

**Задача:** в списке тысяча строк, и при вводе количества в одной из них всё поле мигает и теряет фокус. Почему и как исправить?

```rust
{move || lines.get().into_iter().map(|l| view! { <Row line=l /> }).collect_view()}
```

<details>
<summary>Подсказка</summary>


Что зависит от сигнала `lines`?


</details>

<details>
<summary>Решение</summary>

Замыкание читает весь список, поэтому любое изменение создаёт тысячу строк заново. Нужен `<For>` с постоянным ключом, а количество — отдельный `RwSignal` внутри строки, чтобы ввод не менял `lines` вовсе.

</details>

## 3. Выбрать средство

**Задача:** магазину нужен конструктор чайной смеси: 30 ползунков, расчёт вкуса по модели на Rust, остальной сайт — на React. Переписывать ли сайт на Leptos?

<details>
<summary>Подсказка</summary>


Что действительно должно быть на Rust?


</details>

<details>
<summary>Решение</summary>

Нет. Модель собирается через `wasm-bindgen` и отдаёт одну функцию `taste(shares) -> Taste`, интерфейс остаётся на React с его компонентами. Загружать `.wasm` стоит только при открытии конструктора. Leptos окупился бы, если вся команда пишет на Rust и делит код с сервером.

</details>
