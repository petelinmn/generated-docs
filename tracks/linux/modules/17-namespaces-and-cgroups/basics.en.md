---
title: "Namespaces and cgroups: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-28
---

# Namespaces and cgroups: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

The examples were run in a privileged disposable Ubuntu 26.04 container: `unshare` and writing to cgroups need root. Do not repeat the cgroup experiments on a working machine.

## What this module is about

A container is not a separate virtual machine but an ordinary Linux process with two sets of restrictions: what it sees (namespaces) and how much it can consume (cgroups). The module takes both mechanisms apart by hand, without Docker. It builds on [processes](../06-processes/basics.en.md) and [resource diagnostics](../15-performance-troubleshooting/basics.en.md): the same `ps`, `vmstat` and process states help to see the effect.

By the end of the module the reader can:

- explain what each kind of namespace isolates;
- run a command in new namespaces through `unshare`;
- create a cgroup and set memory, process and processor limits;
- read from cgroup files whether a limit was exhausted.

## Kinds of namespaces

| Namespace | Isolates |
|---|---|
| `mnt` | mount points |
| `pid` | process numbers |
| `net` | interfaces, ports, routes |
| `uts` | the host name |
| `ipc` | queues and shared memory |
| `user` | users and their privileges |
| `cgroup` | the view of the cgroup tree |
| `time` | monotonic clocks |

Every process belongs to one namespace of each kind:

```console
$ ls -l /proc/self/ns | awk 'NR>1 {print $9, $11}'
cgroup cgroup:[4026535780]
ipc ipc:[4026535651]
mnt mnt:[4026535649]
net net:[4026535781]
pid pid:[4026535779]
pid_for_children pid:[4026535779]
time time:[4026535851]
time_for_children time:[4026535851]
user user:[4026531837]
uts uts:[4026535650]
```

## unshare

A host name inside a new UTS namespace does not affect the outer one:

```console
$ hostname outer
$ unshare --uts bash -c 'hostname inner; echo "inside: $(hostname)"'
inside: inner
$ echo "outside: $(hostname)"
outside: outer
```

In a new PID namespace the command sees only itself and gets PID 1:

```console
$ unshare --pid --fork --mount-proc ps -o pid,comm
    PID COMMAND
      1 ps
```

A new network namespace contains only a down loopback:

```console
$ unshare --net ip -br link
lo               DOWN           00:00:00:00:00:00 <LOOPBACK> 
```

## Cgroups

A group is a directory; controllers and membership are read from files:

```console
$ cat /sys/fs/cgroup/cgroup.controllers
cpuset cpu io memory hugetlb pids rdma
$ cat /proc/self/cgroup
0::/init
```

A memory limit: a process exceeding it is killed (code 137 = 128 + SIGKILL).

```console
$ mkdir /sys/fs/cgroup/demo
$ echo 20M > /sys/fs/cgroup/demo/memory.max
$ echo 0 > /sys/fs/cgroup/demo/memory.swap.max
$ cat /sys/fs/cgroup/demo/memory.max
20971520
$ bash -c 'echo $$ > /sys/fs/cgroup/demo/cgroup.procs && head -c 100M /dev/zero | tail > /dev/null'; echo "exit=$?"
bash: line 1:   521 Broken pipe                head -c 100M /dev/zero
       522 Killed                     | tail > /dev/null
exit=137
$ grep oom_kill /sys/fs/cgroup/demo/memory.events
oom_kill 1
```

## An analogy: a hotel room

A hotel room is arranged like a container. Namespaces are the walls and the sign: from the room only its own things and its own telephone are visible, while neighbouring rooms and the common accounts are hidden. Cgroups are meters and limits: how much water, electricity and parking places the room is entitled to. The building is one and the foundation is shared: rooms are not separate houses but isolated parts of one kernel.

```mermaid
flowchart TB
    K["one Linux kernel"]
    K --> N["namespaces: what a process sees"]
    K --> G["cgroups: how much it can take"]
    N --> U["uts: host name"]
    N --> P["pid: processes"]
    N --> W["net: network"]
    G --> M["memory"]
    G --> C["cpu"]
    G --> I["pids"]
```

## A scenario: a sandbox by hand

First `unshare` runs `bash` in new namespaces: UTS (host name), PID (processes) and network. Then cgroups are created with a limit on the number of processes (`pids.max=5`) and the processor (`cpu.max=20000 100000`, that is 20 ms of every 100 ms, a fifth of a core), and for comparison one group without a limit. The cgroup work goes in a disposable privileged Ubuntu 26.04 container (`docker run --rm --privileged`), which has its own cgroup space, so the host is not touched. The cgroup root cannot hold processes and enable controllers in child groups at the same time, so the shell is first moved to the group `init`:

