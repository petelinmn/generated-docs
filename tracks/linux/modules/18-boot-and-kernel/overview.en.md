---
title: "Boot and kernel"
lang: en
track: linux
kind: module
doc: overview
slug: 18-boot-and-kernel
part: 3
levels: [1, 2, 3, 4]
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Boot and kernel

🌐 [Русский](overview.ru.md) · **English**

> Module: what happens from power-on to the login prompt and how to configure the kernel.

## In short

Booting is a chain: **firmware (UEFI)** → **boot loader (GRUB)** → **kernel** and **initramfs** → **real root** → **systemd** (PID 1). The loader passes parameters to the kernel (the result is visible in `/proc/cmdline`). The kernel is extended with **modules** and tuned on the fly through **sysctl** (`/proc/sys`). You need to understand the chain to repair a server that does not boot: the stage where it stopped tells where to look.

## Key ideas

- initramfs is a small temporary file system with the drivers needed to mount the real root.
- Boot parameters are visible in `/proc/cmdline`.
- `modprobe` loads a module together with its dependencies.
- `sysctl` reads and changes kernel parameters; persistent ones go to `/etc/sysctl.d/`.
- `journalctl -b` and `dmesg` are the main sources for boot failures.
- Older kernels in the GRUB menu are the rollback path.

## Minimal example

```console
$ cat /proc/sys/kernel/ostype
Linux
$ sysctl net.ipv4.ip_forward vm.swappiness
net.ipv4.ip_forward = 1
vm.swappiness = 60
$ cat /proc/sys/vm/swappiness
60
$ sysctl -a 2>/dev/null | wc -l
956
```

## When to use and when not

| Task | Means |
|---|---|
| Enable packet forwarding | `sysctl` + a file in `/etc/sysctl.d` |
| Load a driver at start | `/etc/modules-load.d` |
| Change a boot parameter | `/etc/default/grub` + `update-grub` |
| The server does not boot | the GRUB menu, `journalctl -b -1`, rescue mode |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | boot stages, kernel parameters, modules |
| [2. Advanced theory](advanced.en.md) | GRUB, initramfs, sysctl, boot troubleshooting |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 18-boot-and-kernel level 5` |
| 6. Tests | not created yet — `/learn linux 18-boot-and-kernel level 6` |

## Related materials

- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [17 · Namespaces and cgroups](../../modules/17-namespaces-and-cgroups/overview.en.md)
