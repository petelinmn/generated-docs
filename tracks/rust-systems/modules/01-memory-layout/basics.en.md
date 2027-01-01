---
title: "01 · Memory and layout: basics"
lang: en
track: rust-systems
kind: module
doc: basics
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Memory and layout: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ownership](../../../rust/modules/02-ownership-and-borrowing/overview.en.md), [smart pointers](../../../rust/modules/11-smart-pointers/overview.en.md) · **Time:** ~45 min

## What this module is about

A shop keeps a million records "price, amount left, is it deleted" in memory. Counting the fields gives 11 bytes per record, and the program took 24 MB instead of 11. Where did the rest go? By the end of the module the reader can:

- say what lies on the stack and what in the heap;
- compute the size of a structure;
- remove extra bytes.

The running example of the track is a **key–value store** for the shop: from a record in memory to a file, an allocator and several threads.

## Model: shelves and boxes

Memory is a long row of numbered cells of one byte each. The number of a cell is its **address**.

- The **stack** is a pile of trays: a function began, a tray was put; it ended, the tray was taken away. It is fast, but the size of a tray is known in advance.
- The **heap** is a warehouse: one asks for a place of a needed size, gets an address, returns it later. It is slower, but any size is possible.

```mermaid
flowchart LR
  subgraph stack
    A["name: String<br>address · length · capacity<br>24 bytes"]
  end
  subgraph heap
    B["s e n c h a"]
  end
  A --> B
```

```rust
fn main() {
    let count: u32 = 3;
    let name = String::from("sencha");

    println!("the variable `name` takes {} bytes on the stack", size_of_val(&name));
    println!("its text takes {} bytes on the heap", name.len());

    let stack = &raw const count as usize;
    let header = &raw const name as usize;
    let text = name.as_ptr() as usize;
    println!("count and name are neighbours: {}", stack.abs_diff(header) < 1024);
    println!("the text is far away: {}", text.abs_diff(header) > 1024);

    let moved = name; // 24 bytes are copied, the text stays where it was
    println!("after the move the text is in the same place: {}", moved.as_ptr() as usize == text);
}
```

```text
the variable `name` takes 24 bytes on the stack
its text takes 6 bytes on the heap
count and name are neighbours: true
the text is far away: true
after the move the text is in the same place: true
```

The variable `name` takes 24 bytes with any length of the text. A move copies only them: the text stays in place. So passing a string of a gigabyte is as cheap as an empty one.

## Size and alignment

A processor reads a `u64` number in one movement if its address is divisible by 8. This requirement is **alignment**.

| Type | Size | Alignment |
|---|---|---|
| `u8`, `bool` | 1 | 1 |
| `u16` | 2 | 2 |
| `u32`, `char`, `f32` | 4 | 4 |
| `u64`, `usize`, `f64`, `&T` | 8 | 8 |
| `u128` | 16 | 16 |

The numbers are for 64-bit processors.

## Empty bytes

The example from the [overview](overview.en.md): three fields of 1, 8 and 2 bytes.

```text
AsWritten: d · · · · · · · p p p p p p p p c c · · · · · ·    24 bytes
Record:    p p p p p p p p c c d · · · · ·                    16 bytes
```

The dots are **padding**. In the first structure there are seven empty bytes before the price for it to get to an address divisible by 8. There are six more at the end: in an array the next record follows this one, and its price has to be aligned too.

In the second one Rust put the big field first. It has the right to, because the order of fields of an ordinary structure is **not promised**. One cannot rely on it: another version of the compiler rearranges differently.

`#[repr(C)]` forbids rearranging. It is needed when someone else reads the structure: a C program, a device, another process.

The size of a structure is always a multiple of the biggest alignment among its fields.

## How to look

- `size_of::<T>()`, `align_of::<T>()`, `offset_of!(T, field)` in a program.
- In nightly `-Zprint-type-sizes` prints all types with padding.
- `const _: () = assert!(size_of::<Record>() == 16);` is a check at compile time: the size does not grow unnoticed.

## When to use

| Attribute | Order of fields | When |
|---|---|---|
| none | chosen by Rust | almost always |
| `repr(C)` | as written | C, shared memory |
| `repr(transparent)` | the wrapper equals the contents | a new type around one field |
| `repr(u8)` of an enum | a number of a known size | a protocol, C |
| `repr(packed)` | without gaps | rarely: reading is harder |
| `repr(align(N))` | alignment of at least N | cache lines, devices |

**Does not fit:** writing a structure to a file as bytes as it is. There is garbage in padding, and the byte order depends on the processor. Fields are written one by one.

## Try it yourself

<details>
<summary>Rearrange the fields in `AsWritten`: `price`, `count`, `deleted`.</summary>


16 bytes: with `repr(C)` you choose the order, and from big to small there are fewer gaps.


</details>

<details>
<summary>Replace `price: u64` with `u32` in `Record`.</summary>


8 bytes: 4 + 2 + 1 and one empty.


</details>

<details>
<summary>What is the size of `()`?</summary>


0: there is one value, nothing to store.


</details>

## Beginner mistakes

- ❌ Adding up the sizes of fields → ✅ `size_of`.
- ❌ Expecting fields to lie in order → ✅ `repr(C)` if it matters.
- ❌ A `Box` around a number "to save space" → ✅ the pointer itself takes 8 bytes.
- ❌ A big array on the stack → ✅ `vec![0; N]`: the stack of a thread is 2 MB, of the main one usually 8 MB.

## Summary

- The size of a type is fields and padding.
- A move copies the header and not the data in the heap.
- Rust reduces gaps itself unless asked otherwise.

**Next:** how to get to a byte by its address without a reference is in [module 02](../02-raw-pointers/overview.en.md).

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [Performance and memory in Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [Rust Reference: Type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [std::mem](https://doc.rust-lang.org/std/mem/)
- [Rustonomicon: Data layout](https://doc.rust-lang.org/nomicon/data.html)
