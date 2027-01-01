---
title: "11 · Distribution: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 11-distribution
part: 3
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# 11 · Distribution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arguments with clap](../02-clap/overview.en.md), [Cargo](../../../rust/modules/01-basics-and-cargo/overview.en.md) · **Time:** ~45 min

## What this module is about

The tool works on the author's machine. A colleague copies the file to a server and sees `version GLIBC_2.39 not found`, or cannot start anything because they have a Mac. After the module the reader can:

- build a file that starts for others;
- show an exact version in it;
- choose a way of delivery.

## The model: takeaway food

A dish from a restaurant can be given in three ways. A **recipe**: let them cook themselves, this is `cargo install`, a kitchen (Rust) is needed. A **dish without cutlery**: eat if there is a fork at home, this is an ordinary Linux build that needs a system C library no older than on the author's machine. A **set with cutlery**: open and eat, this is a static file. And every country needs its own box: Windows, macOS and Linux read different formats.

```mermaid
flowchart TD
  S["sources"] --> L["x86_64-unknown-linux-musl"] --> A1[".tar.gz archive"]
  S --> M["aarch64-apple-darwin"] --> A2[".tar.gz archive"]
  S --> W["x86_64-pc-windows-msvc"] --> A3[".zip archive"]
  A1 --> R["release page + SHA256SUMS"]
  A2 --> R
  A3 --> R
```

## The build target

A **target** is a name like `x86_64-unknown-linux-musl`: a processor, a vendor, an OS, a C library.

```bash
rustup target add x86_64-unknown-linux-musl
cargo build --release --target x86_64-unknown-linux-musl
# the file: target/x86_64-unknown-linux-musl/release/shop
```

The result is in the overview: `ldd` found no external libraries, the file started with an empty environment. **musl** is a C library that is convenient to put into the file itself. The ordinary target `…-linux-gnu` uses the **glibc** of the system, and what is built on a new system may not start on an old one.

`rustup` adds the standard library for the target, but the linker has to be your own. The easiest way is to build every OS on itself, in CI ([advanced](advanced.en.md)).

## The version

The first question to a user's complaint is "which version?". The number is taken from `Cargo.toml`: with clap `#[command(version)]` is enough. It is useful to add the commit too; `build.rs` finds it out, a program that Cargo runs before the build:

```rust
use std::process::Command;

fn main() {
    let commit = std::env::var("SHOP_COMMIT").ok().or_else(|| {
        let output = Command::new("git").args(["rev-parse", "--short", "HEAD"]).output().ok()?;
        output.status.success().then(|| String::from_utf8_lossy(&output.stdout).trim().to_string())
    });
    println!("cargo::rustc-env=SHOP_COMMIT={}", commit.unwrap_or_else(|| "unknown".into()));
    println!("cargo::rerun-if-env-changed=SHOP_COMMIT");
}
```

```rust
const VERSION: &str = concat!(env!("CARGO_PKG_VERSION"), " (", env!("SHOP_COMMIT"), ")");

fn main() {
    println!("shop {VERSION}");
}
```

```text
shop 0.1.0 (a1b2c3d)
```

`env!` inserts a variable at compile time. If git is unavailable (a build from an archive), the program is still built, with the word `unknown`.

Numbers follow **SemVer**: a fix is the third number, a new feature the second, a break of compatibility the first. For a tool a break is a change of options, exit codes and the format for scripts.

## The simplest way: cargo install

```bash
cargo install --path .                                  # from the folder
cargo install shop --locked                             # from crates.io
cargo install --git https://github.com/example/shop     # from a repository
```

`--locked` takes the versions from the author's `Cargo.lock`; without it the dependencies are updated, and the build may differ from the checked one. `cargo binstall` downloads a ready file from a release instead of building.

## When to use it

**Suitable:** as soon as somebody besides the author uses the tool.

**Not suitable, take something else:**

- a personal tool → `cargo install --path .`;
- a dozen lines → a script;
- a service on a server → a container ([Docker](../../../docker/overview.en.md)).

| | `cargo install` | Archive | Package manager | Container |
|---|---|---|---|---|
| Rust is needed | yes | no | no | no |
| Installation | minutes | download, unpack | one command | `docker run` |
| Updating | repeat | by hand | shared with the system | a new image |
| The author's work | almost none | CI | a description for each | an image |

## Try it yourself

<details>
<summary>Run `ldd` for an ordinary build on Linux. What do you see?</summary>


A list: `libc.so.6`, `libgcc_s.so.1` and the loader. The glibc version in the system has to be no older than the one the file requires.


</details>

<details>
<summary>Change `version` in `Cargo.toml` and build. What does `--version` show?</summary>


The new number: Cargo passed it through `CARGO_PKG_VERSION`.


</details>

<details>
<summary>Build without `git` and without `SHOP_COMMIT`. Why must the build not fail?</summary>


A package is built from an archive of sources, where there is no `.git` folder.


</details>

## Beginner mistakes

- ❌ Giving a file from `target/debug` → ✅ `--release`.
- ❌ Building on the newest system for old servers → ✅ musl or an old image.
- ❌ OpenSSL libraries for the sake of one request → ✅ `rustls`: a static file is easier to build.
- ❌ Not keeping the `Cargo.lock` of a tool in git → ✅ keep it: the build is repeatable.

## Summary

- The target decides where the file starts; musl is the most independent variant for Linux.
- The version and the commit are visible in `--version`.
- The way of delivery is chosen by who the recipient is.

**Next:** the track is complete. Tools that need the network and much simultaneous work continue in [Rust: async and Tokio](../../../rust-async/overview.en.md); closer to the system is [Rust: systems programming](../../../rust-systems/overview.en.md).

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [rustc: Platform Support](https://doc.rust-lang.org/rustc/platform-support.html)
- [cargo install](https://doc.rust-lang.org/cargo/commands/cargo-install.html)
- [The Cargo Book: Build Scripts](https://doc.rust-lang.org/cargo/reference/build-scripts.html)
