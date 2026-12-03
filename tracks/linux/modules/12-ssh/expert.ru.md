---
title: "SSH: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-03
---

# SSH: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: OpenSSH 10.2p1 (Ubuntu 26.04).

## Справочник

### Клиент

| Команда/флаг | Назначение |
|---|---|
| `ssh [-p порт] [-i ключ] пользователь@хост [команда]` | подключение |
| `-L л:хост:п`, `-R у:хост:п`, `-D порт` | туннели |
| `-N`, `-f`, `-n`, `-T` | без команды, в фон, stdin из `/dev/null`, без терминала |
| `-J хост` | через промежуточный хост (ProxyJump) |
| `-o Опция=значение`, `-G`, `-v` | опции, итоговая конфигурация, отладка |
| `ssh-keygen -t ed25519`, `-R хост`, `-F хост`, `-l -f ключ` | ключи и known_hosts |
| `ssh-copy-id`, `ssh-keyscan`, `ssh-add`, `ssh-agent` | раздача ключей, ключи хостов, агент |
| `scp`, `sftp`, `rsync -a [--delete] [--dry-run] [-e ssh]` | копирование |

### `~/.ssh/config`

| Опция | Смысл |
|---|---|
| `Host`, `HostName`, `User`, `Port` | псевдоним и адрес |
| `IdentityFile`, `IdentitiesOnly` | какой ключ, только он |
| `ProxyJump` | через бастион |
| `LocalForward`, `RemoteForward` | туннели в конфигурации |
| `ServerAliveInterval` | поддерживать соединение |
| `StrictHostKeyChecking yes/accept-new/no` | проверка ключа хоста |

### Сервер (`sshd_config`)

| Опция | Безопасное значение |
|---|---|
| `PasswordAuthentication` | `no` |
| `PermitRootLogin` | `no` (по умолчанию `prohibit-password`) |
| `PubkeyAuthentication` | `yes` |
| `AllowUsers`, `AllowGroups` | список |
| `MaxAuthTries`, `LoginGraceTime` | ограничить попытки и время |
| `X11Forwarding`, `AllowTcpForwarding` | отключать, если не нужно |

### Права файлов

| Путь | Права |
|---|---|
| `~/.ssh` | `700` |
| приватный ключ, `config`, `authorized_keys` | `600` |
| `*.pub`, `known_hosts` | `644` |

## Внутреннее устройство

- **Установка соединения:** обмен ключами (Diffie–Hellman/гибридные постквантовые алгоритмы) → шифрованный канал → проверка ключа хоста → аутентификация пользователя.
- **Аутентификация по ключу:** клиент подписывает данные сессии приватным ключом, сервер проверяет подпись публичным ключом из `authorized_keys`.
- **Каналы:** в одном соединении мультиплексируются сессии, туннели и передача файлов.
- **`sshd`** на каждое соединение порождает процесс с правами пользователя после аутентификации.

## Подвохи

### Смена ключа хоста

```console
$ ssh -o BatchMode=yes web true
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
@    WARNING: REMOTE HOST IDENTIFICATION HAS CHANGED!     @
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
Offending ECDSA key in /home/me/.ssh/known_hosts:3
Host key verification failed.
$ ssh-keygen -R server
# Host server found: line 1
/home/me/.ssh/known_hosts updated.
Original contents retained as /home/me/.ssh/known_hosts.old
$ ssh -o StrictHostKeyChecking=accept-new web hostname
Warning: Permanently added 'server' (ED25519) to the list of known hosts.
server
```

На стенде ключи хоста перегенерировали намеренно. На реальном сервере сначала выясните причину.

### Хешированный known_hosts

```console
$ grep -c server ~/.ssh/known_hosts
0
$ ssh-keygen -F server | head -1 | cut -c1-20
# Host server found:
```

Имена хостов в Ubuntu хешируются, поэтому `grep` их не находит.

### `ssh` читает stdin

Скрипт, переданный в оболочку через stdin (`bash -s < script`), оборвался после первой команды `ssh`: она прочитала оставшиеся строки как свой ввод. То же происходит в `while read …; do ssh …; done`. Решение — `ssh -n` или `< /dev/null`.

### `accept-new` не спасает от смены ключа

`StrictHostKeyChecking=accept-new` принимает **новые** хосты, но изменившийся ключ по-прежнему отклоняется — это правильное поведение.

### Синтаксическая ошибка в конфигурации сервера

```console
$ printf 'PasswordAuthentication maybe\n' > /etc/ssh/sshd_config.d/99-bad.conf
$ sshd -t; echo exit=$?
/etc/ssh/sshd_config.d/99-bad.conf line 1: unsupported option "maybe".
exit=255
```

