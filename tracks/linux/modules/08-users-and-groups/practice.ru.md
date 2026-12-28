---
title: "Практикум: пользователи и группы"
lang: ru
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

# Практикум: пользователи и группы

🌐 **Русский** · [English](practice.en.md)

Учётные записи, файлы passwd и shadow, группы, пароли и ограниченное правило sudo. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Всё выполняется в одноразовом контейнере без особых привилегий: ваша система не меняется, а `exit` удаляет контейнер вместе со всем созданным. Первая команда набирается на своей машине (нужен Docker), остальные — уже внутри контейнера, под `root`.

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

## Часть 1. Кто я и новый пользователь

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

## Часть 2. Пароли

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

## Часть 3. Группы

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

## Часть 4. Ограниченное правило sudo

Файлы sudoers проверяют `visudo -c` до того, как они начнут действовать: ошибка в них может лишить прав всех.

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

## Часть 5. Удаление

```bash
userdel ann; ls -d /home/ann; getent passwd ann; echo "exit=$?"    # the home directory stays
userdel -r bob 2>/dev/null; ls -d /home/bob
```

```text
/home/ann
exit=2
ls: cannot access '/home/bob': No such file or directory
```

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
