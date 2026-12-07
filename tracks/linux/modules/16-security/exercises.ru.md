---
title: "Упражнения: Безопасность"
lang: ru
track: linux
kind: module
doc: exercises
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-07
---

# Упражнения: Безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Точечный sudo

**Задача:** разрешите пользователю `ops` только `systemctl status ssh` и проверьте синтаксис правила.

**Ожидаемый результат:** `parsed OK`.

<details><summary>Подсказка</summary>

полный путь к `systemctl`.

</details>

<details><summary>Решение</summary>

```console
$ echo 'ops ALL=(root) NOPASSWD: /usr/bin/systemctl status ssh' > /lab/ops && visudo -cf /lab/ops
/lab/ops: parsed OK
```

</details>

## 2. Найти опасные права

**Задача:** найдите в `/lab` файлы, доступные на запись всем.

**Ожидаемый результат:** список путей.

<details><summary>Подсказка</summary>

`find -perm -0002`.

</details>

<details><summary>Решение</summary>

```console
$ touch /lab/open.cfg && chmod 666 /lab/open.cfg
$ find /lab -type f -perm -0002
/lab/open.cfg
```

</details>

## 3. Приватный файл

**Задача:** создайте файл, читаемый только владельцем, не вызывая `chmod`.

**Ожидаемый результат:** права 600.

<details><summary>Подсказка</summary>

`umask`.

</details>

<details><summary>Решение</summary>

```console
$ (umask 077; echo secret > /lab/token); stat -c '%a' /lab/token
600
```

</details>
