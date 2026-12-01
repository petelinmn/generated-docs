---
title: "SSMS: продвинутая теория"
lang: ru
track: mssql
kind: library
doc: advanced
slug: ssms
part: 1
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# SSMS: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Планы и производительность

Включите фактический план и читайте операторы справа налево; толщина стрелок отражает объём строк. Подробнее — [планы](../../modules/09-performance-plans/overview.ru.md).

## Администрирование

- **Activity Monitor** — активные процессы и ожидания.
- **Generate Scripts** — получить скрипт объектов, чтобы изменения хранить в репозитории.
- Экспорт базы в `.bacpac` или схемы в `.dacpac`.
- Диалоги резервного копирования и восстановления: почти в каждом есть кнопка **Script**.

## Хорошие привычки

Прежде чем нажать «OK», нажмите **Script** и прочитайте T-SQL: так вы видите, что именно произойдёт, и можете повторить это скриптом.

## Источники

- [SSMS release notes](https://learn.microsoft.com/ssms/release-notes-22)

## Связанные материалы

- [Резервные копии](../../modules/12-backups-and-recovery/overview.ru.md)
