---
title: "09 · Размер и скорость"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 09-size-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# 09 · Размер и скорость

🌐 **Русский** · [English](overview.en.md)

> 50 килобайтов ради одной строки «чай: цена» — и 14 после пяти настроек и отказа от `format!`.

## Коротко

Модуль показывает, из чего складывается размер `.wasm`, как его уменьшить и когда код на Rust действительно быстрее JavaScript.

## Ключевые идеи

- Сначала измерить, потом менять.
- Размер: `opt-level`, `lto`, `panic`, затем `wasm-opt`.
- `format!` и паника с текстом весят больше вашей логики.
- Вызов с числами дёшев, строки и мелкие вызовы — нет.
- Выигрыш дают большие расчёты внутри, 64-битные числа и SIMD.

## Минимальный пример

```bash

```

```text
                                               bytes    gzip
release                                        50234   19728
+ lto, codegen-units = 1                       46348   18134
+ opt-level = z                                41233   17204
+ panic = "abort"                              41233   17204
+ wasm-opt -Oz --strip-debug                   31900   15103
+ without format!                              13775    6278
```

Каждая строка добавляет одну настройку к предыдущим.

## Когда применять и когда нет

| Случай | Что делать |
|---|---|
| страница для покупателей | уменьшать, сжимать, грузить по требованию |
| расчёт на сервере | `opt-level = 3`, размер не важен |
| обработка DOM | Rust не ускорит |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | из чего складывается размер, настройки сборки |
| [2. Продвинутая теория](advanced.ru.md) | цена границы, измерение, SIMD |
| [3. Экспертная теория](expert.ru.md) | сравнение с JavaScript, профилирование, загрузка, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 09-size-and-performance level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 09-size-and-performance level 6` |

## Связанные материалы

- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [Тестирование и отладка](../10-testing-and-debugging/overview.ru.md)
- [Потоки и ограничения](../11-threads-and-limits/overview.ru.md)
- [Системное программирование на Rust](../../../rust-systems/overview.ru.md)
- [Web Vitals](../../../web-platform/modules/14-web-vitals/overview.ru.md)
