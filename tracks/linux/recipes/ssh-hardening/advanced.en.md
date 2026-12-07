---
title: "SSH hardening: advanced"
lang: en
track: linux
kind: recipe
doc: advanced
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# SSH hardening: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same server.

## Typos and order

An error in a directive fails the check — and would stop the service from restarting:

```console
$ printf 'PermitRootLogn no\n' > /tmp/bad.conf
$ sshd -t -f /tmp/bad.conf; echo "exit=$?"
/tmp/bad.conf: line 1: Bad configuration option: PermitRootLogn
/tmp/bad.conf: terminating, 1 bad configuration options
exit=255
```

The first value wins, so a `99-…` file does not override `00-…`:

```console
$ echo 'MaxAuthTries 6' > /etc/ssh/sshd_config.d/99-late.conf
$ sshd -T | grep '^maxauthtries'
maxauthtries 3
$ rm /etc/ssh/sshd_config.d/99-late.conf
$ grep -n '^Include' /etc/ssh/sshd_config
24:Include /etc/ssh/sshd_config.d/*.conf
```

`Include` is at the top of the main file, so fragments are read before its settings.

## Match

Separate rules for a user, group or address, checked with `sshd -T -C`:

```console
$ printf '%s\n' 'Match User deploy' '    AllowTcpForwarding yes' '    X11Forwarding no' '    ForceCommand /usr/bin/uptime -s' > /etc/ssh/sshd_config.d/90-deploy.conf
$ sshd -t && sshd -T -C user=deploy,host=x,addr=203.0.113.5 | grep -E '^(allowtcpforwarding|forcecommand) '
allowtcpforwarding yes
forcecommand /usr/bin/uptime -s
$ sshd -T -C user=admin,host=x,addr=203.0.113.5 | grep -E '^(allowtcpforwarding|forcecommand) '
allowtcpforwarding no
forcecommand none
```

Everything after `Match` applies only inside the block, so put such blocks last.

## Restricted keys

Options in `authorized_keys`: `restrict` turns off everything extra, `command=` allows one command, `from=` limits addresses.

```console
$ echo "restrict,command=\"date +%Y\" $(cat ~/.ssh/id_ed25519.pub)" > /home/admin/.ssh/authorized_keys
$ ssh -o BatchMode=yes admin@127.0.0.1 'cat /etc/passwd'
2026
$ echo "from=\"10.0.0.0/8\" $(cat ~/.ssh/id_ed25519.pub)" > /home/admin/.ssh/authorized_keys
$ ssh -o BatchMode=yes admin@127.0.0.1 true
admin@127.0.0.1: Permission denied (publickey).
$ install -m 600 -o admin -g admin ~/.ssh/id_ed25519.pub /home/admin/.ssh/authorized_keys
```

The requested `cat` did not run — the fixed command did; with `from=` the key was refused from a foreign address.

## File permissions

```console
$ chmod 666 /home/admin/.ssh/authorized_keys
$ ssh -o BatchMode=yes admin@127.0.0.1 true
admin@127.0.0.1: Permission denied (publickey).
$ grep 'bad ownership' /var/log/sshd.log | tail -1 | sed -E 's/^.*(Authentication refused)/\1/'
Authentication refused: bad ownership or modes for file /home/admin/.ssh/authorized_keys
$ chmod 600 /home/admin/.ssh/authorized_keys
$ ssh -o BatchMode=yes admin@127.0.0.1 'echo ok again'
ok again
```

## Related materials

- [Expert theory](expert.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)

## Sources

- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [sshd(8): authorized_keys format](https://man.openbsd.org/sshd.8)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen.1)
- [OpenSSH in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/openssh-server/)
