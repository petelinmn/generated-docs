---
title: "Пользователи и группы: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-28
---

# Пользователи и группы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков (sudo-rs 0.2.13).

## sudo и sudoers

```console
$ su ann -c "id -un; sudo -n true"; echo exit=$?
ann
sudo: I'm sorry ann. I'm afraid I can't do that
exit=1
$ usermod -aG sudo ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann),27(sudo),1002(devs)
$ echo "ann ALL=(ALL) NOPASSWD: ALL" > /etc/sudoers.d/ann; chmod 440 /etc/sudoers.d/ann; visudo -c 2>&1 | tail -2
/etc/sudoers: parsed OK
$ su ann -c "sudo -n id -un"
root
$ sudo -l -U ann | tail -2
    (ALL : ALL) ALL
    (ALL) NOPASSWD: ALL
$ su ann -c "sudo -u bob id -un"
bob
```

- Без прав `sudo` отказывает. В Ubuntu членам группы `sudo` разрешено всё (правило в `/etc/sudoers`).
- Правило `пользователь хосты=(как_кто) команды`; `NOPASSWD:` отключает запрос пароля — используйте только там, где это необходимо.
- Свои правила кладите в `/etc/sudoers.d/` (права `440`), а не правьте основной файл.
- `sudo -u bob команда` выполняет от другого пользователя, `sudo -l -U ann` показывает права.
- `-n` (не спрашивать пароль) полезен в скриптах: вместо зависания будет ошибка.

## visudo: проверять до применения

```console
$ echo "ann BAD LINE" > /etc/sudoers.d/bad; visudo -cf /etc/sudoers.d/bad 2>&1 | head -2; rm /etc/sudoers.d/bad
/etc/sudoers.d/bad:1:9: syntax error: expecting '=' but found 'L'
ann BAD LINE
```

Ошибка в `sudoers` может лишить вас `sudo` вовсе, поэтому правьте через `visudo` и проверяйте `visudo -c` (для одного файла — `-cf`).

## su и оболочка входа

```console
$ su ann -c "umask; echo \$HOME; echo \$SHELL"
0002
/home/ann
/bin/sh
$ su - ann -c "pwd"
/home/ann
$ su svc -c id; echo exit=$?
This account is currently not available.
exit=1
$ su -s /bin/sh svc -c id
uid=999(svc) gid=999(svc) groups=999(svc)
```

`su - имя` запускает оболочку входа с чистым окружением и переходом в домашний каталог. Для учётной записи с оболочкой `nologin` вход отклоняется; обойти можно явным `-s`, и это удобно для отладки службы.

## Системные пользователи и диапазоны UID

```console
$ useradd -r -s /usr/sbin/nologin svc; getent passwd svc; id svc
svc:x:999:999::/home/svc:/usr/sbin/nologin
uid=999(svc) gid=999(svc) groups=999(svc)
$ grep -E "^(UID_MIN|UID_MAX|PASS_MAX_DAYS)" /etc/login.defs
PASS_MAX_DAYS	99999
UID_MIN			 1000
UID_MAX			60000
```

`-r` создаёт системного пользователя с UID ниже `UID_MIN` и без домашнего каталога (в записи путь указан, но каталог не создан). Параметры по умолчанию лежат в `/etc/login.defs`.

## Срок действия пароля и параметры useradd

```console
$ chage -l ann | head -3
Last password change					: Dec 03, 2026
Password expires					: never
Password inactive					: never
$ useradd -m -u 1500 -g devs -c "Carl Test" carl; id carl; getent passwd carl
uid=1500(carl) gid=1002(devs) groups=1002(devs)
carl:x:1500:1002:Carl Test:/home/carl:/bin/sh
$ usermod -s /usr/sbin/nologin carl; getent passwd carl | cut -d: -f7
/usr/sbin/nologin
```

`chage` управляет сроками действия пароля. `useradd` принимает `-u` (UID), `-g` (основная группа), `-c` (комментарий), `-s`, `-m`; `usermod` меняет их позже.

## Лучшие практики

- Один человек — одна учётная запись; доступ по SSH-ключам, пароли — только при необходимости.
- Службы запускайте от отдельных системных пользователей с `nologin`.
- Права `sudo` — минимально необходимые, по возможности на конкретные команды.
- Правила `sudoers` — в `/etc/sudoers.d/`, проверка через `visudo`.
- Удаляйте и блокируйте учётные записи уволившихся сотрудников.

## Частые ошибки

- ❌ `usermod -G` без `-a` → ✅ `-aG`: иначе пользователь теряет, например, группу `sudo`.
- ❌ Правка `sudoers` обычным редактором → ✅ `visudo`.
- ❌ `NOPASSWD: ALL` для всех → ✅ узкие правила.
- ❌ Общий пароль root → ✅ `sudo` с аудитом.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [sudoers(5) — sudo-rs](https://github.com/trifectatechfoundation/sudo-rs/blob/main/docs/sudoers.5.md)
- [visudo(8) — man7](https://man7.org/linux/man-pages/man8/visudo.8.html)
- [su(1) — man7](https://man7.org/linux/man-pages/man1/su.1.html)
- [login.defs(5) — man7](https://man7.org/linux/man-pages/man5/login.defs.5.html)
- [chage(1) — man7](https://man7.org/linux/man-pages/man1/chage.1.html)
