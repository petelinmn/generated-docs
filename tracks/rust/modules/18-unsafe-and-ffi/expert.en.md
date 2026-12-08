---
title: "18 · Unsafe and FFI: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 18-unsafe-and-ffi
part: 3
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 18 · Unsafe and FFI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Invariants, uninitialized memory, representation and UB.

## MaybeUninit and an invariant

```rust
use std::mem::MaybeUninit;

struct Stack<const N: usize> {
    items: [MaybeUninit<String>; N],
    len: usize, // invariant: items[..len] are initialized, the rest are not
}

impl<const N: usize> Stack<N> {
    fn new() -> Self {
        Stack {
            items: [const { MaybeUninit::uninit() }; N],
            len: 0,
        }
    }

    fn push(&mut self, value: String) -> Result<(), String> {
        if self.len == N {
            return Err(value);
        }
        self.items[self.len].write(value);
        self.len += 1;
        Ok(())
    }

    fn pop(&mut self) -> Option<String> {
        self.len = self.len.checked_sub(1)?;
        // SAFETY: the slot at the old top was initialized and is now out of range.
        Some(unsafe { self.items[self.len].assume_init_read() })
    }
}

impl<const N: usize> Drop for Stack<N> {
    fn drop(&mut self) {
        while self.pop().is_some() {} // MaybeUninit never drops on its own
    }
}

fn main() {
    let mut stack: Stack<2> = Stack::new();
    println!("{:?}", stack.push("a".into()));
    println!("{:?}", stack.push("b".into()));
    println!("{:?}", stack.push("c".into()));
    println!("{:?}", stack.pop());
}
```

```text
Ok(())
Ok(())
Err("c")
Some("b")
```

The soundness of the `unsafe` here depends on the whole module: any code changing `len` can break it. That is why the fields stay private.

## Memory representation

```rust
#[repr(C)]
union Word {
    number: u32,
    bytes: [u8; 4],
}

#[repr(C)]
struct Header {
    kind: u8,
    length: u32,
    flag: u8,
}

fn main() {
    let word = Word {
        number: 0x0102_0304,
    };
    // SAFETY: every bit pattern is a valid [u8; 4].
    println!("{:?}", unsafe { word.bytes }); // depends on the byte order

    // Safe functions cover most uses of `transmute`.
    println!("{:?}", 0x0102_0304u32.to_be_bytes());
    println!("{:#010x}", 1.5f32.to_bits());
    println!("{}", u32::from_le_bytes([1, 0, 0, 0]));

    println!("repr(C): {} bytes", size_of::<Header>());
}
```

```text
[4, 3, 2, 1]
[1, 2, 3, 4]
0x3fc00000
1
repr(C): 12 bytes
```

The field order of an ordinary (`repr(Rust)`) struct is unspecified; FFI needs `repr(C)`.

## static mut

```rust
static mut TOTAL: u32 = 0;

fn main() {
    // SAFETY: only this thread exists.
    unsafe {
        TOTAL += 1;
        println!("{TOTAL}");
    }
}
```

```text
error: creating a shared reference to mutable static
 --> main.rs:7:20
  |
7 |         println!("{TOTAL}");
  |                    ^^^^^ shared reference to mutable static
  |
  = note: shared references to mutable statics are dangerous; it's undefined behavior if the static is mutated or if a mutable reference is created for it while the shared reference lives
  = help: use a type that relies on "interior mutability" instead; to read more on this, visit <https://doc.rust-lang.org/reference/interior-mutability.html>
  = note: for more information, see <https://doc.rust-lang.org/edition-guide/rust-2024/static-mut-references.html>
  = note: `#[deny(static_mut_refs)]` (part of `#[deny(rust_2024_compatibility)]`) on by default
```

Formatting `{TOTAL}` takes a reference, and this compiler rejects a reference to a `static mut` by default (the `static_mut_refs` lint). An atomic, a `Mutex` or a `OnceLock` is almost always better:

```rust
use std::sync::atomic::{AtomicU32, Ordering};

static TOTAL: AtomicU32 = AtomicU32::new(0);

fn main() {
    TOTAL.fetch_add(1, Ordering::Relaxed);
    println!("{}", TOTAL.load(Ordering::Relaxed));
}
```

```text
1
```

## unsafe impl and NonNull

```rust
use std::ptr::NonNull;
use std::thread;

struct Owned(NonNull<i32>); // a hand-written Box<i32>

// SAFETY: `Owned` is the only owner of the allocation, like Box<i32>.
unsafe impl Send for Owned {}

impl Owned {
    fn new(value: i32) -> Self {
        Owned(NonNull::from(Box::leak(Box::new(value))))
    }

    fn get(&self) -> i32 {
        // SAFETY: the allocation lives until drop.
        unsafe { *self.0.as_ref() }
    }
}

impl Drop for Owned {
    fn drop(&mut self) {
        // SAFETY: created from a Box in `new` and freed only here.
        drop(unsafe { Box::from_raw(self.0.as_ptr()) });
    }
}

fn main() {
    let value = Owned::new(5);
    let result = thread::spawn(move || value.get()).join().unwrap();
    println!("{result} {}", size_of::<Option<Owned>>());
}
```

```text
5 8
```

## Edition 2024 changes

```rust
unsafe fn read(pointer: *const u8) -> u8 {
    *pointer // edition 2024 wants an explicit unsafe block here
}

