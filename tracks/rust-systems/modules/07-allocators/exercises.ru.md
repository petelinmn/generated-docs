---
title: "Упражнения: 07 · Аллокаторы"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# Упражнения: 07 · Аллокаторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Запрет выделений

**Задача:** напишите аллокатор для тестов и функцию `without_memory(|| …)`, которая падает, если внутри попросили память.

<details>
<summary>Подсказка</summary>


Флаг на поток. Не забудьте, что сама паника просит память.


</details>

<details>
<summary>Решение</summary>


```rust
use std::alloc::{GlobalAlloc, Layout, System};
use std::cell::Cell;

struct Strict;

thread_local! {
    static FORBIDDEN: Cell<bool> = const { Cell::new(false) };
}

fn check() {
    if FORBIDDEN.get() {
        FORBIDDEN.set(false); // the panic itself needs memory
        panic!("memory was asked for in a place where it must not be");
    }
}

// SAFETY: calls go to System; a panic here is only for tests.
unsafe impl GlobalAlloc for Strict {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        check();
        unsafe { System.alloc(layout) }
    }
    unsafe fn dealloc(&self, place: *mut u8, layout: Layout) {
        unsafe { System.dealloc(place, layout) }
    }
}

#[global_allocator]
static ALLOCATOR: Strict = Strict;

fn without_memory<T>(work: impl FnOnce() -> T) -> T {
    FORBIDDEN.set(true);
    let result = work();
    FORBIDDEN.set(false);
    result
}

fn main() {
    let prices = [450_u64, 900];
    println!("{}", without_memory(|| prices.iter().sum::<u64>()));
    std::panic::set_hook(Box::new(|_| ()));
    println!("caught: {}", std::panic::catch_unwind(|| without_memory(|| prices.to_vec())).is_err());
}
```

```text
1350
caught: true
```

По контракту `GlobalAlloc` паниковать нельзя, поэтому такой аллокатор живёт только в тестах. Строже — `abort` с сообщением. Готовый crate — `assert_no_alloc`.


</details>

## 2. Найти выделения

**Задача:** сколько выделений на строку и как свести к нулю?

```rust
fn total(text: &str) -> u64 {
    text.lines()
        .map(|l| l.split(';').collect::<Vec<_>>())
        .map(|parts| parts[1].to_string().parse::<u64>().unwrap())
        .sum()
}
```

<details>
<summary>Подсказка</summary>


Нужен ли весь `Vec`? Нужна ли `String`?


</details>

<details>
<summary>Решение</summary>

Минимум два: `Vec` с частями и `String` для числа. Ни одно не нужно: `l.split(';').nth(1)?.parse()` или `l.split_once(';')`. `parse` работает с `&str`. Остаётся ноль.

</details>

## 3. Арена или пул

**Задача:** что выбрать и почему: а) дерево разбора JSON на запрос; б) открытые соединения сервера; в) узлы LRU-кэша; г) строки журнала, которые сразу пишут в файл.

<details>
<summary>Подсказка</summary>


Кто и когда умирает?


</details>

<details>
<summary>Решение</summary>

- а) арена: всё умирает с запросом;
- б) пул с версиями: приходят и уходят поодиночке, номер удобно отдать в epoll;
- в) пул: размер постоянен, связи — номера соседей;
- г) ни то ни другое: один буфер с `clear`.

</details>
