---
title: "02 · Владение и заимствование: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 02 · Владение и заимствование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Владение, перемещения и ссылки.

## Перемещение и копирование

```rust
fn main() {
    let a = String::from("data");
    let b = a; // ownership moves to b
    println!("{a} {b}");
}
```

```text
error[E0382]: borrow of moved value: `a`
 --> main.rs:4:16
  |
2 |     let a = String::from("data");
  |         - move occurs because `a` has type `String`, which does not implement the `Copy` trait
3 |     let b = a; // ownership moves to b
  |             - value moved here
4 |     println!("{a} {b}");
  |                ^ value borrowed here after move
  |
help: consider cloning the value if the performance cost is acceptable
  |
3 |     let b = a.clone(); // ownership moves to b
  |              ++++++++
```

У строки есть буфер в куче. Две переменные-владельца освободили бы его дважды, поэтому присваивание передаёт владение.

```rust
fn main() {
    let a = String::from("data");
    let b = a.clone(); // an explicit deep copy
    println!("{a} {b}");

    let x = 5;
    let y = x; // i32 is Copy: x stays usable
    println!("{x} {y}");
}
```

```text
data data
5 5
```

`Copy` реализуют типы, которые безопасно копировать побитово: числа, `bool`, `char`, ссылки `&T`, кортежи и массивы из таких типов.

## Передача в функции

```rust
fn consume(s: String) -> usize {
    s.len()
} // s is dropped here

fn borrow(s: &str) -> usize {
    s.len()
}

fn shout(s: &mut String) {
    s.push('!');
}

fn main() {
    let mut name = String::from("Ann");
    println!("{}", borrow(&name));
    shout(&mut name);
    println!("{name}");
    println!("{}", consume(name)); // name cannot be used afterwards
}
```

```text
3
Ann!
4
```

## Освобождение

```rust
struct Noisy(&'static str);

impl Drop for Noisy {
    fn drop(&mut self) {
        println!("drop {}", self.0);
    }
}

fn take(_value: Noisy) {
    println!("inside take");
}

fn main() {
    let _a = Noisy("a");
    let b = Noisy("b");
    let _c = Noisy("c");
    take(b);
    println!("end of main");
}
```

```text
inside take
drop b
end of main
drop c
drop a
```

Переменные освобождаются в порядке, обратном объявлению; перемещённое значение освобождает новый владелец. Так же закрываются файлы и снимаются блокировки (RAII).

## Правила ссылок

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    let first = &mut v;
    let second = &mut v;
    first.push(4);
    second.push(5);
}
```

```text
error[E0499]: cannot borrow `v` as mutable more than once at a time
 --> main.rs:4:18
  |
3 |     let first = &mut v;
  |                 ------ first mutable borrow occurs here
4 |     let second = &mut v;
  |                  ^^^^^^ second mutable borrow occurs here
5 |     first.push(4);
  |     ----- first borrow later used here
```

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

```rust
fn main() {
    let mut v = vec![1, 2, 3];
    let first = &v[0];
    println!("{first}"); // the last use: the borrow ends here
    v.push(4);

    let r1 = &v;
    let r2 = &v; // any number of shared borrows
    println!("{r1:?} {}", r2.len());
}
```

```text
1
[1, 2, 3, 4] 4
```

Заимствование длится до последнего использования ссылки, а не до конца блока.

## Висячие ссылки

```rust
fn make() -> &String {
    let s = String::from("local");
    &s
}

fn main() {
    println!("{}", make());
}
```

```text
error[E0106]: missing lifetime specifier
 --> main.rs:1:14
  |
1 | fn make() -> &String {
  |              ^ expected named lifetime parameter
  |
  = help: this function's return type contains a borrowed value, but there is no value for it to be borrowed from
help: consider using the `'static` lifetime, but this is uncommon unless you're returning a borrowed value from a `const` or a `static`
  |
1 | fn make() -> &'static String {
  |               +++++++
help: instead, you are more likely to want to return an owned value
  |
1 - fn make() -> &String {
1 + fn make() -> String {
  |
```

Локальное значение исчезает при возврате. Верните само значение: перемещение дёшево, данные в куче не копируются.

## Срезы

```rust
fn first_word(s: &str) -> &str {
    s.split(' ').next().unwrap_or("")
}

fn sum(values: &[i32]) -> i32 {
    values.iter().sum()
}

fn main() {
    let text = String::from("hello world");
    println!("{}", first_word(&text)); // &String coerces to &str
    println!("{}", first_word("literal text"));

    let numbers = vec![1, 2, 3, 4];
    println!(
        "{} {} {}",
        sum(&numbers),
        sum(&numbers[1..3]),
        sum(&[10, 20])
    );
}
```

```text
hello
literal
10 5 30
```

Срез — это ссылка на часть чужих данных: адрес и длина. Параметры `&str` и `&[T]` принимают больше вариантов, чем `&String` и `&Vec<T>`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы и Cargo](../../modules/01-basics-and-cargo/overview.ru.md)
- [Срезы и общая память в Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md)
- [Память и GC в .NET](../../../csharp/modules/12-memory-and-gc/overview.ru.md)

## Источники

- [The Book: ownership](https://doc.rust-lang.org/book/ch04-00-understanding-ownership.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
- [std::marker::Copy](https://doc.rust-lang.org/std/marker/trait.Copy.html)
- [std::mem](https://doc.rust-lang.org/std/mem/index.html)
- [slice::split_at_mut](https://doc.rust-lang.org/std/primitive.slice.html#method.split_at_mut)
- [Rustonomicon: references](https://doc.rust-lang.org/nomicon/references.html)
