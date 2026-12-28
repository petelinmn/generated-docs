---
title: "Practicum: processes and signals"
lang: en
track: linux
kind: module
doc: practice
slug: 06-processes
part: 1
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-28
---

# Practicum: processes and signals

🌐 [Русский](practice.ru.md) · **English**

PIDs and states, signals and exit codes, finding processes by name, a program that handles TERM, priority and /proc. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq procps psmisc > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Part 1. What is running

```bash
echo $$; echo $PPID                              # this shell and its parent
ps -eo pid,ppid,stat,comm
sleep 300 & p=$!; sleep 1
ps -o pid,ppid,stat,ni,comm -p $p                # S = sleeping
kill $p; wait $p; echo "exit=$?"
```

```text
1
0
    PID    PPID STAT COMMAND
      1       0 Ss   bash
     64       1 R    ps
    PID    PPID STAT  NI COMMAND
     65       1 S      0 sleep
exit=143
```

## Part 2. Signals and exit codes

```bash
kill -l 15; kill -l 9; kill -l 2; kill -l 1
sleep 300 & p=$!; kill -TERM $p; wait $p; echo "exit=$?"     # 128 + 15
sleep 300 & p=$!; kill -KILL $p; wait $p; echo "exit=$?"     # 128 + 9
sleep 300 & p=$!; sleep 0.5; kill -STOP $p; sleep 0.5; ps -o stat,comm -p $p; kill -CONT $p; sleep 0.5; ps -o stat,comm -p $p; kill $p; wait $p 2>/dev/null
```

```text
TERM
KILL
INT
HUP
exit=143
bash:    69 Killed                     sleep 300
exit=137
STAT COMMAND
T    sleep
STAT COMMAND
S    sleep
```

## Part 3. Finding by name

```bash
sleep 301 & sleep 301 & sleep 0.5
pgrep -a -f "sleep 301"
pkill -f "sleep 301"; sleep 0.5
pgrep -c -f "sleep 301"                          # 0 processes left
```

```text
76 sleep 301
77 sleep 301
0
```

## Part 4. A program that stops gracefully

```bash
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
./worker.sh > w1.log 2>&1 & p=$!; sleep 2.5
kill -TERM $p; wait $p; echo "exit=$?"
cat w1.log; ls worker.pid
./worker.sh > w2.log 2>&1 & p=$!; sleep 2.5
kill -KILL $p; wait $p; echo "exit=$?"
cat w2.log; ls worker.pid                        # KILL leaves no chance to clean up
kill -0 $p; echo "kill -0 exit=$?"               # is it alive?
```

```text
exit=0
worker: job done
worker: job done
worker: job done
worker: TERM received, finishing current job
worker: clean exit
ls: cannot access 'worker.pid': No such file or directory
bash:    93 Killed                     ./worker.sh > w2.log 2>&1
exit=137
worker: job done
worker: job done
worker: job done
worker.pid
bash: kill: (93) - No such process
kill -0 exit=1
```

**Check:** after `TERM` the pid file is gone, after `KILL` it stays.

## Part 5. Priority, /proc and the process tree

```bash
nice -n 10 sleep 300 & p=$!; sleep 0.5
ps -o pid,ni,comm -p $p
renice -n 15 -p $p
grep -E '^(Name|State|PPid|Threads)' /proc/$p/status
tr '\0' ' ' < /proc/$p/cmdline; echo
ls -l /proc/$p/fd | tail -3 | awk '{print $(NF-2), $(NF-1), $NF}'
pstree -p $$
kill $p
```

```text
    PID  NI COMMAND
    100  10 sleep
100 (process ID) old priority 10, new priority 15
Name:	sleep
State:	S (sleeping)
PPid:	1
Threads:	1
sleep 300
0 -> /dev/null
1 -> pipe:[345468]
2 -> pipe:[345468]
bash(1)-+-pstree(109)
        `-sleep(100)
```

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