fn main() {
    let byte = 7;
    // SAFETY: the pointer refers to a live byte.
    println!("{}", unsafe { read(&byte) });
}
```

```text
warning[E0133]: dereference of raw pointer is unsafe and requires unsafe block
 --> main.rs:2:5
  |
2 |     *pointer // edition 2024 wants an explicit unsafe block here
  |     ^^^^^^^^ dereference of raw pointer
  |
  = note: raw pointers may be null, dangling or unaligned; they can violate aliasing rules and cause data races: all of these are undefined behavior
note: an unsafe function restricts its caller, but its body is safe by default
 --> main.rs:1:1
  |
1 | unsafe fn read(pointer: *const u8) -> u8 {
  | ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  = note: for more information, see <https://doc.rust-lang.org/edition-guide/rust-2024/unsafe-op-in-unsafe-fn.html>
  = note: `#[warn(unsafe_op_in_unsafe_fn)]` (part of `#[warn(rust_2024_compatibility)]`) on by default

warning: 1 warning emitted

For more information about this error, try `rustc --explain E0133`.
7
```

In addition, `extern` blocks are written `unsafe extern`, the `no_mangle`, `export_name` and `link_section` attributes as `#[unsafe(…)]`, and `std::env::set_var` became `unsafe`.

## Undefined behaviour

Examples of undefined behaviour from the Reference:

- dereferencing a dangling or misaligned pointer;
- breaking aliasing rules: mutating data behind a `&T` (outside `UnsafeCell`), or two live `&mut`;
- producing an invalid value: a `bool` equal to 3, an uninitialized integer, a null reference;
- a data race;
- going out of bounds through `get_unchecked` or pointer arithmetic;
- calling a function with the wrong ABI or signature.

Tests that passed once do not prove there is no UB. Miri (`cargo +nightly miri test`) runs the program in an interpreter and finds many violations; sanitizers also need nightly.

> ⚠️ Check: Miri and sanitizers were not run here, and the examples of this module were not checked with them.

## Pitfalls

- Keeping the pointer from `CString::new(s)?.as_ptr()` leaves it dangling: the temporary string is already gone.
- `transmute` between types with unspecified layout is unsound even when the sizes match.
- `mem::zeroed` for a reference or a `NonZero` is immediate UB.
- A pointer obtained from `&T` must not be written through.
- `Vec::set_len` without initializing the elements breaks the invariant.
- An `extern` declaration with a wrong signature compiles and fails at run time.
- Unsafe code inside a safe function that does not check its arguments makes the API unsound.

> ⚠️ Check: These points come from the Reference, the Rustonomicon and the `std` docs; they were not run here.

## Interview questions

<details><summary>1. Which is safe: creating or dereferencing a raw pointer?</summary>

Creating.

→ [basics](basics.en.md#raw-pointers)

</details>

<details><summary>2. Does `unsafe` disable the borrow checker?</summary>

No.

→ [basics](basics.en.md#what-unsafe-permits)

</details>

<details><summary>3. What is a sound wrapper?</summary>

No safe call can cause UB.

→ [basics](basics.en.md#a-safe-wrapper)

</details>

<details><summary>4. Who upholds the conditions of an `unsafe fn`?</summary>

The caller.

→ [basics](basics.en.md#unsafe-fn)

</details>

<details><summary>5. How do `CString` and `CStr` differ?</summary>

Owned versus borrowed.

→ [advanced](advanced.en.md#calling-c)

</details>

<details><summary>6. Who frees Rust memory?</summary>

Rust, through its own function.

→ [advanced](advanced.en.md#an-opaque-handle)

</details>

<details><summary>7. What does a panic at an `extern "C"` boundary do?</summary>

Aborts the process.

→ [advanced](advanced.en.md#panics-at-the-boundary)

</details>

<details><summary>8. Why does `Stack` implement `Drop`?</summary>

`MaybeUninit` never drops its contents.

→ [expert](expert.en.md#maybeuninit-and-an-invariant)

</details>

<details><summary>9. Why `repr(C)`?</summary>

It fixes a C-compatible layout.

→ [expert](expert.en.md#memory-representation)

</details>

<details><summary>10. Do tests prove there is no UB?</summary>

No.

→ [expert](expert.en.md#undefined-behaviour)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [11 · Smart pointers](../../modules/11-smart-pointers/overview.en.md)
- [12 · Concurrency](../../modules/12-concurrency/overview.en.md)
- [Span and Memory](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Go reflection, unsafe and codegen](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)

## Sources

- [Reference: unsafety](https://doc.rust-lang.org/reference/unsafety.html)
- [Reference: behaviour considered undefined](https://doc.rust-lang.org/reference/behavior-considered-undefined.html)
- [The Rustonomicon: FFI](https://doc.rust-lang.org/nomicon/ffi.html)
- [std::ffi](https://doc.rust-lang.org/std/ffi/)
- [std::mem::MaybeUninit](https://doc.rust-lang.org/std/mem/union.MaybeUninit.html)
- [Edition Guide: unsafe extern](https://doc.rust-lang.org/edition-guide/rust-2024/unsafe-extern.html)
- [Miri](https://github.com/rust-lang/miri)
