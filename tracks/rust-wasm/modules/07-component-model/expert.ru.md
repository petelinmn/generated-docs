---
title: "07 · Компонентная модель: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 07 · Компонентная модель: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Ресурсы

Корзину с тысячей строк невыгодно копировать на каждый вызов. Для таких вещей есть `resource`: наружу уходит номер.

`wit/cart.wit`:

```wit
package shop:cart@1.0.0;

interface carts {
  /// A handle: the contents stay inside the component.
  resource cart {
    constructor(owner: string);
    add: func(name: string, price: u32);
    total: func() -> u32;
    merge: static func(a: cart, b: cart) -> cart;
  }
}

world store {
  export carts;
}
```

`src/lib.rs`:

```rust
wit_bindgen::generate!({ world: "store" });

use exports::shop::cart::carts::{Cart, Guest, GuestCart};
use std::cell::RefCell;

struct Store;

struct MyCart { owner: String, lines: RefCell<Vec<(String, u32)>> }

impl Guest for Store { type Cart = MyCart; }

impl GuestCart for MyCart {
    fn new(owner: String) -> Self {
        Self { owner, lines: RefCell::default() }
    }
    fn add(&self, name: String, price: u32) { // always &self: several handles may exist
        self.lines.borrow_mut().push((name, price));
    }
    fn total(&self) -> u32 {
        self.lines.borrow().iter().map(|(_, price)| price).sum()
    }
    fn merge(a: Cart, b: Cart) -> Cart { // both handles are taken away from the caller
        let (a, b) = (a.into_inner::<MyCart>(), b.into_inner::<MyCart>());
        a.lines.borrow_mut().append(&mut b.lines.borrow_mut());
        Cart::new(MyCart { owner: format!("{} and {}", a.owner, b.owner), lines: a.lines.take().into() })
    }
}

impl Drop for MyCart {
    fn drop(&mut self) { println!("the cart of {} is gone", self.owner); }
}

export!(Store);
```

`main.mjs`:

```js
import { carts } from './js/store.js'

const ann = new carts.Cart('Ann')
const bob = new carts.Cart('Bob')
ann.add('sencha', 450)
bob.add('oolong', 900)
const both = carts.Cart.merge(ann, bob)
console.log(both.total())
try { ann.total() } catch (e) { console.log(e.constructor.name + ':', e.message) }
both[Symbol.dispose]()
```

```bash
cargo build -q --release --target wasm32-wasip2
npx jco transpile target/wasm32-wasip2/release/store.wasm -o js --quiet
node main.mjs
```

```text
the cart of Bob is gone
the cart of Ann is gone
1350
TypeError: Resource error: Not a valid "Cart" resource.
the cart of Ann and Bob is gone
```

- `merge` принимает `cart` по значению: **владение** ушло в компонент, и старый номер больше не действует. `borrow<cart>` только одолжил бы его.
- Методы получают `&self`: номеров может быть несколько, поэтому внутри `RefCell`.
- Деструкторы сработали в компоненте: два при слиянии, третий — по просьбе JavaScript.

Это владение и заём из Rust, но на границе языков, и проверяет их среда.

## Канонический ABI

Внутри компонента лежит обычный модуль, который по-прежнему знает только числа. Перевод описан в **каноническом ABI**:

| Тип | Как передаётся |
|---|---|
| числа, `bool`, `char`, `enum` | числом |
| `string`, `list<T>` | адрес и длина |
| `record` | поля подряд |
| `variant`, `option`, `result` | номер ветви и данные |
| `resource` | номер в таблице |

Если полей много, они идут через память. Место просят у получателя функцией `cabi_realloc`, строка проверяется на верный UTF-8. Передающий не видит памяти получателя: копирует среда.

## Справочник WIT

| Запись | Значение |
|---|---|
| `package имя:пакет@1.0.0;` | имя и версия |
| `use types.{line};` | взять тип из другого интерфейса |
| `include wasi:cli/imports@0.2.0;` | добавить чужой `world` |
| `flags rights { read, write }` | набор битов |
| `tuple<u32, string>` | кортеж |
| `type price = u32;` | другое имя |
| `own<cart>`, `borrow<cart>` | владение, заём |
| `async func`, `stream<T>`, `future<T>` | асинхронность (третье поколение WASI) |

## Подвохи

- **Дженериков нет**: `list<T>` встроен, свой `page<T>` описать нельзя.
- **Рекурсивных типов нет**: дерево передают списком с номерами или ресурсом.
- **`enum` в `--invoke`** пишется именем, без кавычек; строка — в кавычках.
- **`std` приносит импорты WASI**, даже если они не нужны: среда должна их дать или нужен `no_std`.
- **Повторный вход запрещён**: пока компонент ждёт ответа чужой функции, вызвать его снова нельзя.
- **Паника** ломает весь экземпляр: вызывающий получит ловушку, а не `Err`.

## Вопросы с собеседований

<details>
<summary>Чем компонент отличается от модуля?</summary>


Описанием типов и границей, через которую не видна память.


</details>

<details>
<summary>Что такое WIT?</summary>


Язык описания интерфейсов между компонентами.


</details>

<details>
<summary>Чем `interface` отличается от `world`?</summary>


Набор функций и типов против полного списка импортов и экспортов.


</details>

<details>
<summary>Делят ли компоненты память?</summary>


Нет, данные копируются.


</details>

<details>
<summary>Зачем `resource`?</summary>


Держать большое внутри и передавать номер.


</details>

<details>
<summary>Что делает канонический ABI?</summary>


Определяет, как типы переводятся в числа и память.


</details>

<details>
<summary>Как запустить компонент в браузере?</summary>


Перевести через `jco`.


</details>

<details>
<summary>Когда `wasm-bindgen` лучше?</summary>


Когда нужен только JavaScript и доступ к DOM.


</details>

<details>
<summary>Как развивать интерфейс?</summary>


Версией пакета, несовместимое — новой старшей.


</details>

<details>
<summary>Почему плагин на JavaScript такой большой?</summary>


Внутри движок языка.


</details>

## Чек-лист code review

- У пакета WIT есть версия.
- Вызовы крупные, большие данные — ресурсом.
- Ошибки — `variant`, а не строка.
- Нет паники на входных данных.
- Список импортов готового файла просмотрен.
- Описание WIT берётся из одного места.

## Связанные материалы

- [WASI](../06-wasi/overview.ru.md)
- [Встраивание](../08-embedding/overview.ru.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [FFI в Rust](../../../rust-systems/modules/04-ffi/overview.ru.md)

## Источники

- [Canonical ABI](https://github.com/WebAssembly/component-model/blob/main/design/mvp/CanonicalABI.md)
- [WIT specification](https://github.com/WebAssembly/component-model/blob/main/design/mvp/WIT.md)
- [Crate wit-bindgen](https://github.com/bytecodealliance/wit-bindgen)
