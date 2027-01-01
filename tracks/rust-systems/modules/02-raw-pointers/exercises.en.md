---
title: "Exercises: 02 · Raw pointers"
lang: en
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

# Exercises: 02 · Raw pointers

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Every second

**Task:** add up every other element with a raw pointer without going past the end either by reading or by an offset.

<details>
<summary>Hint</summary>


Move the index and not the pointer.


</details>

<details>
<summary>Solution</summary>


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

The safe variant `values.iter().step_by(2).sum()` is not slower. This is the usual conclusion: the safe one first.


</details>

## 2. Swap places

**Task:** write `swap(values, a, b)` with pointers. What happens when `a == b`?

<details>
<summary>Hint</summary>


Check the indexes before `unsafe`.


</details>

<details>
<summary>Solution</summary>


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

`ptr::swap` allows the places to coincide, and `swap_nonoverlapping` does not.


</details>

## 3. Find the violations

**Task:** name the mistakes.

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
<summary>Hint</summary>


The length, the border of the loop, the owner.


</details>

<details>
<summary>Solution</summary>

1. `set_len` before writing: `out[i] = …` destroys an "old" string from empty memory, which is UB.
2. `0..=len` is one too many. Here it is a panic, but at this moment `out` is full of garbage, and its `Drop` is UB again.
3. `ptr::read` copies a string: there are two owners, a double free.

The right way: `names.to_vec()`. A `String` cannot be copied as bytes, a `clone` is needed.

</details>
