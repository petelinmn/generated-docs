---
title: "Пользователи и группы: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-28
---

# Пользователи и группы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [файлы и права](../04-files-and-permissions/basics.ru.md). Вывод получен в контейнере `ubuntu:26.04` под root (пакеты `sudo` и `passwd`). В этом выпуске `sudo` — это **sudo-rs** 0.2.13 (реализация на Rust), поэтому часть сообщений отличается от классического sudo.

> ⚠️ Примеры создают пользователей и правят `sudoers`. Запускайте их только в одноразовой среде: `docker run --rm -it ubuntu:26.04 bash`.

## О чём этот модуль

В [модуле 04](../04-files-and-permissions/basics.ru.md) права зависели от владельца и группы, но откуда берутся пользователи и кто решает, что обычный сотрудник может перезапустить службу? Модуль объясняет учётные записи Linux, файлы, где они хранятся, группы и механизм `sudo`, который выдаёт ограниченные права администратора.

К концу модуля читатель умеет:

- создавать, блокировать и удалять пользователей и группы;
- читать `/etc/passwd`, `/etc/group` и понимать, чем `shadow` отличается от них;
- добавлять пользователя в группу (`usermod -aG`) и знать, когда это вступит в силу;
- выдать группе право выполнять только одну команду от имени root через `sudoers.d`.

## Кто я

```console
$ id; whoami; groups
uid=0(root) gid=0(root) groups=0(root)
root
root
$ useradd -m -s /bin/bash ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann)
```

`id` показывает UID, основную группу и дополнительные. `-m` создаёт домашний каталог, `-s` задаёт оболочку. Без `-s` в этом образе у пользователя оболочка `/bin/sh`.

## /etc/passwd, /etc/group, /etc/shadow

```console
$ getent passwd ann
ann:x:1001:1001::/home/ann:/bin/bash
$ getent group ann
ann:x:1001:
$ ls -l /etc/passwd /etc/shadow | cut -c1-30
-rw-r--r-- 1 root root   925 D
-rw-r----- 1 root shadow 527 D
$ passwd -S ann
ann L 2026-12-03 0 99999 7 -1
```

Поля `/etc/passwd` через двоеточие: `имя:x:UID:GID:комментарий:домашний каталог:оболочка`. `x` значит «пароль в `/etc/shadow`». `getent` читает базы через настроенные источники (файлы, LDAP и т. д.), поэтому надёжнее, чем `grep /etc/passwd`. В `passwd -S` статус `L` — пароль заблокирован (у только что созданного пользователя пароля нет), `P` — пароль задан.

## Пароль и блокировка

```console
$ echo "ann:s3cret" | chpasswd; passwd -S ann
ann P 2026-12-03 0 99999 7 -1
$ passwd -l ann; passwd -S ann; passwd -u ann >/dev/null; passwd -S ann
passwd: password changed.
ann L 2026-12-03 0 99999 7 -1
ann P 2026-12-03 0 99999 7 -1
```

`chpasswd` задаёт пароль из `имя:пароль` на stdin (удобно в скриптах, но пароль виден в истории команд — не делайте так с реальными паролями). `passwd -l` блокирует пароль, `-u` разблокирует.

## Группы

```console
$ groupadd devs; usermod -aG devs ann; id ann; getent group devs
uid=1001(ann) gid=1001(ann) groups=1001(ann),1002(devs)
devs:x:1002:ann
$ useradd -m bob; usermod -aG devs bob; getent group devs; gpasswd -d bob devs; getent group devs
devs:x:1002:ann,bob
Removing user bob from group devs
devs:x:1002:ann
```

- `groupadd` создаёт группу, `usermod -aG` добавляет пользователя (**с `-a`!**), `gpasswd -d` убирает.
- Изменение групп вступает в силу для **новых** сеансов: уже открытая оболочка пользователя не увидит новую группу.

## Удаление

```console
$ userdel ann; ls -d /home/ann; getent passwd ann; echo exit=$?
/home/ann
exit=2
$ userdel -r bob; ls -d /home/bob 2>&1
userdel: bob mail spool (/var/mail/bob) not found
ls: cannot access '/home/bob': No such file or directory
```

`userdel` убирает запись, но оставляет домашний каталог; `-r` удаляет и его. `getent` для несуществующего имени возвращает код 2.

## Аналогия: пропускная система компании

Пользователь — сотрудник с личным пропуском (UID), группа — отдел, а root — связка универсальных ключей от всех дверей. Выдавать связку каждому опасно, поэтому для редких операций используется `sudo`: сотрудник не получает ключи, а просит охрану открыть конкретную дверь, и охрана смотрит в список разрешений. Если сотрудник в списке нет, ему отвечают отказом, и вся такая попытка записывается в журнал.

