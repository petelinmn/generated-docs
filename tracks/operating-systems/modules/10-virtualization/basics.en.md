---
title: "Virtualization and containers: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Virtualization and containers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls and modes](../01-os-structure/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 01](../01-os-structure/basics.en.md) the kernel isolated programs from each other. The module explains how to isolate whole systems: virtual machines and containers. By the end of the module the reader can:

- explain how a virtual machine differs from a container;
- name the two mechanisms of containers: namespaces (what is visible) and cgroups (how much is allowed);
- predict the behaviour of a container when memory runs out.

## The model: two ways to live in one building

A **virtual machine** (VM) pretends to be a whole computer: a **hypervisor** gives the guest OS virtual hardware; the processor runs ordinary instructions directly and privileged ones cause a trap (VM exit) and the hypervisor emulates them. The guest has its own kernel. A **container** is ordinary processes of the host with restrictions: they share the kernel but have their own **namespaces** (their own process numbers, network, file system: “what is visible”) and **cgroups** (control groups: memory and processor limits: “how much is allowed”). The analogy is separate flats in one house (a VM, own walls and utilities) and rooms with shared utilities (containers).

```mermaid
flowchart TB
  subgraph VM["virtual machine"]
    G["guest OS + own kernel"] --> HV["hypervisor"]
  end
  subgraph CT["containers"]
    C1["process + namespaces + cgroup"] --> HK["host kernel"]
    C2["process + namespaces + cgroup"] --> HK
  end
  HV --> HW["hardware"]
  HK --> HW
```

## Preparation

Docker (Linux containers) is needed. The models in the sections below run with ordinary Python; the scenario commands run in the host terminal.

## Why it matters

One physical server is shared by many systems: isolated, movable between machines and quick to deploy.

## Virtual machine

The guest believes it runs on hardware. Ordinary instructions execute directly, while privileged ones hand control to the hypervisor (VM exit).

```python
class Hypervisor:
    def __init__(self):
        self.virtual_cr3 = {}                          # per-guest copy of privileged state
        self.exits = 0

    def run(self, guest, instructions):
        for op, arg in instructions:
            if op in ("load_cr3", "halt"):             # privileged: trap and emulate
                self.exits += 1
                if op == "load_cr3":
                    self.virtual_cr3[guest] = arg
            # everything else runs directly on the CPU
        return self.exits

h = Hypervisor()
program = [("add", 1), ("load_cr3", 100), ("add", 2), ("halt", None)]
print(h.run("vm1", program), h.virtual_cr3)
```

```text
2 {'vm1': 100}
```

## Container: what is visible

A PID namespace gives processes their own numbering.

```python
class PidNamespace:
    def __init__(self):
        self.next, self.inside = 1, {}

    def spawn(self, host_pid):
        self.inside[self.next] = host_pid
        self.next += 1
        return self.next - 1

a, b = PidNamespace(), PidNamespace()
print(a.spawn(4021), a.spawn(4022), b.spawn(5100))
print(a.inside, b.inside)
```

```text
1 2 1
{1: 4021, 2: 4022} {1: 5100}
```

## Container: how much

```python
class CGroup:
    def __init__(self, memory_max, cpu_quota, period=100_000):
        self.memory_max, self.used = memory_max, 0
        self.cpus = cpu_quota / period

    def charge(self, size):
        if self.used + size > self.memory_max:
            return "OOM"
        self.used += size
        return "ok"

g = CGroup(memory_max=100, cpu_quota=50_000)
print(g.charge(60), g.charge(60), g.cpus)
```

```text
ok OOM 0.5
```

## Beginner mistakes

- ❌ Treating a container as a small VM → ✅ it shares the host kernel.
- ❌ Setting no limits → ✅ one container can take everything.
- ❌ Keeping data in the top layer → ✅ use volumes.

## A scenario: what a container really gives

