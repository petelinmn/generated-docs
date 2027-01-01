---
title: "03 · wasm-bindgen: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# 03 · wasm-bindgen: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [первый модуль в браузере](../02-first-module/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Строка, переданная вручную, заняла сорок строк кода и договор в комментариях. Корзина магазина — это строки, список и ошибки сразу. К концу модуля читатель умеет:

- отдать в JavaScript структуру с методами;
- вернуть список, «ничего нет» и ошибку;
- собрать пакет для Node.js и для страницы.

## Модель: гардероб

Корзина остаётся в Rust, как пальто в гардеробе. JavaScript получает номерок — небольшой объект с числом внутри. Каждый метод предъявляет номерок. Пальто наружу не выносят, поэтому копирования нет.

```mermaid
flowchart LR
  J["JavaScript<br>cart = номерок"] -->|"cart.add('сенча', …)"| G["cart.js<br>перекодирует строку"]
  G -->|"адрес, длина, числа"| R["cart_bg.wasm<br>struct Cart"]
```

`cart.js` — тот самый код, который в прошлом модуле писали руками.

## Подготовка

`Cargo.toml`:

```toml
[package]
name = "cart"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib", "rlib"]

[dependencies]
wasm-bindgen = "0.2.132"
```

Программу ставят **той же версии**, что и crate:

```bash
cargo install wasm-bindgen-cli --version 0.2.132
```

```bash
cargo build -q --release --target wasm32-unknown-unknown
wasm-bindgen --target nodejs --out-dir pkg target/wasm32-unknown-unknown/release/cart.wasm
ls pkg
```

```text
cart.d.ts
cart.js
cart_bg.wasm
cart_bg.wasm.d.ts
```

`cart_bg.wasm` — код на Rust, `cart.js` — переводчик, `.d.ts` — типы для редактора и TypeScript.

Часто вместо двух команд берут `wasm-pack build`: он делает то же и добавляет `package.json`.

## Что во что превращается

Код — в [обзоре](overview.ru.md). По строкам вывода:

| Rust | JavaScript |
|---|---|
| `#[wasm_bindgen(constructor)] new()` | `new Cart()` |
| `&str` | строка, скопированная в память Rust |
| `#[wasm_bindgen(getter)] total()` | `cart.total`, без скобок |
| `Vec<String>` | массив строк |
| `Option<u32>` | число или `undefined` |
| `Result<(), JsError>` | обычный вызов или исключение `Error` |

Описание типов составлено по тому же коду:

```bash
sed -n '/export class Cart/,/^}/p' pkg/cart.d.ts
```

```text
export class Cart {
    free(): void;
    [Symbol.dispose](): void;
    /**
     * Adds packs of tea; the price is in kopecks.
     */
    add(name: string, price: number, count: number): void;
    find(name: string): number | undefined;
    names(): string[];
    constructor();
    readonly total: number;
}
```

Комментарии `///` стали подсказками в редакторе.

## На странице

```bash
wasm-bindgen --target web --out-dir web target/wasm32-unknown-unknown/release/cart.wasm
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<ul id="lines"></ul>
<script type="module">
  import init, { Cart } from './web/cart.js'

  await init() // loads cart_bg.wasm
  const cart = new Cart()
  cart.add('sencha', 45000, 3)
  for (const name of cart.names()) {
    document.querySelector('#lines').append(Object.assign(document.createElement('li'), { textContent: name }))
  }
  console.log('total:', cart.total)
</script>
```

```text
total: 135000
on the page: sencha
```

Отличие одно: `init()` нужно дождаться. Он скачивает `cart_bg.wasm`, который лежит рядом с `cart.js`.

## Когда использовать

| | вручную | `wasm-bindgen` | компонентная модель |
|---|---|---|---|
| строки, структуры | сами | готово | готово |
| другая сторона | любая | JavaScript | любой язык |
| браузер | да | да | через перевод в JavaScript |
| лишний код | нет | несколько КБ | больше |

**Не подходит:** отдавать наружу всю программу. Чем меньше функций на границе, тем лучше: одна `checkout(order)` вместо двадцати мелких.

## Попробуйте сами

<details>
<summary>Вызовите `cart.add('сенча', -1, 1)`.</summary>


Отрицательное число станет огромным `u32`. Проверка диапазона — ваша забота.


</details>

<details>
<summary>Уберите `pub` у `total`.</summary>


Сборка откажет: наружу можно отдать только открытое.


</details>

## Ошибки новичка

- ❌ Версии программы и crate разные → ✅ одинаковые, сообщение подскажет команду.
- ❌ Править `cart.js` → ✅ он создаётся заново.
- ❌ `panic!` для ошибок ввода → ✅ `Result<_, JsError>`.
- ❌ Забыть `await init()` на странице → ✅ до первого вызова.

## Итоги

- Одна пометка — и тип виден с другой стороны.
- Структуры не копируются, строки копируются.
- Ошибки превращаются в исключения.

**Дальше:** кнопки, поля и запросы прямо из Rust — [модуль 04](../04-web-apis/overview.ru.md).

## Связанные материалы

- [Первый модуль в браузере](../02-first-module/overview.ru.md)
- [Web API из Rust](../04-web-apis/overview.ru.md)
- [serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [JavaScript interop в Blazor](../../../blazor/modules/11-js-interop/overview.ru.md)

## Источники

- [The wasm-bindgen Guide](https://wasm-bindgen.github.io/wasm-bindgen/)
- [Supported types](https://wasm-bindgen.github.io/wasm-bindgen/reference/types.html)
- [Deployment targets](https://wasm-bindgen.github.io/wasm-bindgen/reference/deployment.html)
