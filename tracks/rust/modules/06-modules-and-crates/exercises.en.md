---
title: "Exercises: 06 · Modules and crates"
lang: en
track: rust
kind: module
doc: exercises
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Exercises: 06 · Modules and crates

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Hide a field

**Task:** a `counter` module only allows incrementing and reading.

**Expected result:** `2`.

<details><summary>Hint</summary>

A private field and public methods.

</details>

<details><summary>Solution</summary>

```rust
mod counter {
    #[derive(Default)]
    pub struct Counter {
        value: u32,
    }

    impl Counter {
        pub fn increment(&mut self) {
            self.value += 1;
        }

        pub fn value(&self) -> u32 {
            self.value
        }
    }
}

fn main() {
    let mut c = counter::Counter::default();
    c.increment();
    c.increment();
    println!("{}", c.value());
}
```

```text
2
```

</details>

## 2. A validating constructor

**Task:** an `Email` type cannot be created without `@`.

**Expected result:** `true false`.

<details><summary>Hint</summary>

A private field and a `parse` returning `Option`.

</details>

<details><summary>Solution</summary>

```rust
mod email {
    pub struct Email(String);

    impl Email {
        pub fn parse(text: &str) -> Option<Self> {
            text.contains('@').then(|| Email(text.to_string()))
        }
    }
}

fn main() {
    use email::Email;
    println!(
        "{} {}",
        Email::parse("a@b.c").is_some(),
        Email::parse("nope").is_some()
    );
}
```

```text
true false
```

</details>

## 3. A facade

**Task:** re-export a function from nested modules so it is called as `api::run()`.

**Expected result:** `running`.

<details><summary>Hint</summary>

`pub use`.

</details>

<details><summary>Solution</summary>

```rust
mod api {
    mod internal {
        pub mod engine {
            pub fn run() {
                println!("running");
            }
        }
    }

    pub use internal::engine::run;
}

fn main() {
    api::run();
}
```

```text
running
```

</details>
