---
title: "Упражнения: Hardening SSH"
lang: ru
track: linux
kind: recipe
doc: exercises
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# Упражнения: Hardening SSH

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Проверить значение

**Задача:** выведите действующее `LoginGraceTime`.

**Ожидаемый результат:** `logingracetime 30`.

<details><summary>Подсказка</summary>

`sshd -T`.

</details>

<details><summary>Решение</summary>

```console
$ sshd -T | grep '^logingracetime'
logingracetime 30
```

</details>

## 2. Пустить пользователя

**Задача:** дайте `deploy` право входа через группу.

**Ожидаемый результат:** группа `ssh-users` у `deploy`.

<details><summary>Подсказка</summary>

`usermod -aG`.

</details>

<details><summary>Решение</summary>

```console
$ usermod -aG ssh-users deploy
$ id -nG deploy
deploy ssh-users
```

</details>

## 3. Отпечаток ключа

**Задача:** выведите тип и комментарий своего публичного ключа.

**Ожидаемый результат:** `admin@laptop (ED25519)`.

<details><summary>Подсказка</summary>

`ssh-keygen -lf`.

</details>

<details><summary>Решение</summary>

```console
$ ssh-keygen -lf ~/.ssh/id_ed25519.pub | awk '{print $3, $4}'
admin@laptop (ED25519)
```

</details>
