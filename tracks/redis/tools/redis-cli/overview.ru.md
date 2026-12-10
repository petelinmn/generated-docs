---
title: "redis-cli"
lang: ru
track: redis
kind: library
doc: overview
slug: redis-cli
part: 2
levels: [1, 2, 3, 4]
tags: [redis-cli, redis, cli, scan, bigkeys, latency, mass-insertion]
versions: "Redis 8.12.2; redis-cli 8.12.2"
status: draft
updated: 2026-12-10
---

# redis-cli

🌐 **Русский** · [English](overview.en.md)

## Коротко

`redis-cli` — клиент командной строки, который поставляется вместе с Redis. Он работает как интерактивная оболочка с подсказками и справкой, выполняет одну команду для shell-скриптов и включает набор диагностических режимов: поиск ключей без блокировки, анализ больших ключей и памяти, измерение задержек, статистику, массовую загрузку и снятие снимка RDB.

## Ключевые идеи

- Два режима: интерактивный (без команды в аргументах) и одной командой (`redis-cli GET k`).
- Формат вывода зависит от того, терминал ли stdout: в терминале — `(integer) 1`, в канале — `1`. Явно: `--raw`, `--no-raw`, `--csv`, `--json`.
- Ошибка Redis по умолчанию даёт код возврата 0; для скриптов нужен `-e`.
- `--scan --pattern` вместо `KEYS`: обход курсором не блокирует сервер.
- `--bigkeys` (элементы), `--memkeys` (память), `--keystats` (топ и перцентили) — поиск больших ключей.
- `--latency`, `--stat`, `MONITOR` — диагностика; `--pipe` — быстрая загрузка; `--eval` — скрипты Lua из файла.
- Пароль — через `REDISCLI_AUTH` или `--askpass`, а не `-a`.

## Минимальный пример

```bash
redis-cli FLUSHALL
redis-cli PING
redis-cli SET greeting "hello world"
redis-cli GET greeting
redis-cli INCR visits
```

```text
OK
PONG
OK
hello world
1
```

Команды выполняются в оболочке контейнера трека (`docker exec -it learn-redis sh`); вывод сырой, потому что stdout — не терминал.

## Когда применять, а когда нет

- ✅ Проверить подключение и данные, выполнить разовую команду.
- ✅ Диагностика на работающем сервере: задержки, большие ключи, поток команд.
- ✅ Простые shell-скрипты, cron, массовая загрузка через `--pipe`.
- ❌ Логика с ветвлениями, повторными попытками и произвольными именами ключей — удобнее и надёжнее в клиентской библиотеке ([redis-py](../../libraries/redis-py/overview.ru.md)).
- ❌ Наглядный обзор данных мышкой — для этого есть GUI Redis Insight.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовый](basics.ru.md) | режимы, формат вывода, подключение, `-x`, `-e`, `-r`, `HELP` |
| [2. Продвинутый](advanced.ru.md) | `--scan`, `--bigkeys`/`--memkeys`/`--keystats`, задержки, `--stat`, `MONITOR`, CSV/JSON, `--eval`, `--pipe` |
| [3. Экспертный](expert.ru.md) | справочник флагов, протокол, `--rdb`, аутентификация, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |

## Связанные материалы

- Модули: [01 · Основы Redis](../../modules/01-redis-basics/overview.ru.md); [13 · Производительность и память](../../modules/13-performance-and-memory/overview.ru.md); [14 · Безопасность и эксплуатация](../../modules/14-security-and-operations/overview.ru.md).
- Рядом: [redis-py](../../libraries/redis-py/overview.ru.md) — клиент для Python.
- Другие треки: [консольные утилиты Kafka](../../../kafka/tools/kafka-cli/overview.ru.md); [psql](../../../postgresql/tools/psql/overview.ru.md); [sqlcmd](../../../mssql/tools/sqlcmd/overview.ru.md).
- [clickhouse-client — консольный клиент ClickHouse](../../../clickhouse/tools/clickhouse-client/overview.ru.md)
