---
title: "Упражнения: SSH"
lang: ru
track: linux
kind: module
doc: exercises
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-03
---

# Упражнения: SSH

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Вход по ключу

**Задача:** на стенде создайте ключ ed25519, разместите его на сервере и выполните `hostname` без пароля.

**Ожидаемый результат:** `server`.

<details><summary>Подсказка</summary>

`ssh-keygen`, `ssh-copy-id` (на стенде через `sshpass`).

</details>

<details><summary>Решение</summary>

```bash
ssh-keygen -t ed25519 -N "" -f ~/.ssh/id_ed25519 -q
sshpass -p pass123 ssh-copy-id -o StrictHostKeyChecking=accept-new ann@server
ssh -n ann@server hostname
```

</details>

## 2. 🟡 Псевдоним

**Задача:** заведите в `~/.ssh/config` хост `web` и покажите итоговые `user` и `hostname`.

**Ожидаемый результат:** `user ann`, `hostname server`.

<details><summary>Подсказка</summary>

`ssh -G web`.

</details>

<details><summary>Решение</summary>

```bash
cat > ~/.ssh/config <<'EOF'
Host web
    HostName server
    User ann
    IdentityFile ~/.ssh/id_ed25519
    ServerAliveInterval 30
EOF
chmod 600 ~/.ssh/config
ssh -G web | grep -E '^(user|hostname) '
```

</details>

## 3. 🟡 Туннель

**Задача:** доберитесь до сервиса, слушающего только `127.0.0.1:18090` на сервере, через локальный порт 18091.

**Ожидаемый результат:** `secret page`.

<details><summary>Подсказка</summary>

`ssh -f -N -L`.

</details>

<details><summary>Решение</summary>

```bash
ssh -f -N -L 18091:127.0.0.1:18090 web
sleep 0.5
curl -s localhost:18091
pkill -f 'ssh -f -N -L 18091'
```

</details>

## 4. 🔴 Синхронизация с удалением

**Задача:** синхронизируйте каталог `proj` на сервер, удалите локальный файл и посмотрите, что `--delete` сделает на сервере, сначала в режиме `--dry-run`.

**Ожидаемый результат:** `deleting a.txt`, затем на сервере только `c.txt` и `sub/b.txt`.

<details><summary>Подсказка</summary>

`rsync -a`, `--delete`, `--dry-run`, косая черта в конце источника.

</details>

<details><summary>Решение</summary>

```bash
mkdir -p proj/sub; echo one > proj/a.txt; echo two > proj/sub/b.txt
rsync -a proj/ web:backup/
echo three > proj/c.txt; rm proj/a.txt
rsync -av --delete --dry-run proj/ web:backup/
rsync -a --delete proj/ web:backup/
ssh -n web 'find backup -type f | sort'
```

</details>
