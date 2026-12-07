---
title: "Boot and kernel: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Boot and kernel: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

| Command or file | Purpose |
|---|---|
| `uname -a`, `/proc/version` | kernel version |
| `/proc/cmdline` | boot parameters |
| `dmesg -T`, `journalctl -k` | kernel messages |
| `lsmod`, `modinfo`, `modprobe`, `depmod` | modules |
| `sysctl -a`, `-w`, `-p file`, `--system` | parameters |
| `lspci -k`, `lsusb` | devices and their drivers |
| `udevadm monitor`, `udevadm info` | device events and properties |
| `efibootmgr` | UEFI boot entries |
| `systemd-analyze` | boot time and order |
| `mokutil --sb-state` | Secure Boot state |

Commonly tuned parameters: `net.ipv4.ip_forward`, `net.core.somaxconn`, `vm.swappiness`, `vm.max_map_count`, `vm.overcommit_memory`, `fs.file-max`, `fs.inotify.max_user_watches`, `kernel.pid_max`.

## Internals

The kernel is monolithic yet modular: a module is loaded into the kernel's address space, so a bug in it can crash the whole system. User space talks to the kernel through system calls and the `/proc` and `/sys` pseudo file systems. When a device is found the kernel emits an event and `udev` loads a matching module and creates a node in `/dev`.

Access to kernel messages may be restricted (`kernel.dmesg_restrict`) and in a container:

```console
$ dmesg 2>&1 | head -2
dmesg: read kernel buffer failed: Operation not permitted
```

## Gotchas

- **`sysctl -w` does not survive a reboot.**
- **A parameter of a module not loaded at `sysctl --system` time** is not applied: load the module earlier.
- **`blacklist` does not forbid loading a module manually** or as a dependency.
- **A full `/boot`** breaks installing a new kernel.
- **A new kernel runs only after a reboot**; an updated package does not yet fix the vulnerability in memory.
- **Secure Boot** refuses to load an unsigned module.
- **A container uses the host's kernel:** `uname -r` inside shows it.

## Trade-offs

- **Tuning sysctl** without measuring often harms; change one parameter at a time.
- **A newer kernel** brings features and a risk of regressions.
- **Live patching** closes holes without a reboot but does not replace updating.
- **GRUB** is universal; `systemd-boot` is simpler but UEFI only.

## Interview questions

<details><summary>1. Name the boot stages.</summary>

UEFI, GRUB, kernel with initramfs, real root, systemd.

→ [basics](basics.en.md#the-boot-chain)

</details>

<details><summary>2. Why is initramfs needed?</summary>

To load the drivers needed to mount the root.

→ [basics](basics.en.md#the-boot-chain)

</details>

<details><summary>3. Where to see kernel boot parameters?</summary>

In `/proc/cmdline`.

→ [basics](basics.en.md#the-kernel-and-its-parameters)

</details>

<details><summary>4. How to make a sysctl persistent?</summary>

A file in `/etc/sysctl.d/`.

→ [basics](basics.en.md#sysctl)

</details>

<details><summary>5. How does `modprobe` differ from `insmod`?</summary>

`modprobe` resolves dependencies and finds a module by name.

→ [basics](basics.en.md#kernel-modules)

</details>

<details><summary>6. What to do after editing `/etc/default/grub`?</summary>

`update-grub`.

→ [advanced](advanced.en.md#grub)

</details>

<details><summary>7. A server went into emergency mode. A common cause?</summary>

An error in `/etc/fstab`.

→ [advanced](advanced.en.md#boot-troubleshooting)

</details>

<details><summary>8. Why is a module bug dangerous?</summary>

It runs in the kernel's address space.

→ [expert](expert.en.md#internals)

</details>

<details><summary>9. A kernel package was updated; is the hole closed?</summary>

Only after a reboot (or a live patch).

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Which kernel does a container see?</summary>

The host's.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [17 · Namespaces and cgroups](../../modules/17-namespaces-and-cgroups/overview.en.md)

## Sources

- [bootup(7)](https://www.freedesktop.org/software/systemd/man/latest/bootup.html)
- [GRUB manual: configuration](https://www.gnu.org/software/grub/manual/grub/html_node/Simple-configuration.html)
- [Kernel command-line parameters](https://docs.kernel.org/admin-guide/kernel-parameters.html)
- [sysctl(8)](https://man7.org/linux/man-pages/man8/sysctl.8.html)
- [modprobe(8)](https://man7.org/linux/man-pages/man8/modprobe.8.html)
- [initramfs](https://docs.kernel.org/filesystems/ramfs-rootfs-initramfs.html)
