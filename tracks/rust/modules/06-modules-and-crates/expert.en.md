---
title: "06 · Modules and crates: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 06-modules-and-crates
part: 1
tags: [rust, modules, crates, cargo, semver, workspaces]
versions: "Rust 1.100; Cargo 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 06 · Modules and crates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Version resolution, profiles and publishing.

## SemVer and resolution

- Cargo picks one version per compatible range; incompatible major versions of a crate can coexist.
- Types from different major versions are different types: hence errors like "expected `X`, found `X`".
- `cargo tree -d` shows duplicates.
- For `0.x` a change of the second number is considered breaking.
- `[patch]` temporarily replaces a dependency, for instance with a fixed branch.
- `resolver = "3"` (the default in edition 2024) takes the crate's minimum Rust version (`rust-version`) into account.

> ⚠️ Check: Duplicates, `[patch]` and `rust-version` were not run here.

## Build profiles

| Setting | `dev` | `release` |
|---|---|---|
| `opt-level` | 0 | 3 |
| `debug` | on | off |
| `debug-assertions` | on | off |
| `overflow-checks` | on | off |
| `lto` | off | off |
| `codegen-units` | 256 | 16 |

`lto = true` and `codegen-units = 1` make the program faster at the cost of build time.

> ⚠️ Check: The values come from the Cargo documentation; the effect of `lto` was not measured here.

## Build scripts and supply chain

`build.rs` is a program run before a crate is compiled: it generates code or finds system libraries. Together with procedural macros it runs dependency code **on your machine during the build**. So vet new dependencies, commit `Cargo.lock` and use tools such as `cargo audit` and `cargo deny`.

Before publishing (`cargo publish`) fill in `license`, `description` and `repository`; a published version cannot be deleted, only yanked (`cargo yank`).

> ⚠️ Check: `build.rs`, `cargo audit`, `cargo deny` and publishing were not run here.

## Interview questions

<details><summary>1. What is the default visibility?</summary>

Private.

→ [basics](basics.en.md#modules-and-visibility)

</details>

<details><summary>2. What does `pub use` do?</summary>

Re-exports a name.

→ [basics](basics.en.md#files)

</details>

<details><summary>3. `mod` versus `use`?</summary>

`mod` includes code, `use` shortens a path.

→ [basics](basics.en.md#files)

</details>

<details><summary>4. What is `pub(crate)`?</summary>

Visible in the crate, not outside.

→ [basics](basics.en.md#visibility-levels)

</details>

<details><summary>5. What does `"1.2.3"` allow?</summary>

Any compatible 1.x at or above.

→ [advanced](advanced.en.md#dependencies)

</details>

<details><summary>6. Why must features be additive?</summary>

They are unified across the graph.

→ [advanced](advanced.en.md#features)

</details>

<details><summary>7. What does a workspace share?</summary>

`Cargo.lock` and `target`.

→ [advanced](advanced.en.md#workspaces)

</details>

<details><summary>8. Can two major versions coexist?</summary>

Yes.

→ [expert](expert.en.md#semver-and-resolution)

</details>

<details><summary>9. When does `build.rs` run?</summary>

During the build, on your machine.

→ [expert](expert.en.md#build-scripts-and-supply-chain)

</details>

<details><summary>10. Can a published version be deleted?</summary>

No, only yanked.

→ [expert](expert.en.md#build-scripts-and-supply-chain)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Basics and Cargo](../../modules/01-basics-and-cargo/overview.en.md)
- [Go packages and modules](../../../golang/modules/06-packages-and-modules/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)

## Sources

- [The Book: packages, crates and modules](https://doc.rust-lang.org/book/ch07-00-managing-growing-projects-with-packages-crates-and-modules.html)
- [Reference: visibility and privacy](https://doc.rust-lang.org/reference/visibility-and-privacy.html)
- [Cargo: specifying dependencies](https://doc.rust-lang.org/cargo/reference/specifying-dependencies.html)
- [Cargo: features](https://doc.rust-lang.org/cargo/reference/features.html)
- [Cargo: workspaces](https://doc.rust-lang.org/cargo/reference/workspaces.html)
- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
