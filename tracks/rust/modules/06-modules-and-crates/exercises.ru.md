---
title: "Упражнения: 06 · Модули и крейты"
lang: ru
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

# Упражнения: 06 · Модули и крейты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Скрыть поле

**Задача:** модуль `counter` позволяет только увеличивать значение и читать его.

**Ожидаемый результат:** `2`.

<details><summary>Подсказка</summary>

Приватное поле и публичные методы.

</details>

<details><summary>Решение</summary>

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

## 2. Проверенный конструктор

**Задача:** тип `Email` нельзя создать без `@`.

**Ожидаемый результат:** `true false`.

<details><summary>Подсказка</summary>

Приватное поле и `parse`, возвращающий `Option`.

</details>

<details><summary>Решение</summary>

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

## 3. Фасад

**Задача:** переэкспортируйте функцию из вложенных модулей, чтобы вызывать `api::run()`.

**Ожидаемый результат:** `running`.

<details><summary>Подсказка</summary>

`pub use`.

</details>

<details><summary>Решение</summary>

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
