---
title: "Processes and signals"
lang: en
track: linux
kind: module
doc: overview
slug: 06-processes
part: 1
levels: [1, 2, 3, 4]
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-28
---

# Processes and signals

🌐 [Русский](overview.ru.md) · **English**

> Every running program is a process, and signals are the way to ask it to stop, reload configuration or die.

## In short

A **process** is a running program with its own PID, a parent (PPID), a state and resources. View processes with `ps`, `top`, `pgrep`; control them with **signals** (`kill`), priority (`nice`, `renice`) and shell jobs (`&`, `jobs`, `wait`). Details about each process live in `/proc/PID`.

## Key ideas

- **The process tree:** every process has a parent, the root has PID 1.
- **A signal** is a short message to a process: `TERM` (please exit), `KILL` (die without discussion), `HUP`, `INT`, `STOP`/`CONT`, `USR1`.
- **`KILL` and `STOP` cannot be caught**, others the process may handle (`trap`).
- **The exit code after a signal** is `128 + number` (`TERM` → 143, `KILL` → 137).
- **States:** `R` running, `S` sleeping, `T` stopped, `Z` zombie (finished, but the parent has not collected the code).
- **Background and jobs:** `&` starts in the background, `jobs` lists, `wait` waits for completion.
- **`nice`** lowers CPU priority; **`/proc`** shows a process's state.

## Minimal example

```console
$ sleep 300 & p=$!; kill -TERM $p; wait $p; echo "exit=$?"
exit=143
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Stop a hung program | `kill PID`, if needed `kill -9` |
| Reload a daemon's configuration | `kill -HUP` (if the daemon supports it) |
| Find a process by name | `pgrep -a name` |
| Run a heavy task "quietly" | `nice -n 10 command` |
| A long task on a server | `tmux` or a systemd service, not just `&` |

- ❌ Do not start with `kill -9`: the process cannot clean up (temporary files, locks).

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | process, PID, ps, kill, jobs |
| [2. Advanced theory](advanced.en.md) | signals, trap, nice, /proc |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 06-processes level 5` |
| 6. Tests | not created yet — `/learn linux 06-processes level 6` |

## Related materials

- Before: [03 · Shell basics](../03-shell-basics/overview.en.md), [05 · Text processing](../05-text-processing/overview.en.md)
- Next: [07 · Packages](../07-packages/overview.en.md)
- Bridge to containers: signals and PID 1 matter for [Docker: containers](../../../docker/modules/01-containers-and-docker/overview.en.md) and [Docker: runtime configuration](../../../docker/modules/10-runtime-configuration/overview.en.md)
- Scripts: [09 · Bash scripting](../09-bash-scripting/overview.en.md)
- Services: [11 · systemd](../11-systemd/overview.en.md)
- [15 · Performance and troubleshooting](../../modules/15-performance-troubleshooting/overview.en.md)
- [17 · Namespaces and cgroups](../../modules/17-namespaces-and-cgroups/overview.en.md)
- [Tool: tmux](../../tools/tmux/overview.en.md)
