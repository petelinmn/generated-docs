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
updated: 2026-12-28
---

# Boot and kernel: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

A container has no kernel of its own and does not boot: the commands below were run in an Ubuntu 26.04 container under Docker Desktop and show the kernel of its virtual machine. The GRUB and UEFI stages are described from the documentation.

## What this module is about

From pressing the power button to the login prompt a chain of several programs runs, and when a system does not boot or behaves strangely one must know at which link to look. The kernel is also tuned on the fly: part of the system's behaviour depends on parameters that can be read and changed without a reboot. The module builds on [systemd](../11-systemd/basics.en.md), the last link of the chain, and on [disks](../13-storage-and-disks/basics.en.md): the root file system lives there.

By the end of the module the reader can:

- name the links of booting: UEFI, the bootloader, the kernel with initramfs, systemd;
- read the kernel version and the parameters passed by the bootloader;
- read and change a kernel parameter through `sysctl` and make the change permanent;
- look at loaded kernel modules.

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

## An analogy: starting a theatre performance

Booting resembles preparing a theatre performance. The watchman unlocks the building (UEFI checks the hardware), the administrator chooses which play to give and brings the scenery (the bootloader chooses the kernel and passes parameters), stagehands in the service corridor assemble a minimal stage so as to reach the hall at all (initramfs finds the root file system), and the director assigns actors to roles and leads the show to the end (systemd starts services). Kernel parameters are the director's note, which can be edited even in the hall without stopping the performance (`sysctl`).

The boot chain is shown in the diagram above, and below is a practical look at the link available from a running system: kernel parameters.

## A scenario: tune a kernel parameter so that it survives a reboot

The parameter `vm.swappiness` determines how readily the kernel pushes process memory out to swap (a lower value means less swapping). The administrator lowers it from 60 to 10 for a database server. The scenario ran as root in WSL2 with Ubuntu 24.04 (Linux kernel 6.6.87.2), because in an ordinary container `/proc/sys` is read-only. After the run the value was returned to 60 and the file deleted:

```bash
echo "kernel: $(uname -r)"
echo "=== read, change, verify"
sysctl vm.swappiness
sysctl -w vm.swappiness=10
cat /proc/sys/vm/swappiness
echo "=== the change is lost on reboot unless written to a file"
echo 'vm.swappiness = 10' > /etc/sysctl.d/99-shop.conf
sysctl -w vm.swappiness=60 >/dev/null
echo "before --system: $(cat /proc/sys/vm/swappiness)"
sysctl --system 2>&1 | grep -E '99-shop|swappiness'
echo "after --system:  $(cat /proc/sys/vm/swappiness)"
echo "=== a typo in a key"
sysctl -w vm.swapiness=10; echo "exit=$?"
echo "=== modules"
lsmod | head -3
echo "=== boot facts"
tr ' ' '\n' < /proc/cmdline | head -3
ls /sys/firmware/efi >/dev/null 2>&1 && echo "booted via UEFI" || echo "no /sys/firmware/efi (BIOS or a VM without UEFI)"
rm /etc/sysctl.d/99-shop.conf; sysctl -w vm.swappiness=60 >/dev/null
```

```text
sysctl: cannot stat /proc/sys/vm/swapiness: No such file or directory
wappiness = 60
vm.swappiness = 10
10
=== the change is lost on reboot unless written to a file
before --system: 60
* Applying /etc/sysctl.d/99-shop.conf ...
vm.swappiness = 10
after --system:  10
=== a typo in a key
exit=1
=== modules
Module                  Size  Used by
nfnetlink_queue        24576  1
nft_queue              12288  8
=== boot facts
initrd=\initrd.img
WSL_ROOT_INIT=1
panic=-1
no /sys/firmware/efi (BIOS or a VM without UEFI)
```

### Walkthrough

- `sysctl vm.swappiness` reads the value (60 by default), `sysctl -w` changes it, and `cat /proc/sys/vm/swappiness` confirms: `sysctl` is just a wrapper over the files in `/proc/sys`, dots in the name replace slashes.
- A change through `-w` works only until reboot: at start the kernel returns to its default values. A permanent setting is a file in `/etc/sysctl.d/` (`99-shop.conf`, the number sets the order of application, later files win). After the value was set back to 60 the command `sysctl --system` reread all files and the value became 10 again. The settings are applied the same way at every boot.
- A typo in the key name (`vm.swapiness`) gives `cannot stat /proc/sys/vm/swapiness` and exit code 1, so in scripts the exit code is checked and the result is confirmed by reading. In a container with a read-only `/proc/sys` the same command printed an error but returned code 0 (see above).
- `lsmod` shows loaded kernel modules: drivers and subsystems that are loaded on demand rather than built into the kernel. In WSL the list is short and arranged differently from an ordinary machine.
- The parameters passed by the bootloader are visible in `/proc/cmdline` (here `initrd`, `WSL_ROOT_INIT`, `panic`). The absence of the directory `/sys/firmware/efi` means that the system was not booted through UEFI: for WSL2 this is normal, while on an ordinary machine this check tells UEFI from BIOS.

