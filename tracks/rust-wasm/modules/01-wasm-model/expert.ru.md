---
title: "01 · Модель WebAssembly: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# 01 · Модель WebAssembly: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Стековая машина

У WASM есть и текстовая запись — WAT. Команды берут аргументы со стека и кладут ответ обратно:

`total.wat`:

```wat
(module
  (import "shop" "discount" (func $discount (param i32) (result i32)))
  (memory (export "memory") 1)            ;; one page: 64 KB
  (data (i32.const 16) "sencha")          ;; bytes at address 16

  (func (export "total") (param $price i32) (param $count i32) (result i32)
    (local $full i32)
    local.get $price      ;; stack: price
    local.get $count      ;; stack: price count
    i32.mul               ;; stack: full
    local.set $full       ;; stack: empty
    local.get $full
    local.get $full
    local.get $count
    call $discount        ;; stack: full full percent
    i32.mul
    i32.const 100
    i32.div_u             ;; stack: full, what is taken off
    i32.sub))
```

```bash
wasm-tools parse total.wat -o total.wasm
wc -c < total.wasm
wasm-tools objdump total.wasm
```

```text
158
  types                                  |        0xa -       0x16 |        12 bytes | 2 count
  imports                                |       0x18 -       0x29 |        17 bytes | 1 count
  functions                              |       0x2b -       0x2d |         2 bytes | 1 count
  memories                               |       0x2f -       0x32 |         3 bytes | 1 count
  exports                                |       0x34 -       0x46 |        18 bytes | 2 count
  code                                   |       0x48 -       0x63 |        27 bytes | 1 count
  data                                   |       0x65 -       0x71 |        12 bytes | 1 count
  custom "name"                          |       0x78 -       0x9e |        38 bytes | 1 count
```

158 байтов на весь модуль. Файл делится на **секции**:

| Секция | Что в ней |
|---|---|
| types | виды функций |
| imports, exports | связь с миром |
| functions, code | какие функции и их тела |
| memories, data | память и начальные байты |
| tables, elements | таблицы функций: для `dyn Trait` и указателей на функции |
| custom | имена, отладка, версии инструментов |

Секции идут в заданном порядке, поэтому браузер компилирует функции, пока файл ещё скачивается.

Функция `total` из Rust выглядит так же просто:

```bash
wasm-tools print price.wasm | sed -n '/^  (func \$total/,/^  )/p'
```

```text
  (func $total (;2;) (type 2) (param i32 i32) (result i32)
    local.get 1
    local.get 0
    i32.mul
  )
```

## Проверка до запуска

```bash
echo '(module (func (result i32) i32.const 1 i64.const 2 i32.add))' > bad.wat
wasm-tools parse bad.wat -o bad.wasm && wasm-tools validate bad.wasm
```

```text
error: func 0 failed to validate

Caused by:
    0: type mismatch: expected i32, found i64 (at offset 0x1c)
```

**Валидация** проходит по коду один раз и следит за типами на стеке. После неё невозможны прыжок в середину команды, порча адреса возврата, обращение к чужой локальной переменной. Остаётся проверять при работе только память, таблицы и деление.

Чего она **не** проверяет: логику внутри линейной памяти. Переполнение буфера в коде на C по-прежнему испортит соседние данные модуля, но не хозяина.

## Почему это быстро

- Типы известны, ничего не угадывается: скорость ровная с первого вызова.
- Движки компилируют в два прохода: быстро и просто, затем горячее — с оптимизацией.
- Проверку границ памяти делает сам процессор: резервируют 4 ГБ адресов, и выход попадает на защищённую страницу.

## Возможности

Формат расширяют отдельными предложениями. Цель `wasm32-unknown-unknown` включает те, что давно есть везде.

| Возможность | Включено по умолчанию |
|---|---|
| изменяемые глобальные, знаковое расширение, bulk memory, несколько ответов, reference types | да |
| SIMD (`simd128`) | нет: `-C target-feature=+simd128` |
| потоки и атомики | нет, см. [модуль 11](../11-threads-and-limits/overview.ru.md) |
| хвостовые вызовы, исключения | нет |
| сборщик мусора (WasmGC) | не для Rust: для Kotlin, Dart, Java |
| 64-битная память | цель `wasm64-unknown-unknown`, без готовой `std` |

## Подвохи

- **Адрес 0 — обычная память**: чтение по нему не падает. Rust нулевых ссылок не даёт, а код на C ошибётся молча.
- **Стек Rust** лежит в линейной памяти (1 МБ) и виден снаружи. Второй стек, самого движка, — нет.
- **4 ГБ** — предел 32-битных адресов, а браузеры иногда дают меньше.
- **`usize` — 32 бита**: `as usize` от `u64` срежет старшее.
- **NaN** может отличаться битами на разных машинах — единственная неопределённость в базовом наборе.
- **`u128` и структуры по значению** в `extern "C"` передаются не так, как кажется: берите указатели.

## Вопросы с собеседований

<details>
<summary>Чем модуль отличается от экземпляра?</summary>


Код против кода с памятью и состоянием.


</details>

<details>
<summary>Какие типы проходят через границу?</summary>


`i32`, `i64`, `f32`, `f64`, ещё `v128` и ссылки; не строки.


</details>

<details>
<summary>Как передать массив?</summary>


Записать в линейную память и передать адрес с длиной.


</details>

<details>
<summary>Может ли модуль прочитать файл?</summary>


Только если ему дали такую функцию.


</details>

<details>
<summary>Что такое ловушка?</summary>


Остановка вызова: для JavaScript — `RuntimeError`.


</details>

<details>
<summary>Почему вид на память стал пустым?</summary>


Память выросла, прежний буфер отсоединён.


</details>

<details>
<summary>Почему `u32` пришёл отрицательным?</summary>


У `i32` знака нет, JavaScript читает его как знаковый.


</details>

<details>
<summary>Что даёт валидация?</summary>


Гарантию типов и переходов до запуска.


</details>

<details>
<summary>WASM быстрее JavaScript?</summary>


В расчётах часто, но вызовы DOM идут через JavaScript. Мерить.


</details>

<details>
<summary>Можно ли скрыть в нём ключ?</summary>


Нет, файл разбирается.


</details>

## Чек-лист code review

- Адреса и длины от другой стороны проверяются.
- Виды на память создаются после вызовов.
- `u32` читают через `>>> 0`.
- После ловушки экземпляр заменяют.
- Импортов столько, сколько нужно.
- В файле нет секретов.

## Связанные материалы

- [Первый модуль в браузере](../02-first-module/overview.ru.md)
- [Rust без стандартной библиотеки](../../../rust-systems/modules/11-no-std-and-runtime/overview.ru.md)
- [Граница с другим языком](../../../rust-systems/modules/04-ffi/overview.ru.md)
- [WebAssembly в Blazor](../../../blazor/modules/16-webassembly-in-depth/overview.ru.md)

## Источники

- [WebAssembly: binary format](https://webassembly.github.io/spec/core/binary/modules.html)
- [WebAssembly features](https://webassembly.org/features/)
- [wasm-tools](https://github.com/bytecodealliance/wasm-tools)
