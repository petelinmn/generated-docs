---
title: "Boot and kernel: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Boot and kernel: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A container has no kernel of its own and does not boot: the commands below were run in an Ubuntu 26.04 container under Docker Desktop and show the kernel of its virtual machine. The GRUB and UEFI stages are described from the documentation.

## The boot chain

```mermaid
flowchart LR
    A[UEFI firmware] --> B[GRUB]
    B --> C[kernel + initramfs]
    C --> D[real root filesystem]
    D --> E[systemd, PID 1]
    E --> F[default.target]
```

1. **UEFI** checks the hardware and starts the loader from the EFI system partition.
2. **GRUB** shows a menu, loads the kernel and initramfs, passes parameters.
3. **The kernel** initialises hardware and unpacks the initramfs into memory.
4. **/init** from the initramfs loads drivers, finds the root (LVM, RAID, encryption) and switches to it.
5. **systemd** starts units up to the `default.target`.

> ⚠️ Check: stages 1–4 were not reproduced here.

## The kernel and its parameters

```console
$ uname -r
6.6.87.2-microsoft-standard-WSL2
$ uname -m
x86_64
$ cat /proc/cmdline
initrd=\initrd.img WSL_ROOT_INIT=1 panic=-1 nr_cpus=12 hv_utils.timesync_implicit=1 console=hvc0 debug pty.legacy_count=0 WSL_ENABLE_CRASH_DUMP=1
```

The first command is the kernel version, `/proc/cmdline` the parameter line passed by the loader.

## sysctl

Kernel parameters are files under `/proc/sys`; dots in a name correspond to directories.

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

`sysctl -w name=value` changes a value until reboot. In an unprivileged container `/proc/sys` is mounted read-only. Note the catch: this version of `sysctl` prints an error and the "new" value while returning 0, so verify by reading the value back.

```console
$ sysctl -w vm.swappiness=10; echo "exit=$?"
sysctl: setting key "vm.swappiness", ignoring: Read-only file system
vm.swappiness = 10
exit=0
```

## Kernel modules

```console
$ wc -l < /proc/modules
40
$ lsmod | head -4
Module                  Size  Used by
intel_rapl_msr         16384  0
intel_rapl_common      32768  1 intel_rapl_msr
kvm_intel             356352  0
```

`modinfo <module>` shows information and parameters, `modprobe <module>` loads, `modprobe -r` unloads. Module files live in `/lib/modules/$(uname -r)/`.

## Related materials

- [Advanced theory](advanced.en.md)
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
