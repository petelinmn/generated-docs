---
title: "Упражнения: 06 · WASI"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Упражнения: 06 · WASI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Две папки

**Задача:** программа читает файлы из `/in`, сортирует строки и пишет в `/out`. Без папки для записи — понятная ошибка и код неудачи.

<details>
<summary>Подсказка</summary>


Программе всё равно, какие это папки на диске: она знает только `/in` и `/out`.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "sort"
version = "0.1.0"
edition = "2024"
```

`src/main.rs`:

```rust
use std::{fs, io, path::Path, process::ExitCode};

/// Reads from /in, writes to /out: two folders with different rights.
fn work() -> io::Result<usize> {
    let mut names: Vec<_> = fs::read_dir("/in")?.map(|e| Ok(e?.path())).collect::<io::Result<_>>()?;
    names.sort(); // the order of read_dir is not promised
    for path in &names {
        let text = fs::read_to_string(path)?;
        let mut lines: Vec<_> = text.lines().collect();
        lines.sort();
        fs::write(Path::new("/out").join(path.file_name().unwrap()), lines.join("\n") + "\n")?;
    }
    Ok(names.len())
}

fn main() -> ExitCode {
    match work() {
        Ok(n) => { println!("{n} files"); ExitCode::SUCCESS }
        Err(e) => { eprintln!("error: {e}"); ExitCode::from(2) }
    }
}
```

`input/teas.txt`:

```text
sencha
oolong
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/sort.wasm .
wasmtime run --dir input::/in --dir output::/out sort.wasm
cat output/teas.txt
wasmtime run --dir input::/in sort.wasm || echo "code $?"
```

```text
1 files
oolong
sencha
error: No such file or directory (os error 44)
code 1
```

Код 2 превратился в 1: WASI передаёт только «удачно» или «нет». Порядок `read_dir` не обещан, поэтому список отсортирован.


</details>

## 2. Составить права

**Задача:** отчёт партнёра читает `orders/2026`, пишет один файл и берёт курс валют с одного сайта. Какие права выдать?

<details>
<summary>Подсказка</summary>


Сеть в командной строке — всё или ничего.


</details>

<details>
<summary>Решение</summary>

`--dir orders/2026::/in --dir out/partner::/out`, пределы времени и памяти, без переменных. Сеть не открывать: с ней программа увидит и внутренние адреса. Курс скачивает ваша сторона и кладёт файлом в `/in` или передаёт через `--env RATE=…`. Запись `/in` тоже возможна, поэтому партнёру отдают копию.

</details>

## 3. Контейнер или WASI

**Задача:** выберите для каждого: а) изменение размера картинок по запросу; б) PostgreSQL; в) правило скидки, которое пишет клиент; г) сервис на Java.

<details>
<summary>Подсказка</summary>


Потоки, файлы, доверие, язык.


</details>

<details>
<summary>Решение</summary>

а) WASI подходит, если хватает одного потока на запрос; б) контейнер; в) WASI без прав, а лучше [плагин](../../overview.ru.md#дорожная-карта) прямо в вашей программе; г) контейнер.

</details>
