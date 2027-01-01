---
title: "11 · Distribution: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 11-distribution
part: 3
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# 11 · Distribution: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## A reference of targets

| Target | For what |
|---|---|
| `x86_64-unknown-linux-gnu` | ordinary Linux, needs a glibc no older than the build one |
| `x86_64-unknown-linux-musl`, `aarch64-unknown-linux-musl` | a static file |
| `aarch64-apple-darwin`, `x86_64-apple-darwin` | macOS; `lipo` makes one common file |
| `x86_64-pc-windows-msvc` | Windows, the Microsoft linker |
| `x86_64-pc-windows-gnu`, `…-gnullvm` | Windows, MinGW |
| `wasm32-wasip2` | WebAssembly environments |

Code that depends on the target is chosen by `cfg!`:

```rust
fn config_hint() -> &'static str {
    if cfg!(target_os = "windows") {
        r"%APPDATA%\shop\config.toml"
    } else if cfg!(target_os = "macos") {
        "~/Library/Application Support/shop/config.toml"
    } else {
        "~/.config/shop/config.toml"
    }
}

fn main() {
    println!("{} {}", std::env::consts::OS, std::env::consts::FAMILY);
    println!("{}, static C library: {}", config_hint(), cfg!(target_feature = "crt-static"));
}
```

```text
$ shop
linux unix
~/.config/shop/config.toml, static C library: true
```

`cfg!(…)` is a value, both branches are compiled; `#[cfg(…)]` cuts code out before compilation and is needed when a function simply does not exist on another OS.

## Building from one machine

| Way | How it works |
|---|---|
| `cross` | a build in a ready Docker container |
| `cargo zigbuild` | the linker from Zig; a glibc version can be given: `…-gnu.2.17` |
| `cargo xwin` | Windows libraries on Linux |
| `rust-lld` and a musl target | the bundled linker is enough for pure Rust; the examples of this track were built this way |

Difficulties are created by crates with C code (`openssl-sys`, `ring`, `libsqlite3-sys`): they need a C compiler for the target. Builds for macOS from other systems are limited by the SDK license.

## musl: the price of independence

- The memory allocator is slower, especially in several threads: connect `mimalloc`.
- Host names are resolved by its own code without `nsswitch`: corporate settings may not work.
- Threads created by C code have a small stack; `std::thread` sets its own 2 MB.

## Trust

- **A signature.** Windows SmartScreen and macOS Gatekeeper warn about unsigned files. A certificate is needed and, for macOS, notarization by Apple.
- **Provenance.** `actions/attest-build-provenance` records from which commit and by which workflow the file was built; the check is `gh attestation verify`.
- **Dependencies.** `cargo audit` looks for known vulnerabilities, `cargo deny` checks licenses and sources, `cargo auditable` puts the list of dependencies into the file itself.
- `curl … | sh` is convenient but requires trust: give a manual way too.

## Updating

Versions cannot be compared as strings:

```rust
#[derive(Debug, PartialEq, Eq, PartialOrd, Ord)]
struct Version(u32, u32, u32);

fn parse(text: &str) -> Option<Version> {
    let mut parts = text.trim().trim_start_matches('v').split('.').map(str::parse);
    let version = Version(parts.next()?.ok()?, parts.next()?.ok()?, parts.next()?.ok()?);
    parts.next().is_none().then_some(version)
}

fn main() {
    println!("{}", parse("v1.10.0") > parse("1.9.3"));
    println!("{}", "v1.10.0" > "v1.9.3");
    println!("{:?} {:?}", parse("1.4"), parse("nightly"));
}
```

```text
true
false
None None
```

```text
true
false
None None
```

The full SemVer rules (pre-releases, builds) are implemented by the `semver` crate. If the tool checks for updates itself: not more than once a day, with a way to turn it off, without sending data about the user. What a package manager installed is updated only by it.

On Linux and macOS a running file can be replaced by a rename; on Windows the old one is renamed first, since a running `.exe` cannot be deleted (the `self-replace` crate).

## Interview questions

<details>
<summary>Why does a file from a new Ubuntu not start on an old server?</summary>


Symbols of a newer glibc are required. Build on an old system, through `zigbuild` or for musl.


</details>

<details>
<summary>How is a static build worse?</summary>


An update of the system library does not fix it: a new release is needed. Plus the peculiarities of musl.


</details>

<details>
<summary>Why `--locked`?</summary>


For the build to use the checked `Cargo.lock`.


</details>

<details>
<summary>What does `strip` do?</summary>


Removes symbols: the file is smaller, the stack has no names.


</details>

<details>
<summary>How to make the file smaller?</summary>


`opt-level = "z"`, LTO, one codegen unit, `panic = "abort"`, `strip`; then remove heavy dependencies (`cargo bloat`).


</details>

<details>
<summary>How to get the version in a program?</summary>


`env!("CARGO_PKG_VERSION")`.


</details>

<details>
<summary>Why checksums?</summary>


To detect damage; against substitution a signature is needed.


</details>

<details>
<summary>How does `cargo binstall` differ from `cargo install`?</summary>


It downloads a ready file from a release instead of building.


</details>

<details>
<summary>How to support several OSes in code?</summary>


`#[cfg]` for missing APIs, `cfg!` for values, tests on every OS in CI.


</details>

<details>
<summary>What is MSRV?</summary>


The minimum supported Rust version, the field `rust-version`; raising it is described in the changelog.


</details>

## Code review checklist

- A release is built by CI from a tag, not by a developer.
- `--locked`, tests on all targets.
- `--version` shows the number and the commit.
- There are checksums, a license, a changelog.
- Completions and the man page are in the archive.
- Breaks of compatibility are reflected in the version number.
- Permissions and secrets in the workflow are minimal.

## Related materials

- [02 · Parsing arguments with clap](../02-clap/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [rustc: Platform Support](https://doc.rust-lang.org/rustc/platform-support.html)
- [Cargo: Profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [actions/attest-build-provenance](https://github.com/actions/attest-build-provenance)
- [cargo-zigbuild](https://github.com/rust-cross/cargo-zigbuild)
