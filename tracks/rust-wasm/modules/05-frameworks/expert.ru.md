---
title: "05 · Фреймворки интерфейса: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# 05 · Фреймворки интерфейса: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Как работают сигналы

`src/bin/effect.rs`:

```rust
use leptos::{logging::log, prelude::*};

#[component]
fn Demo() -> impl IntoView {
    log!("the component function"); // runs once
    let price = RwSignal::new(450);
    let count = RwSignal::new(1);
    let unused = RwSignal::new(0);

    Effect::new(move |_| log!("effect: {}", price.get() * count.get()));
    let once = count.get_untracked() * 10; // a number, not a dependence: never changes

    view! {
        <p>{count} " " {once}</p>
        <button on:click=move |_| {
            unused.set(1); // nobody reads it: nothing happens
            price.set(500);
            count.set(2); // two changes, one effect
        }>"Change"</button>
    }
}

fn main() {
    mount_to_body(Demo);
}
```

```text
the component function
effect: 450
effect: 1000
2 10
```

- «the component function» напечатано один раз: сама функция больше не вызывается.
- Два изменения в одном обработчике дали один запуск эффекта: эффекты ждут конца текущей работы.
- `unused` никто не читал — ничего не произошло.
- `once` получен через `get_untracked`: это просто число 10.

Чтение через `get()` внутри эффекта записывает связь «читатель — источник». Связи строятся заново при каждом запуске, поэтому ветка `if`, в которую не зашли, не создаёт зависимости. Запись помечает читателей устаревшими, `Memo` сначала сравнивает новый ответ со старым и будит дальше, только если он другой.

Сами значения лежат в общем хранилище (arena), а сигнал — номер в нём. Отсюда `Copy`. Владелец — компонент: исчез он — исчезли его сигналы. `ArcRwSignal` считает ссылки и живёт дольше.

## Размер

```bash
wasm-opt -Oz pkg/cart_bg.wasm -o cart.opt.wasm && gzip -9 -k -f cart.opt.wasm
wc -c pkg/cart_bg.wasm cart.opt.wasm cart.opt.wasm.gz | head -3
```

```text
368565 pkg/cart_bg.wasm
160359 cart.opt.wasm
 58732 cart.opt.wasm.gz
```

Последнее число — то, что поедет по сети. Для сравнения: расчёт цены без фреймворка — единицы килобайт. Куда уходит место и как его вернуть — в [модуле 09](../09-size-and-performance/overview.ru.md).

## Справочник

| Что | Зачем |
|---|---|
| `get` / `with` / `read` | копия / замыкание / ссылка-страж |
| `set` / `update` / `write` | запись целиком / замыкание / страж |
| `Effect::new` | связь с внешним миром: хранилище, заголовок |
| `provide_context`, `use_context` | значение для всех вложенных |
| `NodeRef` | настоящий элемент |
| `on_cleanup` | действие при исчезновении |
| `StoredValue` | хранить без реактивности |
| `<ErrorBoundary>` | показать ошибку вместо ветви |

## Сравнение с JavaScript

Оба мира платят за DOM одинаково: обращения идут через JavaScript. Выигрыш Rust — типы, общий код и расчёты. Проигрыш — размер, время сборки, число готовых компонентов. Сигналы того же рода есть в Solid, Vue (`ref`) и Angular.

## Подвохи

- **`{x.get()}` в `view!`** без `move ||` — разовое чтение.
- **Страж `write()`** предупреждает читателей при удалении, даже если значение прежнее.
- **`read()` и `write()` одного сигнала сразу** — паника, как у `RefCell`.
- **Hydration**: HTML сервера и браузера должны совпасть; время и случайные числа их разводят.
- **Сигнал после исчезновения владельца**: чтение паникует, `try_get` вернёт `None`.

## Вопросы с собеседований

<details>
<summary>Чем сигналы отличаются от виртуального DOM?</summary>


Меняют точное место, не сравнивая деревья.


</details>

<details>
<summary>Сколько раз вызывается функция компонента?</summary>


Один, при создании.


</details>

<details>
<summary>Зачем `Memo`, если есть замыкание?</summary>


Считает один раз для всех читателей и не будит их при том же ответе.


</details>

<details>
<summary>Для чего `Effect`?</summary>


Для связи с внешним миром, не для вычислений.


</details>

<details>
<summary>Почему сигнал `Copy`?</summary>


Это номер в хранилище, а не само значение.


</details>

<details>
<summary>Зачем `key` в `For`?</summary>


Чтобы сопоставить старые и новые строки.


</details>

<details>
<summary>Быстрее ли Leptos, чем React?</summary>


Обновления точнее, но загрузка больше: мерить на своей странице.


</details>

<details>
<summary>Что такое hydration?</summary>


Присоединение обработчиков к HTML с сервера.


</details>

<details>
<summary>Чем опасна `#[server]`?</summary>


Это открытый адрес, права проверяются внутри.


</details>

<details>
<summary>Что общего у браузера и сервера?</summary>


Типы, проверки, расчёты в отдельном crate.


</details>

## Чек-лист code review

- Вычисления — в `Memo` или замыкании, не в `Effect`.
- `key` постоянен.
- Логика — в crate без браузера и проверена обычными тестами.
- Ошибка и ожидание показаны.
- В `#[server]` проверены права и данные.
- Размер сборки измерен.

## Связанные материалы

- [Web API из Rust](../04-web-apis/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [React](../../../react/overview.ru.md)
- [Vue](../../../vue/overview.ru.md)
- [Веб на Rust](../../../rust-web/overview.ru.md)
- [Blazor WebAssembly](../../../blazor/modules/16-webassembly-in-depth/overview.ru.md)

## Источники

- [Leptos: how the reactive system works](https://book.leptos.dev/appendix_reactive_graph.html)
- [Leptos: life cycle](https://book.leptos.dev/appendix_life_cycle.html)
- [Crate leptos](https://docs.rs/leptos/latest/leptos/)
