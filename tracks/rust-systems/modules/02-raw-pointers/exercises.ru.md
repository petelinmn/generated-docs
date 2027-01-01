---
title: "Упражнения: 02 · Сырые указатели"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Упражнения: 02 · Сырые указатели

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Каждый второй

**Задача:** сложите элементы через один сырым указателем, не выйдя за конец ни чтением, ни сдвигом.

<details>
<summary>Подсказка</summary>


Сдвигайте индекс, а не указатель.


</details>

<details>
<summary>Решение</summary>


```rust
/// Sum of every second element.
fn every_second(values: &[u64]) -> u64 {
    let mut sum = 0;
    let mut i = 0;
    while i < values.len() {
        // SAFETY: i < len.
        sum += unsafe { *values.as_ptr().add(i) };
        i += 2; // moving the index and not the pointer: nothing goes past the end
    }
    sum
}

fn main() {
    println!("{} {} {}", every_second(&[1, 2, 3, 4, 5]), every_second(&[7]), every_second(&[]));
}
```

```text
9 7 0
```

Безопасный вариант `values.iter().step_by(2).sum()` не медленнее. Это и есть обычный вывод: сначала безопасный.


</details>

## 2. Поменять местами

**Задача:** напишите `swap(values, a, b)` на указателях. Что будет при `a == b`?

<details>
<summary>Подсказка</summary>


Проверьте индексы до `unsafe`.


</details>

<details>
<summary>Решение</summary>


```rust
fn swap<T>(values: &mut [T], a: usize, b: usize) {
    assert!(a < values.len() && b < values.len());
    let start = values.as_mut_ptr();
    // SAFETY: both indexes were checked; ptr::swap allows the same place twice.
    unsafe { std::ptr::swap(start.add(a), start.add(b)) }
}

fn main() {
    let mut names = ["sencha", "oolong", "puer"].map(String::from);
    swap(&mut names, 0, 2);
    swap(&mut names, 1, 1);
    println!("{names:?}");
}
```

```text
["puer", "oolong", "sencha"]
```

`ptr::swap` разрешает совпадение мест, а `swap_nonoverlapping` — нет.


</details>

## 3. Найти нарушения

**Задача:** назовите ошибки.

```rust
fn copy(names: &[String]) -> Vec<String> {
    let mut out = Vec::with_capacity(names.len());
    unsafe {
        out.set_len(names.len());
        for i in 0..=names.len() {
            out[i] = std::ptr::read(&names[i]);
        }
    }
    out
}
```

<details>
<summary>Подсказка</summary>


Длина, граница цикла, владелец.


</details>

<details>
<summary>Решение</summary>

1. `set_len` до записи: `out[i] = …` уничтожает «старую» строку из пустой памяти — UB.
2. `0..=len` — на один больше. Здесь паника, но в этот миг `out` полон мусора, и его `Drop` — снова UB.
3. `ptr::read` копирует строку: владельцев двое, двойное освобождение.

Верно: `names.to_vec()`. `String` нельзя скопировать байтами, нужен `clone`.

</details>
