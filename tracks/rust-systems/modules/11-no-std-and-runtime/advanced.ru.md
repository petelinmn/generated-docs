---
title: "11 · Без стандартной библиотеки: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 11-no-std-and-runtime
part: 3
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 11 · Без стандартной библиотеки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Программа без std

Пример — в [обзоре](overview.ru.md). В нём всё, что обычно скрыто:

| Часть | Кто делает обычно |
|---|---|
| `_start` | среда C (`crt1.o`), затем `std` |
| `syscall` | libc |
| `exit` | `std` после возврата из `main` |
| `#[panic_handler]` | `std` печатает и раскручивает стек |

- `_start` — не функция: её никто не вызывал, адреса возврата на стеке нет. Отсюда `naked` (без пролога) и `-> !`.
- Стек выравнивают на 16 байтов: этого требует соглашение о вызовах, иначе команды SSE упадут.
- Номера 1 и 60 — `write` и `exit` на x86-64. На ARM64 они другие.

Сборка:

```bash
rustc --edition 2024 --target x86_64-unknown-none -C opt-level=s \
      -C relocation-model=static -C strip=symbols tiny.rs
```

## Размер

Такая же программа со `std`:

```rust
fn main() {
    println!("no library at all");
}
```

```bash
./tiny; echo "code: $?"
wc -c tiny full
```

```text
$ ./tiny; echo "code: $?"
no library at all
code: 0
$ wc -c tiny full
  1112 tiny
565376 full
566488 total
```

Почти всё в большом файле — обработка паники, печать чисел, разбор отладочных сведений для стека вызовов, аллокатор. Обычную программу уменьшают настройками:

```toml
[profile.release]
opt-level = "z"
lto = true
codegen-units = 1
panic = "abort"
strip = true
```

## Куча и сообщение о панике

Чтобы заработали `Vec` и `format!`, нужен аллокатор. Чтобы заработал `write!` — одна функция:

```rust
#![no_std]
#![no_main]

extern crate alloc;

use alloc::{format, vec::Vec};
use core::{
    alloc::{GlobalAlloc, Layout},
    arch::{asm, naked_asm},
    cell::UnsafeCell,
    fmt::{self, Write},
    panic::PanicInfo,
    ptr,
    sync::atomic::{AtomicUsize, Ordering::Relaxed},
};

/// 64 KB inside the program; memory is only given out and never returned.
struct Bump {
    block: UnsafeCell<[u8; 65536]>,
    used: AtomicUsize,
}

// SAFETY: every piece is given out once: `used` changes atomically.
unsafe impl Sync for Bump {}

unsafe impl GlobalAlloc for Bump {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        let base = self.block.get() as usize;
        let mut used = self.used.load(Relaxed);
        loop {
            let start = (base + used).next_multiple_of(layout.align()) - base;
            let Some(end) = start.checked_add(layout.size()).filter(|e| *e <= 65536) else { return ptr::null_mut() };
            match self.used.compare_exchange(used, end, Relaxed, Relaxed) {
                Ok(_) => return unsafe { self.block.get().cast::<u8>().add(start) },
                Err(actual) => used = actual,
            }
        }
    }
    unsafe fn dealloc(&self, _: *mut u8, _: Layout) {}
}

#[global_allocator]
static HEAP: Bump = Bump { block: UnsafeCell::new([0; 65536]), used: AtomicUsize::new(0) };

struct Out(usize);

impl Write for Out { // after this write! and writeln! work
    fn write_str(&mut self, text: &str) -> fmt::Result {
        syscall(1, self.0, text.as_ptr() as usize, text.len());
        Ok(())
    }
}

#[panic_handler]
fn panic(info: &PanicInfo) -> ! {
    let _ = writeln!(Out(2), "{info}"); // the message, the file and the line
    syscall(60, 101, 0, 0);
    loop {}
}

extern "C" fn main() -> ! {
    let names: Vec<_> = ["sencha", "oolong"].iter().map(|n| format!("{n}!")).collect();
    let _ = writeln!(Out(1), "{names:?}, used {} bytes", HEAP.used.load(Relaxed));
    let missing = names.iter().position(|n| n == "puer");
    let _ = writeln!(Out(1), "{}", missing.expect("there is no such tea"));
    loop {}
}

#[unsafe(no_mangle)]
#[unsafe(naked)]
extern "C" fn _start() -> ! {
    naked_asm!("and rsp, -16", "call {main}", main = sym main)
}

fn syscall(number: usize, a: usize, b: usize, c: usize) -> isize {
    let result;
    // SAFETY: only `write` of a live str and `exit` are called.
    unsafe {
        asm!("syscall", inlateout("rax") number => result, in("rdi") a, in("rsi") b, in("rdx") c,
             lateout("rcx") _, lateout("r11") _, options(nostack));
    }
    result
}
```

```bash
shop; echo "code: $?"
```

```text
$ shop; echo "code: $?"
["sencha!", "oolong!"], used 64 bytes
panicked at src/main.rs:65:44:
there is no such tea
code: 101
```

- `#[global_allocator]` с блоком в самой программе: память только выдают. Для коротких программ и загрузчиков этого хватает.
- `impl Write for Out` даёт всё форматирование языка.
- `PanicInfo` содержит сообщение, файл и строку. Код 101 — обычай Rust.

Если `alloc` вернёт ноль, `Vec` вызовет `handle_alloc_error`; без `std` это паника.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| два `#[panic_handler]` | не соберётся | только в программе, не в библиотеке |
| зависимость с `std` | E0463 для цели `none` | `default-features = false` |
| `loop {}` в панике на батарейке | ядро занято | перезапуск или сон |
| стек не выровнен | падение на команде SSE | `and rsp, -16` |
| `cargo test` в `no_std`-программе | два обработчика паники | логика — в библиотеке, тесты там |

## Связанные материалы

- [Аллокаторы](../07-allocators/overview.ru.md)
- [Системные вызовы](../08-os-interfaces/overview.ru.md)
- [Rust для встраиваемых систем](../../../rust-embedded/overview.ru.md)
- [Ассемблер и вызовы](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)

## Источники

- [Rustonomicon: #[panic_handler]](https://doc.rust-lang.org/nomicon/panic-handler.html)
- [Reference: naked functions](https://doc.rust-lang.org/reference/attributes/codegen.html#the-naked-attribute)
- [min-sized-rust](https://github.com/johnthagen/min-sized-rust)
