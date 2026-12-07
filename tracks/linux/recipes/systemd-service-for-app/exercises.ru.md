---
title: "Упражнения: systemd-сервис для приложения"
lang: ru
track: linux
kind: recipe
doc: exercises
slug: systemd-service-for-app
part: 2
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# Упражнения: systemd-сервис для приложения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Узнать PID и пользователя

**Задача:** выведите пользователя главного процесса сервиса.

**Ожидаемый результат:** пользователь, отличный от `root`.

<details><summary>Подсказка</summary>

`systemctl show -p MainPID --value`.

</details>

<details><summary>Решение</summary>

```console
$ ps -o user= -p $(systemctl show hello -p MainPID --value)
61895
```

</details>

## 2. Повысить лимит

**Задача:** добавьте drop-in с `MemoryMax=300M` и проверьте значение.

**Ожидаемый результат:** 314572800 байт.

<details><summary>Подсказка</summary>

файл в `hello.service.d`.

</details>

<details><summary>Решение</summary>

```console
$ printf '%s\n' '[Service]' 'MemoryMax=300M' > /etc/systemd/system/hello.service.d/mem.conf
$ systemctl daemon-reload
$ systemctl show hello -p MemoryMax
MemoryMax=314572800
```

</details>

## 3. Проверить автозапуск

**Задача:** отключите и снова включите автозапуск, показывая состояние.

**Ожидаемый результат:** `disabled`, затем `enabled`.

<details><summary>Подсказка</summary>

`is-enabled`.

</details>

<details><summary>Решение</summary>

```console
$ systemctl disable hello 2>/dev/null; systemctl is-enabled hello
disabled
$ systemctl enable hello 2>/dev/null; systemctl is-enabled hello
enabled
```

</details>
