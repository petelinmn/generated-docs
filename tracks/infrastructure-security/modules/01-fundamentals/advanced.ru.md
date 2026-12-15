---
title: "Основы безопасности инфраструктуры: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 01-fundamentals
part: 1
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
versions: "Python 3.14 (examples)"
status: draft
updated: 2026-12-15
---

# Основы безопасности инфраструктуры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Модель угроз

Практичный порядок: (1) что защищаем (активы), (2) от кого (нарушители и их возможности), (3) как могут атаковать (пути), (4) что уже есть (меры), (5) что добавить по приоритету. Для классификации угроз используют STRIDE (подмена, изменение, отказ от авторства, раскрытие, отказ в обслуживании, повышение привилегий), но главное — привести угрозы к реестру с приоритетами, как в примере.

## Управление уязвимостями и конфигурацией

Поверхность растёт с каждой зависимостью и сервисом. Нужны: перечень активов, базовые (эталонные) конфигурации, регулярное обновление, проверка отклонений ([усиление хоста](../02-host-hardening/advanced.ru.md), [уязвимости](../10-vulnerability-management/overview.ru.md)).

## Безопасность по умолчанию

Новое окружение создаётся уже закрытым: сеть без входящих правил, учётные записи без прав, шифрование включено. Открывают явно и записывают причину. Это дешевле, чем искать забытое открытое.

## Разделение обязанностей и сред

Среды разработки, проверки и боевая изолированы: разные учётные записи, секреты, сети. Администратор, выдающий права, не должен сам их одобрять. Так одна ошибка или один злоумышленник не получает всё.

## Мониторинг и реагирование

Профилактика не бывает полной: нужны журналы, оповещения и план реагирования ([обнаружение](../11-detection-and-monitoring/overview.ru.md), [реагирование](../12-incident-response/overview.ru.md)). Чем быстрее обнаружение, тем меньше ущерб.

## Безопасность как процесс

Регулярные обновления, проверки конфигурации, пересмотр доступа ([жизненный цикл идентичности](../../../identity/modules/15-identity-lifecycle/overview.ru.md)), учения. Измеряйте: время устранения критичных уязвимостей, доля непропатченных систем, число открытых портов наружу.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [Microsoft: Shared responsibility in the cloud](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [OWASP: Attack Surface Analysis Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Attack_Surface_Analysis_Cheat_Sheet.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