```bash
apt-get update -qq >/dev/null 2>&1; apt-get install -y -qq iproute2 >/dev/null 2>&1
hostname shop-host
CG=/sys/fs/cgroup
mkdir $CG/init; echo $$ > $CG/init/cgroup.procs   # the root group may not hold processes and children at once
echo "+cpu +pids" > $CG/cgroup.subtree_control
echo "=== a sandbox: new namespaces"
unshare --uts --pid --fork --mount-proc --net bash -c '
  hostname sandbox
  echo "hostname: $(hostname)"
  echo "processes:"; ps -eo pid,comm
  echo "interfaces:"; ip -br link | awk "{print \$1, \$2}"
'
echo "hostname outside: $(hostname)"
echo "=== limit processes: pids.max=5"
mkdir $CG/box1; echo 5 > $CG/box1/pids.max
bash -c 'echo $$ > '$CG'/box1/cgroup.procs
exec 3<> <(:)                      # a pipe nobody writes to: lets the shell wait without forking
for i in 1 2 3 4 5 6 7 8; do sleep 20 & done 2>/tmp/err
read -t 3 -u 3' &
sleep 2
echo "processes in the group: $(cat $CG/box1/pids.current) (limit $(cat $CG/box1/pids.max))"
grep max $CG/box1/pids.events
sed "s/^bash: line [0-9]*: //" /tmp/err | sort -u
echo 1 > $CG/box1/cgroup.kill; { wait; } 2>/dev/null
echo "=== limit CPU: cpu.max=20000 100000 (20% of one core)"
mkdir $CG/box2; echo "20000 100000" > $CG/box2/cpu.max
bash -c 'echo $$ > '$CG'/box2/cgroup.procs; timeout 5 sh -c "while :; do :; done"'
awk '$1=="usage_usec" {printf "CPU used in 5 s of wall time: %.1f s\n", $2/1000000} $1=="nr_throttled" {print "periods throttled:", ($2>0 ? "yes" : "no")}' $CG/box2/cpu.stat
echo "=== no limit, for comparison"
mkdir $CG/box3
bash -c 'echo $$ > '$CG'/box3/cgroup.procs; timeout 5 sh -c "while :; do :; done"'
awk '$1=="usage_usec" {printf "CPU used in 5 s of wall time: %.1f s\n", $2/1000000}' $CG/box3/cpu.stat
echo $$ > $CG/cgroup.procs 2>/dev/null; rmdir $CG/box1 $CG/box2 $CG/box3 2>/dev/null
```

```text
=== a sandbox: new namespaces
hostname: sandbox
processes:
    PID COMMAND
      1 bash
      4 ps
interfaces:
lo DOWN
hostname outside: shop-host
=== limit processes: pids.max=5
processes in the group: 5 (limit 5)
max 2
bash: fork: retry: Resource temporarily unavailable
=== limit CPU: cpu.max=20000 100000 (20% of one core)
CPU used in 5 s of wall time: 1.0 s
periods throttled: yes
=== no limit, for comparison
CPU used in 5 s of wall time: 5.0 s
```

### Walkthrough

- Inside the new namespaces `hostname` returns `sandbox` while outside it stays `shop-host`: UTS isolates the host name. In the PID namespace `bash` got number 1, and `ps` sees only two processes, its own `bash` and `ps` itself; the host's processes are invisible. The new network namespace contains only a switched-off `lo` (`DOWN`): no host interfaces and no host ports. A "container" consists of these three isolations: it has its own name, processes and network.
- `pids.max=5`: after five processes in the group (`pids.current` equals 5) `fork` stops working. `bash: fork: retry: Resource temporarily unavailable` is the shell's message that one more `sleep` could not be created, and `pids.events` with the line `max 2` counts how many times the limit refused to create a process. This is protection against fork bombs.
- `cpu.max=20000 100000` allows 20 ms of processor time in every period of 100 ms. An endless loop got only 1.0 second of CPU in 5 seconds of wall time (`usage_usec`, 20%), and `cpu.stat` recorded throttling. The group without a limit used all 5.0 seconds in the same time. The process is not killed but slowed down: this is how CPU limits work in Kubernetes.
- The difference in behaviour is fundamental: exceeding a memory limit kills the process (OOM kill, as in the `memory.max` experiment above: exit code 137), exceeding CPU only slows it down, exceeding `pids.max` blocks creating processes.

## How this relates to Docker and systemd

Docker and containerd do not invent isolation, they create the same namespaces and cgroups. The flag `docker run --memory 256m` writes the value into the container group's `memory.max`, `--cpus 0.5` into `cpu.max`, `--pids-limit 100` into `pids.max`. So knowing these files makes it possible to understand why a container ended with code 137: `memory.max` fired and the `oom_kill` counter in `memory.events` grew. In systemd every service has its own group, and the directives `MemoryMax=`, `CPUQuota=` and `TasksMax=` in a unit file ([systemd](../11-systemd/basics.en.md)) control the same files. The command `systemd-cgls` shows the tree of groups and `systemd-cgtop` the consumption by them.

