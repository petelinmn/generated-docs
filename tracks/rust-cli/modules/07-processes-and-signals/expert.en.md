---
title: "07 · Processes and signals: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 07-processes-and-signals
part: 2
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 07 · Processes and signals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~50 min

## A process group

`kill` kills one child, and its own children live on. A group solves this:

```rust
use std::{io, os::unix::process::CommandExt, process::Command, thread, time::Duration};

fn count() -> usize {
    let output = Command::new("pgrep").args(["-f", "^sleep 77"]).output().unwrap();
    output.stdout.iter().filter(|b| **b == b'\n').count()
}

fn main() -> io::Result<()> {
    let script = "sleep 77 & sleep 77 & wait";
    let mut child = Command::new("sh").args(["-c", script]).process_group(0).spawn()?;
    thread::sleep(Duration::from_millis(200));
    println!("sleeping: {}", count());

    // A negative id means the whole group.
    unsafe { libc::kill(-(child.id() as i32), libc::SIGTERM) };
    println!("shell: {}", child.wait()?);
    thread::sleep(Duration::from_millis(100));
    println!("sleeping: {}", count());
    Ok(())
}
```

```text
$ shop
sleeping: 2
shell: signal: 15 (SIGTERM)
sleeping: 0
```

`process_group(0)` creates a new group, a negative number in `kill` addresses it as a whole. The other side: only the foreground group gets `Ctrl+C` from the terminal, and a separated child will not see it, so pass the signal yourself.

## exec: becoming another program

```rust
use std::{os::unix::process::CommandExt, process::Command};

fn main() {
    println!("setting up");
    let error = Command::new("sh").args(["-c", "echo \"now $0\"; exit 7", "sh"]).exec();
    eprintln!("shop: {error}"); // only if the start failed
    std::process::exit(127);
}
```

```text
$ shop; echo "code: $?"
setting up
now sh
code: 7
```

On Unix `exec` replaces the current process: the same number, the same terminal, the exit code of the new program. Wrappers do this (`env`, `sudo`, a start in a container). Destructors do not run. There is no `exec` in Windows: a child is started and its code is returned.

## Different signals

```rust
use std::{thread, time::Duration};

use signal_hook::{
    consts::{SIGHUP, SIGTERM, SIGUSR1},
    iterator::Signals,
};

fn main() -> std::io::Result<()> {
    let mut signals = Signals::new([SIGHUP, SIGUSR1, SIGTERM])?;
    let worker = thread::spawn(move || {
        for signal in signals.forever() {
            match signal {
                SIGHUP => println!("read the settings again"),
                SIGUSR1 => println!("progress: 40%"),
                _ => {
                    println!("finishing");
                    return;
                }
            }
        }
    });
    let pid = std::process::id() as i32;
    for signal in [SIGHUP, SIGUSR1, SIGTERM] {
        unsafe { libc::kill(pid, signal) };
        thread::sleep(Duration::from_millis(50));
    }
    worker.join().unwrap();
    Ok(())
}
```

```text
$ shop
read the settings again
progress: 40%
finishing
```

| Signal | When it comes | By default |
|---|---|---|
| `SIGINT` (2) | `Ctrl+C` | termination |
| `SIGTERM` (15) | `kill`, stopping a service or a container | termination |
| `SIGHUP` (1) | the terminal is closed; for services, reread the settings | termination |
| `SIGKILL` (9) | `kill -9`, out of memory | termination, cannot be caught |
| `SIGPIPE` (13) | a write to a closed pipe | ignored in Rust |
| `SIGTSTP` (20) | `Ctrl+Z` | a pause |

Inside a real signal handler only a few functions are allowed: `println!` and memory allocation may hang. The `ctrlc` and `signal-hook` crates run your code in an ordinary thread. `ctrlc` catches only `SIGINT` by default; the `termination` feature adds `SIGTERM` and `SIGHUP`.

The user expects a second `Ctrl+C` to mean "immediately": if the flag is already set, end at once.

## Windows

- A program gets one string of arguments and parses it itself; Rust puts quotes by the usual rules. `.bat` and `.cmd` have other rules: Rust rejects unsafe arguments with the error `InvalidInput`.
- There are no signals, there are console events; `ctrlc` understands them.
- `kill` is `TerminateProcess`, there is no soft request. A Job Object replaces the group.
- Names are looked up with the extension `.exe`; the script `npm` is `npm.cmd`, and it has to be named in full.

