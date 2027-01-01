---
title: "07 · Processes and signals: advanced"
lang: en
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

# 07 · Processes and signals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A pipeline without a shell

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

The output of one program is passed as the input of another, the data does not go through the tool. Every child has to be waited for: otherwise it stays a zombie until the end of the tool.

## A deadlock on pipes

A pipe has a limited buffer (usually 64 KB on Linux). If everything is written first and read later, `cat` fills its output and stops reading the input: both sides wait for each other. The solution is to write and read at the same time:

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

The same happens with stdout and stderr: they cannot be read in turn. `output()` and `wait_with_output()` read both pipes at once.

## A timeout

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

`try_wait` does not block. After `kill` a `wait` is needed to remove the record of the process. A ready solution is the `wait-timeout` crate, in asynchronous code it is `tokio::time::timeout`.

## Several processes at once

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

The number of worker threads is limited by the number of cores: a process for every file would exhaust memory and descriptors.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `spawn` without `wait` | zombies, an unknown result | wait for each |
| a `Child` is just destroyed | the process keeps working | explicit `kill` and `wait` |
| parsing text for people | breaks with the language and version | `--json`, `--porcelain`, `LC_ALL=C` |
| a file name starts with `-` | becomes a flag | `--` before paths |
| a shared `/tmp/shop.txt` | two runs spoil each other, file substitution | `tempfile` |

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [std: process::Child](https://doc.rust-lang.org/std/process/struct.Child.html)
- [std: process::Stdio](https://doc.rust-lang.org/std/process/struct.Stdio.html)
- [pipe(7)](https://man7.org/linux/man-pages/man7/pipe.7.html)
