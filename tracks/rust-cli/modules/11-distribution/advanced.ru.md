---
title: "11 · Распространение: продвинутая теория"
lang: ru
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

# 11 · Распространение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Дополнения оболочки

По клавише Tab оболочка должна предлагать команды и значения. Скрипт для неё строит `clap_complete` из того же описания:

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

Проверка в bash (вместо нажатия Tab вызвана функция дополнения):

```text
$ shop completions bash > shop.bash; source ./shop.bash
$ COMP_WORDS=(shop l); COMP_CWORD=1; _shop shop l shop; echo "${COMPREPLY[@]}"
list load
$ COMP_WORDS=(shop list --format ''); COMP_CWORD=3; _shop shop '' --format; echo "${COMPREPLY[@]}"
table json
```

Как подключить: bash — `source <(shop completions bash)` в `~/.bashrc`, zsh — файл `_shop` в папке из `fpath`, fish — `~/.config/fish/completions/shop.fish`. Динамические значения (имена товаров) умеет механизм `CompleteEnv` того же крейта (возможность `unstable-dynamic`): оболочка спрашивает саму утилиту.

## man-страница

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

## Размер файла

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

Настройки `small` уместны, когда файл скачивают часто. Плата — время сборки, скорость вычислений и отсутствие имён в стеке при панике.

## Упаковка и проверка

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

Контрольная сумма ловит повреждение при загрузке. От подмены она защищает, только если получена из другого источника или подписана.

## Выпуск из CI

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

> ⚠️ Проверить: этот workflow не запускался на GitHub.

Релиз создаётся отдельной задачей, когда собраны все платформы. Готовый генератор такого workflow, установщиков и формул Homebrew — `dist` (бывший `cargo-dist`).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| сборка в CI без `--locked` | в релизе не те зависимости | `--locked` |
| тег не совпадает с `Cargo.toml` | путаница версий | проверка в CI, `cargo release` |
| в архиве нет лицензии | нарушение условий | файл LICENSE, `cargo about` для чужих |
| права на запись у всех задач | риск при взломе зависимости | `permissions` по минимуму, у каждой задачи свои |

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [clap_complete](https://docs.rs/clap_complete/latest/clap_complete/)
- [clap_mangen](https://docs.rs/clap_mangen/latest/clap_mangen/)
- [min-sized-rust](https://github.com/johnthagen/min-sized-rust)
- [dist](https://axodotdev.github.io/cargo-dist/)
