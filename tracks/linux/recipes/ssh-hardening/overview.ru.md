---
title: "Hardening SSH"
lang: ru
track: linux
kind: recipe
doc: overview
slug: ssh-hardening
part: 2
levels: [1, 2, 3, 4]
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# Hardening SSH

🌐 **Русский** · [English](overview.en.md)

> Рецепт: закрыть типовые дыры SSH-сервера и не запереть себя снаружи.

## Коротко

SSH — главный вход на сервер и главная цель переборщиков. Базовая защита: **только ключи**, **без прямого входа root**, **явный список** тех, кому можно, и выключенные ненужные возможности. Правки складывают в файл в `sshd_config.d`, проверяют `sshd -t`, применяют перезагрузкой конфигурации и **проверяют новым подключением, не закрывая текущую сессию**.

## Ключевые идеи

- Сначала ключ и проверка входа, потом отключение паролей.
- `sshd -t` — синтаксис, `sshd -T` — действующие значения.
- В `sshd_config` побеждает **первое** найденное значение.
- `AllowGroups` — белый список входа.
- Ключ в `authorized_keys` можно ограничить опциями.
- Держите запасной доступ: консоль провайдера.

## Минимальный пример

`/etc/ssh/sshd_config.d/00-hardening.conf`:

```ini
# /etc/ssh/sshd_config.d/00-hardening.conf
PermitRootLogin no
PasswordAuthentication no
KbdInteractiveAuthentication no
PubkeyAuthentication yes
AllowGroups ssh-users
MaxAuthTries 3
LoginGraceTime 30
X11Forwarding no
AllowAgentForwarding no
AllowTcpForwarding no
ClientAliveInterval 300
ClientAliveCountMax 2
```

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| Любой сервер с SSH из интернета | эта настройка |
| Много людей и серверов | SSH-сертификаты или бастион с SSO |
| Доступ вообще не нужен снаружи | VPN, сессионный доступ облака |
| Только передача файлов | SFTP с `ForceCommand internal-sftp` и chroot |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вход по ключу, запрет паролей и root, безопасное применение |
| [2. Продвинутая теория](advanced.ru.md) | ограничения по пользователям и адресам, Match, ключи с ограничениями, аудит |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux ssh-hardening level 5` |
| 6. Тесты | пока не создан — `/learn linux ssh-hardening level 6` |

## Связанные материалы

- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
