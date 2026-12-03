---
title: "Пользователи и группы: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-03
---

# Пользователи и группы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Ubuntu 26.04, shadow-utils, sudo-rs 0.2.13.

## Справочник

### Файлы

| Файл | Содержимое |
|---|---|
| `/etc/passwd` | `имя:x:UID:GID:комментарий:дом:оболочка` |
| `/etc/shadow` | хеш пароля и сроки (`chage`) |
| `/etc/group`, `/etc/gshadow` | группы и их участники |
| `/etc/login.defs` | значения по умолчанию (`UID_MIN`, `UID_MAX`, `PASS_MAX_DAYS`, `UMASK`) |
| `/etc/sudoers`, `/etc/sudoers.d/` | правила `sudo` |
| `/etc/nsswitch.conf` | источники баз (`files`, `dns`, `ldap`…) |
| `/etc/skel/` | шаблон домашнего каталога для `useradd -m` |
| `/etc/shells` | допустимые оболочки |

### Команды

| Команда | Назначение |
|---|---|
| `useradd -m -s ОБОЛОЧКА -u UID -g ГРУППА -G ДОП -c КОММЕНТАРИЙ -r` | создать пользователя |
| `usermod -aG`, `-G`, `-s`, `-l`, `-L`, `-U`, `-e` | изменить: группы, оболочку, имя, блокировка, срок |
| `userdel [-r]` | удалить (с домашним каталогом) |
| `groupadd`, `groupmod`, `groupdel`, `gpasswd -d/-a` | группы |
| `passwd [-l -u -S -e]` | пароль: блокировка, статус, принудительная смена |
| `chpasswd` | пароли пакетно из stdin |
| `chage -l`, `-M`, `-E` | срок действия пароля и записи |
| `id`, `groups`, `getent`, `whoami` | сведения |
| `su [-] [-s] [-c]`, `sudo [-u] [-l] [-n] [-i]` | сменить пользователя |
| `visudo [-c] [-f]` | правка и проверка `sudoers` |

### Формат правила sudoers

| Часть | Пример |
|---|---|
| Кто | `ann`, `%group` |
| Где | `ALL` (хосты) |
| От кого | `(ALL)`, `(bob)`, `(ALL : ALL)` |
| Что | `ALL`, `/usr/bin/systemctl restart app` |
| Теги | `NOPASSWD:` |

## Внутреннее устройство

- **Идентичность процесса:** у процесса есть реальный и эффективный UID/GID и список дополнительных групп; права проверяются по эффективному.
- **`getent` и NSS:** библиотека C разрешает имена через модули, перечисленные в `/etc/nsswitch.conf`; `/etc/passwd` — лишь один из источников.
- **`sudo`** — программа с setuid-битом (см. [файлы и права](../04-files-and-permissions/expert.ru.md)), она проверяет правила и запускает команду с другой идентичностью.
- **Хеши в `shadow`:** формат `$id$salt$hash`; алгоритм задаётся настройками системы.
- **Группы в сеансе** фиксируются при входе, поэтому изменения применяются после нового входа.

## Подвохи

### `usermod -G` затирает группы

```console
$ usermod -aG sudo ann; usermod -aG devs ann; id ann; usermod -G devs ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann),27(sudo),1002(devs)
uid=1001(ann) gid=1001(ann) groups=1001(ann),1002(devs)
```

Группа `sudo` пропала — вместе с правом администрировать.

### Пользователь без оболочки по умолчанию

`useradd` без `-s` в этом образе даёт `/bin/sh` (значение по умолчанию задают `/etc/default/useradd` и дистрибутив), а не `bash`. Проверяйте результат через `getent passwd`.

### Системный пользователь и домашний каталог

```console
$ useradd -r -s /usr/sbin/nologin svc; getent passwd svc
svc:x:999:999::/home/svc:/usr/sbin/nologin
```

В записи есть `/home/svc`, но каталога нет: `-r` не создаёт его.

### `nologin` не запрещает всё

`su -s /bin/sh svc -c id` работает: `nologin` лишь оболочка. Реальная защита — права на файлы, блокировка пароля и правила SSH.

### Сообщения sudo-rs

В Ubuntu 26.04 `sudo` — это sudo-rs: `sudo --version` печатает `sudo-rs 0.2.13`, исполняемый файл — `/usr/lib/cargo/bin/sudo`. Для типичных правил поведение совпадает, но текст ошибок (`I'm sorry ann. I'm afraid I can't do that`) и редкие возможности могут отличаться от классического sudo.

### Права `/etc/sudoers.d/`

Файл правил должен иметь права `0440` и принадлежать root; иначе `sudo` может отказаться его читать. Проверяйте `visudo -c`.

### `getent` и коды выхода

`getent passwd несуществующий` возвращает код 2 и ничего не печатает — удобно для проверки в скриптах.

