---
title: "Linux host hardening: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
versions: "Ubuntu 24.04 (WSL2, kernel 6.6), OpenSSH 10.3, Python 3.14"
status: draft
updated: 2026-12-15
---

# Linux host hardening: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Permissions.** Access is determined by the owner, the group and others (rwx) plus special bits: setuid/setgid (run with the owner's/group's rights) and sticky (in a shared directory only the file's owner may delete: `/tmp` has `1777`). The `umask` subtracts bits from the default permissions (`666` for files, `777` for directories): `022` gives `644`, `077` gives `600` (verified).

**Capabilities.** Root's rights are split into separate kernel capabilities; a process can be given only the needed ones (for example binding to a port <1024) instead of full root. For the ordinary process in the example `CapEff: 0000000000000000` — an empty set of capabilities; `NoNewPrivs: 0` and `Seccomp: 0` show that the ban on gaining new privileges and the system-call filter are not enabled (container tools enable them — [containers](../05-container-security/overview.en.md)).

**ASLR and kernel protections.** `kernel.randomize_va_space = 2` randomizes the placement of the stack, heap, libraries and (for PIE) executable code, making exploitation harder. `kptr_restrict` hides kernel addresses, `dmesg_restrict` — the kernel log; `protected_symlinks`/`protected_hardlinks` block the classic link attacks in shared directories.

**SSH.** `sshd` reads directives in order and for most keywords uses the **first** value obtained; so a line added at the end may have no effect, and configurations from `sshd_config.d` are included with the `Include` directive and obey the order too. The effective values are viewed with `sshd -T`.

**Audit.** `auditd` receives events from the kernel by rules (watching files `-w`, system calls `-a`); the rules and the log are protected from editing, and if needed the rules are made immutable until reboot.

> ⚠️ Verify: the commands `auditctl`, `unattended-upgrades`, `ufw`/`nftables` and parsing `sshd -T` were not run: the test environment (WSL2 without root) has no `sshd`, `auditd` or firewall. Check the `auditd` rule format and the sshd options against `man auditctl` and `man sshd_config`.

## Reference

| What | Recommendation | Check |
|---|---|---|
| a private key | `600`, the `.ssh` directory `700` | `stat -c '%a %n'` |
| `PermitRootLogin` | `no` | configuration audit |
| `PasswordAuthentication` | `no` | configuration audit |
| `MaxAuthTries` | a small number (3 in the example) | configuration audit |
| `kernel.randomize_va_space` | `2` | `sysctl -n` |
| `kernel.dmesg_restrict` | `1` | `sysctl -n` |
| `net.ipv4.tcp_syncookies` | `1` | `sysctl -n` |
| setuid programs | a minimum, the list is known | `find -perm -4000` |

## Gotchas

### Gotcha 1. The first value wins

`PermitRootLogin no` at the end of the file will not cancel the `yes` above (verified: `first value wins: yes`). Look at the effective configuration with `sshd -T`.

### Gotcha 2. Closed passwords without testing keys

You can lose access; test key sign-in in a separate session before restarting sshd.

### Gotcha 3. Wide permissions on a private key

The SSH client refuses to use the key, and with shared access others can read it.

### Gotcha 4. `sysctl` parameters not persisted

A value set by a command disappears after reboot; save it in `/etc/sysctl.d/`.

### Gotcha 5. Hardening without rechecking

Configuration drifts; a one-time check guarantees nothing.

### Gotcha 6. Local logs

After a breach they are deleted; send them to an external store.

## Code review checklist

- [ ] Security fixes are installed automatically; there is a reboot plan.
- [ ] SSH: keys only, root forbidden, users and attempts limited; the port is not on the internet.
- [ ] No shared accounts; `sudo` is personal and logged.
- [ ] Permissions on keys and secrets are minimal; the list of setuid programs is known.
- [ ] Kernel parameters are set and persisted; the firewall is deny-by-default.
- [ ] Logs and audit go to an external store.
- [ ] The configuration is built as code and regularly checked for drift.

## Interview questions

**1. Why must an SSH private key be `600`?**

<details><summary>Answer</summary>

Only the owner should read the key; the SSH client refuses a key with wide permissions.

</details>

**2. What does `umask 077` do?**

<details><summary>Answer</summary>

Removes all rights from the group and others for new files: a file gets `600` (verified).

</details>

**3. (Trick) (Trick) In `sshd_config` `PermitRootLogin yes`, below it `PermitRootLogin no`. Which applies?**

<details><summary>Answer</summary>

`yes`: the first value obtained is used (verified on the model).

</details>

**4. How to see sshd's effective configuration?**

<details><summary>Answer</summary>

`sshd -T`.

</details>

**5. What is ASLR and which parameter enables it?**

<details><summary>Answer</summary>

Random address placement; `kernel.randomize_va_space = 2`.

</details>

**6. (Trick) (Trick) Why are setuid programs a risk?**

<details><summary>Answer</summary>

They run with the owner's rights (often root); a vulnerability in them gives a privilege increase.

</details>

**7. What is the sticky bit on `/tmp`?**

<details><summary>Answer</summary>

In a shared directory only the file's owner may delete it (`1777`).

</details>

**8. Why centralize logs?**

<details><summary>Answer</summary>

A compromised host can erase local logs.

</details>

**9. (Trick) (Trick) Why is "hardening by hand" bad?**

<details><summary>Answer</summary>

No repeatability or checks; configuration drifts. An image and configuration as code are needed.

</details>

**10. What are CIS Benchmarks?**

<details><summary>Answer</summary>

Verifiable reference lists of settings with level 1 and level 2 profiles.

</details>

## Cheat sheet

```text
auto updates   SSH: keys, no root, AllowUsers
keys 600, .ssh 700, umask 077   setuid: a list
sysctl: ASLR=2, dmesg_restrict=1, syncookies=1
auditd + logs outward   an image as code + drift checks
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [OpenSSH: sshd_config(5)](https://man.openbsd.org/sshd_config)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
- [Ubuntu Server: Automatic updates](https://documentation.ubuntu.com/server/how-to/software/automatic-updates/)
- [Linux kernel: sysctl documentation](https://docs.kernel.org/admin-guide/sysctl/index.html)
- [auditctl(8)](https://man7.org/linux/man-pages/man8/auditctl.8.html)
