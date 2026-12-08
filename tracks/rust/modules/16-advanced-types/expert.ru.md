---
title: "16 · Продвинутая система типов: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 16 · Продвинутая система типов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Const-дженерики

```rust
#[derive(Debug)]
struct Matrix<const R: usize, const C: usize>([[i32; C]; R]);

impl<const R: usize, const C: usize> Matrix<R, C> {
    fn mul<const K: usize>(&self, other: &Matrix<C, K>) -> Matrix<R, K> {
        let mut out = [[0; K]; R];
        for (i, row) in out.iter_mut().enumerate() {
            for (j, cell) in row.iter_mut().enumerate() {
                *cell = (0..C).map(|x| self.0[i][x] * other.0[x][j]).sum();
            }
        }
        Matrix(out)
    }
}

fn main() {
    let row = Matrix([[1, 2]]); // 1x2
    let column = Matrix([[3], [4]]); // 2x1
    println!("{:?}", row.mul(&column));
    println!("{:?}", column.mul(&row));
}
```

```text
Matrix([[11]])
Matrix([[3, 6], [4, 8]])
```

Несовместимые размеры матриц не скомпилируются. Параметрами-константами могут быть целые числа, `bool` и `char`.

## Обобщённые ассоциированные типы

```rust
trait Lender {
    type Item<'a>
    where
        Self: 'a;

    // Each item borrows from the lender itself, which `Iterator` cannot express.
    fn lend<'a>(&'a mut self) -> Option<Self::Item<'a>>;
}

struct Windows {
    data: Vec<u32>,
    at: usize,
}

impl Lender for Windows {
    type Item<'a> = &'a mut [u32];

    fn lend<'a>(&'a mut self) -> Option<&'a mut [u32]> {
        let start = self.at;
        self.at += 1;
        self.data.get_mut(start..start + 2)
    }
}

fn main() {
    let mut windows = Windows {
        data: vec![1, 1, 1],
        at: 0,
    };
    while let Some(pair) = windows.lend() {
        pair[1] += pair[0];
    }
    println!("{:?}", windows.data);
}
```

```text
[1, 2, 3]
```

## Ограничения для любого времени жизни

```rust
// `for<'a>`: the closure must work with a reference of any lifetime,
// including one to a local created inside the function.
fn apply<F>(f: F) -> usize
where
    F: for<'a> Fn(&'a str) -> &'a str,
{
    let local = String::from("  padded  ");
    f(&local).len()
}

fn main() {
    println!("{}", apply(|s| s.trim()));
    println!("{}", apply(str::trim_start));
}
```

```text
6
8
```

В простых сигнатурах `Fn(&str) -> &str` компилятор подставляет `for<'a>` сам.

## Типы без значений

```rust
use std::convert::Infallible;

fn always_works() -> Result<u32, Infallible> {
    Ok(1)
}

fn stop() -> ! {
    std::process::exit(0)
}

fn main() {
    let Ok(value) = always_works(); // the error case cannot exist
    println!("{value} {}", size_of::<Result<u32, Infallible>>());
    let number: u32 = if value == 1 { 5 } else { stop() }; // `!` fits any type
    println!("{number}");
}
```

```text
1 4
5
```

`!` — тип выражений, не возвращающих управление. Начиная с Rust 1.100 его можно писать и как обычный тип, а `Infallible` является его псевдонимом.

## Что захватывает impl Trait

```rust
struct Registry {
    names: Vec<String>,
}

impl Registry {
    // `use<'_>`: the hidden type may borrow from self and from nothing else listed.
    fn short(&self, limit: usize) -> impl Iterator<Item = &str> + use<'_> {
        self.names
            .iter()
            .map(String::as_str)
            .filter(move |n| n.len() <= limit)
    }

    // `use<>`: borrows nothing, so it can outlive the registry.
    fn count(&self) -> impl Fn() -> usize + use<> {
        let n = self.names.len();
        move || n
    }
}

