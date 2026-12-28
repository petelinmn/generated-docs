---
title: "Practicum: users and groups"
lang: en
track: linux
kind: module
doc: practice
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-28
---

# Practicum: users and groups

🌐 [Русский](practice.ru.md) · **English**

Accounts, the passwd and shadow files, groups, passwords and a restricted sudo rule. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq sudo > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Part 1. Who am I and a new user

```bash
id; whoami
useradd -m -s /bin/bash ann; id ann
getent passwd ann
getent group ann
ls -l /etc/passwd /etc/shadow | cut -c1-30
```

```text
uid=0(root) gid=0(root) groups=0(root)
root
uid=1001(ann) gid=1001(ann) groups=1001(ann)
ann:x:1001:1001::/home/ann:/bin/bash
ann:x:1001:
-rw-r--r-- 1 root root   925 D
-rw-r----- 1 root shadow 527 D
```

## Part 2. Passwords

```bash
passwd -S ann                       # L = locked, no password yet
echo "ann:s3cret" | chpasswd; passwd -S ann
passwd -l ann; passwd -S ann
passwd -u ann; passwd -S ann
```

```text
ann L 2026-12-28 0 99999 7 -1
ann P 2026-12-28 0 99999 7 -1
passwd: password changed.
ann L 2026-12-28 0 99999 7 -1
passwd: password changed.
ann P 2026-12-28 0 99999 7 -1
```

## Part 3. Groups

```bash
groupadd devs; usermod -aG devs ann; id ann
useradd -m bob; usermod -aG devs bob; getent group devs
gpasswd -d bob devs; getent group devs
```

```text
uid=1001(ann) gid=1001(ann) groups=1001(ann),1002(devs)
devs:x:1002:ann,bob
Removing user bob from group devs
devs:x:1002:ann
```

## Part 4. A restricted sudo rule

sudoers files are checked with `visudo -c`: a mistake in them can lock everyone out.

```bash
groupadd shopops; usermod -aG shopops ann
su ann -c 'sudo -n whoami'                        # no rule yet
echo '%shopops ALL=(root) NOPASSWD: /usr/bin/id' > /etc/sudoers.d/shopops
chmod 440 /etc/sudoers.d/shopops
visudo -c -f /etc/sudoers.d/shopops
su - ann -c 'sudo -l | tail -2'
su - ann -c 'sudo -n id -un'                      # the allowed command
su - ann -c 'sudo -n whoami'                      # any other command is refused
echo '%shopops ALL=(root) NOPASSWD /usr/bin/id' > /tmp/bad
visudo -c -f /tmp/bad                             # a broken file is caught before it is installed
```

```text
sudo: I'm sorry ann. I'm afraid I can't do that
/etc/sudoers.d/shopops: parsed OK
User ann may run the following commands on learn:
    (root) NOPASSWD: /usr/bin/id
root
sudo: I'm sorry ann. I'm afraid I can't do that
/tmp/bad:1:30: syntax error: expecting ':' but found '/'
%shopops ALL=(root) NOPASSWD /usr/bin/id
                             ^
visudo: invalid sudoers file
```

## Part 5. Removal

```bash
userdel ann; ls -d /home/ann; getent passwd ann; echo "exit=$?"    # the home directory stays
userdel -r bob 2>/dev/null; ls -d /home/bob
```

```text
/home/ann
exit=2
ls: cannot access '/home/bob': No such file or directory
```

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
