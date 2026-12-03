---
title: "Упражнения: Пакеты"
lang: ru
track: linux
kind: module
doc: exercises
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-03
---

# Упражнения: Пакеты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Владелец файла

**Задача:** установите `tree` и выясните, какому пакету принадлежит `/usr/bin/tree`.

**Ожидаемый результат:** `tree: /usr/bin/tree`.

<details><summary>Подсказка</summary>

`apt-get update`, `apt-get install`, `dpkg -S`.

</details>

<details><summary>Решение</summary>

```bash
apt-get update -qq
apt-get install -y tree
dpkg -S /usr/bin/tree
```

</details>

## 2. 🟡 remove и purge

**Задача:** поставьте `nano`, удалите его через `remove`, покажите состояние и конфигурацию, затем выполните `purge`.

**Ожидаемый результат:** после `remove` — `rc` и `/etc/nanorc`; после `purge` — файла нет.

<details><summary>Подсказка</summary>

`dpkg -l nano`, `ls /etc/nanorc`.

</details>

<details><summary>Решение</summary>

```bash
apt-get update -qq
apt-get install -y nano
apt-get remove -y nano
dpkg -l nano | tail -1 | cut -c1-30
ls /etc/nanorc
apt-get purge -y nano
dpkg -l nano
ls /etc/nanorc
```

</details>

## 3. 🟡 Что будет установлено

**Задача:** смоделируйте установку `jq` и выведите, какие пакеты будут добавлены.

**Ожидаемый результат:** строки `Inst` для `libonig5`, `libjq1`, `jq`.

<details><summary>Подсказка</summary>

`apt-get -s install`.

</details>

<details><summary>Решение</summary>

```bash
apt-get update -qq
apt-get -s install jq | grep '^Inst' | cut -d' ' -f1,2
```

</details>

## 4. 🔴 Пакет по файлу

**Задача:** в Fedora поставьте `tree` и выясните пакет по пути `/usr/bin/tree`, затем удалите пакет.

**Ожидаемый результат:** `tree-2.3.1-2.fc45.x86_64` (версия может отличаться), затем `package tree is not installed`.

<details><summary>Подсказка</summary>

Контейнер `fedora:latest`; `dnf install`, `rpm -qf`, `dnf remove`.

</details>

<details><summary>Решение</summary>

```bash
# inside: docker run --rm -it fedora:latest bash
dnf -q install -y tree
rpm -qf /usr/bin/tree
dnf -q remove -y tree
rpm -q tree
```

</details>
