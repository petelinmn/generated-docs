---
title: "Exercises: 11 · Distribution"
lang: en
track: rust-cli
kind: module
doc: exercises
slug: 11-distribution
part: 3
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# Exercises: 11 · Distribution

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Information about the build

**Task:** print the version from `Cargo.toml`, the kind of the build and the processor.

<details>
<summary>Hint</summary>


`env!`, `cfg!(debug_assertions)`, `std::env::consts`.


</details>

<details>
<summary>Solution</summary>


```rust
fn main() {
    let version = env!("CARGO_PKG_VERSION");
    let built_for = if cfg!(debug_assertions) { "debug" } else { "release" };
    println!("shop {version} ({built_for}, {})", std::env::consts::ARCH);
}
```

```text
shop 0.1.0 (debug, x86_64)
```


</details>

## 2. The name of a release file

**Task:** by the OS and the processor return the name of the archive or `None` if there is no build.

<details>
<summary>Hint</summary>


`match` on a pair of strings.


</details>

<details>
<summary>Solution</summary>


```rust
fn asset(version: &str, os: &str, arch: &str) -> Option<String> {
    let target = match (os, arch) {
        ("linux", "x86_64") => "x86_64-unknown-linux-musl",
        ("linux", "aarch64") => "aarch64-unknown-linux-musl",
        ("macos", "aarch64") => "aarch64-apple-darwin",
        ("windows", "x86_64") => "x86_64-pc-windows-msvc",
        _ => return None,
    };
    let extension = if os == "windows" { "zip" } else { "tar.gz" };
    Some(format!("shop-{version}-{target}.{extension}"))
}

fn main() {
    println!("{:?}", asset("1.4.0", "linux", "aarch64"));
    println!("{:?}", asset("1.4.0", "windows", "x86_64"));
    println!("{:?}", asset("1.4.0", "freebsd", "x86_64"));
}
```

```text
Some("shop-1.4.0-aarch64-unknown-linux-musl.tar.gz")
Some("shop-1.4.0-x86_64-pc-windows-msvc.zip")
None
```

```text
Some("shop-1.4.0-aarch64-unknown-linux-musl.tar.gz")
Some("shop-1.4.0-x86_64-pc-windows-msvc.zip")
None
```


</details>

## 3. A reliable installer

**Task:** a script puts a file into a folder so that a failure does not spoil the previous version.

<details>
<summary>Hint</summary>


A temporary file in the same folder, a check by running, `mv`.


</details>

<details>
<summary>Solution</summary>


```sh
#!/bin/sh
set -eu
dir="${1:-$HOME/.local/bin}"
mkdir -p "$dir"
temporary=$(mktemp "$dir/.shop.XXXXXX")
trap 'rm -f "$temporary"' EXIT
cp built "$temporary"
chmod 755 "$temporary"
"$temporary" --version > /dev/null  # does it start here at all?
mv "$temporary" "$dir/shop"
echo "installed to $dir/shop"
```

```text
$ cp $(which shop) built; sh install.sh ./bin; ./bin/shop --version
installed to ./bin/shop
shop 1.4.0
$ echo 'exit 1' > built; sh install.sh ./bin; echo "code: $?"
code: 1
$ ./bin/shop --version; ls -A bin
shop 1.4.0
shop
```

The unfit file did not pass the trial run, the previous version is in place, there is no garbage.


</details>

## 4. Files for a package

**Task:** create completions for four shells and a man page in the `dist` folder.

<details>
<summary>Hint</summary>


`clap_complete::generate_to` returns a path.


</details>

<details>
<summary>Solution</summary>


```rust
use std::fs;

use clap::{Arg, Command};
use clap_complete::{Shell, generate_to};

fn cli() -> Command {
    Command::new("shop").version("1.4.0").arg(Arg::new("limit").long("limit"))
}

fn main() -> std::io::Result<()> {
    fs::create_dir_all("dist")?;
    for shell in [Shell::Bash, Shell::Zsh, Shell::Fish, Shell::PowerShell] {
        println!("{}", generate_to(shell, &mut cli(), "shop", "dist")?.display());
    }
    clap_mangen::Man::new(cli()).render(&mut fs::File::create("dist/shop.1")?)
}
```

```text
$ shop; ls dist
dist/shop.bash
dist/_shop
dist/shop.fish
dist/_shop.ps1
_shop
_shop.ps1
shop.1
shop.bash
shop.fish
```


</details>
