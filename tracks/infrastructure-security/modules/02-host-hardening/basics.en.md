---
title: "Linux host hardening: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
versions: "Ubuntu 24.04 (WSL2, kernel 6.6), OpenSSH 10.3, Python 3.14"
status: draft
updated: 2026-12-15
---

# Linux host hardening: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Linux](../../../linux/overview.en.md), [infrastructure security fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~2 h

The commands below were run on Ubuntu 24.04 (WSL2, kernel 6.6) without root; their actual output was checked.

## File permissions and keys

The `umask` mask sets the permissions of new files. Private keys and secrets must be accessible only to the owner.

```bash
umask 022; touch plain; (umask 077; touch private)
stat -c '%a %n' plain private
mkdir -p .ssh && chmod 700 .ssh && ssh-keygen -q -t ed25519 -N '' -C 'demo' -f .ssh/id_ed25519
stat -c '%a %n' .ssh .ssh/id_ed25519 .ssh/id_ed25519.pub
```

```text
644 plain
600 private
700 .ssh
600 .ssh/id_ed25519
644 .ssh/id_ed25519.pub
```

`umask 077` gives `600` for a file; an SSH private key is `600`, the `.ssh` directory `700`. If a private key's permissions are wider, the SSH client refuses to use it.

## SSH: keys only

An Ed25519 key is created without a passphrase only for the example; in real life a private key is protected with a passphrase or kept on a hardware token. The fingerprint is checked at the first connection.

```text
256 demo (ED25519)
```

Recommended `sshd_config` options: root login forbidden, passwords disabled, an attempt limit, a list of allowed users. The options are checked by a script. Verified by running (Python 3.14): the "first value wins" rule and finding deviations.

```python
def parse(text):
    cfg = {}
    for line in text.splitlines():
        line = line.split("#", 1)[0].strip()
        if not line: continue
        key, _, val = line.partition(" ")
        cfg.setdefault(key.lower(), val.strip())            # sshd uses the FIRST value it sees
    return cfg

def audit(text):
    cfg, problems = parse(text), []
    for k, (want, why) in RULES.items():
        got = cfg.get(k)
        if got is None: problems.append(f"{k}: not set (depends on the default) - {why}")
        elif k == "maxauthtries":
            if int(got) > int(want): problems.append(f"{k}: {got} > {want} - {why}")
        elif got.lower() != want: problems.append(f"{k}: {got} (want {want}) - {why}")
    return problems
```

```text
weak:
  permitrootlogin: yes (want no) - no direct root login
  passwordauthentication: yes (want no) - keys only
  pubkeyauthentication: not set (depends on the default) - key authentication on
  maxauthtries: 6 > 3 - limit guesses per connection
  x11forwarding: yes (want no) - no needless forwarding
  permitemptypasswords: not set (depends on the default) - no empty passwords
strong: no findings
first value wins: yes
```

Shown: in the "weak" configuration `PermitRootLogin yes` comes before `no` and wins (sshd takes the first value it gets); in the "strong" one there are no deviations.

## Kernel parameters

Some protections are switched on through `sysctl`. Verified by reading the values:

```bash
for k in kernel.randomize_va_space kernel.kptr_restrict kernel.dmesg_restrict net.ipv4.tcp_syncookies fs.protected_symlinks; do printf '%s = ' "$k"; sysctl -n "$k"; done
```

```text
kernel.randomize_va_space = 2
kernel.kptr_restrict = 1
kernel.dmesg_restrict = 0
net.ipv4.tcp_syncookies = 1
fs.protected_symlinks = 1
```

- `kernel.randomize_va_space = 2` — full ASLR (random address placement);
- `kernel.kptr_restrict = 1` — kernel addresses are hidden from ordinary users;
- `kernel.dmesg_restrict = 0` — the kernel log is readable by all: tighten to `1`;
- `net.ipv4.tcp_syncookies = 1` — SYN-flood protection;
- `fs.protected_symlinks = 1` — protection from symlink attacks in shared directories.

## Programs with setuid

The setuid bit runs a program with its owner's rights (usually root): this is a privilege increase by design, so their list must be known and reduced.

```bash
find /usr/bin /bin -xdev -perm -4000 -type f | sort | head -5
```

```text
/usr/bin/chfn
/usr/bin/chsh
/usr/bin/fusermount3
/usr/bin/gpasswd
/usr/bin/mount
```

## Updates, `auditd`, the firewall

- **Updates.** Automatic installation of security fixes (in Ubuntu — `unattended-upgrades`) and planned reboots to update the kernel.
- **`auditd`.** The kernel audit subsystem records selected events (file changes, `sudo` calls, time changes).
- **The firewall.** Everything inbound is denied by default, only the needed ports are open ([network security](../03-network-security/basics.en.md)).

> ⚠️ Verify: the commands `auditctl`, `unattended-upgrades`, `ufw`/`nftables` and parsing `sshd -T` were not run: the test environment (WSL2 without root) has no `sshd`, `auditd` or firewall. Check the `auditd` rule format and the sshd options against `man auditctl` and `man sshd_config`.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [OpenSSH: sshd_config(5)](https://man.openbsd.org/sshd_config)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
- [Ubuntu Server: Automatic updates](https://documentation.ubuntu.com/server/how-to/software/automatic-updates/)
- [Linux kernel: sysctl documentation](https://docs.kernel.org/admin-guide/sysctl/index.html)
- [auditctl(8)](https://man7.org/linux/man-pages/man8/auditctl.8.html)
