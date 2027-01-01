---
title: "11 · Without the standard library: advanced"
lang: en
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

# 11 · Without the standard library: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A program without std

The example is in the [overview](overview.en.md). It has everything that is usually hidden:

| Part | Who usually does it |
|---|---|
| `_start` | the C environment (`crt1.o`), then `std` |
| `syscall` | libc |
| `exit` | `std` after the return from `main` |
| `#[panic_handler]` | `std` prints and unwinds the stack |

- `_start` is not a function: nobody called it, there is no return address on the stack. Hence `naked` (no prologue) and `-> !`.
- The stack is aligned to 16 bytes: the calling convention requires it, otherwise SSE instructions crash.
- Numbers 1 and 60 are `write` and `exit` on x86-64. On ARM64 they differ.

The build:

```bash
rustc --edition 2024 --target x86_64-unknown-none -C opt-level=s \
      -C relocation-model=static -C strip=symbols tiny.rs
```

## Size

The same program with `std`:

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

Almost everything in the big file is the handling of a panic, printing numbers, parsing debug information for the call stack, an allocator. An ordinary program is made smaller with settings:

```toml
[profile.release]
opt-level = "z"
lto = true
codegen-units = 1
panic = "abort"
strip = true
```

## A heap and a panic message

For `Vec` and `format!` to work an allocator is needed. For `write!` to work one function is enough:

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

- `#[global_allocator]` with a block in the program itself: memory is only given out. This is enough for short programs and boot loaders.
- `impl Write for Out` gives all the formatting of the language.
- `PanicInfo` has the message, the file and the line. Code 101 is a custom of Rust.

If `alloc` returns null, `Vec` calls `handle_alloc_error`; without `std` it is a panic.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| two `#[panic_handler]` | does not build | only in a program, not in a library |
| a dependency with `std` | E0463 for a `none` target | `default-features = false` |
| `loop {}` in a panic on a battery | the core is busy | a restart or sleep |
| the stack is not aligned | a crash on an SSE instruction | `and rsp, -16` |
| `cargo test` in a `no_std` program | two panic handlers | the logic in a library, tests there |

## Related materials

- [Allocators](../07-allocators/overview.en.md)
- [System calls](../08-os-interfaces/overview.en.md)
- [Embedded Rust](../../../rust-embedded/overview.en.md)
- [Assembly and calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)

## Sources

- [Rustonomicon: #[panic_handler]](https://doc.rust-lang.org/nomicon/panic-handler.html)
- [Reference: naked functions](https://doc.rust-lang.org/reference/attributes/codegen.html#the-naked-attribute)
- [min-sized-rust](https://github.com/johnthagen/min-sized-rust)
