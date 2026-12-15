---
title: "Усиление хоста Linux: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 02-host-hardening
part: 1
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
versions: "Ubuntu 24.04 (WSL2, kernel 6.6), OpenSSH 10.3, Python 3.14"
status: draft
updated: 2026-12-15
---

# Усиление хоста Linux: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Эталоны CIS

CIS Benchmarks — подробные проверяемые списки настроек для ОС и ПО, с профилями «уровень 1» (практичный минимум без заметных потерь) и «уровень 2» (строже, для повышенных требований). Их применяют как основу, а не слепо: каждое отклонение документируют. Проверку автоматизируют (сканеры соответствия) и запускают регулярно.

## Усиление в образе и как код

Лучший способ — не усиливать работающий сервер руками, а собирать образ или шаблон с усилением и проверять его в конвейере ([IaC](../08-iac-security/overview.ru.md)). Тогда конфигурация повторяема, ревьюится, а отклонения (drift) ловятся сравнением. Серверы заменяют, а не «лечат».

## SSH: детали

- Доступ через бастион или VPN, порт SSH не открыт в интернет.
- Короткоживущие сертификаты SSH или ключи, привязанные к людям, вместо общих ключей.
- Отключить лишнее: переадресации, туннели, если не нужны.
- Ограничить пользователей и группы (`AllowUsers`, `AllowGroups`).
- Не забывать про порядок: первое значение побеждает (проверено на модели).

## Журнал и аудит

Централизуйте журналы: хост, который взломан, может стереть локальные. Фиксируйте входы, `sudo`, изменения чувствительных файлов; события отправляйте во внешнее хранилище ([обнаружение](../11-detection-and-monitoring/overview.ru.md)). В правилах `auditd` следят за путями и системными вызовами.

## Отказоустойчивость мер

Усиление не должно ломать работу: проверяйте на тестовой среде, вводите постепенно (сначала режим наблюдения), имейте путь отката. Например, отключение паролей SSH без проверки ключей закроет вас снаружи.

## Что не делать

- Отключать SELinux/AppArmor «чтобы заработало»; лучше настроить профиль.
- Выдавать `NOPASSWD: ALL` в `sudo` без причины.
- Оставлять учётные записи по умолчанию и пустые пароли.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [OpenSSH: sshd_config(5)](https://man.openbsd.org/sshd_config)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
- [Ubuntu Server: Automatic updates](https://documentation.ubuntu.com/server/how-to/software/automatic-updates/)
- [Linux kernel: sysctl documentation](https://docs.kernel.org/admin-guide/sysctl/index.html)
- [auditctl(8)](https://man7.org/linux/man-pages/man8/auditctl.8.html)
