---
title: "01 · A message preview"
lang: en
track: rust
kind: code-review
doc: task
slug: 01-message-preview
part: 1
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 01 · A message preview 🟢

🌐 [Русский](01-message-preview.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Helpers for a chat list. Texts are in any language, with emoji. Requirements:

- `preview` returns at most `max` characters; if the text is cut, `…` is added.
- `initials` returns the upper-case first letters of the words of a name; the name arrives from the user as is.
- `is_valid_username`: from 3 to 16 characters.

## Code

`message_preview.rs`:

```rust
pub fn preview(text: &str, max: usize) -> String {
    format!("{}…", &text[..max])
}

pub fn initials(name: &str) -> String {
    name.split(' ')
        .map(|word| word.chars().next().unwrap().to_ascii_uppercase())
        .collect()
}

pub fn is_valid_username(name: &str) -> bool {
    name.len() >= 3 && name.len() <= 16
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · blocker · a string is sliced by bytes**

`str` indices are UTF-8 bytes. If `max` falls inside a character (Cyrillic, emoji) or exceeds the length, the program panics. Find the boundary with `char_indices().nth(max)`. And `…` must be added only when the text is really cut.

**PR comment:** "Blocker: panics on non-ASCII and on short text"

</details>

<details><summary>Problem 2</summary>

**Line 7 · blocker · `unwrap` on an empty word**

`split(' ')` yields empty strings for a double or trailing space. Use `split_whitespace` and `filter_map`. Also `to_ascii_uppercase` leaves non-ASCII letters unchanged.

**PR comment:** "Blocker: a double space in a name crashes"

</details>

<details><summary>Problem 3</summary>

**Line 12 · important · `len` counts bytes**

`"ян"` is 4 bytes and passes, while a name of 12 Cyrillic letters is rejected. Count `chars().count()`.

**PR comment:** "Length in characters, not bytes"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 2.** Returning a new `String` is justified: a character is appended to the slice. Returning `&str` would be impossible.

</details>

<details><summary>Comments that do not count</summary>

`chars()` are Unicode scalar values, not visible characters: a composed emoji can be split. Exactness needs the `unicode-segmentation` crate.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/message_preview.rs](code/src/fixed/message_preview.rs), [code/tests/message_preview.rs](code/tests/message_preview.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test message_preview
```

</details>

<details><summary>Related materials</summary>

- [04 · Collections and strings](../modules/04-collections-and-strings/overview.en.md)

</details>

<details><summary>Sources</summary>

- [str: char_indices](https://doc.rust-lang.org/std/primitive.str.html#method.char_indices)
- [Storing UTF-8 text with strings](https://doc.rust-lang.org/book/ch08-02-strings.html)

</details>
