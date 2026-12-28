---
title: "Processes and signals: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 06-processes
part: 1
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-28
---

# Processes and signals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The output is from real runs (see the conditions in the basic theory).

## trap: handling a signal in a script

```bash
#!/usr/bin/env bash
trap 'echo "got TERM, cleaning up"; exit 0' TERM
trap 'echo "exit trap"' EXIT
echo started
while true; do sleep 0.2; done
```

```console
$ ./t.sh & p=$!; sleep 1; kill -TERM $p; wait $p; echo "exit=$?"
started
got TERM, cleaning up
exit trap
exit=0
```

The `TERM` handler cleaned up and exited with code 0; the `EXIT` trap ran on exit. If a script **ignores** `TERM` (`trap '' TERM`), it keeps living:

```console
$ ./ign.sh & p=$!; sleep 1; kill -TERM $p; sleep 0.5; kill -0 $p && echo "still alive"; kill -9 $p; wait $p 2>/dev/null; echo "exit=$?"
still alive
exit=137
```

`KILL` and `STOP` cannot be caught or ignored.

## Pausing and resuming

```console
$ sleep 300 & p=$!; sleep 0.3; kill -STOP $p; sleep 0.2; ps -o stat,comm -p $p; kill -CONT $p; sleep 0.2; ps -o stat,comm -p $p; kill $p
STAT COMMAND
T    sleep
STAT COMMAND
S    sleep
```

`STOP` moves a process into the `T` state, `CONT` puts it back to work. This is how `Ctrl+Z` and `fg` work.

## Zombies and orphans

```console
$ bash z.sh & sleep 0.5; ps -eo pid,ppid,stat,comm | grep -E "STAT|Z|sleep"; wait
    PID    PPID STAT COMMAND
     69       1 S    sleep
     71      69 Z    bash
```

The script `z.sh` starts a short subprocess in the background and replaces itself with `sleep` (`exec`), which never calls `wait`. The finished child remains an entry in the process table in the `Z` state (zombie) until the parent collects the exit code or itself exits. A zombie cannot be killed: it is already dead, deal with the parent. If a parent dies before its children, PID 1 adopts them.

## Priority: nice and renice

```console
$ nice -n 10 bash -c "ps -o ni= -p \$\$"
 10
$ sleep 300 & p=$!; renice -n 15 -p $p; ps -o pid,ni -p $p; kill $p
116 (process ID) old priority 0, new priority 15
    PID  NI
    116  15
```

The `nice` value runs from −20 (highest priority) to 19 (lowest). Only root can raise priority (lower the value); in a container without the needed capability `nice -n -5` prints the warning `setpriority: Permission denied`.

## Background work after logout

```console
$ nohup sleep 300 >/dev/null 2>&1 & p=$!; sleep 0.3; ps -o stat,comm -p $p; kill $p
STAT COMMAND
S    sleep
$ setsid sleep 300 & sleep 0.3; ps -o pid,ppid,sid,comm -C sleep; pkill sleep
    PID    PPID     SID COMMAND
     92       1      92 sleep
```

- `nohup` ignores `HUP`, so the process survives closing the terminal.
- `setsid` starts a process in a new session: it has its own `SID` and no controlling terminal.
- For long tasks on a server prefer `tmux` or a systemd service.

## /proc: what is going on inside

```console
$ sleep 300 & p=$!; sleep 0.3; cat /proc/$p/cmdline | tr "\0" " "; echo; grep -E "^(Name|State|PPid)" /proc/$p/status; kill $p
sleep 300
Name:	sleep
State:	S (sleeping)
PPid:	1
```

`/proc/PID` holds `cmdline` (arguments separated by null bytes), `status`, `cwd` and `exe` (symbolic links to the working directory and the executable), `fd/` (open descriptors), `limits`. `/proc/loadavg` contains the load averages for 1, 5 and 15 minutes and two more fields.

## Best practices

- End processes this way: `TERM`, a pause, then `KILL`.
- In scripts clean up with `trap … EXIT`.
- Do not use `kill -9` out of habit: it gives the process no chance to clean up.
- For services use systemd, not home-made `&` and `nohup`.
- Check the target with `pgrep -a` before `pkill`.

## Common mistakes

- ❌ Trying to kill a zombie → ✅ deal with the parent.
- ❌ Catching `KILL` in `trap` → ✅ impossible, use `TERM`.
- ❌ Expecting `nice -n -5` to work without privileges → ✅ root or `CAP_SYS_NICE` is needed.
- ❌ Forgetting `wait` for background processes in a script → ✅ `wait` before exit.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [signal(7) — Linux man pages](https://man7.org/linux/man-pages/man7/signal.7.html)
- [proc(5) — Linux man pages](https://man7.org/linux/man-pages/man5/proc.5.html)
- [nice(1) — Linux man pages](https://man7.org/linux/man-pages/man1/nice.1.html)
- [credentials(7): sessions and process groups](https://man7.org/linux/man-pages/man7/credentials.7.html)
- [Bash Reference Manual: trap](https://www.gnu.org/software/bash/manual/html_node/Bourne-Shell-Builtins.html)
