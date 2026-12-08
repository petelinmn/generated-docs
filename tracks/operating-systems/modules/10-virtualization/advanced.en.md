---
title: "Virtualization and containers: advanced"
lang: en
track: operating-systems
kind: module
doc: advanced
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Virtualization and containers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Hardware support

Intel VT-x and AMD-V add a guest mode with trapping, and EPT/NPT a second level of page tables.

```python
guest_table = {0: 5, 1: 9}                # guest virtual page -> guest physical page
host_table = {5: 40, 9: 12}               # guest physical page -> host physical page

def translate(page):
    return host_table[guest_table[page]]  # hardware walks both tables

print(translate(0), translate(1))
```

```text
40 12
```

On a TLB miss walking two four-level tables takes noticeably more memory references:

```python
def walk_references(guest_levels, host_levels):
    return (guest_levels + 1) * (host_levels + 1) - 1

print(walk_references(4, 0), walk_references(4, 4))
```

```text
4 24
```

## Paravirtualization

The guest gets hypervisor-aware drivers (such as virtio): less emulation and fewer exits.

## Image layers

An image is a stack of read-only layers plus a thin writable one.

```python
from collections import ChainMap

base = {"/bin/sh": "shell", "/etc/os": "debian"}
app = {"/app/main.py": "print()"}
writable = {}
fs = ChainMap(writable, app, base)           # lower layers are read-only

fs["/etc/os"] = "patched"                    # copy-on-write into the top layer
print(fs["/etc/os"], base["/etc/os"], list(writable))
```

```text
patched debian ['/etc/os']
```

## CPU quotas

Once the quota is spent the process waits for the next period.

```python
def wall_time(cpu_ms, quota_ms, period_ms=100):
    full, rest = divmod(cpu_ms, quota_ms)
    if rest == 0:
        full, rest = full - 1, quota_ms
    return full * period_ms + rest

print(wall_time(50, 100), wall_time(150, 100), wall_time(150, 50))
```

```text
50 150 250
```

## Best practices

- Run containers as non-root with minimal capabilities.
- Set memory and CPU limits.
- For untrusted code use a VM or a sandbox with its own kernel.

## Common mistakes

- ❌ `--privileged` "to make it work" → ✅ grant specific permissions.
- ❌ Mounting the Docker socket into a container → ✅ that is effectively root on the host.

## Comparison with other tracks

Docker Desktop on Windows and macOS runs Linux containers inside a virtual machine.

## Related materials

- Next: [expert theory](expert.en.md)
- [Virtual memory](../../../computer-architecture/modules/07-virtual-memory/overview.en.md)

## Sources

- [Linux kernel: Control Group v2](https://docs.kernel.org/admin-guide/cgroup-v2.html)
- [Linux kernel: Overlay Filesystem](https://docs.kernel.org/filesystems/overlayfs.html)
- [Linux kernel: KVM](https://docs.kernel.org/virt/kvm/index.html)
