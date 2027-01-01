---
title: "01 · Модель WebAssembly: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# 01 · Модель WebAssembly: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модули и crates](../../../rust/modules/06-modules-and-crates/overview.ru.md), основы [JavaScript](../../../javascript/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Магазин считает цену заказа на сервере и хочет показать ту же цену на странице сразу, без запроса. Писать расчёт второй раз на JavaScript — значит однажды получить две разные цены. Rust можно собрать в файл, который выполнит браузер. К концу модуля читатель умеет:

- объяснить, что такое модуль, экземпляр и линейная память;
- собрать функцию и вызвать её из JavaScript;
- передать массив, имея только числа.

## Модель: мастер за стеклом

Представьте мастера в закрытой комнате со стеклом. Ему передают записки **с числами**, он отдаёт записку с числом. В комнате стоит длинный стол с пронумерованными местами: это память. Через окошко до стола дотягиваются и снаружи. Телефона в комнате нет, пока его не поставят.

```mermaid
flowchart LR
  subgraph W["экземпляр модуля"]
    F["функции"] --> M["линейная память<br>байты 0, 1, 2 …"]
  end
  J["JavaScript"] -->|"total(450, 3)"| F
  J <-->|"memory.buffer"| M
  F -->|"только импорты"| J
```

- **Модуль** — скомпилированный файл, как класс.
- **Экземпляр** (instance) — модуль с собственной памятью, как объект. Их можно создать много.

## Подготовка

```bash
rustup target add wasm32-unknown-unknown
```

В названии цели: 32-битные адреса, неизвестный производитель, неизвестная система — то есть никакой. Ещё нужны Node.js и `wasm-tools`.

`Cargo.toml`:

```toml
[package]
name = "price"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]
```

`cdylib` велит собрать файл, который загружает кто-то снаружи.

## Первый вызов

Код — в [обзоре](overview.ru.md). `extern "C"` фиксирует способ передачи аргументов, `no_mangle` оставляет имя. Последняя команда печатает то, что видно снаружи: память и три функции.

`call.mjs`:

```js
import { readFile } from 'node:fs/promises'

const { instance } = await WebAssembly.instantiate(await readFile('price.wasm'))
const { total, prices, sum, memory } = instance.exports

console.log(total(450, 3))

// The same bytes are seen by both sides.
const cells = new Uint32Array(memory.buffer, prices(), 100)
cells.set([450, 900, 300])
console.log(sum(3), 'at address', prices() > 0)
```

```bash
node call.mjs
```

```text
1350
1650 at address true
```

1. `instantiate` проверяет файл, компилирует и создаёт экземпляр.
2. `total(450, 3)` — обычный вызов функции, без сервера и без копий.
3. Массив так не передать: у функции WASM бывают только числа.

## Массив через память

`prices()` возвращает адрес — просто число, место на столе. JavaScript создаёт **вид** (`Uint32Array`) на ту же память, начиная с этого адреса, и кладёт три цены. Потом говорит функции, сколько их.

Ни одна сторона не знает о типах другой. Если написать `Float32Array`, ошибки не будет, будут неверные числа.

Так устроена вся передача строк и структур. В [модуле 02](../02-first-module/overview.ru.md) это сделано вручную, а начиная с третьего эту работу берёт на себя `wasm-bindgen`.

## Когда использовать

| | WASM | JavaScript | Сервер |
|---|---|---|---|
| скорость расчётов | высокая, ровная | высокая после разогрева | любая |
| доступ к странице | через JavaScript | прямой | нет |
| готовый код на Rust | да | переписать | да |
| задержка | нет | нет | сеть |

**Не подходит:** скрыть алгоритм. Файл скачивает каждый, и его можно разобрать.

## Попробуйте сами

<details>
<summary>Передайте в `total` строку `'450'`.</summary>


JavaScript приведёт её к числу: ответ 1350. Проверки типов на границе нет.


</details>

<details>
<summary>Что будет с `sum(200)`?</summary>


Паника в Rust: срез короче. Для JavaScript это исключение `RuntimeError`.


</details>

## Ошибки новичка

- ❌ Ждать, что функция примет массив или строку → ✅ адрес и длина.
- ❌ `println!` в `wasm32-unknown-unknown` → ✅ молчит: выводить некуда.
- ❌ Собирать без `--release` → ✅ файл в тысячи раз больше.
- ❌ Забыть `crate-type` → ✅ без `cdylib` файла `.wasm` не будет.

## Итоги

- Модуль — код, экземпляр — код с памятью.
- Через границу идут числа, остальное лежит в общей памяти.
- Без импортов модуль не может ничего, кроме счёта.

**Дальше:** та же функция на настоящей странице и первые строки — [модуль 02](../02-first-module/overview.ru.md).

## Связанные материалы

- [Первый модуль в браузере](../02-first-module/overview.ru.md)
- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)
- [Граница с другим языком](../../../rust-systems/modules/04-ffi/overview.ru.md)
- [WebAssembly в Blazor](../../../blazor/modules/16-webassembly-in-depth/overview.ru.md)

## Источники

- [MDN: WebAssembly concepts](https://developer.mozilla.org/en-US/docs/WebAssembly/Guides/Concepts)
- [rustc: wasm32-unknown-unknown](https://doc.rust-lang.org/rustc/platform-support/wasm32-unknown-unknown.html)
- [WebAssembly specification](https://webassembly.github.io/spec/core/)
