---
title: "04 · Collections and strings: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 04 · Collections and strings: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Choosing, complexity and subtleties.

## Complexity

| Collection | Access or search | Insertion and removal |
|---|---|---|
| `Vec` | by index O(1), by value O(n) | at the end amortized O(1), in the middle O(n) |
| `VecDeque` | by index O(1) | amortized O(1) at both ends |
| `HashMap`, `HashSet` | expected O(1) | expected O(1) |
| `BTreeMap`, `BTreeSet` | O(log n) | O(log n) |
| `BinaryHeap` | greatest O(1) | push and `pop` O(log n) |
| `LinkedList` | O(n) | O(1) at the ends; rarely needed |

## Ranges in BTreeMap

```rust
use std::collections::BTreeMap;

fn main() {
    let scores = BTreeMap::from([(10, "a"), (20, "b"), (30, "c"), (40, "d")]);
    println!("{:?}", scores.range(15..=30).collect::<Vec<_>>());
    println!("{:?}", scores.first_key_value());
    println!("{:?}", scores.range(..25).next_back()); // the greatest key below 25
}
```

```text
[(20, "b"), (30, "c")]
Some((10, "a"))
Some((20, "b"))
```

## Inside HashMap

- The default hasher (SipHash 1-3 in the current implementation) resists collision attacks and uses random state, so iteration order differs between runs.
- For hot paths with trusted keys a faster hasher is plugged in.
- A key must implement `Eq` and `Hash` consistently: equal values, equal hashes. A key must not be changed while in the map.
- `f64` implements neither `Eq` nor `Hash`, so it cannot be a key.
- A `HashMap<String, V>` can be searched with `&str` thanks to the `Borrow` trait.

> ⚠️ Check: The hash function is named per the documentation; it was not checked here.

## Cow and other strings

```rust
use std::borrow::Cow;

// Allocates only when something has to change.
fn clean(input: &str) -> Cow<'_, str> {
    if input.contains(' ') {
        Cow::Owned(input.replace(' ', "_"))
    } else {
        Cow::Borrowed(input)
    }
}

fn main() {
    for s in ["ok", "needs work"] {
        let out = clean(s);
        println!("{out} {}", matches!(out, Cow::Borrowed(_)));
    }
}
```

```text
ok true
needs_work false
```

| Type | Used for |
|---|---|
| `String`, `&str` | UTF-8 text |
| `Vec<u8>`, `&[u8]` | arbitrary bytes |
| `OsString`, `&OsStr` | operating system strings |
| `PathBuf`, `&Path` | paths |
| `CString`, `&CStr` | NUL-terminated strings for C |

## Interview questions

<details><summary>1. `v[i]` versus `v.get(i)`?</summary>

A panic versus an `Option`.

→ [basics](basics.en.md#vec)

</details>

<details><summary>2. `String` versus `&str`?</summary>

An owning buffer versus a reference.

→ [basics](basics.en.md#string-and-str)

</details>

<details><summary>3. What does a string's `len` return?</summary>

The number of bytes.

→ [basics](basics.en.md#utf-8)

</details>

<details><summary>4. What does `insert` return for an existing key?</summary>

The old value.

→ [basics](basics.en.md#hashmap-and-hashset)

</details>

<details><summary>5. Why `entry`?</summary>

One lookup instead of two.

→ [advanced](advanced.en.md#entry)

</details>

<details><summary>6. How to sort `f64`?</summary>

`sort_by(f64::total_cmp)`.

→ [advanced](advanced.en.md#sorting-and-searching)

</details>

<details><summary>7. Does `clear` free memory?</summary>

No, capacity stays.

→ [advanced](advanced.en.md#capacity)

</details>

<details><summary>8. When `BTreeMap` over `HashMap`?</summary>

For order or ranges.

→ [expert](expert.en.md#complexity)

</details>

<details><summary>9. Why does `HashMap` order change?</summary>

Random hasher state.

→ [expert](expert.en.md#inside-hashmap)

</details>

<details><summary>10. What does `Cow` give?</summary>

It copies only when modifying.

→ [expert](expert.en.md#cow-and-other-strings)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Ownership and borrowing](../../modules/02-ownership-and-borrowing/overview.en.md)
- [Go slices, maps and strings](../../../golang/modules/02-slices-maps-strings/overview.en.md)
- [C# collections](../../../csharp/modules/06-collections-and-generics/overview.en.md)

## Sources

- [std::collections](https://doc.rust-lang.org/std/collections/)
- [std::vec::Vec](https://doc.rust-lang.org/std/vec/struct.Vec.html)
- [std::string::String](https://doc.rust-lang.org/std/string/struct.String.html)
- [std::collections::HashMap](https://doc.rust-lang.org/std/collections/struct.HashMap.html)
- [The Book: strings](https://doc.rust-lang.org/book/ch08-02-strings.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
