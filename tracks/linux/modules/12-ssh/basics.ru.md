---
title: "SSH: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-03
---

# SSH: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [пользователей](../08-users-and-groups/basics.ru.md) и [сеть](../10-networking/basics.ru.md). Вывод получен на двух контейнерах Ubuntu 26.04 с OpenSSH 10.2p1: сервер `server` (пользователь `ann`) и клиент `client` (пользователь `me`) в общей сети:

```dockerfile
FROM ubuntu:26.04
ENV DEBIAN_FRONTEND=noninteractive
RUN apt-get update && apt-get install -y --no-install-recommends openssh-server openssh-client rsync netcat-openbsd curl procps && rm -rf /var/lib/apt/lists/* && mkdir -p /run/sshd
CMD ["/usr/sbin/sshd","-D","-e"]
```

```bash
docker build -t learn/ssh:1 .
docker network create learn-ssh
docker run -d --name learn-sshd --hostname server --network learn-ssh learn/ssh:1
docker run -d --name learn-sshc --hostname client --network learn-ssh learn/ssh:1 sleep infinity
docker exec learn-sshd bash -c 'useradd -m -s /bin/bash ann; echo ann:pass123 | chpasswd'
docker exec learn-sshc bash -c 'apt-get update && apt-get install -y sshpass; useradd -m -s /bin/bash me'
docker exec -it -u me learn-sshc bash
```

Уборка: `docker rm -f learn-sshd learn-sshc; docker network rm learn-ssh`.

> ⚠️ Пароль `pass123` и `sshpass` — только для одноразового стенда. На реальных серверах вход по паролю отключают.

## Первое подключение и ключ хоста

```console
$ ssh -o BatchMode=yes ann@server true; echo exit=$?
Host key verification failed.
exit=255
$ ssh-keyscan -t ed25519 server 2>/dev/null | cut -c1-40
# server:22 SSH-2.0-OpenSSH_10.2p1 Ubunt
server ssh-ed25519 AAAAC3NzaC1lZDI1NTE5A
```

Клиент не знает ключ хоста `server`. Интерактивно `ssh` спросит, доверять ли отпечатку; в режиме `BatchMode` спрашивать некого, и подключение отклонено (код 255 — ошибка самого `ssh`). Отпечаток стоит сверить с тем, что сообщил администратор.

## Ключи пользователя

```console
$ ssh-keygen -t ed25519 -N "" -C "me@client" -f ~/.ssh/id_ed25519 -q
$ ls -l ~/.ssh | tail -n +2 | awk '{print $1, $NF}'
-rw------- id_ed25519
-rw-r--r-- id_ed25519.pub
$ sshpass -p pass123 ssh-copy-id -o StrictHostKeyChecking=accept-new ann@server 2>&1 | grep '^Number'
Number of key(s) added: 1
$ ssh ann@server "hostname; id -un; stat -c %a ~/.ssh ~/.ssh/authorized_keys"
server
ann
700
600
```

- `ed25519` — современный тип ключа, короткий и быстрый. `-N ""` — без парольной фразы (только для стенда), на практике ставьте фразу и используйте агент.
- `ssh-copy-id` дописывает публичный ключ в `~/.ssh/authorized_keys` на сервере и выставляет права. `sshpass` нужен здесь только чтобы ввести пароль неинтерактивно.
- `accept-new` принимает ключ нового хоста, но откажет, если известный ключ изменился.

## Команды на сервере

```console
$ ssh ann@server "exit 5"; echo exit=$?
exit=5
```

`ssh хост команда` выполняет команду и возвращает её код выхода, поэтому `ssh` удобно использовать в скриптах.

## ~/.ssh/config

```text
Host web
    HostName server
    User ann
    IdentityFile ~/.ssh/id_ed25519
    ServerAliveInterval 30
```

```console
$ ssh web hostname
server
$ ssh -G web | grep -E "^(hostname|user|port|serveraliveinterval) "
user ann
hostname server
port 22
serveraliveinterval 30
```

`ssh -G` показывает итоговые настройки для хоста — удобно для отладки конфигурации. Права на `~/.ssh/config` — `600`.

## Типичные ошибки новичков

- ❌ Отвечать `yes` на отпечаток не глядя → ✅ сверять отпечаток с источником.
- ❌ Копировать приватный ключ на сервер → ✅ на сервер — только `.pub`.
- ❌ Права `644` на приватный ключ → ✅ `600` (см. [продвинутую теорию](advanced.ru.md#права-и-отладка)).
- ❌ Длинные команды `ssh -i … -p … user@host` → ✅ `~/.ssh/config`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [08 · Пользователи и группы](../08-users-and-groups/basics.ru.md)

## Источники

- [ssh(1) — OpenBSD manual](https://man.openbsd.org/ssh)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen)
- [ssh_config(5)](https://man.openbsd.org/ssh_config)
- [ssh-copy-id(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/ssh-copy-id.1.html)
