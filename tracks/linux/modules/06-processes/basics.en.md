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
updated: 2026-12-28
---

# Processes and signals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [shell basics](../03-shell-basics/basics.en.md). The output was obtained in a `ubuntu:26.04` container (bash 5.3, procps-ng 4.0.4: `apt-get install -y procps psmisc`). In a container PID 1 is bash itself, so process numbers in your runs will differ.

> ⚠️ Run the examples in a disposable environment: `docker run --rm -it ubuntu:26.04 bash`. `kill` and `pkill` act on processes by name — on a personal machine check the target with `pgrep` first.

## What this module is about

The commands in the previous modules started and finished, while server programs run for hours and must stop gracefully. Every running program is a process: it has a number, a parent, a state and an exit code. The module explains how to see them, stop them and how the signals `TERM` and `KILL` differ.

By the end of the module the reader can:

- look at processes (`ps`, `top`, `pgrep`) and understand PID, PPID and states;
- run tasks in the background and wait for them (`&`, `wait`);
- send signals and read the exit code (143, 137, 130);
- write a program that terminates correctly on `TERM`.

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

## An analogy: a factory shift

A process is a worker in a factory and a signal is a message to them from the boss. `TERM` sounds like "finish your shift": the worker completes the part, puts the tools away and leaves. `KILL` is switching the power off in the workshop: the worker stops instantly and whatever they did not put away stays where it is. So first they are asked to finish gracefully and only then is the power cut.

```mermaid
flowchart LR
    P["the process runs"] -->|"TERM (15)"| H{"is there a handler?"}
    H -->|"yes"| C["finishes, cleans up, exit 0"]
    H -->|"no"| D["ends at once, code 143"]
    P -->|"KILL (9)"| K["the kernel kills it, code 137, no handler is called"]
```

## A scenario: a service that terminates correctly

The program `worker.sh` imitates a worker process: once a second it "processes a task", writes its PID to the file `worker.pid` and on the `TERM` signal finishes the current step, deletes the file and exits. The scenario starts it twice and stops it in different ways (an Ubuntu 26.04 container):

```bash
mkdir -p /lab && cd /lab
cat > worker.sh <<'W'
#!/usr/bin/env bash
# Processes "jobs" in a loop; on TERM finishes the current job and removes its pid file.
echo $$ > worker.pid
stop=0
trap 'stop=1; echo "worker: TERM received, finishing current job"' TERM
while [ "$stop" -eq 0 ]; do
  echo "worker: job done"; sleep 1 & wait $!
done
rm -f worker.pid
echo "worker: clean exit"
W
chmod +x worker.sh
echo "=== graceful stop (TERM)"
./worker.sh > w1.log 2>&1 &
p=$!; sleep 2.5
ps -o pid,ppid,stat,comm -p $p
kill -TERM $p; wait $p; echo "exit=$?"
cat w1.log; ls worker.pid 2>&1
echo "=== hard stop (KILL)"
./worker.sh > w2.log 2>&1 &
p=$!; sleep 2.5
kill -KILL $p; wait $p; echo "exit=$?"
cat w2.log; ls worker.pid
echo "=== is it alive?"
kill -0 $p 2>&1; echo "kill -0 exit=$?"
```

```text
=== graceful stop (TERM)
    PID    PPID STAT COMMAND
     10       1 S    bash
exit=0
worker: job done
worker: job done
worker: job done
worker: TERM received, finishing current job
worker: clean exit
ls: cannot access 'worker.pid': No such file or directory
=== hard stop (KILL)
exit=137
/s.sh: line 24:    19 Killed                     ./worker.sh > w2.log 2>&1
worker: job done
worker: job done
worker: job done
worker.pid
=== is it alive?
/s.sh: line 27: kill: (19) - No such process
kill -0 exit=1
```

### Walkthrough

- `./worker.sh &` starts the process in the background, `$!` holds its PID, and `ps -o pid,ppid,stat,comm` shows that its parent PPID is 1 (in a container it is the shell), the state `S` (sleeping: most of the time it waits for `sleep`) and the name `bash`, because the script is executed by an interpreter.
- `trap '...' TERM` registers a handler. On `TERM` the script does not die: the handler sets a flag, the loop reaches the check, the script deletes `worker.pid`, writes `clean exit` and finishes with the code `0`. That is why `wait $p` returned `exit=0` and the PID file is gone.
- For `KILL` the handler is not called: the kernel kills the process without asking it. The exit code `137` equals 128 + 9, the shell prints `Killed`, and the log has no `clean exit` line. The file `worker.pid` remained: it now points to a non-existent process. A service that does this leaves litter behind (locks, PID files, unfinished writes).
- `kill -0 $p` sends nothing: it is an existence check. The answer `No such process` and the code `1` prove that the process has ended. The check is useful to tell a live PID file from a stale one.
- Hence the practical rule: `TERM` first, wait a few seconds, then `KILL`. Service managers and Kubernetes do exactly this: when a pod stops, `TERM` comes first, and after the grace period `KILL` ([Kubernetes: Pod](../../../kubernetes/modules/04-pods/basics.en.md)).

