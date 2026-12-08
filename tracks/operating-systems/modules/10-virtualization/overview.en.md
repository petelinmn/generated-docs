---
title: "Virtualization and containers"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 10-virtualization
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtualization and containers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Virtualization creates the illusion of a separate computer. A hypervisor runs virtual machines with their own kernels and intercepts privileged actions with processor support. Containers are lighter: processes of a shared kernel, isolated by namespaces and limited by cgroups.

## Key ideas

- A type 1 hypervisor runs on hardware, type 2 on top of an OS.
- Most guest instructions run directly.
- Memory is translated twice.
- Namespaces limit what a process sees.
- cgroups limit how much it consumes.
- A container is isolated less strongly than a VM.

## Minimal example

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

## When to use and when not

- ✅ Choosing between VMs and containers.
- ✅ Understanding limits in Docker and Kubernetes.
- ❌ Untrusted code in a plain container is weak protection.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | virtual machines and containers |
| [2. Advanced](advanced.en.md) | hardware support, namespaces, cgroups, layers |
| [3. Expert](expert.en.md) | reference, isolation, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 10-virtualization level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 10-virtualization level 6` |

## Related materials

- Prerequisites: [01 · What an OS does](../01-os-structure/overview.en.md), [07 · Virtual memory](../07-virtual-memory/overview.en.md)
- Next: [11 · OS protection and security](../11-security/overview.en.md)
- Practice: [Docker](../../../docker/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md)
