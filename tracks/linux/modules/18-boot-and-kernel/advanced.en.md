---
title: "Boot and kernel: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Boot and kernel: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The GRUB commands, `update-initramfs` and rebooting were not run here.

## Persistent settings

```console
$ printf '%s\n' 'vm.swappiness = 10' 'net.core.somaxconn = 4096' > /etc/sysctl.d/90-app.conf
$ mkdir -p /etc/modules-load.d && echo 'br_netfilter' > /etc/modules-load.d/k8s.conf
$ echo 'blacklist pcspkr' > /etc/modprobe.d/blacklist-pcspkr.conf
$ ls /etc/sysctl.d/ /usr/lib/sysctl.d/ 2>/dev/null
/etc/sysctl.d/:
90-app.conf
README.sysctl

/usr/lib/sysctl.d/:
55-bufferbloat.conf
55-console-messages.conf
55-ipv6-privacy.conf
55-kernel-hardening.conf
55-magic-sysrq.conf
55-map-count.conf
55-network-security.conf
55-ptrace.conf
55-zeropage.conf
```

| File | Effect |
|---|---|
| `/etc/sysctl.d/*.conf` | parameters at boot; apply now with `sysctl --system` |
| `/etc/modules-load.d/*.conf` | modules to load at start |
| `/etc/modprobe.d/*.conf` | module options and blacklists |

Files are read in name order: a later one overrides.

## GRUB

Settings are in `/etc/default/grub` and `/etc/default/grub.d/`:

```bash
GRUB_TIMEOUT=5
GRUB_CMDLINE_LINUX_DEFAULT="quiet splash"
GRUB_CMDLINE_LINUX="console=ttyS0,115200"
```

After a change run `sudo update-grub` (on RHEL `grub2-mkconfig -o /boot/grub2/grub.cfg`). `grub.cfg` is generated: do not edit it by hand. One-off parameters are changed in the menu with `e`.

Useful parameters: `systemd.unit=rescue.target`, `systemd.unit=emergency.target`, `nomodeset`, `init=/bin/bash` (last resort).

> ⚠️ Check: the GRUB settings follow the GRUB manual and were not run. A mistake can make a machine unbootable: have console access.

## Inside an initramfs

An initramfs is a compressed cpio archive with an `/init` program. Let us build a toy one and list it:

```console
$ mkdir -p /lab/ir/bin /lab/ir/etc && cd /lab/ir
$ printf '%s\n' '#!/bin/sh' 'echo "mount the real root here"' > init && chmod +x init
$ find . | cpio -o -H newc --quiet | gzip > /lab/initrd.img
$ zcat /lab/initrd.img | cpio -t --quiet
.
bin
etc
init
$ cd /lab
```

A real image is rebuilt with `update-initramfs -u` (Debian/Ubuntu) or `dracut -f` (RHEL, Fedora) and inspected with `lsinitramfs` or `lsinitrd`. Recent Ubuntu versions are moving to the dracut generator.

> ⚠️ Check: check on the system itself which generator a given Ubuntu version uses.

## Boot troubleshooting

| Symptom | Where to look |
|---|---|
| No loader menu | firmware, boot order, the EFI partition |
| `grub rescue>` | GRUB did not find its files |
| `Kernel panic: unable to mount root` | the `root=` parameter, an initramfs without the needed driver |
| An `(initramfs)` shell | the root was not found or is damaged |
| `emergency mode` | an error in `/etc/fstab` or `fsck` |
| Slow boot | `systemd-analyze blame`, `critical-chain` |

Logs of the previous boot: `journalctl -b -1 -p err` (if the journal is persistent).

## Related materials

- [Expert theory](expert.en.md)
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
