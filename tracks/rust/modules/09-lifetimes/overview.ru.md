---
title: "09 · Времена жизни"
lang: ru
track: rust
kind: module
doc: overview
slug: 09-lifetimes
part: 2
levels: [1, 2, 3, 4]
tags: [rust, lifetimes, borrowing, references]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 09 · Времена жизни

🌐 **Русский** · [English](overview.en.md)

> Время жизни — это область, в которой ссылка действительна. Аннотации ничего не продлевают: они описывают связи между ссылками, чтобы компилятор мог их проверить.

## Коротко

Аннотации, опускание, структуры со ссылками и характерные ошибки показаны настоящим выводом Rust 1.100.1.

## Ключевые идеи

- Аннотация связывает результат с входами.
- Часто аннотации выводятся по правилам опускания.
- Структура со ссылкой не переживёт источник.
- `'static` — «может жить сколько угодно».
- Проще хранить значение, чем ссылку.

## Минимальный пример

```rust
// The result lives no longer than both arguments.
fn longest<'a>(a: &'a str, b: &'a str) -> &'a str {
    if a.len() >= b.len() { a } else { b }
}

fn main() {
    let first = String::from("borrowing");
    let second = String::from("rules");
    println!("{}", longest(&first, &second));
}
```

```text
borrowing
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Функция возвращает часть аргумента | аннотация или опускание |
| Временный разбор без копий | структура с `'a` |
| Долгоживущие данные | владеть: `String`, `Vec` |
| Передать в поток | `move`, `Arc` или `thread::scope` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | аннотации, опускание, структуры со ссылками |
| [2. Продвинутая теория](advanced.ru.md) | несколько параметров, static, вариантность |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 09-lifetimes level 5` |
| 6. Тесты | пока не создан — `/learn rust 09-lifetimes level 6` |

## Связанные материалы

- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [Span и Memory в C#](../../../csharp/modules/12a-span-and-memory/overview.ru.md)
- [Замыкания и итераторы в Rust](../10-closures-and-iterators/overview.ru.md)
- [Умные указатели в Rust](../11-smart-pointers/overview.ru.md)
- [Продвинутая система типов Rust](../16-advanced-types/overview.ru.md)
