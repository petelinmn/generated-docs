---
title: "07 · Processes and signals"
lang: en
track: rust-cli
kind: module
doc: overview
slug: 07-processes-and-signals
part: 2
levels: [1, 2, 3, 4]
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 07 · Processes and signals

🌐 [Русский](overview.ru.md) · **English**

> Other programs are functions too: arguments in, output and a code out. Only they may hang, and you may be interrupted.

## In brief

The module is about running programs from a tool and about ending decently on `Ctrl+C` without leaving half of a file.

## Key ideas

- `Command` passes arguments as a list: no shell takes part, no quotes are needed.
- `output()` collects the output, `status()` lets it through to the screen, `spawn()` does not wait.
- The exit code is always checked: `Ok` only means "it started".
- `Ctrl+C` is a signal; the handler sets a flag, the main code finishes the work.
- `tempfile` deletes temporary files if destructors are allowed to run.

## Minimal example

```rust
use std::process::Command;

use anyhow::{Context, Result, bail};

fn version(program: &str) -> Result<String> {
    let output = Command::new(program)
        .arg("--version")
        .output()
        .with_context(|| format!("cannot start {program}: is it installed?"))?;
    if !output.status.success() {
        bail!("{program}: {}", output.status);
    }
    let text = String::from_utf8_lossy(&output.stdout);
    Ok(text.lines().next().unwrap_or_default().to_string())
}

fn main() {
    for program in ["sort", "no-such-program"] {
        match version(program) {
            Ok(line) => println!("{line}"),
            Err(error) => eprintln!("shop: {error:#}"),
        }
    }
}
```

```text
$ shop
sort (GNU coreutils) 9.4
shop: cannot start no-such-program: is it installed?: No such file or directory (os error 2)
```

## When to use it and when not

| Task | Choice |
|---|---|
| a ready program does something complex (git, ffmpeg) | `Command` |
| a trifle like `cp`, `grep` | the means of Rust: without a process and portable |
| dozens of processes with the network and timeouts | `tokio::process` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | running programs, their output and code, Ctrl+C, temporary files |
| [2. Advanced](advanced.en.md) | pipelines, deadlock, a timeout, running in parallel |
| [3. Expert](expert.en.md) | process groups, exec, Windows, security, a review, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 07-processes-and-signals level 5` |
| 6. Tests | not created yet — `/learn rust-cli 07-processes-and-signals level 6` |

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
