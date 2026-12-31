---
title: "08 · Async в трейтах и замыканиях: базовая теория"
lang: ru
track: rust-async
kind: module
doc: basics
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 08 · Async в трейтах и замыканиях: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 07](../07-networking-and-io/basics.ru.md), [трейты](../../../rust/modules/08-traits-and-generics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

У «Лавки чая» несколько поставщиков: цены одного лежат на складе, другого — в чужом API. Остальному коду всё равно, кто отвечает. [Трейт](../../../rust/modules/08-traits-and-generics/basics.ru.md) описывает общее умение, но теперь ответ нужно ждать. К концу модуля читатель умеет:

- объявлять асинхронные методы в трейте;
- писать функции, работающие с любой реализацией;
- хранить разные реализации в одном списке.

## Модель: два вида договора

**Обобщённая функция** — договор с заранее известным поставщиком: компилятор создаёт отдельную версию функции для каждого. **Трейт-объект** (`dyn`) — договор «пришлите кого угодно»: тип выясняется во время работы, и все должны подходить под одну форму.

Асинхронный метод возвращает [будущее](../01-futures-and-executor/basics.ru.md), а оно у каждой реализации своего размера: хранит разные локальные переменные. Первому договору это не мешает, второму нужна упаковка одного размера — коробка в куче.

```mermaid
flowchart TD
  T[trait Supplier: async fn price]
  T --> G["generic: quote::&lt;Local&gt;, quote::&lt;Remote&gt;"]
  T --> D["dyn Supplier: needs Box of a future"]
  G --> F1[future of its own size, no allocation]
  D --> F2["Pin&lt;Box&lt;dyn Future&gt;&gt;: one size, an allocation per call"]
```

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md) и `cargo add async-trait`.

## Асинхронный метод

```rust
trait Supplier {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct Local;
struct Remote {
    delivery: u32,
}

impl Supplier for Local {
    async fn price(&self, tea: &str) -> Option<u32> {
        (tea == "sencha").then_some(450)
    }
}

impl Supplier for Remote {
    async fn price(&self, tea: &str) -> Option<u32> {
        tokio::time::sleep(std::time::Duration::from_millis(5)).await;
        Some(tea.len() as u32 * 50 + self.delivery)
    }
}

async fn quote<S: Supplier>(supplier: &S, tea: &str) -> String {
    match supplier.price(tea).await {
        Some(price) => format!("{tea}: {price}"),
        None => format!("{tea}: not sold here"),
    }
}

#[tokio::main]
async fn main() {
    println!("{}", quote(&Local, "assam").await);
    println!("{}", quote(&Remote { delivery: 100 }, "assam").await);
}
```

```text
assam: not sold here
assam: 350
```

Разбор:

- В трейте и в реализациях пишется обычная `async fn`, крейты не нужны.
- `quote` не знает, ждёт поставщик сеть или отвечает сразу.
- Вызов `price` без `.await` ничего не сделает: это будущее, как у любой `async fn`.

## Список разных поставщиков

Попытка сложить их в один вектор не собирается:

```rust
trait Supplier {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct Local;

impl Supplier for Local {
    async fn price(&self, _tea: &str) -> Option<u32> {
        Some(450)
    }
}

#[tokio::main]
async fn main() {
    let suppliers: Vec<Box<dyn Supplier>> = vec![Box::new(Local)];
    println!("{}", suppliers.len());
}
```

```text
error[E0038]: the trait `Supplier` is not dyn compatible
  --> src/main.rs:15:32
   |
15 |     let suppliers: Vec<Box<dyn Supplier>> = vec![Box::new(Local)];
   |                                ^^^^^^^^ `Supplier` is not dyn compatible
   |
note: for a trait to be dyn compatible it needs to allow building a vtable
      for more information, visit <https://doc.rust-lang.org/reference/items/traits.html#dyn-compatibility>
  --> src/main.rs:2:14
   |
 1 | trait Supplier {
   |       -------- this trait is not dyn compatible...
 2 |     async fn price(&self, tea: &str) -> Option<u32>;
   |              ^^^^^ ...because method `price` is `async`
   = help: consider moving `price` to another trait
   = help: only type `Local` implements `Supplier`; consider using it directly instead.
```