## Process states and kinship

Every process except the very first was created by another process, and this "parent — child" relation forms a tree. When a parent ends before its child, the child is adopted by the process with PID 1. When a child has ended and the parent has not yet read its exit code (`wait`), the child stays in the process table in the zombie state (`Z`): it takes no memory but takes a PID number. Their accumulation points to an error in the parent program, which does not call `wait`.

The letter in the `STAT` column is read like this: `R` — running or ready to run, `S` — sleeping, waiting for an event and can be woken by a signal, `D` — waiting for input-output and not interruptible by signals, `T` — stopped, `Z` — zombie. Processes in the `D` state are not killed even by `KILL` until the operation completes, and their growth often points to problems with a disk or a network file system ([performance diagnostics](../15-performance-troubleshooting/basics.en.md)).

## When to use what

| Task | Solution | Why |
|---|---|---|
| find out what is running | `ps aux`, `top` | a snapshot and a live list |
| find a PID by name | `pgrep -a name` | no need to parse `ps` |
| stop a service | `kill -TERM`, then `-KILL` | time for correct termination |
| a process hung and does not react to `TERM` | `kill -KILL` | cannot be caught |
| reread a daemon's configuration | `kill -HUP` | an accepted convention |
| run a long task and leave the terminal | `nohup`, `tmux` or a systemd service | a background task depends on the terminal |
| limit the impact on others | `nice` ([advanced theory](advanced.en.md)) | scheduler priority |

Comparison: in Windows ending a process resembles `KILL` (`taskkill /F`), and a soft ending requires sending a message to a window. In Linux signals are part of the kernel: a program declares in advance what to do on `TERM`, and this is the basis of correct service shutdown. For long-lived services processes are managed by systemd ([systemd](../11-systemd/basics.en.md)), and in containers by the runtime.

## Try it yourself

1. Run `kill -STOP $p`, then `ps -o stat= -p $p`. What state will `ps` show and how to continue the process?
2. How to check that the process from a PID file is still alive without sending it anything?
3. What is the exit code of a process killed by the `TERM` signal?

<details>
<summary>Answers</summary>

1. `T`: the `STOP` signal suspends the process, `ps` shows the state `T`; after `CONT` the process is `S` again (sleeping, waiting for a timer).
2. `kill -0 PID`: no signal is sent, the command only checks that the process exists and returns `0` if it does and `1` if not (in the scenario: `No such process`). The PID file after `KILL` stays "stale".
3. `143`: the exit code on a signal is 128 plus the signal number (TERM is number 15). For `KILL` it is 137, for `INT` 130.

</details>

## Common beginner mistakes

- ❌ `kill -9` as the first step → ✅ `TERM` first, wait, then `KILL`.
- ❌ `pkill python` without looking at what matches → ✅ `pgrep -a python` first.
- ❌ Assuming `&` survives closing the terminal → ✅ `nohup`, `tmux` or a service.
- ❌ Confusing `kill` with "kill": it sends a signal → ✅ the process may handle or ignore it.

## Summary

- A process is a running program with a PID, a parent (PPID), a state and an exit code; it can be viewed through `ps`, `top`, `pgrep`.
- A signal is a message to a process: `TERM` asks it to finish and can be handled, `KILL` kills without a handler, `INT` corresponds to `Ctrl+C`, `HUP` often means "reread the configuration".
- The exit code on a signal equals 128 plus the signal number: 143 for `TERM`, 137 for `KILL`, 130 for `INT`.
- A correct service catches `TERM`, finishes its work and cleans up after itself; `KILL` leaves PID files and locks behind.
- The stopping order: `TERM` first, then a pause, then `KILL`; `kill -0` checks whether a process is alive.

**Next:** the programs that run are installed with packages. [Module 07](../07-packages/basics.en.md) shows `apt`, repositories and dependencies.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · Shell basics](../03-shell-basics/basics.en.md)

## Sources

- [signal(7) — Linux man pages](https://man7.org/linux/man-pages/man7/signal.7.html)
- [kill(1) — Linux man pages](https://man7.org/linux/man-pages/man1/kill.1.html)
- [ps(1) — Linux man pages](https://man7.org/linux/man-pages/man1/ps.1.html)
- [Bash Reference Manual: Job Control](https://www.gnu.org/software/bash/manual/html_node/Job-Control.html)
