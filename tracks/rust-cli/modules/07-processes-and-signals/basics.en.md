---
title: "07 · Processes and signals: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 07-processes-and-signals
part: 2
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 07 · Processes and signals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [exit codes](../01-first-tool/overview.en.md), [errors](../04-errors/overview.en.md) · **Time:** ~50 min

## What this module is about

The report of the shop has to be compressed and sent: proven programs for that exist already. And the user may press `Ctrl+C` at any second, and half of a report must not remain on the disk. After the module the reader can:

- run a program and handle the result;
- pass data to it;
- stop on a signal and clean up.

## The model: a contractor

You hire a contractor: give a task (arguments), materials (stdin) and wait. They return the result (stdout), remarks (stderr) and a mark "done" or "failed" (the code). "The contractor picked up the phone" does not mean the work is done. And if the customer shouts "stop!" (`Ctrl+C`), a decent worker does not drop the hammer but finishes the movement and puts the tools away.

```mermaid
flowchart LR
  U["tool"] -->|"arguments, stdin"| C["child process"]
  C -->|stdout| U
  C -->|stderr| U
  C -->|"a code or a signal"| U
  K["Ctrl+C: SIGINT"] --> U
  K --> C
```

A started program is called a **child process**.

## The start and the result

In the example from the overview `output()` returned `Err` only when the program could not be **started**. Its own failure is the `status`:

```rust
use std::{io, process::Command};

fn main() -> io::Result<()> {
    let status = Command::new("ls").args(["-1", "/etc/hostname"]).status()?;
    println!("success: {}, code: {:?}", status.success(), status.code());

    let output = Command::new("ls").arg("/no/such").env("LC_ALL", "C").output()?;
    println!("code: {:?}", output.status.code());
    print!("stderr: {}", String::from_utf8_lossy(&output.stderr));

    let killed = Command::new("sh").args(["-c", "kill -TERM $$"]).status()?;
    println!("code: {:?}, {killed}", killed.code());
    Ok(())
}
```

```text
$ shop
/etc/hostname
success: true, code: Some(0)
code: Some(2)
stderr: ls: cannot access '/no/such': No such file or directory
code: None, signal: 15 (SIGTERM)
```

- `status()` does not capture the output: the line `/etc/hostname` is printed by `ls` itself.
- Code 2 and the error text are the answer of `ls`, and for Rust everything went well.
- A process killed by a signal has no code: `None`.

Arguments are passed as a list. A file name with a space or `;` remains one argument: there is no shell between you, and nobody expands `*` and `~` either.

## Data to the input

```rust
use std::{
    io::{self, Write},
    process::{Command, Stdio},
};

fn main() -> io::Result<()> {
    let mut child = Command::new("sort").stdin(Stdio::piped()).stdout(Stdio::piped()).spawn()?;
    child.stdin.take().expect("piped").write_all(b"tea\ncup\nlamp\n")?;
    let output = child.wait_with_output()?;
    print!("{}", String::from_utf8_lossy(&output.stdout));
    Ok(())
}
```

```text
$ shop
cup
lamp
tea
```

`Stdio::piped()` attaches a pipe. `take()` takes its end; when it is destroyed, the program sees the end of the input. Without that `sort` would wait forever. `wait_with_output` reads the output and waits for the end.

## Ctrl+C and cleaning up

A **signal** is a short message to a process from the system. `Ctrl+C` sends `SIGINT`, and by default the program dies on the spot: destructors do not run, the temporary file remains. The `ctrlc` crate allows noticing the request and finishing by yourself:

```rust
use std::{
    sync::atomic::{AtomicBool, Ordering},
    thread,
    time::Duration,
};

use tempfile::NamedTempFile;

static STOP: AtomicBool = AtomicBool::new(false);

fn main() -> anyhow::Result<()> {
    ctrlc::set_handler(|| STOP.store(true, Ordering::Relaxed))?;

    let part = NamedTempFile::new_in(".")?;
    for id in 1..=100 {
        if STOP.load(Ordering::Relaxed) {
            eprintln!("shop: stopped after {} orders", id - 1);
            drop(part); // process::exit does not run destructors
            std::process::exit(130);
        }
        thread::sleep(Duration::from_millis(50));
    }
    part.persist("report.txt")?;
    println!("done");
    Ok(())
}
```

```text
$ timeout --preserve-status -s INT 0.28 shop
shop: stopped after 6 orders
$ echo "code: $?"
code: 130
$ ls -A | wc -l
0
```

- The handler only sets a flag: it may run at any moment, and complex work in it is dangerous.
- The loop checks the flag between orders.
- `NamedTempFile` deletes the file in the destructor, but `process::exit` does not call destructors, so `drop` is explicit.
- Code 130 = 128 + 2, where 2 is the number of `SIGINT`: such is the convention.
- The folder is empty: neither half of a report nor a temporary file.

## When to use it

Running programs is **suitable** for git, ssh, ffmpeg, the user's editor, a wrapper over somebody else's tool.

**Not suitable, take something else:**

- copying, searching, sorting → `std::fs`, iterators: faster and works in Windows;
- the program has a library → a crate: errors with types instead of parsing text;
- many simultaneous processes → [Tokio](../../../rust-async/overview.en.md).

| | `output()` | `status()` | `spawn()` |
|---|---|---|---|
| Waits for the end | yes | yes | no |
| stdout and stderr | to memory | to the screen | to the screen or as configured |
| stdin | empty | from the keyboard | from the keyboard |
| For what | the text of the answer is needed | show the work | your own exchange of data |

## Try it yourself

<details>
<summary>Pass the argument `*.txt` to `ls` through `Command`. What will `ls` answer?</summary>


There is no file named `*.txt`: the shell expands the asterisk, and it is absent here.


</details>

<details>
<summary>Remove `take()` of `stdin` and write through `child.stdin.as_mut()`. What happens?</summary>


With `wait_with_output` nothing: it closes stdin itself. If `stdout` is read by hand, the program hangs: the input stays open.


</details>

<details>
<summary>Delete `drop(part)` in the `Ctrl+C` example. What will `ls -A` show?</summary>


A temporary file `.tmp…`: `process::exit` ends the process without calling destructors.


</details>

## Beginner mistakes

- ❌ `Command::new("ls -la")` → ✅ `.arg("-la")`: otherwise a program with a space in its name is looked for.
- ❌ `sh -c` with an inserted file name → ✅ arguments as a list: the name `; rm -rf ~` becomes a command.
- ❌ `output()?` without checking `status` → ✅ `success()`.
- ❌ Deleting a temporary file at the end of a function → ✅ `tempfile`: an early return does not reach the end.

## Summary

- `Command` runs without a shell; `Ok` is not a success yet.
- The input is closed so that the program finishes.
- A signal sets a flag, the code finishes the work.

**Next:** all of this has to be checked automatically by running the real tool, see [module 08](../08-testing/overview.en.md).

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [std: process::Command](https://doc.rust-lang.org/std/process/struct.Command.html)
- [ctrlc](https://docs.rs/ctrlc/latest/ctrlc/)
- [Command Line Applications in Rust: Signal handling](https://rust-cli.github.io/book/in-depth/signals.html)
