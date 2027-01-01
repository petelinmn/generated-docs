---
title: "17 · Макросы"
lang: ru
track: rust
kind: module
doc: overview
slug: 17-macros
part: 3
levels: [1, 2, 3, 4]
tags: [rust, macros, metaprogramming, code-generation]
versions: "Rust 1.100; edition 2024; syn 3.0; quote 1.0"
status: draft
updated: 2026-12-07
---

# 17 · Макросы

🌐 **Русский** · [English](overview.en.md)

> Макрос — это код, порождающий код при компиляции. Он принимает то, чего не может функция: переменное число аргументов, новые элементы, собственный синтаксис.

## Коротко

`macro_rules!`, гигиена, рекурсия и три вида процедурных макросов проверены запуском на Rust 1.100.1.

## Ключевые идеи

- `macro_rules!` сопоставляет токены с шаблонами и подставляет фрагменты.
- Повторения `$( … ),*` обрабатывают списки.
- Локальные переменные макроса гигиеничны.
- Процедурный макрос — функция на Rust из `TokenStream` в `TokenStream` в отдельном крейте.
- Сначала попробуйте функцию или дженерик.

## Минимальный пример

```rust
use std::collections::BTreeMap;

macro_rules! map {
    ($($key:expr => $value:expr),* $(,)?) => {{
        let mut map = BTreeMap::new();
        $( map.insert($key, $value); )*
        map
    }};
}

fn main() {
    let ages = map! {
        "ann" => 30,
        "bob" => 25, // the trailing comma is accepted
    };
    println!("{ages:?}");
}
```

```text
{"ann": 30, "bob": 25}
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Одна логика для разных типов | дженерик |
| Переменное число аргументов | `macro_rules!` |
| Однотипные `impl` или структуры | `macro_rules!` |
| Свой `derive` по полям структуры | процедурный макрос |
| Обычное вычисление | функция, `const fn` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | macro_rules!, шаблоны, повторения |
| [2. Продвинутая теория](advanced.ru.md) | гигиена, рекурсия, процедурные макросы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 17-macros level 5` |
| 6. Тесты | пока не создан — `/learn rust 17-macros level 6` |

## Связанные материалы

- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [06 · Модули и крейты](../../modules/06-modules-and-crates/overview.ru.md)
- [Рефлексия и source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Декораторы и замыкания в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [Рефлексия, unsafe и кодогенерация в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)
- [02 · Проверка запросов при компиляции (Rust databases)](../../../rust-databases/modules/02-checked-queries/overview.ru.md)
- [02 · Разбор аргументов с clap (Rust CLI)](../../../rust-cli/modules/02-clap/overview.ru.md)
