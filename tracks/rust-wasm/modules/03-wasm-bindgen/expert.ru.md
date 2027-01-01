---
title: "03 · wasm-bindgen: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# 03 · wasm-bindgen: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Что внутри

```bash
wasm-tools print pkg/cart_bg.wasm | grep -E "^  \((export|import)" | cut -c1-90
sed -n '/^    find(name)/,/^    }/p' pkg/cart.js
```

```text
  (import "./cart_bg.js" "__wbg___wbindgen_throw_5fdf39e2e70b75b3" (func $"wasm_bindgen[5f
  (import "./cart_bg.js" "__wbg_Error_02b8ce375795f720" (func $"wasm_bindgen[5f6e513666b6a
  (import "./cart_bg.js" "__wbindgen_init_externref_table" (func (;2;) (type 0)))
  (import "./cart_bg.js" "__wbindgen_generic_0000000000000001" (func $"Ref(String) -> Exte
  (export "memory" (memory 0))
  (export "__wbg_cart_free" (func $__wbg_cart_free))
  (export "cart_add" (func $"cart_add multivalue shim"))
  (export "cart_find" (func $cart_find))
  (export "cart_names" (func $"cart_names multivalue shim"))
  (export "cart_new" (func $cart_new))
  (export "cart_total" (func $cart_total))
  (export "__instance_terminated" (global 1))
  (export "__abort_handler" (global 2))
  (export "__wbindgen_externrefs" (table $__wbindgen_externrefs))
  (export "__wbindgen_malloc" (func $__wbindgen_malloc))
  (export "__wbindgen_realloc" (func $__wbindgen_realloc))
  (export "__wbindgen_free" (func $__wbindgen_free))
  (export "__externref_table_dealloc" (func $__externref_table_dealloc))
  (export "__externref_drop_slice" (func $__externref_drop_slice))
  (export "__wbindgen_start" (func 2))
    find(name) {
        const ptr0 = passStringToWasm0(name, wasm.__wbindgen_malloc, wasm.__wbindgen_realloc);
        const len0 = WASM_VECTOR_LEN;
        const ret = wasm.cart_find(this.__wbg_ptr, ptr0, len0);
        return ret === Number.MAX_SAFE_INTEGER ? undefined : ret;
    }
```

- `cart_add`, `cart_find` — ваши методы, принимают числа.
- `__wbindgen_malloc`, `__wbindgen_free` — место для строк, как `take` и `give` из прошлого модуля.
- `__wbindgen_externrefs` — таблица, где лежат объекты JavaScript. `JsValue` в Rust — номер в ней.
- `wasm_bindgen` пишет в файл описание типов, а программа читает его, создаёт `.js` и удаляет. Поэтому версии должны совпадать.

`Option<u32>` вернулся как число: «ничего» закодировано значением, которого у `u32` не бывает.

## Заём через границу

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

#[wasm_bindgen]
pub struct Cart { total: u32 }

#[wasm_bindgen]
impl Cart {
    #[wasm_bindgen(constructor)]
    pub fn new() -> Self { Self { total: 450 } }

    #[wasm_bindgen(getter)]
    pub fn total(&self) -> u32 { self.total }

    /// Calls JavaScript while `self` is borrowed for changes.
    pub fn update(&mut self, rule: &js_sys::Function) {
        if let Ok(new) = rule.call0(&JsValue::NULL) {
            self.total = new.as_f64().unwrap_or(0.0) as u32;
        }
    }

    /// Takes the cart away from JavaScript.
    pub fn pay(self) -> u32 { self.total }
}
```

`main.mjs`:

```js
import { Cart } from './pkg/again.js'

