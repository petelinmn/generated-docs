---
title: "Упражнения: 07 · Процессы и сигналы"
lang: ru
track: rust-cli
kind: module
doc: exercises
slug: 07-processes-and-signals
part: 2
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Упражнения: 07 · Процессы и сигналы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Свой time

**Задача:** запустите программу из аргументов, напечатайте время в stderr и верните её код. Если она не найдена — код 127.

<details>
<summary>Подсказка</summary>


`status().code()` — `Option`: у убитого сигналом кода нет.


</details>

<details>
<summary>Решение</summary>


```rust
use std::process::Command;

fn main() {
    let mut args = std::env::args().skip(1);
    let Some(program) = args.next() else {
        eprintln!("usage: shop PROGRAM [ARGS]");
        std::process::exit(2);
    };
    let start = std::time::Instant::now();
    match Command::new(&program).args(args).status() {
        Ok(status) => {
            eprintln!("{program}: {:.1} s", start.elapsed().as_secs_f64());
            std::process::exit(status.code().unwrap_or(1));
        }
        Err(error) => {
            eprintln!("shop: {program}: {error}");
            std::process::exit(127);
        }
    }
}
```

```text
$ shop sh -c 'sleep 0.2; exit 3'; echo "code: $?"
sh: 0.2 s
code: 3
$ shop nothing; echo "code: $?"
shop: nothing: No such file or directory (os error 2)
code: 127
```


</details>

## 2. Открыть редактор

**Задача:** дайте пользователю исправить текст в программе из `EDITOR`, в которой могут быть аргументы и кавычки.

<details>
<summary>Подсказка</summary>


Временный файл с расширением; разбор строки — крейт `shlex`.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{fs, io, process::Command};

use anyhow::{Context, Result, ensure};

fn edit(text: &str) -> Result<String> {
    let file = tempfile::Builder::new().prefix("shop-").suffix(".txt").tempfile()?;
    fs::write(file.path(), text)?;
    let editor = std::env::var("EDITOR").context("set EDITOR")?;
    let words = shlex::split(&editor).context("EDITOR has an unclosed quote")?;
    let (program, args) = words.split_first().context("EDITOR is empty")?;
    let status = Command::new(program).args(args).arg(file.path()).status()?;
    ensure!(status.success(), "the editor failed: {status}");
    Ok(fs::read_to_string(file.path()).map_err(io::Error::other)?)
}

fn main() -> Result<()> {
    print!("{}", edit("black tea\n")?);
    Ok(())
}
```

```text
$ EDITOR="sed -i 's/black/green/'" shop
green tea
```


</details>

## 3. Повторы

**Задача:** запускайте команду до трёх раз с растущей паузой, но не повторяйте, если программы нет.

<details>
<summary>Подсказка</summary>


`Err` от `status()` и неудачный статус — разные случаи.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{process::Command, thread, time::Duration};

fn main() {
    let args: Vec<String> = std::env::args().skip(1).collect();
    let mut pause = Duration::from_millis(50);
    for attempt in 1..=3 {
        match Command::new(&args[0]).args(&args[1..]).status() {
            Ok(status) if status.success() => return println!("attempt {attempt}: success"),
            Ok(status) => eprintln!("attempt {attempt}: {status}"),
            Err(error) => {
                eprintln!("shop: {error}");
                std::process::exit(127); // repeating will not help
            }
        }
        thread::sleep(pause);
        pause *= 2;
    }
    std::process::exit(1);
}
```

```text
$ shop sh -c 'echo x >> tries; test $(wc -l < tries) -ge 3'
attempt 1: exit status: 1
attempt 2: exit status: 1
attempt 3: success
$ shop false; echo "code: $?"
attempt 1: exit status: 1
attempt 2: exit status: 1
attempt 3: exit status: 1
code: 1
```


</details>

## 4. Подписанный вывод

**Задача:** показывайте строки ребёнка сразу, помечая `[out]` и `[err]`.

<details>
<summary>Подсказка</summary>


По потоку на каждую трубу и общий канал.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{
    io::{self, BufRead, BufReader, Read},
    process::{Command, Stdio},
    sync::mpsc,
    thread,
};

fn forward(stream: impl Read + Send + 'static, name: &'static str, tx: mpsc::Sender<String>) {
    thread::spawn(move || {
        for line in BufReader::new(stream).lines().map_while(Result::ok) {
            let _ = tx.send(format!("[{name}] {line}"));
        }
    });
}

fn main() -> io::Result<()> {
    let script = "echo start; sleep 0.1; echo problem >&2; sleep 0.1; echo end";
    let mut child = Command::new("sh")
        .args(["-c", script])
        .stdout(Stdio::piped())
        .stderr(Stdio::piped())
        .spawn()?;
    let (tx, rx) = mpsc::channel();
    forward(child.stdout.take().expect("piped"), "out", tx.clone());
    forward(child.stderr.take().expect("piped"), "err", tx);
    for line in rx {
        println!("{line}");
    }
    println!("{}", child.wait()?);
    Ok(())
}
```

```text
$ shop
[out] start
[err] problem
[out] end
exit status: 0
```

Взаимный порядок строк из двух труб точно восстановить нельзя: здесь его обеспечили паузы.


</details>
