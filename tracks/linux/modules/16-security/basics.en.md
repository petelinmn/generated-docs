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
updated: 2026-12-28
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

The commands were run as root in a disposable Ubuntu 26.04 container. Do not change login settings on a remote server without keeping a second session open.

## What this module is about

A server reachable over a network is tested constantly, and most break-ins use not clever vulnerabilities but carelessness: a password file readable by everyone, an extra open port, a forgotten account. The module teaches basic hygiene: least privilege, careful `sudo`, SSH hardening and an audit for typical carelessness. It builds on [permissions](../04-files-and-permissions/basics.en.md), [users](../08-users-and-groups/basics.en.md), [networking](../10-networking/basics.en.md) and [SSH](../12-ssh/basics.en.md).

By the end of the module the reader can:

- give users and services the minimum rights needed;
- limit `sudo` to specific commands;
- forbid root login and password login in SSH;
- check a system for careless permissions, extra SUID files, extra superusers and open ports.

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

## An analogy: keys to a building

Server security resembles a bunch of keys in an office. An employee is given the key only to their own room (least privilege), not a master key. The master key is in a safe and used with an entry in a log (`sudo`). The front door is locked with a lock that cannot be picked by guessing (SSH keys instead of passwords), and no side doors are left open (extra ports). Once a month the building manager walks round and checks that there are no unlocked rooms or extra keys. That walk is the audit.

```mermaid
flowchart LR
    A["audit"] --> B["file permissions"]
    A --> C["SUID"]
    A --> D["UID 0"]
    A --> E["ports"]
    B & C & D & E --> F["fix"]
    F --> G["re-check"]
```

## A scenario: auditing a sloppy server

On a training server (a disposable Ubuntu 26.04 container with `iproute2` and `netcat-openbsd`) four pieces of carelessness are introduced on purpose: the file `/srv/shop/.env` with a password is writable by everyone (`666`); a copy of `cp` got the SUID bit; besides `root` there is a second user with UID 0 (`toor`); a service listens on port 9999 on all interfaces. First the script checks what an ordinary user `intern` sees, then the audit runs, then the fixes:

```bash
apt-get update -qq >/dev/null 2>&1; apt-get install -y -qq iproute2 netcat-openbsd >/dev/null 2>&1
mkdir -p /srv/shop; cd /srv/shop
# a deliberately sloppy server
echo 'DB_PASSWORD=secret' > /srv/shop/.env; chmod 666 /srv/shop/.env
useradd -m -s /bin/bash intern
cp /bin/cp /usr/local/bin/mycp; chmod u+s /usr/local/bin/mycp
echo 'toor:x:0:0::/root:/bin/bash' >> /etc/passwd
(nc -l -p 9999 -k > /dev/null &) ; sleep 1

echo "=== before: what an ordinary user can read"; su intern -c 'cat /srv/shop/.env'
echo "=== audit"
echo "--- world-writable files in /srv"
find /srv -type f -perm -o+w -printf '%m %p\n'
echo "--- SUID files outside the standard set"
find / -xdev -type f -perm -4000 2>/dev/null | grep -v -E '^/(usr/bin|bin|usr/lib|usr/sbin)/' 
echo "--- accounts with UID 0"
awk -F: '$3==0 {print $1}' /etc/passwd
echo "--- listeners on all interfaces"
ss -ltnH | awk '{print $4}' | grep -E '^(0\.0\.0\.0|\*|\[::\]):' 

echo "=== fix"
chmod 600 /srv/shop/.env; stat -c '%a %U %n' /srv/shop/.env
chmod u-s /usr/local/bin/mycp; find /usr/local/bin -perm -4000 | wc -l
sed -i '/^toor:/d' /etc/passwd; awk -F: '$3==0 {print $1}' /etc/passwd
su intern -c 'cat /srv/shop/.env' 2>&1; echo "exit=$?"
```

```text
=== before: what an ordinary user can read
DB_PASSWORD=secret
=== audit
--- world-writable files in /srv
666 /srv/shop/.env
--- SUID files outside the standard set
/usr/local/bin/mycp
--- accounts with UID 0
root
toor
--- listeners on all interfaces
0.0.0.0:9999
=== fix
600 root /srv/shop/.env
0
root
cat: /srv/shop/.env: Permission denied
exit=1
```

### Walkthrough

