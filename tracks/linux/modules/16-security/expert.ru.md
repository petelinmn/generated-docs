---
title: "Безопасность: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-07
---

# Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Чек-лист hardening

| Область | Действие |
|---|---|
| Вход | только ключи, без root, ограничить `AllowUsers` |
| Привилегии | `sudo` по командам, системные пользователи для сервисов |
| Сеть | файрвол «запрещено по умолчанию», лишние сервисы выключены |
| ПО | обновления, только доверенные репозитории |
| Сервисы | `NoNewPrivileges`, `ProtectSystem=strict`, `PrivateTmp`, `CapabilityBoundingSet` |
| Файловые системы | `nodev,nosuid,noexec` для `/tmp` и съёмных носителей |
| Ядро | `kernel.kptr_restrict`, `kernel.unprivileged_bpf_disabled`, `net.ipv4.tcp_syncookies` |
| Наблюдение | централизованные логи, аудит, оповещения |
| Восстановление | проверенные бэкапы вне сервера |

`systemd-analyze security <unit>` оценивает изоляцию сервиса. Эталонные наборы требований — CIS Benchmarks.

> ⚠️ Проверить: перечисленные директивы systemd и параметры ядра здесь не применялись.

## Внутреннее устройство

Ядро проверяет обращение в несколько этапов: сначала обычные права и ACL с учётом capabilities, затем модуль безопасности (LSM) — AppArmor или SELinux; отказ любого этапа запрещает операцию. `sudo` — это SUID-программа: она запускается с правами root, читает политику и только после этого выполняет разрешённую команду, меняя пользователя.

## Подвохи

- **`sudo` на редактор, пейджер или `find`** равносилен полному root: из них можно запустить оболочку.
- **Шаблоны `*` в sudoers** совпадают и с пробелами — легко разрешить лишнее.
- **Членство в группе `docker`** эквивалентно root.
- **Первое совпадение в `sshd_config` выигрывает:** значение в `sshd_config.d` перекрывает основной файл, если `Include` стоит выше.
- **Файрвол и Docker:** опубликованные порты обходят правила ufw.
- **Нестандартный порт SSH** уменьшает шум в логах, но не является защитой.

> ⚠️ Проверить: поведение `*` в sudoers и обход ufw опубликованными портами Docker взяты из документации и здесь не воспроизводились.

## Компромиссы

- **Строгие политики** повышают защиту и стоимость сопровождения.
- **Автообновления** закрывают уязвимости быстрее, но иногда ломают сервис.
- **AppArmor** проще писать, **SELinux** выразительнее.
- **fail2ban** дешёв, но не защищает от распределённого перебора; ключи надёжнее.

## Вопросы с собеседований

<details><summary>1. Что такое принцип наименьших привилегий?</summary>

Выдавать только права, необходимые для задачи.

→ [основы](basics.ru.md#наименьшие-привилегии)

</details>

<details><summary>2. Почему sudoers правят через `visudo`?</summary>

Он проверяет синтаксис и не даёт сломать sudo.

→ [основы](basics.ru.md#sudo)

</details>

<details><summary>3. Чем `sudo` лучше входа под root?</summary>

Права точечные, действия записываются в журнал.

→ [основы](basics.ru.md#sudo)

</details>

<details><summary>4. Как увидеть действующие настройки sshd?</summary>

`sshd -T`.

→ [основы](basics.ru.md#ssh-и-порты)

</details>

<details><summary>5. Что делает бит SUID?</summary>

Программа выполняется с правами владельца файла.

→ [продвинутая](advanced.ru.md#suid-и-capabilities)

</details>

<details><summary>6. Зачем нужны capabilities?</summary>

Выдать часть прав root вместо всех.

→ [продвинутая](advanced.ru.md#suid-и-capabilities)

</details>

<details><summary>7. Чем MAC отличается от DAC?</summary>

Политику задаёт администратор, и владелец файла её не меняет.

→ [продвинутая](advanced.ru.md#apparmor-и-selinux)

</details>

<details><summary>8. Как проверить фильтр fail2ban?</summary>

`fail2ban-regex` на образце лога.

→ [продвинутая](advanced.ru.md#fail2ban)

</details>

<details><summary>9. Почему `sudo vim` опасен?</summary>

Из редактора можно запустить оболочку root.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Чем опасна группа `docker`?</summary>

Её участник фактически root на хосте.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>11. Что происходит, если права разрешают, а AppArmor запрещает?</summary>

Операция запрещается.

→ [эксперт](expert.ru.md#внутреннее-устройство)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Файлы и права](../../modules/04-files-and-permissions/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [10 · Сеть](../../modules/10-networking/overview.ru.md)

## Источники

- [sudoers manual](https://www.sudo.ws/docs/man/sudoers.man/)
- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [AppArmor in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/apparmor/)
- [SELinux notebook](https://github.com/SELinuxProject/selinux-notebook)
- [fail2ban](https://github.com/fail2ban/fail2ban)