Компилятор говорит, что трейт несовместим с `dyn`, и указывает на `price`. Причина — неизвестный размер будущего. Крейт **`async-trait`** переписывает метод так, чтобы он возвращал упакованное будущее:

```rust
use async_trait::async_trait;

#[async_trait]
trait Supplier: Send + Sync {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct Local;
struct Remote(u32);

#[async_trait]
impl Supplier for Local {
    async fn price(&self, tea: &str) -> Option<u32> {
        (tea == "sencha").then_some(450)
    }
}

#[async_trait]
impl Supplier for Remote {
    async fn price(&self, _tea: &str) -> Option<u32> {
        Some(self.0)
    }
}

#[tokio::main]
async fn main() {
    let suppliers: Vec<Box<dyn Supplier>> = vec![Box::new(Local), Box::new(Remote(480))];
    for tea in ["sencha", "assam"] {
        let mut best = None;
        for supplier in &suppliers {
            let price = supplier.price(tea).await;
            best = best.into_iter().chain(price).min();
        }
        println!("{tea}: {best:?}");
    }
}
```

```text
sencha: Some(450)
assam: Some(480)
```

Разбор:

- Атрибут ставится и на трейт, и на **каждую** реализацию.
- `Send + Sync` у трейта позволяет передавать поставщиков между потоками.
- Плата — выделение памяти на каждый вызов. Рядом с сетевым запросом она незаметна.

## Когда использовать

| Критерий | `async fn` в трейте | `async-trait` | перечисление |
|---|---|---|---|
| разные типы в одном списке | нет | да | да |
| выделение памяти | нет | на каждый вызов | нет |
| новые реализации извне | да | да | нет |
| сложность типов | параметр в сигнатурах | `Box<dyn …>` | `match` |

Если вариантов два-три и все свои, перечисление с методом `price` проще всего. В C# и Go вопроса нет: там результат ожидания всегда лежит в куче.

## Попробуйте сами

<details>
<summary>Уберите `#[async_trait]` у одной реализации. Что скажет компилятор?</summary>


Время жизни в сигнатуре метода не совпадает с объявлением: атрибут меняет настоящую сигнатуру, поэтому нужен с обеих сторон.


</details>

<details>
<summary>Добавьте поставщика, который всегда отвечает `None`. Изменится ли лучшая цена?</summary>


Нет: `None` не добавляет цены в цепочку, минимум считается по остальным.


</details>

## Ошибки новичка

- ❌ `async-trait` везде по привычке → ✅ он нужен только для `dyn`.
- ❌ Блокирующий код в `async fn` трейта → ✅ `spawn_blocking` в реализации.
- ❌ Трейт ради одной реализации → ✅ обычная структура.

## Итоги

- `async fn` в трейте поддержана языком.
- Обобщённый код работает без упаковки.
- Для `dyn` будущее кладут в `Box`.
- Выбор зависит от того, известны ли реализации при компиляции.

**Дальше:** как проверять код, в котором есть ожидание и время: [модуль 09](../09-testing-async/overview.ru.md).

## Связанные материалы

- [Будущие и исполнитель](../01-futures-and-executor/overview.ru.md)
- [Среда выполнения и задачи](../02-runtime-and-tasks/overview.ru.md)
- [Трейты и обобщения (Rust)](../../../rust/modules/08-traits-and-generics/overview.ru.md)
- [Состояние и конфигурация (Rust web)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)

## Источники

- [Async fn in traits](https://blog.rust-lang.org/2023/12/21/async-fn-rpit-in-traits/)
- [async-trait](https://docs.rs/async-trait/latest/async_trait/)
