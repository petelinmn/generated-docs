---
title: "Security: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-07
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The commands were run as root in a disposable Ubuntu 26.04 container. Do not change login settings on a remote server without keeping a second session open.

## Least privilege

```console
$ useradd -m -s /bin/bash deploy
$ id deploy
uid=1001(deploy) gid=1001(deploy) groups=1001(deploy)
$ passwd -S deploy | awk '{print $1, $2}'
deploy L
$ su deploy -c 'cat /etc/shadow' ; echo "exit=$?"
cat: /etc/shadow: Permission denied
exit=1
```

The new user has no password (`L` means locked) and no access to others' secrets. For services create separate system users without a shell.

## sudo

The rule allows exactly one command with a specific argument:

```console
$ echo 'deploy ALL=(root) NOPASSWD: /usr/bin/ls /root' > /etc/sudoers.d/deploy
$ chmod 440 /etc/sudoers.d/deploy
$ visudo -cf /etc/sudoers.d/deploy
/etc/sudoers.d/deploy: parsed OK
$ su deploy -c 'sudo -n /usr/bin/ls /root && echo allowed'
allowed
$ su deploy -c 'sudo -n /usr/bin/cat /etc/shadow' 2>&1 | tail -1
sudo: I'm sorry deploy. I'm afraid I can't do that
$ sudo -l -U deploy | tail -2
User deploy may run the following commands on c6761c18b661:
    (root) NOPASSWD: /usr/bin/ls /root
```

The syntax is `who where=(as_whom) what`. A file is checked before installing:

```console
$ echo 'deploy ALL=(root NOPASSWD ALL' > /tmp/bad
$ visudo -cf /tmp/bad 2>&1 | head -1
/tmp/bad:1:18: syntax error: expecting ')' but found 'N'
```

A mistake in sudoers can leave you without `sudo`, hence `visudo` only.

On Ubuntu 26.04 the `sudo` command is `sudo-rs` by default (a Rust reimplementation; version 0.2.13 here), hence the unusual refusal text. Some rarely used features of the classic sudo may be missing in it.

## SSH and ports

Forbid root and passwords; `sshd -T` shows the effective values:

```console
$ mkdir -p /run/sshd && ssh-keygen -A > /dev/null
$ printf '%s\n' 'PermitRootLogin no' 'PasswordAuthentication no' 'X11Forwarding no' > /etc/ssh/sshd_config.d/10-hardening.conf
$ sshd -t && echo config-ok
config-ok
$ sshd -T | grep -E '^(permitrootlogin|passwordauthentication|x11forwarding|maxauthtries)'
maxauthtries 6
permitrootlogin no
passwordauthentication no
x11forwarding no
```

Check what actually listens on the network: `ss -tulnp`. Disable what is not needed and firewall the rest (`ufw`, `nftables`).

## Related materials

- [Advanced theory](advanced.en.md)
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
