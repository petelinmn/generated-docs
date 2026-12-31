---
title: "10 · Замыкания и итераторы"
lang: ru
track: rust
kind: module
doc: overview
slug: 10-closures-and-iterators
part: 2
levels: [1, 2, 3, 4]
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 10 · Замыкания и итераторы

🌐 **Русский** · [English](overview.en.md)

> Замыкания захватывают переменные из окружения, а итераторы ленивы: цепочка преобразований выполняется, только когда результат кто-то потребляет.

## Коротко

Захват, три трейта замыканий, адаптеры, ленивость и свои итераторы проверены запуском на Rust 1.100.1.

## Ключевые идеи

- Замыкание захватывает минимально необходимым способом.
- `Fn`, `FnMut`, `FnOnce` описывают, что оно делает с захваченным.
- Адаптеры ленивы, потребители запускают цепочку.
- Достаточно реализовать `next`, чтобы получить все адаптеры.
- Тип коллекции для `collect` задаёт вызывающий.

## Минимальный пример

```rust
fn main() {
    let words = ["apple", "fig", "banana", "kiwi"];
    let long: Vec<String> = words
        .iter()
        .filter(|w| w.len() > 3)
        .map(|w| w.to_uppercase())
        .collect();
    println!("{long:?}");

    let total: usize = words.iter().map(|w| w.len()).sum();
    println!("{total} {:?}", words.iter().position(|w| *w == "fig"));
    println!(
        "{} {}",
        words.iter().any(|w| w.starts_with('k')),
        words.iter().all(|w| w.len() > 3)
    );
    println!("{:?}", words.iter().max_by_key(|w| w.len()));
}
```

```text
["APPLE", "BANANA", "KIWI"]
18 Some(1)
true false
Some("banana")
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Преобразовать и отфильтровать | цепочка адаптеров |
| Сложная логика с ранним выходом | обычный `for` |
| Вернуть замыкание | `impl Fn` или `Box<dyn Fn>` |
| Хранить функцию без захвата | указатель `fn` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | замыкания, адаптеры, collect |
| [2. Продвинутая теория](advanced.ru.md) | Fn, FnMut, FnOnce, свои итераторы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 10-closures-and-iterators level 5` |
| 6. Тесты | пока не создан — `/learn rust 10-closures-and-iterators level 6` |

## Связанные материалы

- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- [Итераторы и генераторы в Python](../../../python/modules/07-iterators-and-generators/overview.ru.md)
- [Многопоточность в Rust](../12-concurrency/overview.ru.md)
- [Async и Tokio в Rust](../13-async-and-tokio/overview.ru.md)
- [06 · Потоки значений (Rust async)](../../../rust-async/modules/06-streams/overview.ru.md)
