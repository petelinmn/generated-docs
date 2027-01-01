---
title: "Упражнения: 11 · Без стандартной библиотеки"
lang: ru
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

# Упражнения: 11 · Без стандартной библиотеки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Список без кучи

**Задача:** напишите `Short<T, N>` — список на стеке с пределом. Переполнение — не паника, а ответ.

<details>
<summary>Подсказка</summary>


Массив из `Option<T>` и длина: `unsafe` не нужен.


</details>

<details>
<summary>Решение</summary>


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

`Option<u16>` занимает 4 байта вместо 2. `heapless::Vec` хранит `MaybeUninit<T>` и этого не платит.


</details>

## 2. Сделать библиотеку no_std

**Задача:** что мешает этой функции жить в `core`?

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
<summary>Подсказка</summary>


Пройдите по каждому имени.


</details>

<details>
<summary>Решение</summary>

- `&[String]` → `&[&str]`: не требует кучи от вызывающего;
- `HashMap` → не нужна: сумма количеств равна `lines.len()`;
- `Instant`, `println!` → убрать: время и журнал — дело вызывающего;
- `Result<_, String>` → `Option<u64>` или свой тип ошибки.

Остаётся функция без `alloc`. Требование `no_std` часто просто улучшает код.

</details>

## 3. Найти ошибку

**Задача:** программа без `std` печатает первое сообщение и падает на втором. Что проверить?

```rust
unsafe { asm!("syscall", in("rax") 1, in("rdi") 1, in("rsi") p, in("rdx") n) }
```

<details>
<summary>Подсказка</summary>


Что меняет ядро?


</details>

<details>
<summary>Решение</summary>

Не описаны выход `rax` (число записанных байтов) и испорченные `rcx`, `r11`. Компилятор считает, что в них прежние значения, и пользуется ими дальше, например как адресом второго сообщения.

Верно: `inlateout("rax") 1 => _`, `lateout("rcx") _`, `lateout("r11") _`.

</details>
