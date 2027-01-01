---
title: "05 · Фреймворки интерфейса"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 05-frameworks
part: 2
levels: [1, 2, 3, 4]
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# 05 · Фреймворки интерфейса

🌐 **Русский** · [English](overview.en.md)

> Изменилось число — на странице поменялся один текстовый узел. Ни сравнения деревьев, ни повторного вызова компонента.

## Коротко

Leptos — фреймворк интерфейса на Rust. Модуль строит на нём корзину: сигналы, компоненты, списки, загрузка данных, форма.

## Ключевые идеи

- Сигнал — значение, которое помнит, кто его читал.
- Компонент — функция, которая выполняется один раз.
- `view!` описывает разметку, замыкания в ней обновляются сами.
- `Memo` хранит вычисленное, `For` — список с ключами.
- Проверки и типы — общие с сервером на Rust.

## Минимальный пример

`src/bin/counter.rs`:

```rust
use leptos::prelude::*;

#[component]
fn Counter() -> impl IntoView {
    let (count, set_count) = signal(1_u32);
    let total = move || count.get() * 450; // computed again when `count` changes

    view! {
        <button on:click=move |_| set_count.update(|n| *n += 1)>"More"</button>
        <p id="total">{count} " × 450 = " {total}</p>
    }
}

fn main() {
    mount_to_body(Counter);
}
```

```text
1 × 450 = 450
3 × 450 = 1350
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| команда на Rust, общий код с сервером | Leptos, Dioxus, Yew |
| большая команда фронтенда, готовые компоненты | [React](../../../react/overview.ru.md), [Vue](../../../vue/overview.ru.md) |
| важна скорость первой загрузки | HTML с сервера и немного JavaScript |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сигналы, компоненты, корзина на Leptos |
| [2. Продвинутая теория](advanced.ru.md) | списки, загрузка данных, общий код с сервером |
| [3. Экспертная теория](expert.ru.md) | как работают сигналы, сравнение с JavaScript, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 05-frameworks level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 05-frameworks level 6` |

## Связанные материалы

- [Web API из Rust](../04-web-apis/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [React](../../../react/overview.ru.md)
- [Vue](../../../vue/overview.ru.md)
- [Веб на Rust](../../../rust-web/overview.ru.md)
- [Blazor WebAssembly](../../../blazor/modules/16-webassembly-in-depth/overview.ru.md)
