---
title: "Безопасность"
lang: ru
track: linux
kind: module
doc: overview
slug: 16-security
part: 3
levels: [1, 2, 3, 4]
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-28
---

# Безопасность

🌐 **Русский** · [English](overview.en.md)

> Модуль: базовая защита сервера — привилегии, sudo, SSH, мандатный контроль доступа и защита от подбора паролей.

## Коротко

Защита строится слоями: **минимум сервисов**, **минимум привилегий**, своевременные **обновления**, вход по **ключам**, **файрвол**, а поверх обычных прав — мандатный контроль доступа (**AppArmor** или **SELinux**) и **аудит**. `sudo` выдаёт конкретные команды конкретным людям и оставляет след в журнале. **fail2ban** блокирует адреса, подбирающие пароли. Никакой один инструмент не заменяет остальные.

## Ключевые идеи

- Каждому процессу и человеку — только то, что нужно.
- Работайте под обычным пользователем, `sudo` — точечно.
- Файлы sudoers правят только через `visudo`.
- SUID-программы и capabilities — точки повышения привилегий.
- MAC (AppArmor/SELinux) ограничивает даже root-процесс политикой.
- Обновления и закрытые порты важнее экзотических настроек.

## Минимальный пример

```console
$ echo 'deploy ALL=(root) NOPASSWD: /usr/bin/ls /root' > /etc/sudoers.d/deploy
$ chmod 440 /etc/sudoers.d/deploy
$ visudo -cf /etc/sudoers.d/deploy
/etc/sudoers.d/deploy: parsed OK
$ su deploy -c 'sudo -n /usr/bin/ls /root && echo allowed'
allowed
$ su deploy -c 'sudo -n /usr/bin/cat /etc/shadow' 2>&1 | tail -1
sudo: I'm sorry deploy. I'm afraid I can't do that
$ sudo -l -U deploy | tail -2
User deploy may run the following commands on c6761c18b661:
    (root) NOPASSWD: /usr/bin/ls /root
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Дать право на одну команду | правило в `/etc/sudoers.d` |
| Ограничить взломанный сервис | AppArmor/SELinux, опции systemd |
| Остановить подбор паролей | ключи + fail2ban |
| Узнать, кто что сделал | auditd, журнал |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | принцип наименьших привилегий, sudo, обновления, файрвол |
| [2. Продвинутая теория](advanced.ru.md) | sudoers, SUID, AppArmor и SELinux, аудит, fail2ban |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 16-security level 5` |
| 6. Тесты | пока не создан — `/learn linux 16-security level 6` |

## Связанные материалы

- [04 · Файлы и права](../../modules/04-files-and-permissions/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [10 · Сеть](../../modules/10-networking/overview.ru.md)
- [Рецепт: systemd-сервис для приложения](../../recipes/systemd-service-for-app/overview.ru.md)
- [Рецепт: hardening SSH](../../recipes/ssh-hardening/overview.ru.md)
- Теория: [основы криптографии](../../../cryptography/modules/01-crypto-basics/overview.ru.md)
- Что стоит за SSH-ключами: [асимметричная криптография](../../../cryptography/modules/05-asymmetric-encryption/overview.ru.md)
- Сертификаты: [PKI и сертификаты](../../../cryptography/modules/08-pki-and-certificates/overview.ru.md)