fn main() {
    let registry = Registry {
        names: vec!["ann".into(), "robert".into()],
    };
    println!("{:?}", registry.short(3).collect::<Vec<_>>());
    let count = registry.count();
    drop(registry);
    println!("{}", count());
}
```

```text
["ann"]
2
```

В edition 2024 `impl Trait` в возвращаемом типе по умолчанию захватывает все времена жизни из сигнатуры; `use<…>` сужает список.

## Справочник

| Конструкция | Смысл |
|---|---|
| `type Alias = …` | другое имя того же типа, новой проверки не даёт |
| `struct New(T)` | отдельный тип |
| `PhantomData<T>` | «использует `T`» без хранения |
| `T: ?Sized` | размер может быть неизвестен |
| `dyn A + Send` | объект с автотрейтами; два обычных трейта сразу нельзя |
| `impl Trait` в аргументе | анонимный дженерик |
| `impl Trait` в результате | один скрытый тип |
| `<T as Trait>::Item` | полное имя ассоциированного элемента |
| `#[repr(transparent)]` | newtype с тем же ABI, что и поле |

| Условие совместимости с `dyn` | Пример нарушения |
|---|---|
| трейт не требует `Self: Sized` | `trait A: Sized` |
| нет обобщённых методов | `fn f<T>(&self)` |
| `Self` не возвращается по значению | `fn dup(&self) -> Self` |
| есть получатель | `fn new() -> u32` без `self` |
| нет ассоциированных констант | `const N: u32;` |

Нарушающие методы можно исключить через `where Self: Sized`.

> ⚠️ Проверить: 

## Подвохи

- `type Meters = f64` не мешает сложить метры с футами.
- `impl Deref` для newtype возвращает все методы внутреннего типа и размывает различие.
- `Box<dyn Trait>` без явного времени жизни означает `+ 'static`.
- `derive` на обобщённом типе добавляет ограничения на параметры, даже если они только в `PhantomData`.
- Typestate удваивает объём кода; он окупается там, где ошибка порядка дорогая.
- Состояние, известное только во время выполнения, всё равно придётся хранить в `enum`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Из чего состоит `&dyn Trait`?</summary>

Адрес данных и адрес vtable.

→ [основы](basics.ru.md#статическая-и-динамическая-диспетчеризация)

</details>

<details><summary>2. Ассоциированный тип или параметр трейта?</summary>

Тип — если выбор один на реализацию.

→ [основы](basics.ru.md#ассоциированные-типы)

</details>

<details><summary>3. Сколько памяти стоит newtype здесь?</summary>

Столько же, сколько поле.

→ [основы](basics.ru.md#newtype)

</details>

<details><summary>4. Что запрещает правило сироты?</summary>

Чужой трейт для чужого типа.

→ [основы](basics.ru.md#правило-сироты)

</details>

<details><summary>5. Почему обобщённый метод мешает `dyn`?</summary>

Для него нельзя заполнить таблицу.

→ [продвинутая](advanced.ru.md#совместимость-с-dyn)

</details>

<details><summary>6. Зачем typestate берёт `self` по значению?</summary>

Чтобы старое состояние исчезло.

→ [продвинутая](advanced.ru.md#typestate)

</details>

<details><summary>7. Что означает `?Sized`?</summary>

Размер может быть неизвестен.

→ [продвинутая](advanced.ru.md#sized-и-sized)

</details>

<details><summary>8. Что такое sealed trait?</summary>

Трейт, который нельзя реализовать снаружи.

→ [продвинутая](advanced.ru.md#общие-и-закрытые-реализации)

</details>

<details><summary>9. Что дают GAT?</summary>

Ассоциированный тип с параметрами.

→ [эксперт](expert.ru.md#обобщённые-ассоциированные-типы)

</details>

<details><summary>10. Что значит `for<'a>`?</summary>

Для любого времени жизни.

→ [эксперт](expert.ru.md#ограничения-для-любого-времени-жизни)

</details>

<details><summary>11. Что значит `use<>`?</summary>

Скрытый тип ничего не захватывает.

→ [эксперт](expert.ru.md#что-захватывает-impl-trait)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [Интерфейсы, структуры и records в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [Коллекции и обобщения в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [The Book: advanced features](https://doc.rust-lang.org/book/ch20-00-advanced-features.html)
- [Reference: traits and dyn compatibility](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: dynamically sized types](https://doc.rust-lang.org/reference/dynamically-sized-types.html)
- [Reference: impl Trait](https://doc.rust-lang.org/reference/types/impl-trait.html)
- [API Guidelines: sealed traits](https://rust-lang.github.io/api-guidelines/future-proofing.html)
- [std::marker::PhantomData](https://doc.rust-lang.org/std/marker/struct.PhantomData.html)