## What is not isolated

Namespaces hide resources but do not create a kernel. All containers of a host run on one kernel: a kernel vulnerability affects them all, and shared system calls remain available unless limited with seccomp. Some kernel data is not virtualised either: in a container `nproc`, `free` and load average show the host's values ([diagnostics](../15-performance-troubleshooting/basics.en.md)), not the cgroup limits, so programs that determine the number of threads by `nproc` must be given the limits explicitly. Isolation by default does not replace permissions: a process with root inside a container without a user namespace remains root for the kernel.

## Tools for inspection

To see in which namespaces a process lives, the directory `/proc/<pid>/ns` is enough: two processes in one namespace show the same `inode` number. The command `lsns` lists the system's namespaces, and `nsenter -t <pid> --net ip addr` runs a command in the network namespace of another process, for example of a container whose image lacks the needed utilities. For groups there are `cat /proc/<pid>/cgroup` (which group a process is in) and `systemd-cgls`.

## When to use what

| Task | Solution | Why |
|---|---|---|
| isolate a process from the rest | `unshare` with the needed namespaces | no Docker |
| enter another namespace for debugging | `nsenter` | diagnosing a container from the host |
| limit a service's memory | `MemoryMax=` in systemd (cgroup) | OOM affects only it |
| limit the processor | `CPUQuota=` or `cpu.max` | throttling |
| protect from fork bombs | `pids.max` / `TasksMax=` | a process limit |
| a full container | Docker, containerd | images, network, volumes on top of the same mechanisms |

Comparison: a virtual machine isolates everything down to the kernel but is heavier and starts slower; a container uses the shared kernel, so it is light but exposed to kernel bugs. Namespace isolation answers "what is visible", not "what is allowed": prohibitions need permissions, capabilities and seccomp ([security](../16-security/basics.en.md)). The same mechanisms underlie [Docker](../../../docker/modules/01-containers-and-docker/basics.en.md) and resources in [Kubernetes](../../../kubernetes/modules/11-probes-and-resources/basics.en.md).

## Try it yourself

1. Why did the `bash` process get number 1 inside `unshare --pid --fork --mount-proc`?
2. How does the behaviour differ when `memory.max`, `cpu.max` and `pids.max` are exceeded?
3. Why did the scenario have to move the shell to the group `init`?

<details>
<summary>Answers</summary>

1. In a new PID namespace numbering starts anew and the first process gets number 1. `--fork` is needed so that the command becomes a child of the new space, and `--mount-proc` mounts its own `/proc` so that `ps` shows only its processes.
2. Memory: the process is killed (OOM kill). Processor: the process is slowed down, the group is throttled. Number of processes: creating a new process fails with an error.
3. In cgroup v2 a group that holds processes cannot enable controllers for child groups (the "no internal processes" rule). To enable `+cpu +pids` in the root, its processes are moved into a child group.

</details>

## Summary

- A container is a Linux process in namespaces (what it sees) and cgroups (how much it takes); it has no kernel of its own.
- Namespaces come in several kinds (`uts`, `pid`, `net`, `mnt`, `ipc`, `user`, `cgroup`, `time`); `unshare` creates them for a command.
- Cgroups v2 are directories in `/sys/fs/cgroup`: limits are set by writing to files (`memory.max`, `cpu.max`, `pids.max`), statistics are read from `memory.events`, `cpu.stat`, `pids.events`.
- Exceeding memory kills the process, exceeding CPU slows it down, exceeding the process count blocks creating new ones.
- Isolation hides, it does not forbid: permissions, capabilities and seccomp remain a separate topic.

**Next:** the process is isolated and limited, and the question remains how the system starts at all. [Module 18](../18-boot-and-kernel/basics.en.md) goes from power-on to the first process and the kernel.

## Related materials

- [Advanced theory](advanced.en.md)
- [06 · Processes and signals](../../modules/06-processes/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [Kubernetes: resources and QoS](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Docker: containers](../../../docker/modules/01-containers-and-docker/overview.en.md)

## Sources

- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [cgroups(7)](https://man7.org/linux/man-pages/man7/cgroups.7.html)
- [unshare(1)](https://man7.org/linux/man-pages/man1/unshare.1.html)
- [nsenter(1)](https://man7.org/linux/man-pages/man1/nsenter.1.html)
- [Control Group v2](https://docs.kernel.org/admin-guide/cgroup-v2.html)
- [user_namespaces(7)](https://man7.org/linux/man-pages/man7/user_namespaces.7.html)
