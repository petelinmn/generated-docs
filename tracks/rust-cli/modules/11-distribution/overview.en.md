---
title: "11 · Distribution"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 11-distribution
part: 3
levels: [1, 2, 3, 4]
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# 11 · Distribution

🌐 [Русский](overview.ru.md) · **English**

> The user needs one file that just starts: without Rust, without libraries, with a clear version.

## In brief

The module is about the last step: building the tool for other systems, packing, releasing and not being afraid of updates.

## Key ideas

- A `--release` build for the needed **target**: a processor, an OS, a C library.
- The target `*-linux-musl` gives a static file that works in any distribution.
- `cargo install` is convenient for programmers; the others need an archive or a package manager.
- Shell completions and man pages are created from the clap description.
- A release is made by CI: a tag → builds → checksums → a release page.

## Minimal example

```rust
use clap::Parser;

/// Manage the shop catalog
#[derive(Parser)]
#[command(name = "shop", version = "1.4.0")]
struct Cli {
    /// Product name
    product: String,
}

fn main() {
    println!("{}: 250", Cli::parse().product);
}
```

```text
$ ldd $(which shop)
	statically linked
$ shop --version
shop 1.4.0
$ env -i $(which shop) tea
tea: 250
```

## When to use it and when not

| For whom | The way |
|---|---|
| Rust programmers | `cargo install`, `cargo binstall` |
| everybody else | archives in a release, Homebrew, winget, deb |
| CI and servers | a static file or a container |
| your own team | an internal package repository |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | building for others, a static file, cargo install, the version |
| [2. Advanced](advanced.en.md) | shell completions, man pages, file size, a release in CI |
| [3. Expert](expert.en.md) | target platforms, glibc, signing, updating, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 11-distribution level 5` |
| 6. Tests | not created yet — `/learn rust-cli 11-distribution level 6` |

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