```mermaid
flowchart LR
    U["пользователь ann"] -->|"sudo id"| S["sudo"]
    S --> R{"правило в sudoers.d?"}
    R -->|"да"| X["команда выполняется от root"]
    R -->|"нет"| N["отказ и запись в журнал"]
```

## Сценарий: выдать команде одну привилегию

Сотрудница `ann` должна перезапускать службу магазина, но не быть полным администратором. Сценарий создаёт группу `shopops`, добавляет в неё `ann` и пишет правило в отдельный файл `/etc/sudoers.d/shopops`. Для краткости разрешённой командой выбран безобидный `/usr/bin/id`; в реальной системе на её месте стоит команда вроде `systemctl restart shop` (контейнер Ubuntu 26.04 под root; имя машины в выводе `sudo -l` у читателя будет своё):

```bash
apt-get update && apt-get install -y sudo        # the image has no sudo
useradd -m -s /bin/bash deploy; useradd -m -s /bin/bash ann
groupadd shopops; usermod -aG shopops ann
echo "--- ann has no sudo yet"
su ann -c 'sudo -n whoami' 2>&1 | head -1
echo "--- drop-in: group shopops may only run one command as root"
cat > /etc/sudoers.d/shopops <<'S'
%shopops ALL=(root) NOPASSWD: /usr/bin/id
S
chmod 440 /etc/sudoers.d/shopops
visudo -c -f /etc/sudoers.d/shopops
echo "--- ann (new session picks up the group)"
su - ann -c 'sudo -l | tail -2'
su - ann -c 'sudo -n id -un'
su - ann -c 'sudo -n whoami' 2>&1 | head -2
echo "--- a broken file is caught before it locks everyone out"
echo '%shopops ALL=(root) NOPASSWD /usr/bin/id' > /tmp/bad
visudo -c -f /tmp/bad 2>&1 | head -2
echo "--- the account databases"
getent passwd deploy
getent group shopops
passwd -S deploy
```

```text
sudo: I'm sorry ann. I'm afraid I can't do that
/etc/sudoers.d/shopops: parsed OK
User ann may run the following commands on <host>:
    (root) NOPASSWD: /usr/bin/id
root
sudo: I'm sorry ann. I'm afraid I can't do that
/tmp/bad:1:30: syntax error: expecting ':' but found '/'
%shopops ALL=(root) NOPASSWD /usr/bin/id
deploy:x:1001:1001::/home/deploy:/bin/bash
shopops:x:1003:ann
deploy L 2026-12-24 0 99999 7 -1
```

(строки-заголовки `---` в выводе опущены, остальные строки идут в том же порядке.)

### Разбор

- Без правила `ann` получает отказ: список разрешений пуст, и `sudo` объясняет это словами. Ключ `-n` запрещает запрос пароля, поэтому команда не зависает в сценарии.
- Правило `%shopops ALL=(root) NOPASSWD: /usr/bin/id` читается так: члены группы (`%` означает группу) на любой машине (`ALL`) могут выполнять от имени root (`(root)`) без пароля (`NOPASSWD`) команду `/usr/bin/id`. Команда указана полным путём, чтобы нельзя было подменить её своей программой через `PATH`.
- `sudo -l` печатает то, что разрешено, а `sudo -n id -un` выводит `root`: команда выполнена с правами администратора. Любая другая команда (`whoami`) получает отказ, хотя `whoami` безвреден: действует принцип «разрешено только перечисленное».
- Файл в `sudoers.d` имеет режим `440`, а перед установкой проверяется `visudo -c`. Битый файл блокирует `sudo` у всех, поэтому опечатка в строке 1 (пропущено двоеточие после `NOPASSWD`) выявляется проверкой с понятным сообщением о позиции ошибки.
- `su - ann` (с дефисом) начинает новый сеанс, в котором членство в группе уже учтено; в уже открытом сеансе новая группа не появится. Это же причина, по которой после `usermod -aG` нужно перелогиниться.
- В базе учёток видно, что `deploy` — обычная запись `имя:x:UID:GID:описание:домашний каталог:оболочка`, а `passwd -S` показывает `L`: у записи нет пароля, и она заблокирована для входа по паролю. Для технических учётных записей так и нужно.

## Учётные записи для людей и для служб

Номера UID делятся на диапазоны: обычным пользователям система выдаёт номера от `UID_MIN` (в Ubuntu 1000), а служебным — меньшие. Запись для службы создаётся флагом `-r`, и ей назначается оболочка `nologin`, которая не позволяет войти интерактивно:

