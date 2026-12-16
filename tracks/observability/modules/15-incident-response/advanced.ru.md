---
title: "Расследование инцидентов: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Расследование инцидентов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Порядок действий

1. Подтвердить и оценить влияние.
2. Объявить инцидент, назначить ведущего.
3. **Смягчить**: откат, отключение флага, переключение, добавление ресурсов.
4. Сообщать о состоянии через равные промежутки.
5. Искать причину и проверять восстановление по SLI.
6. Постмортем и задачи.

## Роли

| Роль | Делает |
|---|---|
| ведущий (incident commander) | координирует и решает |
| исполнитель | меняет систему |
| коммуникатор | сообщает заинтересованным |

## Что проверить первым

Что изменилось: выкатки, конфигурация, флаги, нагрузка, зависимости, сертификаты и квоты.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Google SRE Book: Managing Incidents](https://sre.google/sre-book/managing-incidents/)
- [Google SRE Book: Effective Troubleshooting](https://sre.google/sre-book/effective-troubleshooting/)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [Google SRE Book: Being On-Call](https://sre.google/sre-book/being-on-call/)
