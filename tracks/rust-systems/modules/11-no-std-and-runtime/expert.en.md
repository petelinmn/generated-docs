---
title: "11 · Without the standard library: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 11-no-std-and-runtime
part: 3
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 11 · Without the standard library: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## What happens before main

For an ordinary program on Linux with `std`:

1. `execve`: the kernel maps the file into memory and puts arguments and the environment on the stack.
2. The dynamic loader (`ld.so`) connects libraries. There is none in a static build.
3. `_start` → `__libc_start_main`: the C environment.
4. `lang_start` from `std`: turn `SIGPIPE` off, prepare protection from stack overflow, name the main thread, wrap `main` in a trap for a panic.
5. Your `main`. The answer turns into an exit code through `Termination`.

Point 1 can be seen directly:

```rust
#![no_std]
#![no_main]

use core::{arch::{asm, naked_asm}, ffi::{CStr, c_char}, panic::PanicInfo};

#[unsafe(no_mangle)]
#[unsafe(naked)]
extern "C" fn _start() -> ! {
    naked_asm!("mov rdi, rsp", "and rsp, -16", "call {main}", main = sym main) // the old rsp is the argument
}

/// On the stack: the number of arguments, then pointers to them, then zero, then the environment.
unsafe extern "C" fn main(stack: *const usize) -> ! {
    // SAFETY: the kernel guarantees this form at the start.
    unsafe {
        let count = *stack;
        let arguments = stack.add(1).cast::<*const c_char>();
        for i in 1..count {
            let text = CStr::from_ptr(*arguments.add(i)).to_bytes_with_nul();
            syscall(1, 1, text.as_ptr() as usize, text.len() - 1);
            syscall(1, 1, b"\n".as_ptr() as usize, 1);
        }
        syscall(60, count - 1, 0, 0);
    }
    loop {}
}

unsafe fn syscall(number: usize, a: usize, b: usize, c: usize) {
    // SAFETY: promised by the caller.
    unsafe {
        asm!("syscall", inlateout("rax") number => _, in("rdi") a, in("rsi") b, in("rdx") c,
             lateout("rcx") _, lateout("r11") _, options(nostack));
    }
}

#[panic_handler]
fn panic(_: &PanicInfo) -> ! {
    loop {}
}
```

```bash
shop sencha 5; echo "code: $?"
```

```text
$ shop sencha 5; echo "code: $?"
sencha
5
code: 2
```

`std::env::args` comes from here too: in Rust they are not passed to `main` but taken from what the environment saved.

## Reference of attributes

| Attribute | What it does |
|---|---|
| `#![no_std]` | link `core` instead of `std` |
| `#![no_main]` | do not look for `fn main` |
| `#[panic_handler]` | one per program |
| `#[global_allocator]` | the allocator |
| `#[unsafe(no_mangle)]` | keep the name |
| `#[unsafe(naked)]` | only assembly, no prologue; since Rust 1.88 |
| `#[unsafe(link_section = "…")]` | put into a given part of the file |
| `#![no_builtins]` | do not replace loops with `memcpy` |

## Where memcpy comes from

The compiler has the right to turn copying an array into a call of `memcpy` even if the program does not mention it. On `none` targets these functions are given by `compiler_builtins`, which is part of `core`. A `memcpy` of your own written as a loop may call itself without `#![no_builtins]`.

## Assembly

`asm!` requires describing everything that changes:

| Notation | Meaning |
|---|---|
| `in("rdi") a` | an input |
| `lateout("rcx") _` | spoiled |
| `inlateout("rax") n => r` | an input and an output |
| `options(nostack)` | we do not touch the stack |
| `options(nomem)` | we neither read nor write memory |

`nomem` must not be set here: `write` reads bytes by a pointer, and the compiler might decide that it is too early to write them. A forgotten `rcx` is a mistake that shows up elsewhere: the kernel spoils it at every call.

## Gotchas

- **`x86_64-unknown-none`** builds without SSE (`soft-float`): it was meant for kernels.
- **`-C panic=abort`** is set at once for `none` targets.
- **Features merge:** if at least one crate in the tree has turned `std` on, it is on for all.
- **`cargo build` for a `none` target** does not check dev-dependencies, they may have `std`.
- **`HashMap` is not in `alloc`** because of a random key: it is taken from the OS.
- **`OnceCell`** is in `core`, `OnceLock` is not: there is no way to wait there.

## Interview questions

<details>
<summary>How do `core`, `alloc`, `std` differ?</summary>


The language; plus a heap; plus an operating system.


</details>

<details>
<summary>What is a must for a program without `std`?</summary>


An entry point, a panic handler, and an allocator for `alloc`.


</details>

<details>
<summary>Why does `_start` not return?</summary>


There is nowhere to return: nobody called it.


</details>

<details>
<summary>Why is there no `HashMap` in `no_std`?</summary>


Randomness from the OS is needed. There are `hashbrown`, `BTreeMap`.


</details>

<details>
<summary>Why is the feature called `std` and not `no_std`?</summary>


Features add up and must only add.


</details>

<details>
<summary>How to check that `std` has not leaked in?</summary>


Build for a `*-none-*` target.


</details>

<details>
<summary>Who calls `main`?</summary>


`lang_start` from `std`, the C environment calls that, and `_start` calls the environment.


</details>

<details>
<summary>Where are the arguments at the start?</summary>


On the stack: a number, pointers, a zero, the environment.


</details>

<details>
<summary>How to print a number without `std`?</summary>


`core::fmt::Write` for your device and `write!`.


</details>

<details>
<summary>Why does a program with `std` take hundreds of kilobytes?</summary>


A panic, the call stack, formatting, an allocator.


</details>

## Code review checklist

- A library that needs no OS is `no_std` with a feature `std`.
- CI has a build for a `none` target.
- Dependencies have `default-features = false`.
- Functions do not ask for memory if they can return a reference.
- `asm!` lists all changed registers.
- A panic reports the place before stopping.

## Related materials

- [Allocators](../07-allocators/overview.en.md)
- [System calls](../08-os-interfaces/overview.en.md)
- [Embedded Rust](../../../rust-embedded/overview.en.md)
- [Assembly and calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)

## Sources

- [Reference: inline assembly](https://doc.rust-lang.org/reference/inline-assembly.html)
- [syscall(2)](https://man7.org/linux/man-pages/man2/syscall.2.html)
- [rustc: *-unknown-none](https://doc.rust-lang.org/rustc/platform-support/x86_64-unknown-none.html)
