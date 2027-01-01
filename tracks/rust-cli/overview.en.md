---
title: "Rust: command-line tools"
lang: en
track: rust-cli
kind: track
doc: overview
slug: rust-cli
tags: [rust, cli, clap, tui]
versions: "Rust 1.101, clap 4, ratatui"
default_level: 4
status: draft
updated: 2026-12-31
---

# Rust: command-line tools

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A track about command-line programs in [Rust](../rust/overview.en.md): argument parsing, input and output, errors, a terminal interface and distributing the finished binary.

**Prerequisites:** Rust: modules 01–08.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is a utility that manages the catalogue of an online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `cargo new learn`, add crates with `cargo add`, `cargo run -- --help` |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The first tool](modules/01-first-tool/overview.en.md) — arguments, exit codes, stdout and stderr
- [02 · Argument parsing with clap](modules/02-clap/overview.en.md) — derive, subcommands, validation, help
- [03 · Files and streams](modules/03-files-and-streams/overview.en.md) — reading by lines, pipes, large inputs
- [04 · Errors for users](modules/04-errors/overview.en.md) — `anyhow`, `thiserror`, readable messages

### Part 2. Advanced topics

- [05 · Configuration](modules/05-configuration/overview.en.md) — files, environment variables, precedence, OS directories
- [06 · Output](modules/06-output/overview.en.md) — colours, progress, tables, JSON for scripts
- [07 · Processes and signals](modules/07-processes-and-signals/overview.en.md) — running commands, `Ctrl+C`, temporary files
- [08 · Testing](modules/08-testing/overview.en.md) — running the binary from tests, output snapshots

### Part 3. Expert topics

- [09 · Terminal interfaces](modules/09-tui/overview.en.md) — ratatui, events, screen state
- [10 · Performance](modules/10-performance/overview.en.md) — buffering, parallel traversal, profiling
- [11 · Distribution](modules/11-distribution/overview.en.md) — cross-compilation, releases, shell completions

## Related tracks

- [Rust](../rust/overview.en.md)
- [Linux](../linux/overview.en.md)
- [PowerShell](../powershell/overview.en.md)

## Sources

- [Command Line Applications in Rust](https://rust-cli.github.io/book/)
- [clap documentation](https://docs.rs/clap/4/clap/)
