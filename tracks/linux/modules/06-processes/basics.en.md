---
title: "Processes and signals: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 06-processes
part: 1
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-03
---

# Processes and signals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [shell basics](../03-shell-basics/basics.en.md). The output was obtained in a `ubuntu:26.04` container (bash 5.3, procps-ng 4.0.4: `apt-get install -y procps psmisc`). In a container PID 1 is bash itself, so process numbers in your runs will differ.

> ⚠️ Run the examples in a disposable environment: `docker run --rm -it ubuntu:26.04 bash`. `kill` and `pkill` act on processes by name — on a personal machine check the target with `pgrep` first.

## A process, PID and a parent

```console
$ sleep 300 & sleep 1; ps -o pid,ppid,stat,comm -p $!; kill $!
    PID    PPID STAT COMMAND
     63       1 S    sleep
$ echo $$; echo $PPID
1
0
```

- `$$` is the PID of the current shell, `$PPID` its parent's, `$!` the PID of the last background process.
- `STAT` is the state: `S` sleeping (waiting for an event — normal for `sleep`).
- Here the shell's PID is 1 because this is a container; on a normal system PID 1 is `init`/systemd.

## ps: viewing processes

```console
$ ps -eo pid,ppid,stat,comm | head -4
    PID    PPID STAT COMMAND
      1       0 Ss   bash
     66       1 R    ps
     67       1 R    head
```

| Command | What it shows |
|---|---|
| `ps -ef` | all processes, System V style (UID, PID, PPID, CMD) |
| `ps aux` | all processes, BSD style (USER, %CPU, %MEM, STAT) |
| `ps -eo fields` | chosen fields (`pid,ppid,stat,comm`) |
| `ps -p PID` | one process |
| `top` | a live list sorted by CPU |
| `pgrep -a name` | PIDs by name |

## Signals and kill

```console
$ kill -l 15; kill -l 9; kill -l 2; kill -l 1
TERM
KILL
INT
HUP
$ sleep 300 & p=$!; kill -TERM $p; wait $p; echo "exit=$?"
exit=143
$ sleep 300 & p=$!; kill -9 $p; wait $p; echo "exit=$?"
exit=137
$ sleep 300 & p=$!; kill -INT $p; wait $p; echo "exit=$?"
exit=130
```

| Signal | Number | Meaning |
|---|---|---|
| `HUP` | 1 | "hang up"; daemons often reload configuration |
| `INT` | 2 | interrupt, the same as `Ctrl+C` |
| `KILL` | 9 | kill at once, cannot be caught |
| `TERM` | 15 | a polite request to exit (the default for `kill`) |
| `STOP`/`CONT` | — | pause and resume (`STOP` cannot be caught) |

`kill -0 PID` sends nothing and only checks that the process exists and can be signaled: exit code 0, otherwise 1.

## Jobs: background, jobs, wait

```console
$ sleep 5 & echo "pid=$!"; wait; echo done
pid=93
done
```

`command &` starts in the background, `wait` waits for all background processes (`wait PID` — for one, and returns its exit code). In an interactive shell `jobs` lists jobs, `Ctrl+Z` suspends the current one, `fg` and `bg` bring it to the foreground or the background, `kill %1` signals job 1.

## Finding and ending by name

```console
$ sleep 301 & sleep 301 & pgrep -c -f "sleep 301"; pkill -f "sleep 301"; sleep 0.3; pgrep -c -f "sleep 301"
2
0
```

`pgrep` prints PIDs (exit code 1 if there are none), `pkill` sends a signal. The `-f` flag matches the whole command line, not just the name.

## Common beginner mistakes

- ❌ `kill -9` as the first step → ✅ `TERM` first, wait, then `KILL`.
- ❌ `pkill python` without looking at what matches → ✅ `pgrep -a python` first.
- ❌ Assuming `&` survives closing the terminal → ✅ `nohup`, `tmux` or a service.
- ❌ Confusing `kill` with "kill": it sends a signal → ✅ the process may handle or ignore it.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · Shell basics](../03-shell-basics/basics.en.md)

## Sources

- [signal(7) — Linux man pages](https://man7.org/linux/man-pages/man7/signal.7.html)
- [kill(1) — Linux man pages](https://man7.org/linux/man-pages/man1/kill.1.html)
- [ps(1) — Linux man pages](https://man7.org/linux/man-pages/man1/ps.1.html)
- [Bash Reference Manual: Job Control](https://www.gnu.org/software/bash/manual/html_node/Job-Control.html)
