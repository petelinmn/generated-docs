---
title: "Quiz: 02 · Parsing arguments with clap"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 02-clap
part: 1
tags: [rust, cli, clap, argument-parsing]
versions: "Rust 1.101, clap 4.6"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Parsing arguments with clap

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The field `name: String` without attributes is:

- A) the option `--name`
- B) a required positional argument
- C) an optional argument
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How to make the flag `--force`?

- A) `force: String`
- B) `#[arg(long)] force: bool`
- C) `force: bool` without an attribute
- D) `#[arg(long)] force: Option<bool>`

<details>
<summary>Answer</summary>


**B.** D requires a value: `--force true`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Where does the text of the help come from?

- A) from the README file
- B) from `///` comments and field names
- C) from a separate string in `main`
- D) from `Cargo.lock`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How many times is `-v` given in `-vvn`, where `n` is another flag?

- A) one
- B) two
- C) three
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why are subcommands described by an enum?

<details>
<summary>Answer</summary>


Exactly one is always chosen, each has its own data, and `match` forces all of them to be handled. → [Basics](basics.en.md)


</details>

## 6. 🟡 The output format is one of three words. The best description:

- A) a `String` and `match`
- B) an enum with `ValueEnum`
- C) three `bool` flags
- D) `u8`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Both `SHOP_CATALOG` and `--catalog` are given. What wins?

- A) the variable
- B) the argument
- C) the default value
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Exactly one of `--id` and `--name` is needed:

- A) two `Option` and a check in the code
- B) a group `required = true, multiple = false`
- C) `requires`
- D) `global = true`

<details>
<summary>Answer</summary>


**B.** A works but is not reflected in the help. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What does `#[command(flatten)]` do?

<details>
<summary>Answer</summary>


It inserts the arguments of a nested struct at the same level, to reuse a set. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Two options got the same `-p`. When does it become known?

- A) at compile time
- B) when a debug build is run or in a `debug_assert` test
- C) never
- D) with `cargo clippy`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 `--change -5` gives an error. Why and what to do?

<details>
<summary>Answer</summary>


`-5` looks like a short option. Allow `allow_negative_numbers` or write `--change=-5`. → [Expert](expert.en.md)


</details>

## 12. 🔴 The option `--colour` is going to be named `--color`. How not to break other people's scripts?

<details>
<summary>Answer</summary>


Keep the old name through `alias`. → [Expert](expert.en.md)


</details>
