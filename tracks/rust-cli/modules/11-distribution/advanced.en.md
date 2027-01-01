---
title: "11 · Distribution: advanced"
lang: en
track: rust-cli
kind: module
doc: advanced
slug: 11-distribution
part: 3
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# 11 · Distribution: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Shell completions

On the Tab key the shell should offer commands and values. `clap_complete` builds a script for it from the same description:

```rust
use std::io;

use clap::{CommandFactory, Parser, Subcommand, ValueHint};
use clap_complete::{Shell, generate};

#[derive(Parser)]
#[command(name = "shop", version = "1.4.0")]
struct Cli {
    #[command(subcommand)]
    command: Command,
}

#[derive(Subcommand)]
#[allow(dead_code)]
enum Command {
    /// Show products
    List {
        #[arg(long, value_parser = ["table", "json"])]
        format: Option<String>,
    },
    /// Load products from a file
    Load {
        #[arg(value_hint = ValueHint::FilePath)]
        file: String,
    },
    /// Print a completion script
    Completions { shell: Shell },
}

fn main() {
    if let Command::Completions { shell } = Cli::parse().command {
        generate(shell, &mut Cli::command(), "shop", &mut io::stdout());
    }
}
```

A check in bash (the completion function is called instead of pressing Tab):

```text
$ shop completions bash > shop.bash; source ./shop.bash
$ COMP_WORDS=(shop l); COMP_CWORD=1; _shop shop l shop; echo "${COMPREPLY[@]}"
list load
$ COMP_WORDS=(shop list --format ''); COMP_CWORD=3; _shop shop '' --format; echo "${COMPREPLY[@]}"
table json
```

How to connect it: bash is `source <(shop completions bash)` in `~/.bashrc`, zsh is a file `_shop` in a folder from `fpath`, fish is `~/.config/fish/completions/shop.fish`. Dynamic values (names of products) are supported by the `CompleteEnv` mechanism of the same crate (the `unstable-dynamic` feature): the shell asks the tool itself.

## A man page

```rust
use clap::{Arg, Command};

fn main() -> std::io::Result<()> {
    let command = Command::new("shop")
        .version("1.4.0")
        .about("Manage the shop catalog")
        .arg(Arg::new("limit").long("limit").value_name("N").help("Rows in the report"));
    clap_mangen::Man::new(command).render(&mut std::io::stdout())
}
```

```text
$ shop > shop.1
$ MANWIDTH=60 man ./shop.1 | col -b
shop(1)		  General Commands Manual	   shop(1)

NAME
       shop - Manage the shop catalog

SYNOPSIS
       shop [--limit] [-h|--help] [-V|--version]

DESCRIPTION
       Manage the shop catalog

OPTIONS
       --limit <N>
	      Rows in the report

       -h, --help
	      Print help

       -V, --version
	      Print version

VERSION
       v1.4.0

			shop 1.4.0		   shop(1)
```

## The size of the file

```toml
[package]
name = "sizes"
version = "1.4.0"
edition = "2024"

[dependencies]
clap = { version = "4", features = ["derive"] }

[profile.small]
inherits = "release"
opt-level = "z"
lto = true
codegen-units = 1
panic = "abort"
strip = true
```

```bash
T=x86_64-unknown-linux-musl
cargo build -q --release --target $T
cargo build -q --profile small --target $T
for p in release small; do echo "$p: $(($(stat -c %s $CARGO_TARGET_DIR/$T/$p/sizes) / 1024)) KB"; done
```

```text
release: 1124 KB
small: 551 KB
```

```text
release: 1124 KB
small: 551 KB
```

The `small` settings are appropriate when the file is downloaded often. The price is the build time, the speed of computations and the absence of names in the stack on a panic.

## Packing and checking

```text
$ mkdir -p dist/shop-1.4.0; cp $(which shop) dist/shop-1.4.0/; echo 'MIT' > dist/shop-1.4.0/LICENSE
$ tar -C dist -czf shop-1.4.0-linux.tar.gz shop-1.4.0
$ sha256sum *.tar.gz > SHA256SUMS
$ sha256sum --check SHA256SUMS
shop-1.4.0-linux.tar.gz: OK
$ echo x >> shop-1.4.0-linux.tar.gz; sha256sum --check SHA256SUMS
shop-1.4.0-linux.tar.gz: FAILED
sha256sum: WARNING: 1 computed checksum did NOT match
```

A checksum catches damage during the download. It protects from substitution only if it was received from another source or is signed.

## A release from CI

```yaml
name: release
on:
  push:
    tags: ["v*"]
permissions:
  contents: write
jobs:
  build:
    strategy:
      matrix:
        include:
          - { os: ubuntu-latest, target: x86_64-unknown-linux-musl, file: shop }
          - { os: macos-latest, target: aarch64-apple-darwin, file: shop }
          - { os: windows-latest, target: x86_64-pc-windows-msvc, file: shop.exe }
    runs-on: ${{ matrix.os }}
    steps:
      - uses: actions/checkout@v4
      - run: rustup target add ${{ matrix.target }}
      - if: runner.os == 'Linux'
        run: sudo apt-get update && sudo apt-get install -y musl-tools
      - run: cargo test --locked
      - run: cargo build --release --locked --target ${{ matrix.target }}
      - shell: bash
        run: |
          name="shop-$GITHUB_REF_NAME-${{ matrix.target }}"
          mkdir "$name"
          cp "target/${{ matrix.target }}/release/${{ matrix.file }}" README.md LICENSE "$name/"
          tar -czf "$name.tar.gz" "$name"
      - uses: actions/upload-artifact@v4
        with:
          name: ${{ matrix.target }}
          path: "*.tar.gz"
  release:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v4
        with: { merge-multiple: true }
      - run: |
          sha256sum *.tar.gz > SHA256SUMS
          gh release create "$GITHUB_REF_NAME" --generate-notes *.tar.gz SHA256SUMS
        env:
          GH_TOKEN: ${{ github.token }}
          GH_REPO: ${{ github.repository }}
```

> ⚠️ Check: this workflow was not run on GitHub.

The release is created by a separate job when all platforms are built. A ready generator of such a workflow, installers and Homebrew formulas is `dist` (formerly `cargo-dist`).

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a CI build without `--locked` | other dependencies in the release | `--locked` |
| the tag does not match `Cargo.toml` | confusion of versions | a check in CI, `cargo release` |
| no license in the archive | a breach of terms | a LICENSE file, `cargo about` for others' licenses |
| write permissions for all jobs | a risk if a dependency is hacked | minimal `permissions`, each job its own |

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [clap_complete](https://docs.rs/clap_complete/latest/clap_complete/)
- [clap_mangen](https://docs.rs/clap_mangen/latest/clap_mangen/)
- [min-sized-rust](https://github.com/johnthagen/min-sized-rust)
- [dist](https://axodotdev.github.io/cargo-dist/)