## Компромиссы и альтернативы

- **`sudo` или `su`:** `sudo` даёт аудит и точечные права, `su` требует знать пароль целевого пользователя.
- **Локальные пользователи или централизованные (LDAP, SSSD, FreeIPA):** централизация упрощает управление, но добавляет зависимость от сервера.
- **Пароли или SSH-ключи и MFA:** ключи безопаснее.
- **Отдельные пользователи служб или контейнеры:** контейнеры изолируют ещё сильнее (см. [Docker: безопасность](../../../docker/modules/13-security-deep-dive/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Чем UID отличается от имени пользователя?</summary>

Ядро работает с числами; имя — удобное соответствие в `/etc/passwd`. Два имени с одним UID — одна и та же личность для ядра.

→ [Основы](basics.ru.md#etcpasswd-etcgroup-etcshadow)

</details>

<details><summary>2. Зачем `/etc/shadow` отдельно от `/etc/passwd`?</summary>

`/etc/passwd` читают все программы, а хеши паролей должны быть закрыты: `shadow` доступен root и группе `shadow`.

→ [Основы](basics.ru.md#etcpasswd-etcgroup-etcshadow)

</details>

<details><summary>3. Чем `usermod -aG` отличается от `usermod -G`?</summary>

С `-a` группа добавляется к существующим, без него список дополнительных групп заменяется.

→ [Продвинутый](advanced.ru.md#лучшие-практики)

</details>

<details><summary>4. Когда вступает в силу добавление в группу?</summary>

Для новых сеансов: открытая оболочка хранит старый список групп до повторного входа.

→ [Основы](basics.ru.md#группы)

</details>

<details><summary>5. Как заблокировать вход пользователя?</summary>

`passwd -l`, смена оболочки на `nologin` (`usermod -s`), срок действия учётной записи через `usermod -e`/`chage`.

→ [Основы](basics.ru.md#пароль-и-блокировка)

</details>

<details><summary>6. Чем `userdel` отличается от `userdel -r`?</summary>

Без `-r` домашний каталог остаётся, с `-r` удаляется вместе с почтовым ящиком.

→ [Основы](basics.ru.md#удаление)

</details>

<details><summary>7. Зачем `visudo`?</summary>

Он блокирует файл и проверяет синтаксис перед сохранением: ошибка в `sudoers` может лишить вас `sudo`.

→ [Продвинутый](advanced.ru.md#visudo-проверять-до-применения)

</details>

<details><summary>8. Зачем правила в `/etc/sudoers.d/`?</summary>

Отдельные файлы проще добавлять и удалять автоматизацией, основной файл остаётся нетронутым.

→ [Продвинутый](advanced.ru.md#sudo-и-sudoers)

</details>

<details><summary>9. Что делает `NOPASSWD:`?</summary>

Разрешает команду без пароля; безопасно только для узких правил, не для `ALL`.

→ [Продвинутый](advanced.ru.md#sudo-и-sudoers)

</details>

<details><summary>10. Что такое системный пользователь?</summary>

Учётная запись для службы: UID ниже `UID_MIN`, обычно `nologin` и без домашнего каталога (`useradd -r`).

→ [Продвинутый](advanced.ru.md#системные-пользователи-и-диапазоны-uid)

</details>

<details><summary>11. Чем `su` отличается от `su -`?</summary>

`su -` запускает оболочку входа: чистое окружение и домашний каталог.

→ [Продвинутый](advanced.ru.md#su-и-оболочка-входа)

</details>

<details><summary>12. Почему `getent` лучше `grep /etc/passwd`?</summary>

Он спрашивает все источники из `nsswitch.conf` (файлы, LDAP и др.), а не только локальный файл.

→ [Экспертный](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>13. Что такое sudo-rs и чем он отличается?</summary>

Реализация `sudo` на Rust, по умолчанию в Ubuntu 26.04: тот же интерфейс для типичных задач, но не все редкие возможности и тексты сообщений совпадают с классическим sudo.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>14. Что значит UID 0?</summary>

root: ядро не применяет к нему обычные проверки прав. Имя `root` не обязательно — важен UID.

→ [Экспертный](expert.ru.md#подвохи)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Контейнеры: [Docker: безопасность](../../../docker/modules/13-security-deep-dive/overview.ru.md)

## Источники

- [nsswitch.conf(5) — man7](https://man7.org/linux/man-pages/man5/nsswitch.conf.5.html)
- [credentials(7) — man7](https://man7.org/linux/man-pages/man7/credentials.7.html)
- [sudo-rs: документация](https://github.com/trifectatechfoundation/sudo-rs)
- [shadow(5) — man7](https://man7.org/linux/man-pages/man5/shadow.5.html)
- [getent(1) — man7](https://man7.org/linux/man-pages/man1/getent.1.html)