## A code review example

The change: "compress the report with the gzip program".

```rust
use std::process::Command;

fn compress(name: &str) {
    let tmp = "/tmp/shop-report.gz";
    Command::new("sh")
        .arg("-c")
        .arg(format!("gzip -c {name} > {tmp}"))
        .spawn()
        .unwrap();
    std::fs::rename(tmp, format!("{name}.gz")).unwrap();
}

fn main() {
    compress(&std::env::args().nth(1).unwrap());
}
```

Comments:

1. **Critical.** The name is inserted into a shell command: `a; echo HACKED` executes a second action. Arguments go as a list.
2. **Critical.** `spawn` without waiting: `rename` runs before gzip finishes writing, and the result will be cut.
3. **Important.** The exit code is not checked: on a gzip error an empty file replaces the old archive.
4. **Important.** A shared name in `/tmp`: simultaneous runs hinder each other, and somebody else's link with the same name directs the write elsewhere. Besides, `rename` does not work between disks.
5. **Minor.** `unwrap` instead of messages.

Fixed:

```rust
use std::{
    path::Path,
    process::{Command, Stdio},
};

use anyhow::{Context, Result, ensure};
use tempfile::NamedTempFile;

fn compress(path: &Path) -> Result<()> {
    let folder = path.parent().filter(|p| !p.as_os_str().is_empty()).unwrap_or(Path::new("."));
    let result = NamedTempFile::new_in(folder)?;
    let status = Command::new("gzip")
        .arg("-c")
        .arg("--")
        .arg(path)
        .stdout(Stdio::from(result.reopen()?))
        .status()
        .context("cannot start gzip")?;
    ensure!(status.success(), "gzip: {status}");

    let mut target = path.as_os_str().to_owned();
    target.push(".gz");
    result.persist(target)?;
    Ok(())
}

fn main() -> Result<()> {
    let path = std::env::args_os().nth(1).context("specify a file")?;
    compress(Path::new(&path))
}
```

```text
$ echo tea > 'a; echo HACKED'; shop 'a; echo HACKED'; ls
a; echo HACKED
a; echo HACKED.gz
$ zcat *.gz
tea
$ shop none; ls | wc -l
gzip: none: No such file or directory
Error: gzip: exit status: 1
2
```

## Interview questions

<details>
<summary>What does `Ok` from `output()` mean?</summary>


The process was started and ended; success is shown by `status.success()`.


</details>

<details>
<summary>Why is it better not to run through `sh -c`?</summary>


Command injection, a different shell on different systems, none in Windows.


</details>

<details>
<summary>How does a deadlock with pipes appear?</summary>


The parent writes without reading; the child filled its output and does not read the input.


</details>

<details>
<summary>What is a zombie?</summary>


An ended process whose code nobody took. The cure is `wait`.


</details>

<details>
<summary>What happens when a `Child` is destroyed?</summary>


Nothing: the process keeps working.


</details>

<details>
<summary>Why is the code after `Ctrl+C` 130?</summary>


128 plus the number of the signal.


</details>

<details>
<summary>What may be done in a signal handler?</summary>


Write to an atomic variable or a pipe; the rest goes in ordinary code.


</details>

<details>
<summary>How does `SIGTERM` differ from `SIGKILL`?</summary>


The first can be handled to end neatly, the second cannot be caught.


</details>

<details>
<summary>Why did temporary files remain after `process::exit`?</summary>


Destructors are not called. Return the code from `main` or delete explicitly.


</details>

<details>
<summary>How to stop a process together with its descendants?</summary>


A process group on Unix, a Job Object in Windows.


</details>

## Code review checklist

- There is no `sh -c` with user data; `--` goes before paths.
- The exit code is checked.
- Both streams are read at the same time.
- There is a timeout where the program may wait.
- The child is waited for on all paths.
- Temporary files go through `tempfile`.
- `Ctrl+C` does not leave half of a result.

## Related materials

- [03 · Files and streams](../03-files-and-streams/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [std: CommandExt](https://doc.rust-lang.org/std/os/unix/process/trait.CommandExt.html)
- [signal-safety(7)](https://man7.org/linux/man-pages/man7/signal-safety.7.html)
- [signal-hook](https://docs.rs/signal-hook/latest/signal_hook/)
- [std: Windows argument splitting](https://doc.rust-lang.org/std/process/index.html#windows-argument-splitting)
