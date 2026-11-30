---
title: "Основы PostgreSQL: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 01-postgresql-basics
part: 1
tags: [architecture, catalogs, processes, connections, postgres]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Основы PostgreSQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [продвинутую теорию](advanced.ru.md).

## Под капотом

Главный серверный процесс (postmaster) принимает соединения и для каждого запускает отдельный процесс-обработчик (backend). Процессы делят общую память, главная часть которой — кэш страниц `shared_buffers`. Фоновые процессы видны в `pg_stat_activity`:

```text
 autovacuum launcher
 background writer
 checkpointer
 client backend
 logical replication launcher
 walwriter
```

| Процесс | Задача |
|---|---|
| client backend | обслуживает одно соединение |
| walwriter | сбрасывает журнал упреждающей записи (WAL) |
| checkpointer | выполняет контрольные точки |
| background writer | заранее записывает изменённые страницы |
| autovacuum launcher | запускает очистку мёртвых версий строк |
| logical replication launcher | запускает обработчики логической репликации |

Изменение сначала попадает в WAL и становится долговечным при фиксации, а страницы таблиц записываются на диск позже. Поэтому после сбоя сервер восстанавливается, проигрывая WAL.

Поскольку на соединение приходится процесс, тысячи прямых соединений дороги. Число ограничено `max_connections`; приложения используют пул в драйвере или внешний пулер (например, PgBouncer).

Файлы таблиц лежат в каталоге данных (в этом образе `/var/lib/postgresql/data`), путь вида `base/<OID базы>/<номер файла>` возвращает `pg_relation_filepath('app.users')`.

## Справочник

### Значения по умолчанию на стенде

| Параметр | Значение | Контекст |
|---|---|---|
| `port` | 5432 | |
| `max_connections` | 100 | `postmaster` |
| `shared_buffers` | 128MB | `postmaster` |
| `password_encryption` | scram-sha-256 | |
| `listen_addresses` | `*` (задано образом; в исходниках сервера — `localhost`) | |
| `search_path` | `"$user", public` | `user` |
| `work_mem` | | `user` |
| `log_statement` | | `superuser` |

Контекст из `pg_settings` говорит, как применить изменение: `postmaster` — нужен перезапуск; `sighup` — достаточно перечитать конфигурацию (`SELECT pg_reload_conf()`); `superuser` и `user` — можно менять `SET` в сеансе (первое — с привилегиями).

### Где задаётся параметр

`postgresql.conf` → `ALTER SYSTEM` → `ALTER DATABASE ... SET` → `ALTER ROLE ... SET` → `SET` в сеансе → `SET LOCAL` в транзакции: каждый следующий уровень перекрывает предыдущие.

### Подключение

| Что | Флаг `psql` | Переменная окружения |
|---|---|---|
| хост | `-h` | `PGHOST` |
| порт | `-p` | `PGPORT` |
| роль | `-U` | `PGUSER` |
| база | `-d` | `PGDATABASE` |

То же одной строкой: `psql postgresql://user@host:5432/dbname`. Кого и как пускать, определяет файл `pg_hba.conf`.

### Объекты уровня кластера

Роли, базы и табличные пространства общие для кластера. Таблицы, схемы, функции, типы и расширения принадлежат конкретной базе.

## Подвохи

### Между базами нет запросов

```sql
SELECT * FROM postgres.public.t;
-- ERROR:  cross-database references are not implemented: "postgres.public.t"
```

Для доступа к другой базе нужны `postgres_fdw` или `dblink`; часто достаточно схем в одной базе.

### Длинное имя молча совпадает с другим

Два имени, различающиеся только после 63-го байта, после обрезания станут одинаковыми. Об обрезании сообщает лишь `NOTICE`, который легко пропустить в логе миграции.

### COMMIT после ошибки ничего не сохраняет

В прерванной транзакции `COMMIT` отвечает `ROLLBACK`. Скрипт, проверяющий только отсутствие исключения на `COMMIT`, может решить, что всё записано.

### Один порт — один кластер

Два кластера на одной машине должны слушать разные порты. Локально установленный PostgreSQL часто уже занимает 5432, и контейнер не запустится или клиент попадёт не туда: проверяйте `SELECT version()`.

## Компромиссы и альтернативы

| Разделить через | Плюс | Минус |
|---|---|---|
| схемы | общие запросы и транзакции | изоляция только правами |
| базы | сильнее изоляция, отдельное восстановление дампа | нет прямых запросов между ними |
| кластеры | независимые ресурсы, версии и настройки | больше эксплуатации |

SQLite подходит встроенному приложению без сервера; PostgreSQL нужен, когда с данными по сети одновременно работают многие клиенты.

## Вопросы с собеседований

**1. Чем кластер отличается от базы?**

<details><summary>Ответ</summary>

Кластер — все базы под управлением одного экземпляра сервера с общими ролями; база — изолированный набор объектов внутри него.

</details>

**2. Можно ли соединить таблицы из двух баз одним запросом?**

<details><summary>Ответ</summary>

Напрямую нет. Нужны `postgres_fdw`, `dblink` или размещение в схемах одной базы.

</details>

**3. Почему соединения дорогие?**

<details><summary>Ответ</summary>

На каждое запускается отдельный процесс со своей памятью. Поэтому используют пул.

</details>

**4. Что такое WAL и зачем он?**

<details><summary>Ответ</summary>

Журнал изменений, записываемый раньше страниц данных. Он даёт долговечность и восстановление после сбоя, на нём строится репликация.

</details>

**5. Что такое `search_path`?**

<details><summary>Ответ</summary>

Список схем для поиска неуточнённых имён; первая существующая в нём получает новые объекты.

</details>

**6. Подвох: после отката номер identity освободится?**

<details><summary>Ответ</summary>

Нет. Последовательности не откатываются.

</details>

**7. Какие команды нельзя выполнить в транзакции?**

<details><summary>Ответ</summary>

Например, `CREATE DATABASE` и `DROP DATABASE`, `VACUUM`, `CREATE INDEX CONCURRENTLY`. Большинство остального DDL транзакционно.

</details>

**8. Что происходит с транзакцией после ошибки?**

<details><summary>Ответ</summary>

Она прервана: команды отвергаются, пока не будет `ROLLBACK`, `ROLLBACK TO SAVEPOINT` или конец блока.

</details>

**9. Чем `psql`-команда `\dt` отличается от SQL?**

<details><summary>Ответ</summary>

Это метакоманда клиента: она сама выполняет запросы к системным каталогам и в других клиентах не работает.

</details>

**10. Чем `information_schema` отличается от `pg_catalog`?**

<details><summary>Ответ</summary>

Первая — переносимые представления стандарта, второй — полные специфичные для PostgreSQL сведения.

</details>

**11. Как узнать, нужен ли перезапуск после изменения параметра?**

<details><summary>Ответ</summary>

По `pg_settings.context`: `postmaster` требует перезапуска.

</details>

## Связанные материалы

- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)
- [06 · Транзакции](../06-transactions/overview.ru.md)

## Источники

- [PostgreSQL 17: how connections are established](https://www.postgresql.org/docs/17/connect-estab.html)
- [PostgreSQL 17: write-ahead logging](https://www.postgresql.org/docs/17/wal-intro.html)
- [PostgreSQL 17: setting parameters](https://www.postgresql.org/docs/17/config-setting.html)
- [PostgreSQL 17: connection settings](https://www.postgresql.org/docs/17/runtime-config-connection.html)
