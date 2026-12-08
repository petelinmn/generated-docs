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
updated: 2026-12-08
---

# Virtualization and containers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls and modes](../01-os-structure/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Linux](../../../linux/overview.en.md)

## Sources

- [Linux man-pages: namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [Docker: What is Docker?](https://docs.docker.com/get-started/docker-overview/)
