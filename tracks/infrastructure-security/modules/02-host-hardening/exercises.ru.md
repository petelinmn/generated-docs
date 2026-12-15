---
title: "Упражнения: усиление хоста Linux"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
status: draft
updated: 2026-12-15
---

# Упражнения: усиление хоста Linux

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Права

Создайте файл с правами `600` и каталог `700` и проверьте `stat -c '%a %n'`.

<details><summary>Подсказка</summary>

`umask 077` или `chmod`.

</details>

<details><summary>Решение</summary>

`umask 077; touch f; mkdir d; stat -c '%a %n' f d` → `600 f`, `700 d`.

</details>

## 2. Аудит sshd

Прогоните аудит на конфигурации с `PermitRootLogin yes` и `MaxAuthTries 6`. Что вернёт?

<details><summary>Подсказка</summary>

Две находки.

</details>

<details><summary>Решение</summary>

`permitrootlogin: yes (want no)` и `maxauthtries: 6 > 3` (плюс «не задано» для опций, которых нет).

</details>

## 3. Параметры ядра

Прочитайте `kernel.dmesg_restrict` и решите, нужно ли его менять и как сохранить.

<details><summary>Подсказка</summary>

`sysctl`, `/etc/sysctl.d`.

</details>

<details><summary>Решение</summary>

Если `0`, поставить `1`: `sysctl -w kernel.dmesg_restrict=1` и строка в файле `/etc/sysctl.d/90-hardening.conf`, чтобы пережило перезагрузку.

</details>

## 4. Setuid

Как найти setuid-программы и что с ними делать?

<details><summary>Подсказка</summary>

`find -perm -4000`.

</details>

<details><summary>Решение</summary>

`find / -xdev -perm -4000 -type f`; сравнить с эталонным списком, лишние убрать (`chmod u-s`) или удалить пакет.

</details>
