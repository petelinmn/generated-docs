---
title: "20 · Design and idioms"
lang: en
track: rust
kind: module
doc: overview
slug: 20-design-and-idioms
part: 3
levels: [1, 2, 3, 4]
tags: [rust, api-design, idioms, semver, builder]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# 20 · Design and idioms

🌐 [Русский](overview.ru.md) · **English**

> Idiomatic Rust states intent in types and signatures: who owns, what can fail, which values are allowed.

## In short

Signatures, conversions, builders, invariants, compatibility and Clippy findings were checked by running Rust 1.100.1.

## Key ideas

- Take borrowed and general, return concrete and owned.
- Standard traits instead of home-made conversion methods.
- Private fields plus a constructor protect an invariant.
- A public API is a promise measured by SemVer.
- `cargo fmt` and `cargo clippy` settle style arguments.

## Minimal example

```rust
#[derive(Debug)]
struct Server {
    host: String,
    port: u16,
    workers: usize,
}

struct ServerBuilder {
    host: String,
    port: u16,
    workers: usize,
}

impl Server {
    // Required values go here, optional ones become methods.
    fn builder(host: impl Into<String>) -> ServerBuilder {
        ServerBuilder {
            host: host.into(),
            port: 80,
            workers: 4,
        }
    }
}

impl ServerBuilder {
    fn port(mut self, port: u16) -> Self {
        self.port = port;
        self
    }

    fn workers(mut self, workers: usize) -> Self {
        self.workers = workers;
        self
    }

    fn build(self) -> Result<Server, String> {
        if self.workers == 0 {
            return Err("workers must be positive".into());
        }
        Ok(Server {
            host: self.host,
            port: self.port,
            workers: self.workers,
        })
    }
}

fn main() {
    println!("{:?}", Server::builder("localhost").port(8000).build());
    println!("{:?}", Server::builder("localhost").workers(0).build());
}
```

```text
Ok(Server { host: "localhost", port: 8000, workers: 4 })
Err("workers must be positive")
```

## When to use and when not

| Task | Idiom |
|---|---|
| An infallible conversion | `From` |
| A fallible conversion | `TryFrom`, `FromStr` |
| Many optional parameters | a builder |
| Plain data | `Default` and `..` |
| Releasing a resource | a type with `Drop` |
| A method on a foreign type | an extension trait |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | signatures, conversions, builder |
| [2. Advanced theory](advanced.en.md) | invariants, SemVer, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 20-design-and-idioms level 5` |
| 6. Tests | not created yet — `/learn rust 20-design-and-idioms level 6` |

## Related materials

- [05 · Error handling](../../modules/05-error-handling/overview.en.md)
- [06 · Modules and crates](../../modules/06-modules-and-crates/overview.en.md)
- [16 · Advanced type system](../../modules/16-advanced-types/overview.en.md)
- [Go design and idioms](../../../golang/modules/19-design-and-idioms/overview.en.md)
- [C# architecture](../../../csharp/modules/21-architecture/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)
- [12 · Designing asynchronous programs (Rust async)](../../../rust-async/modules/12-design-patterns/overview.en.md)
