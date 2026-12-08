---
title: "10 · Замыкания и итераторы: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 10-closures-and-iterators
part: 2
tags: [rust, closures, iterators, functional]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 10 · Замыкания и итераторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Замыкание — это структура

Компилятор создаёт для каждого замыкания безымянный тип с полями под захваченное.

```rust
fn size<T>(_: &T) -> usize {
    size_of::<T>()
}

fn main() {
    let a: u64 = 1;
    let b: u64 = 2;
    let nothing = || 0;
    let by_ref = || a + b; // two references
    let by_value = move || a + b; // two u64 values
    println!("{} {} {}", size(&nothing), size(&by_ref), size(&by_value));

    let chain = (0..10).map(|x| x + 1).filter(|x| *x > 2);
    println!("{}", size(&chain));
}
```

```text
0 16 16
8
```

Поэтому у двух замыканий разные типы, а цепочка адаптеров — это вложенные структуры без выделений в куче, которые оптимизатор обычно превращает в обычный цикл.

> ⚠️ Проверить: 

## Захват полей

```rust
struct Job {
    name: String,
    runs: u32,
}

fn main() {
    let mut job = Job {
        name: "build".into(),
        runs: 0,
    };
    let mut tick = || job.runs += 1; // captures only the field
    println!("{}", job.name); // so this is allowed
    tick();
    println!("{}", job.runs);
}
```

```text
build
1
```

С edition 2021 замыкание захватывает отдельные поля, а не всю структуру.

## Справочник по методам

| Группа | Методы |
|---|---|
| Преобразование | `map`, `filter`, `filter_map`, `flat_map`, `flatten`, `scan`, `inspect` |
| Границы | `take`, `skip`, `take_while`, `skip_while`, `map_while`, `step_by` |
| Сочетание | `chain`, `zip`, `enumerate`, `peekable`, `cycle`, `rev` |
| Свёртка | `fold`, `try_fold`, `reduce`, `sum`, `product`, `count` |
| Поиск | `find`, `find_map`, `position`, `any`, `all`, `nth`, `last` |
| Экстремумы | `max`, `min`, `max_by_key`, `min_by` |
| Сбор | `collect`, `partition`, `unzip`, `for_each` |

## Подвохи

- `take_while` поглощает первый не прошедший элемент: через `by_ref` он будет потерян.
- `zip` останавливается на более коротком.
- `max_by_key` при равенстве возвращает последний, `min_by_key` — первый.
- `rev` требует `DoubleEndedIterator`.
- `size_hint` — только подсказка для выделения памяти, не гарантия.
- Трейт итератора не обещает, что после `None` всегда будет `None`; это даёт `fuse`.
- Нельзя изменять коллекцию, пока по ней идёт итератор: это запрещает проверка заимствований.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем замыкание отличается от функции?</summary>

Захватывает переменные окружения.

→ [основы](basics.ru.md#замыкания)

</details>

<details><summary>2. Что значит ленивость?</summary>

Работа идёт только при потреблении.

→ [основы](basics.ru.md#ленивость)

</details>

<details><summary>3. Кто выбирает тип результата `collect`?</summary>

Вызывающий через аннотацию.

→ [основы](basics.ru.md#collect)

</details>

<details><summary>4. Что требует `FnMut`?</summary>

Изменяемого доступа к замыканию.

→ [продвинутая](advanced.ru.md#fn-fnmut-fnonce)

</details>

<details><summary>5. Делает ли `move` замыкание `FnOnce`?</summary>

Нет.

→ [продвинутая](advanced.ru.md#возврат-и-хранение)

</details>

<details><summary>6. Почему `Box<dyn Fn>` для разных замыканий?</summary>

У них разные типы.

→ [продвинутая](advanced.ru.md#возврат-и-хранение)

</details>

<details><summary>7. Что реализовать для своего итератора?</summary>

`next` и тип `Item`.

→ [продвинутая](advanced.ru.md#свой-итератор)

</details>

<details><summary>8. Какого размера замыкание без захвата?</summary>

Нулевого.

→ [эксперт](expert.ru.md#замыкание--это-структура)

</details>

<details><summary>9. Что захватывается при обращении к полю?</summary>

Только поле.

→ [эксперт](expert.ru.md#захват-полей)

</details>

<details><summary>10. Где останавливается `zip`?</summary>

На более коротком.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [LINQ](../../../csharp/modules/07-linq/overview.ru.md)
- [Итераторы и генераторы в Python](../../../python/modules/07-iterators-and-generators/overview.ru.md)

## Источники

- [The Book: closures and iterators](https://doc.rust-lang.org/book/ch13-00-functional-features.html)
- [Reference: closure types](https://doc.rust-lang.org/reference/types/closure.html)
- [std::iter](https://doc.rust-lang.org/std/iter/)
- [Iterator trait](https://doc.rust-lang.org/std/iter/trait.Iterator.html)
- [Edition Guide: disjoint capture](https://doc.rust-lang.org/edition-guide/rust-2021/disjoint-capture-in-closures.html)
