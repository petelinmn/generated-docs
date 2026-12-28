---
title: "Security: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-28
---

# Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Ubuntu 26.04 in a container; AppArmor, SELinux and auditd need support from the host kernel.

## SUID and capabilities

Programs with the SUID bit run with the file owner's rights:

```console
$ find / -xdev -perm -4000 -type f 2>/dev/null | sort | head -8
/usr/bin/chfn
/usr/bin/chsh
/usr/bin/gpasswd
/usr/bin/mount
/usr/bin/passwd
/usr/bin/su
/usr/bin/sudo.ws
/usr/bin/umount
```

Capabilities split root's powers into pieces: instead of SUID you can grant, for example, only the right to listen on ports below 1024.

```console
$ cp /usr/bin/sleep /lab/mysleep
$ setcap cap_net_bind_service=+ep /lab/mysleep
$ getcap /lab/mysleep
/lab/mysleep cap_net_bind_service=ep
$ grep -E '^Cap(Prm|Eff|Bnd)' /proc/self/status
CapPrm:	00000000a80425fb
CapEff:	00000000a80425fb
CapBnd:	00000000a80425fb
$ capsh --decode=$(awk '/^CapEff/ {print $2}' /proc/self/status) | cut -c1-90
0x00000000a80425fb=cap_chown,cap_dac_override,cap_fowner,cap_fsetid,cap_kill,cap_setgid,ca
```

## File permissions

```console
$ umask
0022
$ touch /lab/a; (umask 077; touch /lab/b)
$ stat -c '%a %n' /lab/a /lab/b
644 /lab/a
600 /lab/b
$ mkdir /lab/pub && chmod 777 /lab/pub
$ find /lab -type d -perm -0002 ! -perm -1000
/lab/pub
```

`umask` sets the permissions of new files; a world-writable directory without the sticky bit lets anyone delete others' files.

## AppArmor and SELinux

Ordinary permissions are decided by the file owner (DAC). Mandatory access control (MAC) is the administrator's policy applied on top.

| | AppArmor | SELinux |
|---|---|---|
| Default on | Ubuntu, Debian, SUSE | RHEL, Fedora |
| Policy is bound to | the program path | labels on objects |
| Status | `aa-status` | `getenforce`, `sestatus` |
| Soft mode | complain | permissive |
| Debugging | `journalctl -k`, `apparmor="DENIED"` | `ausearch -m avc`, `audit2why` |

Do not disable MAC because of an access error: read the denial and fix the profile or label.

> ⚠️ Check: the AppArmor and SELinux commands were not run here (kernel support is required); the table follows the documentation.

## fail2ban

fail2ban reads logs and after several failures blocks the address. A filter can be tested on a log sample without running the daemon:

```console
$ printf '%s\n' '2026-12-07T10:00:01 host sshd[101]: Failed password for root from 203.0.113.9 port 4222 ssh2' '2026-12-07T10:00:02 host sshd[101]: Failed password for invalid user admin from 203.0.113.9 port 4223 ssh2' '2026-12-07T10:00:03 host sshd[102]: Accepted publickey for deploy from 198.51.100.7 port 5000 ssh2' > /lab/auth.log
$ fail2ban-regex /lab/auth.log sshd 2>/dev/null | grep -E '^Lines:|Failregex:'
Failregex: 3 total
Lines: 3 lines, 1 ignored, 2 matched, 0 missed
```

Settings go into `/etc/fail2ban/jail.local`: `maxretry`, `findtime`, `bantime`. Add your own address to `ignoreip`.

> ⚠️ Check: the actual blocking (firewall rules) was not checked here.

## Auditing and updates

- `auditd`: `auditctl -w /etc/passwd -p wa -k passwd` watches changes, `ausearch -k passwd` reads them.
- `journalctl _COMM=sudo`, `last`, `lastb` show who logged in and what was run.
- `unattended-upgrades` installs security updates automatically.
- Reboot after a kernel update: the `/run/reboot-required` file.

> ⚠️ Check: the auditd commands and unattended-upgrades behaviour were not checked here.

## Related materials

- [Expert theory](expert.en.md)
- [04 · Files and permissions](../../modules/04-files-and-permissions/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [10 · Networking](../../modules/10-networking/overview.en.md)

## Sources

- [sudoers manual](https://www.sudo.ws/docs/man/sudoers.man/)
- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [AppArmor in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/apparmor/)
- [SELinux notebook](https://github.com/SELinuxProject/selinux-notebook)
- [fail2ban](https://github.com/fail2ban/fail2ban)
