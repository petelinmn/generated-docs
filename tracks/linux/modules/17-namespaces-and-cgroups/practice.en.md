---
title: "Practicum: namespaces and cgroups"
lang: en
track: linux
kind: module
doc: practice
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-28
---

# Practicum: namespaces and cgroups

🌐 [Русский](practice.ru.md) · **English**

What an ordinary container shows about namespaces and cgroups, memory, process and CPU limits through Docker, and building isolation by hand in a privileged container. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

```bash
docker version --format '{{.Server.Version}}'
docker pull -q ubuntu:26.04
```

```text
29.1.2
docker.io/library/ubuntu:26.04
```

## Part 1. The namespaces of a process

```bash
docker run --rm ubuntu:26.04 bash -c 'ls -l /proc/self/ns | awk "NR>1 {print \$9, \$11}"'
docker run --rm ubuntu:26.04 bash -c 'readlink /proc/self/ns/pid; hostname; ps -eo pid,comm 2>/dev/null || ls /proc | grep -E "^[0-9]+$"'
docker run --rm ubuntu:26.04 bash -c 'readlink /proc/self/ns/pid'          # another container, another namespace
```

```text
cgroup cgroup:[4026533675]
ipc ipc:[4026533673]
mnt mnt:[4026533671]
net net:[4026533676]
pid pid:[4026533674]
pid_for_children pid:[4026533674]
time time:[4026531834]
time_for_children time:[4026531834]
user user:[4026531837]
uts uts:[4026533672]
...
      1 bash
      9 ps
pid:[4026533674]
```

## Part 2. A memory limit

```bash
docker run --rm --memory=20m --memory-swap=20m ubuntu:26.04 bash -c 'cat /sys/fs/cgroup/memory.max; head -c 100M /dev/zero | tail > /dev/null; echo "exit=$?"; grep oom_kill /sys/fs/cgroup/memory.events'
```

```text
20971520
exit=137
bash: line 1:     8 Broken pipe                head -c 100M /dev/zero
         9 Killed                     | tail > /dev/null
oom_kill 1
```

**Check:** code 137: the process was killed with `SIGKILL` because the group ran out of memory.

## Part 3. A limit on the number of processes

```bash
docker run --rm --pids-limit=5 ubuntu:26.04 bash -c 'cat /sys/fs/cgroup/pids.max; for i in 1 2 3 4 5 6; do sleep 2 & done; sleep 1; grep max /sys/fs/cgroup/pids.events' 2>&1 | sort -u
```

```text
5
bash: fork: retry: Resource temporarily unavailable
max 3
```

## Part 4. A CPU limit

```bash
docker run --rm --cpus=0.2 ubuntu:26.04 bash -c 'cat /sys/fs/cgroup/cpu.max; timeout 5 sh -c "while :; do :; done"; grep -E "usage_usec|nr_throttled" /sys/fs/cgroup/cpu.stat'
```

```text
20000 100000
usage_usec 1059856
nr_throttled 52
```

**Check:** in 5 seconds the process got about one second of CPU.

## Part 5. The same by hand (a privileged container)

⚠️ Check: `unshare` and writing to `/sys/fs/cgroup` need `--privileged`, this step was not rerun while the practicum was written; the output comes from the runs of the [basics](basics.en.md) examples. Run such a container on a practice machine only.

```bash
docker run --rm -it --privileged ubuntu:26.04 bash      # typed on your machine
hostname outer
unshare --uts bash -c 'hostname inner; echo "inside: $(hostname)"'
echo "outside: $(hostname)"
unshare --pid --fork --mount-proc ps -o pid,comm
```

```text
inside: inner
outside: outer
    PID COMMAND
      1 ps
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
