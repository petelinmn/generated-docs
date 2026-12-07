---
title: "02 · Владение и заимствование"
lang: ru
track: rust
kind: module
doc: overview
slug: 02-ownership-and-borrowing
part: 1
levels: [1, 2, 3, 4]
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-04
---

# 02 · Владение и заимствование

🌐 **Русский** · [English](overview.en.md)

> У каждого значения есть один владелец; когда он выходит из области видимости, значение освобождается. Одолжить значение можно по ссылке — по правилам, которые проверяет компилятор.

## Коротко

Перемещения, ссылки, порядок освобождения и ошибки проверки заимствований показаны настоящим выводом компилятора Rust 1.100.1.

## Ключевые идеи

- Присваивание и передача в функцию перемещают значение.
- Простые типы (`Copy`) копируются.
- Либо одна `&mut`, либо сколько угодно `&`.
- Ссылка не переживает значение.
- Значение освобождается детерминированно, без сборщика мусора.

## Минимальный пример

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    let first = &v[0];
    v.push(4); // may reallocate and leave `first` dangling
    println!("{first}");
}
```

```text
error[E0502]: cannot borrow `v` as mutable because it is also borrowed as immutable
 --> main.rs:4:5
  |
3 |     let first = &v[0];
  |                  - immutable borrow occurs here
4 |     v.push(4); // may reallocate and leave `first` dangling
  |     ^^^^^^^^^ mutable borrow occurs here
5 |     println!("{first}");
  |                ----- immutable borrow later used here
```

## Когда использовать и когда нет

| Функции нужно | Параметр |
|---|---|
| только прочитать | `&T`, лучше `&str` и `&[T]` |
| изменить | `&mut T` |
| забрать себе или сохранить | `T` |
| маленькое `Copy`-значение | `T` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | перемещение, Copy, ссылки, срезы |
| [2. Продвинутая теория](advanced.ru.md) | проверка заимствований на практике, mem::take |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust 02-ownership-and-borrowing level 5` |
| 6. Тесты | пока не создан — `/learn rust 02-ownership-and-borrowing level 6` |

## Связанные материалы

- [01 · Основы и Cargo](../../modules/01-basics-and-cargo/overview.ru.md)
- [Срезы и общая память в Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md)
- [Память и GC в .NET](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Структуры, перечисления и шаблоны в Rust](../03-structs-enums-and-patterns/overview.ru.md)
- [Коллекции и строки в Rust](../04-collections-and-strings/overview.ru.md)
- [Времена жизни в Rust](../09-lifetimes/overview.ru.md)
- [Умные указатели в Rust](../11-smart-pointers/overview.ru.md)
- [Unsafe и FFI в Rust](../18-unsafe-and-ffi/overview.ru.md)
