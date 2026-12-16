---
title: "Oracle Database"
lang: ru
track: oracle
kind: track
doc: overview
slug: oracle
tags: [oracle, transaction, index, optimizer, partitioning, backup, data-guard]
versions: "Oracle AI Database 26ai Free 23.26"
default_level: 4
status: draft
updated: 2026-12-16
---

# Oracle Database

🌐 **Русский** · [English](overview.en.md)

## Коротко

Oracle Database — коммерческая реляционная СУБД, распространённая в банках, телекоме и крупных корпоративных системах. Сервер состоит из базы (файлы) и экземпляра (память и процессы); согласованное чтение построено на undo, а журнал redo обеспечивает восстановление. Трек рассказывает про саму СУБД; язык SQL — в треке [SQL](../sql/overview.ru.md), процедурный язык — в треке [PL/SQL](../plsql/overview.ru.md).

**Пререквизиты:** [SQL](../sql/overview.ru.md) (модули 01–06).

## Окружение

| Что | Инструмент |
|---|---|
| СУБД | Oracle AI Database 26ai Free 23.26 в контейнере `container-registry.oracle.com/database/free:latest-lite` |
| Клиент | SQL\*Plus из контейнера: `docker exec -it learn-oracle sqlplus …`; опыты с двумя сеансами — два окна |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Как поднять | см. [базовую теорию модуля об архитектуре](modules/01-architecture/basics.ru.md) |

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Архитектура Oracle](modules/01-architecture/overview.ru.md) — экземпляр и база, CDB и PDB, память, процессы, блоки и сегменты
- [02 · Таблицы и типы данных](modules/02-tables-and-data-types/overview.ru.md) — `NUMBER`, `DATE`, `NULL` и пустая строка, ограничения, последовательности
- [03 · Транзакции и undo](modules/03-transactions-and-undo/overview.ru.md) — согласованное чтение, блокировки, изоляция, deadlock, flashback
- [04 · Индексы](modules/04-indexes/overview.ru.md) — B-tree, составные, по выражению, bitmap, index-organized tables
- [05 · Планы выполнения](modules/05-execution-plans/overview.ru.md) — `DBMS_XPLAN`, методы доступа и соединения

### Часть 2. Продвинутые темы

- [06 · Оптимизатор и статистика](modules/06-optimizer-and-statistics/overview.ru.md) — стоимость, гистограммы, хинты, стабильность планов
- [07 · Курсоры и Shared Pool](modules/07-cursors-and-shared-pool/overview.ru.md) — разбор, связанные переменные, adaptive cursor sharing
- [08 · Секционирование](modules/08-partitioning/overview.ru.md) — range, list, hash, interval, отсечение секций
- [09 · Redo и восстановление](modules/09-redo-and-recovery/overview.ru.md) — журналы, контрольные точки, архивный режим
- [10 · Диагностика производительности](modules/10-performance-diagnostics/overview.ru.md) — события ожидания, AWR, ASH, трассировка

### Часть 3. Темы для опытных

- [11 · Резервное копирование и RMAN](modules/11-backup-and-rman/overview.ru.md) — RMAN, восстановление на момент времени, Data Pump
- [12 · Data Guard](modules/12-data-guard/overview.ru.md) — резервные базы, переключение, уровни защиты
- [13 · RAC и высокая доступность](modules/13-rac-and-availability/overview.ru.md) — кластер, Cache Fusion, сервисы
- [14 · Безопасность](modules/14-security/overview.ru.md) — пользователи, роли, VPD, аудит, шифрование
- [15 · Мультиарендность и обновления](modules/15-multitenant-and-upgrades/overview.ru.md) — операции с PDB, ресурсы, переход между версиями

## Связанные треки

- [PL/SQL](../plsql/overview.ru.md) — процедурный язык внутри базы
- [SQL](../sql/overview.ru.md) — язык запросов
- [Устройство баз данных](../databases-internals/overview.ru.md) — страницы, WAL, MVCC
- [PostgreSQL](../postgresql/overview.ru.md) — сравнение с открытой СУБД
- [Microsoft SQL Server](../mssql/overview.ru.md) — ещё одна корпоративная СУБД
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека

## Источники

- [Oracle AI Database 26ai Documentation](https://docs.oracle.com/en/database/oracle/oracle-database/26/index.html)
- [Database Concepts](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/introduction-to-oracle-database.html)
