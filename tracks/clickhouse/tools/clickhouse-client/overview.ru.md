---
title: "clickhouse-client и clickhouse-local"
lang: ru
track: clickhouse
kind: library
doc: overview
slug: clickhouse-client
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse-client, clickhouse-local, clickhouse, cli, native-protocol]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# clickhouse-client и clickhouse-local

🌐 **Русский** · [English](overview.en.md)

## Коротко

`clickhouse-client` — консольный клиент ClickHouse: интерактивная оболочка с подсветкой и подсказками и пакетный режим для скриптов. Он подключается по родному протоколу (порт 9000), сам разбирает загружаемые файлы и умеет читать и писать файлы на стороне клиента. `clickhouse-local` — тот же движок без сервера: SQL прямо над CSV, JSON и Parquet. Оба — один исполняемый файл `clickhouse`.

## Ключевые идеи

- Пакетный режим: `-q "SQL; SQL"` или `--queries-file`; вывод по умолчанию — `TabSeparated`, формат — `-f` или `FORMAT`.
- Значения передаются параметрами: `{name:Type}` и `--param_name=...`.
- Загрузка: `INSERT ... FORMAT CSVWithNames < file` или `FROM INFILE`; выгрузка: `INTO OUTFILE`.
- `file()` в клиенте выполняется на сервере; файлы на своей машине — через `FROM INFILE`/`INTO OUTFILE`/stdin.
- `clickhouse-local`: `file('*.csv')`, вывод схемы, конвертация форматов, данные stdin как таблица `table`.
- Код возврата — код ошибки ClickHouse по модулю 256.

## Минимальный пример

```bash
clickhouse-client -q "SELECT version()"
clickhouse-client -f PrettyCompact -q "SELECT number, number * 2 AS double FROM numbers(3)"
```

```text
26.8.54.12
   ┌─number─┬─double─┐
1. │      0 │      0 │
2. │      1 │      2 │
3. │      2 │      4 │
   └────────┴────────┘
```

Команды выполняются в оболочке контейнера трека (`docker exec -it clickhouse bash`).

## Когда применять, а когда нет

- ✅ Запросы руками, администрирование, проверка данных.
- ✅ Скрипты загрузки и выгрузки: файлы, сжатие, параметры.
- ✅ Разовый анализ и конвертация файлов без сервера — `clickhouse-local`.
- ❌ Приложение — удобнее клиентская библиотека: [clickhouse-connect](../../libraries/clickhouse-connect/overview.ru.md) или [ClickHouse.Driver](../../libraries/clickhouse-driver-dotnet/overview.ru.md).
- ❌ Доступен только HTTP (порт 8123) — тогда `curl` или библиотека на HTTP.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | интерактивный и пакетный режимы, форматы, подключение, загрузка из stdin, параметры, ошибки, первое знакомство с `clickhouse-local` |
| [2. Продвинутая](advanced.ru.md) | `FROM INFILE`/`INTO OUTFILE`, `file()` на сервере, настройки, скрипты, `clickhouse-local`: схема, stdin, конвертация, маски |
| [3. Экспертная](expert.ru.md) | справочник флагов, конфигурация, родной протокол и разбор `INSERT`, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Модули: [01 · Основы ClickHouse](../../modules/01-clickhouse-basics/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md); [13 · Интеграции](../../modules/13-integrations/overview.ru.md).
- Рядом: [clickhouse-connect](../../libraries/clickhouse-connect/overview.ru.md); рецепт [аналитики логов](../../recipes/log-analytics/overview.ru.md).
- Другие треки: [psql](../../../postgresql/tools/psql/overview.ru.md); [sqlcmd](../../../mssql/tools/sqlcmd/overview.ru.md); [redis-cli](../../../redis/tools/redis-cli/overview.ru.md).
