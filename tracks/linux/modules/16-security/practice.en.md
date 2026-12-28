---
title: "Practicum: security"
lang: en
track: linux
kind: module
doc: practice
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-28
---

# Practicum: security

🌐 [Русский](practice.ru.md) · **English**

Least privilege, a restricted sudo, SSH server settings and a small audit of a deliberately misconfigured machine. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq sudo openssh-server iproute2 netcat-openbsd procps > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Part 1. An ordinary user and sudo

```bash
useradd -m -s /bin/bash deploy
id deploy
passwd -S deploy | awk '{print $1, $2}'                   # L: no password login
su deploy -c 'cat /etc/shadow'; echo "exit=$?"
echo 'deploy ALL=(root) NOPASSWD: /usr/bin/ls /root' > /etc/sudoers.d/deploy
chmod 440 /etc/sudoers.d/deploy
visudo -cf /etc/sudoers.d/deploy
su deploy -c 'sudo -n /usr/bin/ls /root && echo allowed'
su deploy -c 'sudo -n /usr/bin/cat /etc/shadow' 2>&1 | tail -1
sudo -l -U deploy | tail -2
```

```text
uid=1001(deploy) gid=1001(deploy) groups=1001(deploy)
deploy L
cat: /etc/shadow: Permission denied
exit=1
/etc/sudoers.d/deploy: parsed OK
allowed
sudo: I'm sorry deploy. I'm afraid I can't do that
User deploy may run the following commands on learn:
    (root) NOPASSWD: /usr/bin/ls /root
```

## Part 2. SSH server settings

```bash
mkdir -p /run/sshd && ssh-keygen -A > /dev/null
printf '%s\n' 'PermitRootLogin no' 'PasswordAuthentication no' 'X11Forwarding no' > /etc/ssh/sshd_config.d/10-hardening.conf
sshd -t && echo config-ok                                 # check before restarting the server
sshd -T | grep -E '^(permitrootlogin|passwordauthentication|x11forwarding|maxauthtries)'
```

```text
config-ok
maxauthtries 6
permitrootlogin no
passwordauthentication no
x11forwarding no
```

## Part 3. A deliberately sloppy setup

All of this is done in a disposable container only: a SUID copy of `cp` and a second user with UID 0 are security holes.

```bash
mkdir -p /srv/shop
echo 'DB_PASSWORD=secret' > /srv/shop/.env; chmod 666 /srv/shop/.env
useradd -m -s /bin/bash intern
cp /bin/cp /usr/local/bin/mycp; chmod u+s /usr/local/bin/mycp
echo 'toor:x:0:0::/root:/bin/bash' >> /etc/passwd
(nc -l -k 9999 > /dev/null &); sleep 1
su intern -c 'cat /srv/shop/.env'
```

```text
DB_PASSWORD=secret
```

## Part 4. The audit

```bash
find /srv -type f -perm -o+w -printf '%m %p\n'                   # world-writable files
find / -xdev -type f -perm -4000 2>/dev/null | grep -v -E '^/(usr/bin|bin|usr/lib|usr/sbin)/'   # unusual SUID files
awk -F: '$3==0 {print $1}' /etc/passwd                           # accounts with UID 0
ss -ltnH | awk '{print $4}' | grep -E '^(0\.0\.0\.0|\*|\[::\]):'  # listening on all interfaces
```

```text
666 /srv/shop/.env
/usr/local/bin/mycp
root
toor
0.0.0.0:9999
```

## Part 5. The fix

```bash
chmod 600 /srv/shop/.env; stat -c '%a %U %n' /srv/shop/.env
chmod u-s /usr/local/bin/mycp; find /usr/local/bin -perm -4000 | wc -l
sed -i '/^toor:/d' /etc/passwd; awk -F: '$3==0 {print $1}' /etc/passwd
pkill nc; sleep 0.5; ss -ltnH | wc -l
su intern -c 'cat /srv/shop/.env'; echo "exit=$?"
```

```text
600 root /srv/shop/.env
0
root
0
cat: /srv/shop/.env: Permission denied
exit=1
```

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