```text
$ useradd -r -s /usr/sbin/nologin shopsvc; id shopsvc
uid=999(shopsvc) gid=999(shopsvc) groups=999(shopsvc)
$ useradd -m human; id human | cut -d' ' -f1
uid=1001(human)
```

Служба, которая работает от отдельного пользователя, ограничена его правами: при взломе приложения злоумышленник получает только доступ этого пользователя, а не root. Поэтому каждому приложению заводят собственную запись и выдают ей доступ лишь к своим каталогам ([права на файлы](../04-files-and-permissions/basics.ru.md)).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| человеку нужен доступ к серверу | отдельная учётная запись | аудит: видно, кто что делал |
| приложению нужны свои права | системный пользователь (`useradd -r`) | без оболочки и пароля |
| несколько людей работают с общими файлами | группа ([модуль 04](../04-files-and-permissions/basics.ru.md)) | права на группу, а не на людей |
| редкая админ-операция | `sudo` и правило на одну команду | не нужен вход под root |
| полный доступ администратору | группа `sudo` | типичная настройка Ubuntu |
| вход под root по SSH | запретить, использовать ключи и `sudo` | меньше поверхность атаки ([SSH](../12-ssh/basics.ru.md)) |
| учётные записи для многих серверов | централизованный каталог (LDAP, SSO) | единая точка управления |

Сравнение: в Windows администратор запускает программу «от имени администратора» целиком, а UAC запрашивает подтверждение. `sudo` избирательнее: разрешение выдаётся на конкретную команду и пользователя, а все вызовы попадают в журнал. Для людей с доступом ко многим системам используют единые каталоги учётных записей, но локальные пользователи и `sudoers` остаются основой на каждом сервере. Контейнеры по умолчанию запускают процесс от root, и это отдельная тема безопасности ([Kubernetes: безопасность](../../../kubernetes/modules/17-security/basics.ru.md)).

## Попробуйте сами

1. Что означает буква `L` в выводе `passwd -S deploy` и как всё же работать от имени этого пользователя?
2. Зачем проверять файл командой `visudo -c`, а не просто сохранять его?
3. Правило разрешает `/usr/bin/id` без аргументов. Почему сработало `sudo id -un`?

<details>
<summary>Ответы</summary>

1. Буква `L` — учётная запись заблокирована: пароля нет, и войти по паролю нельзя. Это нормально для технической записи: root может переключиться в неё через `su`, а доступ по SSH-ключу, если он настроен, не зависит от пароля.
2. Проверка `visudo -c` разбирает файл и сообщает синтаксическую ошибку (`expecting ':'`), не применяя его. Битый `sudoers` без проверки может лишить всех администраторов права использовать `sudo`.
3. Правило без аргументов разрешает команду с любыми аргументами: `sudo id -un` выполнилось. Чтобы запретить аргументы, в правиле после команды пишут пустую строку `""`.

</details>

## Типичные ошибки новичков

- ❌ `usermod -G группа пользователь` без `-a` → ✅ `usermod -aG`.
- ❌ Править `/etc/passwd` и `/etc/shadow` вручную → ✅ `useradd`, `usermod`, `vipw`.
- ❌ Ждать, что новая группа сразу появится в открытом сеансе → ✅ перезайти.
- ❌ Работать под root без нужды → ✅ обычный пользователь и `sudo`.

## Итоги

- Пользователи хранятся в `/etc/passwd` (имя, UID, GID, домашний каталог, оболочка), группы — в `/etc/group`, хеши паролей — в `/etc/shadow`, доступном только root.
- `useradd`, `usermod`, `userdel` и `groupadd` управляют записями; `usermod -aG` добавляет в группу, и изменение действует в новых сеансах.
- `passwd -S` показывает состояние пароля, `L` — запись заблокирована.
- `sudo` даёт ограниченные права администратора по правилам из `/etc/sudoers.d/`; файл проверяют `visudo -c` и задают ему режим `440`.
- Правило пишут на конкретную команду с полным путём, а работать под root без необходимости не нужно.

**Дальше:** команды и права освоены, и пора собирать их в программы. [Модуль 09](../09-bash-scripting/basics.ru.md) показывает bash-скрипты.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [04 · Файлы и права](../04-files-and-permissions/basics.ru.md)

## Источники

- [useradd(8) — man7](https://man7.org/linux/man-pages/man8/useradd.8.html)
- [passwd(5) — man7](https://man7.org/linux/man-pages/man5/passwd.5.html)
- [shadow(5) — man7](https://man7.org/linux/man-pages/man5/shadow.5.html)
- [usermod(8) — man7](https://man7.org/linux/man-pages/man8/usermod.8.html)