## Why initramfs is needed

The kernel must mount the root file system, but the driver of the disk, RAID or encryption may lie on that very file system. So the bootloader passes the kernel a small initramfs image as well, which is unpacked into memory. It holds a minimal set of drivers and scripts: find the root device (by `UUID`, as in the [disks module](../13-storage-and-disks/basics.en.md)), assemble LVM or RAID, ask for the encryption password, mount the root and hand control to `/sbin/init`, that is systemd. If something is missing at this step the system stops at the initramfs prompt: the root is not found, and the cause is sought in drivers and in `root=` from `/proc/cmdline`.

## If the system does not boot

Diagnosis goes link by link. No bootloader menu: the problem is in UEFI or GRUB. The menu is there but the kernel does not start: look at the parameters in `/proc/cmdline` and try the previous kernel from the GRUB submenu. A stop in initramfs points to the root device. If booting reached systemd but a service does not start, the cause is sought in the journal of the previous boot (`journalctl -b -1`, [systemd](../11-systemd/basics.en.md)). For recovery, rescue mode or booting from installation media and a `chroot` into the installed system's root are used. Before editing the bootloader and `fstab` a copy of the settings is made in advance: a mistake in them can make the system unreachable.

## When to use what

| Task | Solution | Why |
|---|---|---|
| find out the kernel version | `uname -r` | quick |
| look at boot parameters | `/proc/cmdline` | what the bootloader passed |
| change a kernel parameter temporarily | `sysctl -w` | until reboot |
| change it permanently | a file in `/etc/sysctl.d/` and `sysctl --system` | applied at boot |
| load a driver | `modprobe` | dependencies are pulled in |
| do not load a module | `blacklist` in `/etc/modprobe.d/` | ([advanced theory](advanced.en.md)) |
| the system does not boot | the GRUB menu, rescue mode, the journal `journalctl -b -1` | see the link where it stopped |

Comparison: editing `/proc/sys` by hand and `sysctl -w` are equivalent, while `sysctl.d` adds permanence. For a specific service's parameters its own setting is better than a system-wide `sysctl`. In Kubernetes some `sysctl` values are set at pod level (a safe set) or node level, in Docker with the flag `--sysctl` for safe parameters ([Docker](../../../docker/modules/01-containers-and-docker/basics.en.md)). In Windows the analogue is the registry and the bootloader is the Windows Boot Manager.

## Try it yourself

1. Why will a value set through `sysctl -w` vanish after a reboot?
2. What will `sysctl vm.swapiness=10` with a typo show and how does it differ from writing in a container with a read-only `/proc/sys`?
3. Which file contains the parameters passed by the bootloader?

<details>
<summary>Answers</summary>

1. `sysctl -w` changes the value only in the running kernel. At start the kernel takes its defaults, and permanent settings are applied from the files in `/etc/sysctl.d/` (through `sysctl --system` or at boot).
2. With a typo: `cannot stat /proc/sys/vm/swapiness: No such file or directory` and exit code 1. In a container with a read-only `/proc/sys` the key exists, so the command prints a write error but (in that version) returns code 0, so the result is checked by reading.
3. `/proc/cmdline`.

</details>

## Summary

- Booting goes through a chain: UEFI, the bootloader (GRUB), the kernel with initramfs, systemd; the cause is sought at the link where it stopped.
- `uname -r` shows the kernel version, `/proc/cmdline` the bootloader's parameters.
- Kernel parameters live in `/proc/sys` and are changed through `sysctl`; `sysctl -w` works until reboot, permanent settings are kept in `/etc/sysctl.d/`.
- The result of a change is confirmed by reading, not by the exit code.
- Drivers are loaded as modules (`lsmod`, `modprobe`).

**Next:** the basic Linux course is complete. The [advanced theory](advanced.en.md) of this module examines GRUB, initramfs and kernel parameters in more detail, and in practice skills are consolidated by the projects and [code review](../../code-review/overview.en.md) tasks of the track.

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
