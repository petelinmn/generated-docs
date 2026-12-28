---
title: "SSH: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-28
---

# SSH: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков на том же стенде. На сервере запущен тестовый HTTP-сервис, слушающий только `127.0.0.1:18090`.

## Локальный туннель

```console
$ curl -s --max-time 2 server:18090; echo exit=$?
exit=7
$ ssh -f -N -L 18091:127.0.0.1:18090 web; sleep 0.5; curl -s localhost:18091
secret page
$ pkill -f "ssh -f -N -L 18091"
```

- Напрямую сервис недоступен (код 7 — отказ): он слушает только локальный адрес сервера.
- `-L 18091:127.0.0.1:18090` — локальный порт 18091 ведёт в `127.0.0.1:18090` **с точки зрения сервера**.
- `-N` — без команды, `-f` — уйти в фон после подключения.
- Обратный туннель `-R` открывает порт на сервере, ведущий к клиенту; `-D` — SOCKS-прокси.

## Копирование: scp и rsync

```console
$ scp -q proj/a.txt web:/tmp/a.txt && ssh web cat /tmp/a.txt
one
$ rsync -a proj/ web:backup/ && ssh web "find backup -type f | sort"
backup/a.txt
backup/sub/b.txt
$ echo three > proj/c.txt; rm proj/a.txt; rsync -av --delete --dry-run proj/ web:backup/ | grep -vE "^(sending|sent|total|$)"
deleting a.txt
c.txt
$ rsync -a --delete proj/ web:backup/; ssh web "find backup -type f | sort"
backup/c.txt
backup/sub/b.txt
$ rsync -a proj web:copy2/; ssh web "find copy2 -type f | sort"
copy2/proj/c.txt
copy2/proj/sub/b.txt
```

- `rsync -a` — архивный режим (рекурсивно, с правами и временем), передаются только изменения.
- `--delete` удаляет на приёмнике то, чего нет в источнике; сначала проверяйте с `--dry-run`.
- **Косая черта в конце источника важна:** `proj/` копирует содержимое, `proj` — сам каталог.

## Права и отладка

```console
$ chmod 644 ~/.ssh/id_ed25519; ssh -o BatchMode=yes web true 2>&1 | head -3
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
@         WARNING: UNPROTECTED PRIVATE KEY FILE!          @
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
$ chmod 600 ~/.ssh/id_ed25519
$ ssh -v web true 2>&1 | grep -E "Authenticating|Server accepts key" | sed "s/ SHA256:.*//"
debug1: Authenticating to server:22 as 'ann'
debug1: Server accepts key: /home/me/.ssh/id_ed25519 ED25519
```

`ssh` отказывается использовать приватный ключ, доступный другим. `-v` (до `-vvv`) показывает, какие ключи пробуются и что ответил сервер — первый шаг при «Permission denied».

## Агент

```console
$ eval "$(ssh-agent -s)" >/dev/null; ssh-add ~/.ssh/id_ed25519
Identity added: /home/me/.ssh/id_ed25519 (me@client)
$ ssh-add -l | sed "s/SHA256:[^ ]*/SHA256:.../"
256 SHA256:... me@client (ED25519)
```

Агент держит расшифрованные ключи в памяти, чтобы не вводить парольную фразу при каждом подключении.

## Настройка сервера

```console
$ sshd -T | grep -E "^(passwordauthentication|permitrootlogin|pubkeyauthentication|port) "
port 22
permitrootlogin prohibit-password
pubkeyauthentication yes
passwordauthentication yes
$ grep -n "^Include" /etc/ssh/sshd_config
24:Include /etc/ssh/sshd_config.d/*.conf
```

Файл `/etc/ssh/sshd_config.d/50-hardening.conf`:

```text
PasswordAuthentication no
PermitRootLogin no
AllowUsers ann
```

```console
$ sshd -t; echo exit=$?
exit=0
$ sshd -T | grep -E "^(passwordauthentication|permitrootlogin|allowusers) "
permitrootlogin no
passwordauthentication no
allowusers ann
```

После перечитывания конфигурации (`systemctl reload ssh` на обычной системе; на стенде — `kill -HUP` главного процесса `sshd`):

```console
$ sshpass -p pass123 ssh -o PubkeyAuthentication=no ann@server true; echo exit=$?
ann@server: Permission denied (publickey).
exit=255
$ ssh web id -un
ann
```

Вход по паролю отключён, по ключу работает. `sshd -T` показывает итоговые значения, `sshd -t` проверяет синтаксис.

## Лучшие практики

- Только ключи, вход root запрещён, `AllowUsers`/`AllowGroups`.
- Свои настройки — в `/etc/ssh/sshd_config.d/`, проверка `sshd -t` перед перезагрузкой.
- Меняя настройки удалённо, держите открытой вторую сессию.
- Парольная фраза на ключе и агент; разные ключи для разных задач.
- `rsync --dry-run` перед `--delete`.

## Частые ошибки

- ❌ Перезапустить `sshd` с ошибкой в конфигурации → ✅ `sshd -t` сначала.
- ❌ Удалить строку из `known_hosts` при каждом предупреждении → ✅ выяснить, почему ключ сменился.
- ❌ `rsync src dst` без понимания косой черты → ✅ `src/` для содержимого.
- ❌ Открывать сервис наружу ради доступа → ✅ туннель `-L`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [ssh(1): -L, -R, -D](https://man.openbsd.org/ssh)
- [ssh-agent(1)](https://man.openbsd.org/ssh-agent)
- [rsync(1)](https://download.samba.org/pub/rsync/rsync.1)
- [Ubuntu Server: OpenSSH server](https://documentation.ubuntu.com/server/how-to/security/openssh-server/)
