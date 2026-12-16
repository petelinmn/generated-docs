---
title: "07 · A newsletter"
lang: en
track: rust
kind: code-review
doc: task
slug: 07-newsletter
part: 2
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 07 · A newsletter 🟡

🌐 [Русский](07-newsletter.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A function sends a newsletter. Requirements:

- **Every** active user gets the letter.
- `send` returns `false` on failure; the function returns the addresses that were not reached.
- `personalise(emails, names)` builds pairs; lists of different length are a data error, `None`.

## Code

`newsletter.rs`:

```rust
pub struct User {
    pub email: String,
    pub active: bool,
}

pub fn send_all(users: &Vec<User>, send: impl Fn(&str) -> bool) -> Vec<String> {
    let mut failed = Vec::new();
    let _ = users.iter().take_while(|u| u.active).map(|u| {
        if !send(&u.email) {
            failed.push(u.email.clone());
        }
    });
    failed
}

pub fn personalise(emails: &[String], names: &[String]) -> Option<Vec<(String, String)>> {
    Some(emails.iter().cloned().zip(names.iter().cloned()).collect())
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers, 1 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 6 · minor · `&Vec<T>` instead of a slice**

`&[User]` accepts a vector, an array and a part of a vector. Clippy: `ptr_arg`.

**PR comment:** "nit: `&[User]`"

</details>

<details><summary>Problem 2</summary>

**Line 8 · blocker · `take_while` instead of `filter`**

`take_while` stops at the first inactive user: everybody after them gets nothing. Use `filter`.

**PR comment:** "Blocker: use `filter`"

</details>

<details><summary>Problem 3</summary>

**Lines 8 and 9 · blocker · the lazy iterator never runs**

`map` does nothing until the iterator is consumed. Not a single letter is sent, yet the function reports success. `let _ =` hid the compiler warning. Use `for` or `filter(..).collect()`.

**PR comment:** "Blocker: nothing gets sent"

</details>

<details><summary>Problem 4</summary>

**Line 17 · important · `zip` silently drops the tail**

`zip` ends at the shorter list and the function always returns `Some`. Compare the lengths.

**PR comment:** "Different lengths must give `None`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** Public fields on a plain data struct are fine: there is no invariant to protect.

</details>

<details><summary>Comments that do not count</summary>

Letters go one by one; parallel sending is needed only if required. A `bool` does not tell why it failed; a `Result` is better.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/newsletter.rs](code/src/fixed/newsletter.rs), [code/tests/newsletter.rs](code/tests/newsletter.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test newsletter
```

</details>

<details><summary>Related materials</summary>

- [10 · Closures and iterators](../modules/10-closures-and-iterators/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Iterator adapters are lazy](https://doc.rust-lang.org/book/ch13-02-iterators.html)
- [Iterator::take_while](https://doc.rust-lang.org/std/iter/trait.Iterator.html#method.take_while)
- [Iterator::zip](https://doc.rust-lang.org/std/iter/trait.Iterator.html#method.zip)

</details>
