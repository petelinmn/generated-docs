---
title: "08 · Трейты и дженерики: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 08 · Трейты и дженерики: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Правило сирот

```rust
use std::fmt;

impl fmt::Display for Vec<u8> {
    fn fmt(&self, f: &mut fmt::Formatter) -> fmt::Result {
        write!(f, "bytes")
    }
}

fn main() {}
```

```text
error[E0117]: only traits defined in the current crate can be implemented for types defined outside of the crate
 --> main.rs:3:1
  |
3 | impl fmt::Display for Vec<u8> {
  | ^^^^^^^^^^^^^^^^^^^^^^-------
  |                       |
  |                       `Vec` is not defined in the current crate
  |
  = note: impl doesn't have any local type before any uncovered type parameters
  = note: for more information see https://doc.rust-lang.org/reference/items/implementations.html#orphan-rules
  = note: define and implement a trait or new type instead
```

Реализация допустима, только если ваш крейт объявил трейт или тип. Иначе два крейта могли бы дать противоречащие реализации. Обходы:

```rust
// An extension trait implemented for every type that is Display.
trait Shout {
    fn shout(&self) -> String;
}

impl<T: std::fmt::Display> Shout for T {
    fn shout(&self) -> String {
        self.to_string().to_uppercase()
    }
}

struct Wrapper(Vec<String>); // a newtype gets around the orphan rule

impl std::fmt::Display for Wrapper {
    fn fmt(&self, f: &mut std::fmt::Formatter) -> std::fmt::Result {
        write!(f, "[{}]", self.0.join(", "))
    }
}

fn main() {
    println!("{} {}", "abc".shout(), true.shout());
    println!("{}", Wrapper(vec!["a".into(), "b".into()]).shout());
}
```

```text
ABC TRUE
[A, B]
```

## Мономорфизация и const-дженерики

Для каждого набора конкретных типов компилятор создаёт свою копию кода: вызовы прямые и встраиваются, но растут время компиляции и бинарный файл. Тяжёлую необобщённую часть выносят во внутреннюю обычную функцию.

```rust
use std::any::type_name;

struct Matrix<const R: usize, const C: usize>([[i32; C]; R]);

impl<const R: usize, const C: usize> Matrix<R, C> {
    fn transpose(&self) -> Matrix<C, R> {
        Matrix(std::array::from_fn(|c| {
            std::array::from_fn(|r| self.0[r][c])
        }))
    }
}

fn name<T>(_: &T) -> &'static str {
    type_name::<T>()
}

fn main() {
    let m = Matrix([[1, 2, 3], [4, 5, 6]]);
    println!("{:?}", m.transpose().0);
    println!("{}", name(&1u8));
}
```

```text
[[1, 4], [2, 5], [3, 6]]
u8
```

> ⚠️ Проверить: 

## Стандартные трейты

| Трейт | Что даёт |
|---|---|
| `Clone`, `Copy` | явное и неявное копирование |
| `Debug`, `Display` | вывод для разработчика и для пользователя |
| `PartialEq`, `Eq` | `==`; `Eq` — каждое значение равно себе |
| `PartialOrd`, `Ord` | сравнение; `Ord` — полный порядок |
| `Hash` | ключ в хеш-коллекциях |
| `Default` | значение по умолчанию |
| `From`, `TryFrom`, `FromStr` | преобразования и разбор |
| `AsRef`, `Borrow` | взгляд на значение как на другой тип |
| `Deref` | поведение умного указателя |
| `Drop` | код при освобождении |
| `Iterator`, `IntoIterator`, `FromIterator` | итерация и сбор |
| `Send`, `Sync` | передача и разделение между потоками |

## Вопросы с собеседований

<details><summary>1. Что такое реализация по умолчанию?</summary>

Тело метода в самом трейте.

→ [основы](basics.ru.md#трейты)

</details>

<details><summary>2. Зачем ограничения?</summary>

Они разрешают операции над `T`.

→ [основы](basics.ru.md#дженерики)

</details>

<details><summary>3. Что значит `impl Trait` в результате?</summary>

Скрытый конкретный тип.

→ [основы](basics.ru.md#формы-записи-ограничений)

</details>

<details><summary>4. Из чего состоит `&dyn Trait`?</summary>

Из указателей на данные и vtable.

→ [продвинутая](advanced.ru.md#dyn-trait)

</details>

<details><summary>5. Почему трейт с `-> Self` не годится для `dyn`?</summary>

Конкретный тип неизвестен.

→ [продвинутая](advanced.ru.md#dyn-trait)

</details>

<details><summary>6. Что реализовать, чтобы получить `into`?</summary>

`From`.

→ [продвинутая](advanced.ru.md#from-и-into)

</details>

<details><summary>7. Ассоциированный тип или параметр?</summary>

Тип — один выбор на реализацию.

→ [продвинутая](advanced.ru.md#ассоциированные-типы)

</details>

<details><summary>8. Что запрещает правило сирот?</summary>

Чужой трейт для чужого типа.

→ [эксперт](expert.ru.md#правило-сирот)

</details>

<details><summary>9. Что такое мономорфизация?</summary>

Копия кода на каждый набор типов.

→ [эксперт](expert.ru.md#мономорфизация-и-const-дженерики)

</details>

<details><summary>10. Чем `Eq` отличается от `PartialEq`?</summary>

Гарантирует `x == x`.

→ [эксперт](expert.ru.md#стандартные-трейты)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Структуры, перечисления, шаблоны](../../modules/03-structs-enums-and-patterns/overview.ru.md)
- [Интерфейсы в Go](../../../golang/modules/04-interfaces/overview.ru.md)
- [Дженерики в Go](../../../golang/modules/08-generics-and-iterators/overview.ru.md)
- [Интерфейсы и записи в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)

## Источники

- [The Book: generics and traits](https://doc.rust-lang.org/book/ch10-00-generics.html)
- [The Book: trait objects](https://doc.rust-lang.org/book/ch18-02-trait-objects.html)
- [Reference: traits](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: orphan rules](https://doc.rust-lang.org/reference/items/implementations.html#orphan-rules)
- [std::ops](https://doc.rust-lang.org/std/ops/)
- [std::convert](https://doc.rust-lang.org/std/convert/)