const cart = new Cart()
cart.update(() => {
  try {
    return cart.total // Rust is still inside update(&mut self)
  } catch (e) {
    console.log(e.message)
    return 0
  }
})
console.log(cart.pay())
try { cart.pay() } catch (e) { console.log(e.message) }
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/again.wasm
node main.mjs
```

```text
recursive use of an object detected which would lead to unsafe aliasing in rust
0
null pointer passed to rust
```

Правило «один `&mut`» действует и здесь, но проверяется **при вызове**: внутри номерка счётчик, как у `RefCell`. Пока Rust находится в `update(&mut self)`, обратный вызов не может прочитать ту же корзину.

`pay(self)` забирает объект: номерок в JavaScript становится пустым.

## Справочник атрибутов

| Атрибут | Что делает |
|---|---|
| `constructor`, `getter`, `setter` | вид метода |
| `js_name = total`, `js_class` | другое имя |
| `start` | вызвать при загрузке |
| `skip` | не показывать поле или метод |
| `getter_with_clone` | поля `String`, `Vec` читаются копией |
| `catch`, `method`, `structural`, `extends` | описание импортов |
| `typescript_custom_section`, `unchecked_param_type` | свои типы в `.d.ts` |
| `inspectable` | поля видны в `console.log` |
| `variadic` | функция с любым числом аргументов |

Поддерживаются перечисления без данных (становятся числами) и перечисления строк. Дженерики и времена жизни в отмеченных структурах — нет: JavaScript не узнает, какой вариант нужен.

## Подвохи

- **`JsValue` не `Send`**: объект живёт в одном потоке.
- **`Clone` у `JsValue`** копирует ссылку, а не объект.
- **Исключение без `catch`** и паника **не освобождают** память и не снимают отметку заёма: следующий вызов ответит «recursive use».
- **`f64` вместо целого**: 2.5 в `u32` молча станет 2.
- **Строка с непарным суррогатом** UTF-16 испортится при переводе в UTF-8.
- **Возврат `Vec<Cart>`** создаёт отдельный номерок на каждый элемент, и каждый надо освобождать.

## Вопросы с собеседований

<details>
<summary>Что делает `wasm-bindgen`?</summary>


Создаёт код перевода типов на обеих сторонах.


</details>

<details>
<summary>Где живёт структура?</summary>


В линейной памяти, у JavaScript — указатель.


</details>

<details>
<summary>Почему важны одинаковые версии?</summary>


Программа читает описание, которое оставил crate; его формат меняется.


</details>

<details>
<summary>Что такое `JsValue`?</summary>


Номер объекта JavaScript в таблице ссылок.


</details>

<details>
<summary>Как ошибка попадает в JavaScript?</summary>


`Result::Err` становится исключением.


</details>

<details>
<summary>Кто освободит объект?</summary>


`free()`, `using` или, может быть, сборщик мусора.


</details>

<details>
<summary>Почему «recursive use of an object»?</summary>


Повторный вход, пока объект занят через `&mut`.


</details>

<details>
<summary>Чем `--target web` отличается от `bundler`?</summary>


Загружает `.wasm` сам через `init()`.


</details>

<details>
<summary>Как передать объект?</summary>


`serde-wasm-bindgen` или типизированный импорт.


</details>

<details>
<summary>Чем плох импорт без `catch`?</summary>


Исключение пройдёт мимо деструкторов.


</details>

## Чек-лист code review

- На границе мало функций, они крупные.
- Логика не знает о `JsValue`.
- Импорты, которые могут бросить, — с `catch`.
- Большие объекты освобождаются явно.
- Обратный вызов не делается из `&mut self`.
- Версии зафиксированы в `Cargo.lock` и в CI.

## Связанные материалы

- [Первый модуль в браузере](../02-first-module/overview.ru.md)
- [Web API из Rust](../04-web-apis/overview.ru.md)
- [serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [JavaScript interop в Blazor](../../../blazor/modules/11-js-interop/overview.ru.md)

## Источники

- [What does wasm-bindgen generate](https://wasm-bindgen.github.io/wasm-bindgen/contributing/design/index.html)
- [Attributes on exports](https://wasm-bindgen.github.io/wasm-bindgen/reference/attributes/on-rust-exports/index.html)
- [Weak references](https://wasm-bindgen.github.io/wasm-bindgen/reference/weak-references.html)
