---
title: "Упражнения: Пользователи и группы"
lang: ru
track: linux
kind: module
doc: exercises
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-03
---

# Упражнения: Пользователи и группы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Новый пользователь

**Задача:** создайте пользователя `ann` с домашним каталогом и оболочкой bash и покажите его запись.

**Ожидаемый результат:** `ann:x:1001:1001::/home/ann:/bin/bash`.

<details><summary>Подсказка</summary>

`useradd -m -s`, `getent passwd`.

</details>

<details><summary>Решение</summary>

```bash
useradd -m -s /bin/bash ann
getent passwd ann
```

</details>

## 2. 🟡 Группа проекта

**Задача:** создайте группу `devs`, добавьте `ann` и покажите состав группы.

**Ожидаемый результат:** `devs:x:1002:ann`.

<details><summary>Подсказка</summary>

`groupadd`, `usermod -aG`, `getent group`.

</details>

<details><summary>Решение</summary>

```bash
groupadd devs
usermod -aG devs ann
getent group devs
```

</details>

## 3. 🟡 Потеря группы

**Задача:** воспроизведите потерю группы `sudo` из-за `usermod -G` без `-a`.

**Ожидаемый результат:** после второго `id` группы `sudo` нет.

<details><summary>Подсказка</summary>

Добавьте пользователя в `sudo` и `devs`, затем выполните `usermod -G devs`.

</details>

<details><summary>Решение</summary>

```bash
usermod -aG sudo ann
usermod -aG devs ann
id ann
usermod -G devs ann
id ann
```

</details>

## 4. 🔴 Безопасное правило sudo

**Задача:** создайте правило, разрешающее `ann` только `/usr/bin/id` без пароля, проверьте его и вызовите.

**Ожидаемый результат:** `parsed OK` и `root`.

<details><summary>Подсказка</summary>

Файл в `/etc/sudoers.d/` с правами 440, `visudo -c`, `su ann -c`.

</details>

<details><summary>Решение</summary>

```bash
apt-get install -y sudo
echo 'ann ALL=(root) NOPASSWD: /usr/bin/id -un' > /etc/sudoers.d/ann
chmod 440 /etc/sudoers.d/ann
visudo -c
su ann -c 'sudo -n /usr/bin/id -un'
```

</details>
