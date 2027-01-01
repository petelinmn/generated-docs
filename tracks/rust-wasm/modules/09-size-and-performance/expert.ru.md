---
title: "09 · Размер и скорость: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# 09 · Размер и скорость: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Что делает движок

V8 компилирует WebAssembly дважды: сначала быстро и просто (Liftoff), затем часто вызываемые функции — с оптимизацией (TurboFan). Поэтому:

- первый вызов не показывает скорости;
- замер должен длиться дольше прогрева;
- сам код стабильнее, чем у JavaScript: типы известны, возврата к медленному пути из-за смены типа нет.

Каждое обращение к памяти проверяет границы. На 64-битных системах движок обходится без явной проверки: резервирует адресное пространство и ловит промах аппаратно. Проверки индексов самого Rust остаются, от них помогают итераторы.

## Загрузка

| Приём | Зачем |
|---|---|
| `Content-Type: application/wasm` | `instantiateStreaming` компилирует во время загрузки |
| brotli, имя файла с хешем, долгий кэш | второй визит без сети; движок кэширует и машинный код |
| `<link rel="modulepreload">`, `fetch` заранее | убрать ожидание |
| `import()` при первом нужде | не платить на первом экране |
| разбить на два `.wasm` | редкое отдельно, но `std` повторится |

## Профилирование

1. Вкладка Performance браузера показывает функции WASM по именам, если осталась секция `name`. Соберите с `debug = 1` и `wasm-bindgen --keep-debug`.
2. Своя отметка: `performance.mark` и `measure` через `web-sys`.
3. Сам алгоритм — `criterion` на обычной сборке. Это быстрее и точнее, но цену границы не видит.

## Память

- Линейная память только растёт. Один пик в 500 МБ останется до закрытия страницы. Большую работу выносят в Worker, который потом завершают.
- Распределитель по умолчанию — dlmalloc, около 6–10 КБ. Маленькие замены экономят несколько килобайтов ценой скорости.
- `Vec::with_capacity` вдвойне полезен: меньше копий и меньше пик.

## Подвохи

- **`memory.grow`** отсоединяет все представления в JavaScript.
- **`wasm-opt` на файле до `wasm-bindgen`** может убрать описания: сначала `wasm-bindgen`.
- **`-O3` у `wasm-opt`** после `opt-level = "z"` увеличит файл.
- **`u64` в подписи** на стороне JavaScript — `BigInt`: граница съест часть выигрыша.
- **Строки исходных путей** в `data` — от сообщений паник; их сокращает `--remap-path-prefix` или `-Zlocation-detail=none` на nightly.
- **Relaxed SIMD** может дать разный ответ на разных процессорах.

## Вопросы с собеседований

<details>
<summary>Всегда ли WASM быстрее JavaScript?</summary>


Нет: простой код вровень, граница стоит денег.


</details>

<details>
<summary>Из чего складывается размер?</summary>


Код, данные, имена; часто форматирование и паники.


</details>

<details>
<summary>Что делает `wasm-opt`?</summary>


Оптимизирует готовый `.wasm`, чего не сделал LLVM.


</details>

<details>
<summary>Почему `format!` тяжёлый?</summary>


Тянет общую печать, дроби и выравнивание.


</details>

<details>
<summary>Почему строки дороже чисел?</summary>


Память, перекодирование, освобождение.


</details>

<details>
<summary>Как избежать копии массива?</summary>


Держать данные в WASM, давать представление.


</details>

<details>
<summary>Чем опасно представление?</summary>


Отсоединится при росте памяти.


</details>

<details>
<summary>Что даёт LTO?</summary>


Общую оптимизацию и удаление лишнего между crate.


</details>

<details>
<summary>Как включить SIMD?</summary>


`-C target-feature=+simd128`.


</details>

<details>
<summary>Можно ли уменьшить занятую память?</summary>


Нет, только создать экземпляр заново.


</details>

## Чек-лист code review

- Размер сжатого файла проверяется в CI.
- На границе нет вызовов в цикле.
- Ускорение подтверждено замером против хорошего JavaScript.
- Тяжёлые crate оправданы.
- Представления не хранятся.
- `.wasm` отдаётся с верным типом и сжатием.

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Тестирование и отладка](../10-testing-and-debugging/overview.ru.md)
- [Потоки и ограничения](../11-threads-and-limits/overview.ru.md)
- [Системное программирование на Rust](../../../rust-systems/overview.ru.md)
- [Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)

## Источники

- [V8: code caching for WebAssembly](https://v8.dev/blog/wasm-code-caching)
- [Binaryen: optimizer](https://github.com/WebAssembly/binaryen/wiki/Optimizer-Cookbook)
- [min-sized-rust](https://github.com/johnthagen/min-sized-rust)
