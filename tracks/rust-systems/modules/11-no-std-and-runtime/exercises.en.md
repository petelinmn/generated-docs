---
title: "Exercises: 11 · Without the standard library"
lang: en
track: rust-systems
kind: module
doc: exercises
slug: 11-no-std-and-runtime
part: 3
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Exercises: 11 · Without the standard library

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A list without a heap

**Task:** write `Short<T, N>`, a list on the stack with a limit. An overflow is not a panic but an answer.

<details>
<summary>Hint</summary>


An array of `Option<T>` and a length: no `unsafe` is needed.


</details>

<details>
<summary>Solution</summary>


```rust
/// A list on the stack for devices without a heap, like heapless::Vec.
struct Short<T, const N: usize> {
    cells: [Option<T>; N],
    len: usize,
}

impl<T, const N: usize> Short<T, N> {
    const fn new() -> Self {
        Self { cells: [const { None }; N], len: 0 }
    }
    fn push(&mut self, value: T) -> Result<(), T> {
        match self.cells.get_mut(self.len) {
            Some(cell) => {
                *cell = Some(value);
                self.len += 1;
                Ok(())
            }
            None => Err(value), // full: the caller decides, there is no panic
        }
    }
    fn iter(&self) -> impl Iterator<Item = &T> {
        self.cells[..self.len].iter().flatten()
    }
}

fn main() {
    let mut weights = Short::<u16, 2>::new();
    println!("{:?} {:?} {:?}", weights.push(100), weights.push(250), weights.push(500));
    println!("{}", weights.iter().sum::<u16>());
    println!("{} bytes, none of them in the heap", size_of_val(&weights));
}
```

```text
Ok(()) Ok(()) Err(500)
350
16 bytes, none of them in the heap
```

An `Option<u16>` takes 4 bytes instead of 2. `heapless::Vec` keeps `MaybeUninit<T>` and does not pay this.


</details>

## 2. Make a library no_std

**Task:** what keeps this function from living in `core`?

```rust
pub fn total(lines: &[String]) -> Result<u64, String> {
    let mut seen = std::collections::HashMap::new();
    let start = std::time::Instant::now();
    for l in lines { *seen.entry(l).or_insert(0_u64) += 1; }
    println!("took {:?}", start.elapsed());
    seen.values().copied().reduce(|a, b| a + b).ok_or("empty".to_string())
}
```

<details>
<summary>Hint</summary>


Go through every name.


</details>

<details>
<summary>Solution</summary>

- `&[String]` → `&[&str]`: does not require a heap from the caller;
- `HashMap` → not needed: the sum of the counts equals `lines.len()`;
- `Instant`, `println!` → remove: time and logs are the caller's business;
- `Result<_, String>` → `Option<u64>` or an error type of your own.

A function without `alloc` is left. The requirement of `no_std` often simply improves code.

</details>

## 3. Find the mistake

**Task:** a program without `std` prints the first message and crashes on the second. What to check?

```rust
unsafe { asm!("syscall", in("rax") 1, in("rdi") 1, in("rsi") p, in("rdx") n) }
```

<details>
<summary>Hint</summary>


What does the kernel change?


</details>

<details>
<summary>Solution</summary>

The output `rax` (the number of bytes written) and the spoiled `rcx`, `r11` are not described. The compiler thinks the former values are in them and uses them later, for example as the address of the second message.

Right: `inlateout("rax") 1 => _`, `lateout("rcx") _`, `lateout("r11") _`.

</details>
