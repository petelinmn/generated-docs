---
title: "Упражнения: 11 · Распространение"
lang: ru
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

# Упражнения: 11 · Распространение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Сведения о сборке

**Задача:** напечатайте версию из `Cargo.toml`, вид сборки и процессор.

<details>
<summary>Подсказка</summary>


`env!`, `cfg!(debug_assertions)`, `std::env::consts`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Имя файла релиза

**Задача:** по ОС и процессору верните имя архива или `None`, если сборки нет.

<details>
<summary>Подсказка</summary>


`match` по паре строк.


</details>

<details>
<summary>Решение</summary>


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

## 3. Надёжный установщик

**Задача:** скрипт ставит файл в папку так, что неудача не портит прежнюю версию.

<details>
<summary>Подсказка</summary>


Временный файл в той же папке, проверка запуском, `mv`.


</details>

<details>
<summary>Решение</summary>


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

Негодный файл не прошёл пробный запуск, прежняя версия на месте, мусора нет.


</details>

## 4. Файлы для пакета

**Задача:** создайте дополнения для четырёх оболочек и man-страницу в папке `dist`.

<details>
<summary>Подсказка</summary>


`clap_complete::generate_to` возвращает путь.


</details>

<details>
<summary>Решение</summary>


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
