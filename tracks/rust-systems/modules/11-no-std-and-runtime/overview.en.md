---
title: "11 · Without the standard library"
lang: en
track: rust-systems
kind: module
doc: overview
slug: 11-no-std-and-runtime
part: 3
levels: [1, 2, 3, 4]
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 11 · Without the standard library

🌐 [Русский](overview.ru.md) · **English**

> Take `std` away, and the language, `core` and emptiness are left. Output, memory, the start and even a panic become your concern.

## In brief

The module shows what the standard library does for a program and teaches to write code that works both on a server and on a scale with 64 KB of memory.

## Key ideas

- `core` is the language without an OS, `alloc` adds the heap, `std` adds the OS.
- A library should be `no_std` if it needs no files and network.
- A program without `std` needs an entry point and a panic handler.
- The start of a program is code before `main`.

## Minimal example

A program for Linux without a single library:

```rust
#![no_std] // there is no standard library
#![no_main] // and the ordinary start either

use core::{arch::{asm, naked_asm}, panic::PanicInfo};

/// The first instruction of the program. The kernel leaves the arguments on the stack.
#[unsafe(no_mangle)]
#[unsafe(naked)]
extern "C" fn _start() -> ! {
    naked_asm!(
        "and rsp, -16", // the calling convention needs an aligned stack
        "call {main}",
        main = sym main,
    )
}

extern "C" fn main() -> ! {
    write(1, b"no library at all\n");
    exit(0)
}

fn write(fd: usize, bytes: &[u8]) -> isize {
    syscall(1, fd, bytes.as_ptr() as usize, bytes.len())
}

fn exit(code: usize) -> ! {
    syscall(60, code, 0, 0);
    loop {}
}

fn syscall(number: usize, a: usize, b: usize, c: usize) -> isize {
    let result;
    // SAFETY: only `write` of a live slice and `exit` are called; the kernel changes rcx and r11.
    unsafe {
        asm!("syscall", inlateout("rax") number => result, in("rdi") a, in("rsi") b, in("rdx") c,
             lateout("rcx") _, lateout("r11") _, options(nostack));
    }
    result
}

#[panic_handler]
fn panic(_: &PanicInfo) -> ! {
    exit(101)
}
```

```text
no library at all
```

## When to use it and when not

| Case | Is it needed |
|---|---|
| a controller, a kernel, a boot loader | yes |
| a parsing library, cryptography | yes: useful to everyone |
| WebAssembly | often useful for size |
| an ordinary program | no |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | core, alloc and std; a library for any device |
| [2. Advanced](advanced.en.md) | a program without std: the entry point, a panic, memory |
| [3. Expert](expert.en.md) | what happens before main, the file size, arguments, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-systems 11-no-std-and-runtime level 5` |
| 6. Tests | not created yet — `/learn rust-systems 11-no-std-and-runtime level 6` |

## Related materials

- [Allocators](../07-allocators/overview.en.md)
- [System calls](../08-os-interfaces/overview.en.md)
- [Embedded Rust](../../../rust-embedded/overview.en.md)
- [Assembly and calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)
- [01 · A program without an operating system (Rust embedded)](../../../rust-embedded/modules/01-no-std/overview.en.md)
