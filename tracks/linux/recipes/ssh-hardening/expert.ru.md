---
title: "Hardening SSH: экспертная теория"
lang: ru
track: linux
kind: recipe
doc: expert
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# Hardening SSH: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник директив

| Директива | Рекомендация |
|---|---|
| `PermitRootLogin` | `no` (по умолчанию `prohibit-password`) |
| `PasswordAuthentication`, `KbdInteractiveAuthentication` | `no` |
| `AuthenticationMethods` | `publickey,keyboard-interactive` для второго фактора |
| `AllowUsers`, `AllowGroups`, `DenyUsers` | белый список |
| `MaxAuthTries`, `LoginGraceTime`, `MaxStartups` | против перебора |
| `AllowTcpForwarding`, `AllowAgentForwarding`, `X11Forwarding`, `PermitTunnel` | выключить, если не нужно |
| `ClientAliveInterval`, `ClientAliveCountMax` | отсоединять мёртвые сессии |
| `LogLevel VERBOSE` | отпечатки ключей в логах |
| `TrustedUserCAKeys`, `RevokedKeys` | SSH-сертификаты и отзыв |
| `KexAlgorithms`, `Ciphers`, `MACs` | оставлять по умолчанию свежей версии |

Алгоритмы обмена ключами этой версии, включая постквантовые:

```console
$ ssh -Q kex | grep -E 'mlkem|sntrup'
sntrup761x25519-sha512
sntrup761x25519-sha512@openssh.com
mlkem768x25519-sha256
$ sshd -T | grep -E '^kexalgorithms' | tr ',' '\n' | head -3
kexalgorithms mlkem768x25519-sha256
sntrup761x25519-sha512
sntrup761x25519-sha512@openssh.com
```

> ⚠️ Проверить: второй фактор и SSH-сертификаты здесь не настраивались.

## Подлинность сервера

Клиент проверяет сервер по **ключу хоста** и запоминает его в `known_hosts`. Отпечаток при первом подключении нужно сверять по независимому каналу:

```console
$ ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub | awk '{print $1, substr($2,1,12) "…", $NF}'
256 SHA256:Wo3HH… (ED25519)
$ ssh-keygen -F 127.0.0.1 | grep -c ed25519
1
```

`accept-new` принимает новый ключ, но отклоняет изменившийся; `no` отключает защиту от подмены — не используйте.

## Подвохи

- **`PasswordAuthentication no` без `KbdInteractiveAuthentication no`** может оставить вход по паролю через PAM.
- **Файлы cloud-init в `sshd_config.d`** (`50-cloud-init.conf`) могут включать пароли; ваш файл должен читаться раньше.
- **Ubuntu с socket activation:** смена `Port` требует перезапуска `ssh.socket`.
- **`AllowGroups` без себя в группе** — вы заперты.
- **Agent forwarding** даёт root на сервере пользоваться вашим агентом; используйте `ProxyJump`.
- **fail2ban** дополняет, но не заменяет ключи.

> ⚠️ Проверить: поведение cloud-init и socket activation здесь не воспроизводилось.

## Безопасное применение

1. Открыть вторую сессию.
2. Добавить файл, выполнить `sshd -t`.
3. Перечитать конфигурацию (не перезагружать машину).
4. Подключиться заново из другого окна.
5. Только затем закрывать старую сессию.
6. Для массовой выкладки — по одному серверу и с планом отката.

## Вопросы с собеседований

<details><summary>1. Что сделать перед отключением паролей?</summary>

Установить ключ и проверить вход по нему.

→ [основы](basics.ru.md#сначала-ключ)

</details>

<details><summary>2. Чем `sshd -t` отличается от `sshd -T`?</summary>

Первый проверяет синтаксис, второй печатает действующие настройки.

→ [основы](basics.ru.md#конфигурация)

</details>

<details><summary>3. Как не запереть себя?</summary>

Не закрывать сессию, пока не открылась новая.

→ [основы](basics.ru.md#конфигурация)

</details>

<details><summary>4. Какое значение побеждает при повторе директивы?</summary>

Первое.

→ [продвинутая](advanced.ru.md#опечатки-и-порядок)

</details>

<details><summary>5. Для чего `Match`?</summary>

Отдельные правила для части подключений.

→ [продвинутая](advanced.ru.md#match)

</details>

<details><summary>6. Как разрешить ключу только одну команду?</summary>

`restrict,command="…"`.

→ [продвинутая](advanced.ru.md#ограниченные-ключи)

</details>

<details><summary>7. Почему вход по ключу вдруг перестал работать после `chmod`?</summary>

`StrictModes` отвергает доступный другим на запись файл.

→ [продвинутая](advanced.ru.md#права-на-файлы)

</details>

<details><summary>8. Что проверяет ключ хоста?</summary>

Что вы подключились к тому же серверу.

→ [эксперт](expert.ru.md#подлинность-сервера)

</details>

<details><summary>9. Чем опасен agent forwarding?</summary>

Администратор сервера может использовать ваши ключи, пока вы подключены.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Помогает ли смена порта?</summary>

Только уменьшает шум.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)

## Источники

- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [sshd(8): authorized_keys format](https://man.openbsd.org/sshd.8)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen.1)
- [OpenSSH in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/openssh-server/)