С такой ошибкой перезапуск `sshd` оставит сервер без SSH. Всегда `sshd -t` перед `reload`.

## Компромиссы и альтернативы

- **Ключи или сертификаты SSH (CA):** сертификаты упрощают управление на сотнях серверов.
- **Бастион (`ProxyJump`) или VPN:** бастион проще, VPN шире.
- **`scp` или `rsync`/`sftp`:** `rsync` для синхронизации, `scp` для разового файла.
- **SSH или SSM/облачные консоли:** облачные агенты избавляют от открытого порта 22.

## Вопросы с собеседований

<details><summary>1. Как работает аутентификация по ключу?</summary>

Сервер проверяет, что клиент владеет приватным ключом, соответствующим публичному из `authorized_keys`; сам приватный ключ не передаётся.

→ [Основы](basics.ru.md#ключи-пользователя)

</details>

<details><summary>2. Зачем `known_hosts`?</summary>

Хранит ключи хостов: при подмене сервера ключ не совпадёт, и `ssh` откажется подключаться.

→ [Основы](basics.ru.md#первое-подключение-и-ключ-хоста)

</details>

<details><summary>3. Что делать при `REMOTE HOST IDENTIFICATION HAS CHANGED`?</summary>

Выяснить причину (переустановка сервера или атака), затем удалить старую запись `ssh-keygen -R хост` и сверить новый отпечаток.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>4. Почему `ssh` отказывается от ключа с правами `644`?</summary>

Приватный ключ доступен другим — `ssh` считает его скомпрометированным и не использует.

→ [Продвинутый](advanced.ru.md#права-и-отладка)

</details>

<details><summary>5. Что делает `ssh -L 8080:127.0.0.1:80 host`?</summary>

Открывает локальный порт 8080, соединения с которым идут на `127.0.0.1:80` с точки зрения `host`.

→ [Продвинутый](advanced.ru.md#локальный-туннель)

</details>

<details><summary>6. Чем `-L` отличается от `-R` и `-D`?</summary>

`-L` — локальный порт к удалённому сервису, `-R` — порт на сервере к клиенту, `-D` — SOCKS-прокси.

→ [Продвинутый](advanced.ru.md#локальный-туннель)

</details>

<details><summary>7. Чем `rsync` лучше `scp`?</summary>

Передаёт только изменения, сохраняет атрибуты, умеет `--delete`, `--dry-run`, исключения.

→ [Продвинутый](advanced.ru.md#копирование-scp-и-rsync)

</details>

<details><summary>8. Что значит косая черта в `rsync proj/ dst`?</summary>

С косой — копируется содержимое, без неё — сам каталог `proj` внутрь `dst`.

→ [Продвинутый](advanced.ru.md#копирование-scp-и-rsync)

</details>

<details><summary>9. Как проверить конфигурацию `sshd` перед перезапуском?</summary>

`sshd -t` — синтаксис, `sshd -T` — итоговые значения.

→ [Продвинутый](advanced.ru.md#настройка-сервера)

</details>

<details><summary>10. Какие настройки сервера SSH считаются базовыми для безопасности?</summary>

`PasswordAuthentication no`, `PermitRootLogin no`, `AllowUsers`/`AllowGroups`, обновления, по возможности MFA и fail2ban.

→ [Продвинутый](advanced.ru.md#настройка-сервера)

</details>

<details><summary>11. Зачем `ssh-agent`?</summary>

Держит расшифрованные ключи в памяти, чтобы не вводить парольную фразу при каждом подключении.

→ [Продвинутый](advanced.ru.md#агент)

</details>

<details><summary>12. Почему `grep server ~/.ssh/known_hosts` ничего не находит?</summary>

Ubuntu хеширует имена хостов (`HashKnownHosts yes`); искать — `ssh-keygen -F server`.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>13. Почему `ssh` в цикле `while read` «съедает» остальные строки?</summary>

`ssh` читает stdin; нужен `ssh -n` или `< /dev/null`.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>14. Какой код возвращает `ssh host cmd`?</summary>

Код удалённой команды; 255 — ошибка самого `ssh` (подключение, аутентификация).

→ [Основы](basics.ru.md#команды-на-сервере)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Доступ и права: [08 · Пользователи и группы](../08-users-and-groups/overview.ru.md)

## Источники

- [ssh(1)](https://man.openbsd.org/ssh)
- [ssh_config(5)](https://man.openbsd.org/ssh_config)
- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen)
- [OpenSSH release notes](https://www.openssh.com/releasenotes.html)
