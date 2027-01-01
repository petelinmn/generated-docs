---
title: "07 · Процессы и сигналы: продвинутая теория"
lang: ru
track: rust-cli
kind: module
doc: advanced
slug: 07-processes-and-signals
part: 2
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 07 · Процессы и сигналы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Конвейер без оболочки

```rust
use std::{
    io::{self, BufRead, BufReader},
    process::{Command, Stdio},
};

fn main() -> io::Result<()> {
    let mut seq = Command::new("seq").arg("1000000").stdout(Stdio::piped()).spawn()?;
    let mut grep = Command::new("grep")
        .arg("999")
        .stdin(seq.stdout.take().expect("piped"))
        .stdout(Stdio::piped())
        .spawn()?;

    let lines = BufReader::new(grep.stdout.take().expect("piped")).lines();
    println!("{} lines", lines.count());
    println!("{} {}", seq.wait()?, grep.wait()?);
    Ok(())
}
```

```text
$ shop
3700 lines
exit status: 0 exit status: 0
```

Выход одной программы передан как вход другой, данные через утилиту не проходят. Каждого ребёнка нужно дождаться: иначе он остаётся зомби до конца утилиты.

## Взаимная блокировка на трубах

У трубы ограниченный буфер (на Linux обычно 64 КБ). Если сначала писать всё, а потом читать, `cat` заполнит свой выход и перестанет читать вход — обе стороны ждут друг друга. Решение — писать и читать одновременно:

```rust
use std::{
    io::{self, Read, Write},
    process::{Command, Stdio},
    thread,
};

fn main() -> io::Result<()> {
    let text = "tea\n".repeat(200_000);
    let mut child = Command::new("cat").stdin(Stdio::piped()).stdout(Stdio::piped()).spawn()?;
    let mut input = child.stdin.take().expect("piped");
    let mut output = child.stdout.take().expect("piped");

    let mut answer = String::new();
    thread::scope(|scope| {
        let writer = scope.spawn(move || input.write_all(text.as_bytes()));
        output.read_to_string(&mut answer)?;
        writer.join().expect("no panic")
    })?;
    child.wait()?;
    println!("{} bytes", answer.len());
    Ok(())
}
```

```text
$ shop
800000 bytes
```

То же случается с stdout и stderr: читать их по очереди нельзя. `output()` и `wait_with_output()` читают обе трубы сразу.

## Тайм-аут

```rust
use std::{
    io,
    process::{Child, Command, ExitStatus},
    thread,
    time::{Duration, Instant},
};

fn wait_for(child: &mut Child, limit: Duration) -> io::Result<Option<ExitStatus>> {
    let start = Instant::now();
    loop {
        if let Some(status) = child.try_wait()? {
            return Ok(Some(status));
        }
        if start.elapsed() > limit {
            child.kill()?;
            child.wait()?;
            return Ok(None);
        }
        thread::sleep(Duration::from_millis(10));
    }
}

fn main() -> io::Result<()> {
    for seconds in ["0.05", "30"] {
        let mut child = Command::new("sleep").arg(seconds).spawn()?;
        match wait_for(&mut child, Duration::from_millis(300))? {
            Some(status) => println!("sleep {seconds}: {status}"),
            None => println!("sleep {seconds}: stopped by timeout"),
        }
    }
    Ok(())
}
```

```text
$ shop
sleep 0.05: exit status: 0
sleep 30: stopped by timeout
```

`try_wait` не блокирует. После `kill` нужен `wait`, чтобы убрать запись о процессе. Готовое решение — крейт `wait-timeout`, в асинхронном коде — `tokio::time::timeout`.

## Несколько процессов сразу

```rust
use std::{
    num::NonZero,
    process::Command,
    sync::atomic::{AtomicUsize, Ordering},
    thread,
};

fn main() {
    let files = ["/etc/hostname", "/no/file", "/etc/hosts", "/etc/passwd"];
    let next = AtomicUsize::new(0);
    let failed = AtomicUsize::new(0);
    let workers = thread::available_parallelism().map_or(1, NonZero::get).min(files.len());

    thread::scope(|scope| {
        for _ in 0..workers {
            scope.spawn(|| {
                while let Some(file) = files.get(next.fetch_add(1, Ordering::Relaxed)) {
                    let ok = Command::new("test").args(["-r", file]).status().is_ok_and(|s| s.success());
                    if !ok {
                        failed.fetch_add(1, Ordering::Relaxed);
                        eprintln!("shop: cannot read {file}");
                    }
                }
            });
        }
    });
    println!("{} of {} failed", failed.into_inner(), files.len());
}
```

```text
$ shop
shop: cannot read /no/file
1 of 4 failed
```

Число рабочих потоков ограничено числом ядер: запуск по процессу на каждый файл исчерпал бы память и дескрипторы.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `spawn` без `wait` | зомби, неизвестный результат | дождаться каждого |
| `Child` просто уничтожен | процесс продолжает работать | `kill` и `wait` явно |
| разбор текста для людей | сломается от языка и версии | `--json`, `--porcelain`, `LC_ALL=C` |
| имя файла начинается с `-` | станет флагом | `--` перед путями |
| общий `/tmp/shop.txt` | два запуска портят друг друга, подмена файла | `tempfile` |

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [std: process::Child](https://doc.rust-lang.org/std/process/struct.Child.html)
- [std: process::Stdio](https://doc.rust-lang.org/std/process/struct.Stdio.html)
- [pipe(7)](https://man7.org/linux/man-pages/man7/pipe.7.html)