Four Docker commands on the image `python:3.13-slim` show the process namespace, cgroup limits, a kill for lack of memory and the shared kernel. The commands run in the host terminal (Git Bash: put `MSYS_NO_PATHCONV=1` in front of a command with absolute paths inside the container).

```text
$ docker run --rm python:3.13-slim sh -c 'echo "my pid: $$"; ls /proc | grep -c "^[0-9]"; cat /sys/fs/cgroup/memory.max'
my pid: 1
3
max

$ docker run --rm --memory=64m --cpus=0.5 python:3.13-slim sh -c 'cat /sys/fs/cgroup/memory.max /sys/fs/cgroup/cpu.max'
67108864
50000 100000

$ docker run --rm --memory=64m python:3.13-slim sh -c 'python -c "x = bytearray(200 * 1024 * 1024); x[::4096] = b\"1\" * len(x[::4096]); print(\"allocated\")"; echo "exit code: $?"'
exit code: 137
Killed

$ docker run --rm python:3.13-slim uname -r   # twice, compare the output
same kernel in both containers: yes
```

### Walkthrough

- Inside the container the shell got PID 1 and `/proc` shows only three processes, the shell itself and the two commands of the pipeline: the PID namespace hides the other processes of the host. This is what the `PidNamespace` class above models.
- Without limits `memory.max` is `max`: there is no limit. With the flags `--memory=64m --cpus=0.5` the cgroup files contain `67108864` (64 MiB in bytes) and `50000 100000`: processes may use 50,000 µs of every 100,000, that is half a processor. Docker only wrote the numbers and the kernel enforces the limits, as in the `CGroup` model.
- A program trying to occupy and touch 200 MiB under a limit of 64 MiB got `SIGKILL` from the kernel (the OOM killer): the exit code 137 = 128 + 9. Without touching pages the limit would not have fired as [module 06](../06-memory-management/basics.en.md) showed: resident memory is counted.
- Two containers run on one kernel (`uname -r` is the same): a container is isolated processes and not a separate OS. A virtual machine would have its own kernel.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| running different versions of an application on one host | containers | a virtual machine for each |
| another OS or kernel, strong isolation | a virtual machine | a container: shared kernel |
| untrusted code | a VM or a sandbox (gVisor, Firecracker) | an ordinary container |
| fast start, small overhead | a container | a VM |
| resource limits | `--memory`, `--cpus` (cgroups) | no limits |

Comparison with analogues: A container is faster and lighter but shares the kernel: a kernel vulnerability affects all containers. A virtual machine is heavier but the isolation is stronger. Container practice is in the [Docker](../../../docker/overview.en.md) and [Kubernetes](../../../kubernetes/overview.en.md) tracks; the kernel interface is in the [Linux](../../../linux/overview.en.md) track. Container security is in the [infrastructure security](../../../infrastructure-security/overview.en.md) track.

> ⚠️ Verify: the listed sandboxes (gVisor, Firecracker) are named from general knowledge and were not run in this module.

## Try it yourself

1. What PID will the first process of a container get and why?
2. What happens to a program that goes beyond `--memory`?
3. Why is a container not a “small VM”?

<details>
<summary>Answers</summary>

1. PID 1: a container has its own process namespace (scenario).
2. The kernel ends it with `SIGKILL` (code 137) if resident memory exceeds the limit (scenario).
3. A container has no kernel of its own: it shares the host kernel (scenario).

</details>

## Summary

- A VM gives the guest virtual hardware and its own kernel; the hypervisor emulates privileged instructions.
- A container is ordinary host processes with namespaces and cgroups.
- Namespaces define what a process sees; cgroups how many resources it may use.
- Containers share the host kernel: weaker isolation, faster start.
- Memory and processor limits must be set explicitly.

**Next:** how the OS protects programs and data from each other, rights, authentication and privileges, is in [module 11](../11-security/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Linux](../../../linux/overview.en.md)

## Sources

- [Linux man-pages: namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [Docker: What is Docker?](https://docs.docker.com/get-started/docker-overview/)
