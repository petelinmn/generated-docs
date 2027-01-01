---
title: "07 · Allocators: expert"
lang: en
track: rust-systems
kind: module
doc: expert
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# 07 · Allocators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Inside a general allocator

Most modern ones are built alike:

1. **Size classes.** A request is rounded: 24 → 32, 100 → 112. Every class has its own list of free cells.
2. **The reserve of a thread.** Small things are given out without a lock from the list of the thread itself.
3. **The common heap.** It refills reserves of threads, a lock is seldom needed.
4. **Big things** (from 128 KB in glibc, the limit grows) are taken right from the system with `mmap` and returned to it.

| Phenomenon | What it is |
|---|---|
| internal fragmentation | rounding up to a class |
| external | a lot is free but in pieces |
| "memory has not returned" | the allocator keeps pages in reserve |

So the memory taken by a process often does not fall after a `drop`, and it is not a leak.

## The contract of GlobalAlloc

| Rule | Who is responsible |
|---|---|
| the size is not zero | the caller |
| `dealloc` with the same `Layout` | the caller |
| alignment is kept | the allocator |
| no memory → a null pointer | the allocator |
| do not panic | the allocator: unwinding from here is UB |
| do not count on a call | the compiler may remove an allocation |

The last rule means that a counter of allocations may show less than is written in the code.

The `Allocator` trait (an allocator of its own for a separate `Vec`) is so far available only in nightly. In stable there are the crate `allocator-api2` and collections of `bumpalo`.

## When there is no memory

`Vec::push` stops the process when memory runs out. The `try_reserve` methods can return an error:

```rust
fn read_body(length: usize) -> Result<Vec<u8>, String> {
    let mut body = Vec::new();
    // The length came from the network: do not trust it.
    body.try_reserve_exact(length).map_err(|e| format!("{length} bytes: {e}"))?;
    body.resize(length, 0);
    Ok(body)
}

fn main() {
    println!("{:?}", read_body(10).map(|b| b.len()));
    println!("{:?}", read_body(usize::MAX / 2 + 1).map(|b| b.len()));
    println!("{:?}", read_body(1 << 46).map(|b| b.len()));
}
```

```text
Ok(10)
Err("9223372036854775808 bytes: memory allocation failed because the computed capacity exceeded the collection's maximum")
Err("70368744177664 bytes: memory allocation failed because the memory allocator returned an error")
```

The second error is a size over `isize::MAX`, the request did not even leave. The third is a refusal of the system.

On Linux a refusal is rare: the system promises more than it has and kills a process when pressed (the OOM killer). So sizes from the network are limited **by yourself**, before `try_reserve`.

## Reference

| Means | For what |
|---|---|
| `Layout::new::<T>()`, `Layout::array::<T>(n)` | describe a request |
| `alloc`, `alloc_zeroed`, `realloc`, `dealloc` | the common allocator |
| `handle_alloc_error` | the right way to stop |
| `System` | the allocator of the system |
| `Vec::leak`, `Box::leak` | give away forever, get a `&'static` |
| `dhat`, `heaptrack` | who asks and how much |

## Gotchas

- **`vec![0; n]` asks for zeroed memory**: the system gives clean pages, and a big array is "created" instantly, while the price is paid at the first touch.
- **`collect::<Vec<_>>()` from `into_iter()`** may stay in the former block: there are no allocations, but the capacity is big.
- **A `String` of one character** asks for at least 8 bytes.
- **`HashMap::clear`** keeps memory like a `Vec`, and walking an empty big table is slow.
- **Freeing in another thread** is dearer: the cell returns to someone else's reserve.

## Interview questions

<details>
<summary>Why does `push` cost a constant on average?</summary>


Doubling: there are few moves, less than 2n in total.


</details>

<details>
<summary>What is an arena?</summary>


A block from which pieces are given in a row and which is freed as a whole.


</details>

<details>
<summary>Why does `clear` of an arena take `&mut self`?</summary>


So that the compiler proves there are no references given out.


</details>

<details>
<summary>What happens to destructors in an arena?</summary>


They do not run.


</details>

<details>
<summary>Why does a key have a version?</summary>


So that an old key does not show the new contents of a cell.


</details>

<details>
<summary>Why does the memory taken not fall after a `drop`?</summary>


The allocator keeps pages for the next requests.


</details>

<details>
<summary>May one panic in `GlobalAlloc`?</summary>


No: unwinding from it is UB.


</details>

<details>
<summary>How does `try_reserve` differ from `reserve`?</summary>


It returns an error and does not stop the process.


</details>

<details>
<summary>What does `try_reserve` not give on Linux?</summary>


A guarantee: pages appear at a touch, and then the process may be killed.


</details>

<details>
<summary>When to change the whole allocator?</summary>


Many threads and small things, a build for musl; after measuring.


</details>

## Code review checklist

- A size from external data is limited.
- Hot code has no `format!`, `to_string`, needless `collect`.
- Buffers that live long are shrunk.
- Nothing that owns memory is put into an arena.
- Keys of a pool have a version.
- `global_allocator` is only in a program.

## Related materials

- [Raw pointers](../02-raw-pointers/overview.en.md)
- [System calls](../08-os-interfaces/overview.en.md)
- [Performance of Rust](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [The garbage collector of .NET](../../../dotnet-internals/modules/05-gc/overview.en.md)
- [Virtual memory](../../../operating-systems/modules/07-virtual-memory/overview.en.md)

## Sources

- [std::alloc::Layout](https://doc.rust-lang.org/std/alloc/struct.Layout.html)
- [malloc: glibc](https://sourceware.org/glibc/wiki/MallocInternals)
- [Vec::try_reserve](https://doc.rust-lang.org/std/vec/struct.Vec.html#method.try_reserve)
