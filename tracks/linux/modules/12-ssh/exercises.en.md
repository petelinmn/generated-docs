---
title: "Exercises: SSH"
lang: en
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

# Exercises: SSH

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Key login

**Task:** on the lab create an ed25519 key, install it on the server and run `hostname` without a password.

**Expected result:** `server`.

<details><summary>Hint</summary>

`ssh-keygen`, `ssh-copy-id` (on the lab through `sshpass`).

</details>

<details><summary>Solution</summary>

```bash
ssh-keygen -t ed25519 -N "" -f ~/.ssh/id_ed25519 -q
sshpass -p pass123 ssh-copy-id -o StrictHostKeyChecking=accept-new ann@server
ssh -n ann@server hostname
```

</details>

## 2. 🟡 An alias

**Task:** add host `web` to `~/.ssh/config` and show the resulting `user` and `hostname`.

**Expected result:** `user ann`, `hostname server`.

<details><summary>Hint</summary>

`ssh -G web`.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 A tunnel

**Task:** reach the service listening only on the server's `127.0.0.1:18090` through local port 18091.

**Expected result:** `secret page`.

<details><summary>Hint</summary>

`ssh -f -N -L`.

</details>

<details><summary>Solution</summary>

```bash
ssh -f -N -L 18091:127.0.0.1:18090 web
sleep 0.5
curl -s localhost:18091
pkill -f 'ssh -f -N -L 18091'
```

</details>

## 4. 🔴 Sync with deletion

**Task:** sync directory `proj` to the server, delete a local file and see what `--delete` would do on the server, first with `--dry-run`.

**Expected result:** `deleting a.txt`, then only `c.txt` and `sub/b.txt` on the server.

<details><summary>Hint</summary>

`rsync -a`, `--delete`, `--dry-run`, the trailing slash on the source.

</details>

<details><summary>Solution</summary>

```bash
mkdir -p proj/sub; echo one > proj/a.txt; echo two > proj/sub/b.txt
rsync -a proj/ web:backup/
echo three > proj/c.txt; rm proj/a.txt
rsync -av --delete --dry-run proj/ web:backup/
rsync -a --delete proj/ web:backup/
ssh -n web 'find backup -type f | sort'
```

</details>