- The ordinary user `intern` read `.env` and saw the password: permissions `666` allow reading and writing for everyone. Secrets must be accessible only to the owner and the service, `600` or `640`.
- `find /srv -type f -perm -o+w` looks for files writable by "others" (`-o+w`) and shows `666 /srv/shop/.env`. Any local user could not only read but also replace the file.
- Files with the SUID bit run with the owner's rights, that is root. The search `-perm -4000` outside the standard directories found `/usr/local/bin/mycp`: a SUID copy of `cp` lets any user read and overwrite files on behalf of root. Any unexpected SUID file is a cause for alarm.
- An account with UID 0 equals root regardless of the name: `awk -F: '$3==0'` found a second one, `toor`. Such an entry is a classic "back door".
- `ss -ltnH` shows listening sockets; the address `0.0.0.0:9999` means reachable from any interface, unlike `127.0.0.1` ([networking](../10-networking/basics.en.md)). An unneeded service is disabled or bound to loopback, the rest closed with a firewall.
- After the fixes (`chmod 600`, `chmod u-s`, removing `toor`) only the owner reads the file: `intern` gets `Permission denied`, there are no SUID files outside the standard directories, and only `root` has UID 0.

## Three layers of defence

Security is built in layers so that a mistake in one does not open everything. The first layer is identification: who logs in (SSH keys, no shared accounts, locking unused users). The second is authorisation: what a logged-in user may do (file permissions, `sudo`, groups). The third is limiting consequences: if a service is broken into after all, it runs without root, sees only its own files and listens only on the needed port. The audit in the scenario checks all three layers: `toor` and `.env` belong to the first two, SUID and the open port to the third.

Updates close known vulnerabilities and are therefore more important than any setting: security packages are installed regularly, preferably automatically ([packages](../07-packages/basics.en.md)). A firewall by default denies incoming connections and allows only the needed ports. Login logs (`/var/log/auth.log` or `journalctl -u ssh`) show password-guessing attempts; if password login is off such attempts are harmless, but they show that the server is already being scanned.

## Where to keep secrets

Passwords and keys are not put in a repository, in a container image or in files with open permissions. The minimum: a `.env` file outside the repository with permissions `600`, owned by the service user; better a secrets manager or variables passed by the orchestrator. A file with a secret ends up in backups and logs, so permissions of copies are checked too. If a secret was ever accessible to outsiders it is considered compromised and changed, not just closed off by permissions: the old value could have been read. In the scenario an ordinary user read the password from `.env`, so after fixing permissions it should also have been replaced.

## The order of safe changes

Security changes that can cut off access are made in this order: open a second session, make the edit, check the configuration (`sshd -t`, `visudo -cf`), apply it, check the login with a new session and only then close the old one. This way a mistake in `sshd_config` or `sudoers` does not turn into losing the server. Each change is recorded: what, why and how to roll it back.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a service must run without root | a dedicated system user | limits damage on a break-in |
| an admin needs one command as root | a rule in `/etc/sudoers.d/` through `visudo` | minimum rights and a log |
| protect remote login | keys, `PermitRootLogin no`, `PasswordAuthentication no` | no password guessing |
| close extra ports | disable the service, bind to loopback, a firewall | smaller attack surface |
| find carelessness | an audit with `find`, `awk`, `ss` | quick and nothing to install |
| restrict a process beyond permissions | AppArmor, capabilities, seccomp | ([advanced theory](advanced.en.md)) |

Comparison: a manual audit suits a small server and understanding the mechanics. For a fleet of machines, automatic scanners and policies (for example CIS Benchmarks) and configuration management are taken, so that carelessness does not reappear. In containers the same ideas are expressed by `securityContext` and [Pod Security](../../../kubernetes/modules/17-security/basics.en.md) in Kubernetes.

## Try it yourself

1. Why is a SUID `cp` file in `/usr/local/bin` dangerous?
2. Why is a user `toor` with UID 0 as dangerous as `root`?
3. What does the address `127.0.0.1:9999` instead of `0.0.0.0:9999` in `ss` show?

<details>
<summary>Answers</summary>

1. The SUID bit makes a program run with the file owner's rights, that is root. A copying program with that bit reads and overwrites any files of the system as root for any user.
2. The kernel checks the numeric UID, not the name. Any login as `toor` gives the same rights as `root`.
3. The service listens only on the loopback interface: it can be reached from the server itself but not over the network ([networking](../10-networking/basics.en.md)).

</details>

## Summary

- The principle of least privilege: each user and service has only the needed rights, services get dedicated system users.
- `sudo` is limited to specific commands in `/etc/sudoers.d/`, and files are edited only through `visudo`.
- SSH is protected by refusing root and password login (`sshd -T` shows the effective values).
- An audit for carelessness: world-accessible files, extra SUID, extra UID 0, ports listening on all interfaces.
- Fix and re-check close the loop; automation is needed when there are many machines.

**Next:** permissions and ports restrict a process from outside, and isolation from inside is created by the kernel and containers. [Module 17](../17-namespaces-and-cgroups/basics.en.md) shows namespaces and cgroups.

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
