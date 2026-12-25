---
title: "psql: экспертная теория"
lang: ru
track: postgresql
kind: library
doc: expert
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-25
---

# psql: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Справочник

| Ключ | Действие |
|---|---|
| `-h -p -U -d` | куда подключаться |
| `-c`, `-f` | команда, файл |
| `-v name=value` | переменная |
| `-X` | не читать `psqlrc` |
| `-1` | одна транзакция |
| `-A -t -F`, `--csv`, `-H` | формат |
| `-q` | меньше служебных сообщений |
| `-o`, `-L` | вывод в файл, журнал сессии |

| Мета-команда | Действие |
|---|---|
| `\d+`, `\di`, `\dv`, `\df`, `\du`, `\dn`, `\dp`, `\dx` | подробности, индексы, представления, функции, роли, схемы, права, расширения |
| `\i`, `\o`, `\e` | выполнить файл, вывод в файл, редактор |
| `\set`, `\unset`, `\getenv`, `\setenv` | переменные |
| `\gset`, `\gexec`, `\gx` | результат в переменные, выполнить результат, вертикально |
| `\if`, `\elif`, `\else`, `\endif` | условия |
| `\watch` | повторять запрос |
| `\password` | сменить пароль без отправки открытого текста в SQL |
| `\pset` | настройки вывода |
| `\!` | команда оболочки |

## gset и gexec

```sql
SELECT count(*) AS n FROM items \gset
\echo :n
SELECT format('CREATE TABLE tmp%s(id int)', i) FROM generate_series(1,2) i \gexec
\dt tmp*
```

```text
2
CREATE TABLE
CREATE TABLE
        List of relations
 Schema | Name | Type  |  Owner
--------+------+-------+----------
 public | tmp1 | table | postgres
 public | tmp2 | table | postgres
```

## Подвохи

### \if принимает только булево

`\if :n` при `n = 2` даёт `unrecognized value "2" for "\if expression": Boolean expected`. Считайте условие в SQL (`SELECT count(*) > 0 AS has \gset`).

### Ошибка не меняет код возврата скрипта

Без `ON_ERROR_STOP` — код 0.

### -1 без ON_ERROR_STOP

Задавайте их вместе: вместе они дают «всё или ничего» и ненулевой код.

## Альтернативы

[pgAdmin](../pgadmin/overview.ru.md) — графический клиент; драйверы — для приложений.

## Вопросы с собеседований

**1. `\copy` против `COPY`?**

<details><summary>Ответ</summary>

Файл на клиенте против файла на сервере.

</details>

**2. Как остановить скрипт на ошибке?**

<details><summary>Ответ</summary>

`ON_ERROR_STOP=1`.

</details>

**3. Как безопасно подставить значение?**

<details><summary>Ответ</summary>

`:'var'`, идентификатор — `:"var"`.

</details>

**4. Зачем `-X` в автоматизации?**

<details><summary>Ответ</summary>

Чтобы личные настройки не меняли поведение.

</details>

**5. Как посмотреть SQL, стоящий за `\d`?**

<details><summary>Ответ</summary>

Запустить с `-E` (`--echo-hidden`).

</details>

## Чек-лист code review

- Скрипт запускается с `-X -v ON_ERROR_STOP=1`, связанные изменения — с `-1`.
- Значения подставляются через `:'var'` и `:"var"`, а не голым `:var`.
- Пароля нет в командной строке и в репозитории.
- `\copy` и `COPY` не перепутаны: понятно, на чьей стороне файл.
- Код возврата проверяется вызывающим скриптом.

## Шпаргалка

- `\d`, `\x`, `\timing`, `\copy`.
- `-X -v ON_ERROR_STOP=1 -1 -f`.

## Связанные материалы

- [pg_dump](../pg-dump/overview.ru.md)

## Источники

- [psql](https://www.postgresql.org/docs/17/app-psql.html)
