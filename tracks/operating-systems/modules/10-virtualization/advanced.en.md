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
updated: 2026-12-28
---

# Virtualization and containers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Hardware support

Intel VT-x and AMD-V add a guest mode with trapping, and EPT/NPT a second level of page tables.

```mermaid
flowchart LR
    V["guest virtual page 0"] -->|"guest table"| P["guest 'physical' page 5"]
    P -->|"host table (EPT/NPT)"| H["host physical page 40"]
```

Hardware walks both levels: guest page 0 ends up in host page 40, and page 1 through guest page 9 in page 12.

On a TLB miss walking two four-level tables takes noticeably more memory references:

| Page table levels of the guest | Of the host | Memory accesses per TLB miss |
|---|---|---|
| 4 | — (no virtualization) | 4 |
| 4 | 4 | (4 + 1) × (4 + 1) − 1 = 24 |

## Paravirtualization

The guest gets hypervisor-aware drivers (such as virtio): less emulation and fewer exits.

## Image layers

An image is a stack of read-only layers plus a thin writable one.

```mermaid
flowchart TB
    W["writable layer: /etc/os = patched"] --> A["application layer (read only): /app/main.py"]
    A --> B["base layer (read only): /bin/sh, /etc/os = debian"]
```

A read takes the file from the topmost layer that has it. Changing `/etc/os` copies the file into the writable layer (copy-on-write); the base layer keeps the old content.

## CPU quotas

Once the quota is spent the process waits for the next period.

A period of 100 ms:

| CPU time needed | Quota per period | Wall-clock time |
|---|---|---|
| 50 ms | 100 ms | 50 ms |
| 150 ms | 100 ms | 150 ms |
| 150 ms | 50 ms | 250 ms: two full periods and 50 ms more |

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
