---
title: "04 · Миграции: экспертная теория"
lang: ru
track: rust-databases
kind: module
doc: expert
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Миграции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Блокировки `ALTER TABLE`

`ALTER TABLE` требует исключительной блокировки и ждёт конца всех запросов к таблице. Пока он ждёт, за ним выстраиваются и обычные `SELECT`. Предел ожидания превращает остановку сервиса в ошибку миграции:

```rust
use sqlx::PgPool;

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;

    let mut report = pool.begin().await?; // a long report reads the table
    sqlx::query("SELECT count(*) FROM products").execute(&mut *report).await?;

    let mut change = pool.begin().await?;
    sqlx::query("SET LOCAL lock_timeout = '200ms'").execute(&mut *change).await?;
    let result = sqlx::query("ALTER TABLE products ADD COLUMN origin text")
        .execute(&mut *change)
        .await;
    println!("{}", result.unwrap_err());
    Ok(())
}
```

```text
error returned from database: canceling statement due to lock timeout at line 3400
```

| Операция в PostgreSQL | Блокирует надолго? | Обход |
|---|---|---|
| `ADD COLUMN` с постоянным `DEFAULT` | нет (с версии 11) | — |
| `ADD COLUMN` с изменчивым `DEFAULT` | да, перезапись таблицы | добавить без него, заполнить порциями |
| `SET NOT NULL` | да, просмотр таблицы | сначала `CHECK … NOT VALID` и `VALIDATE` |
| `CREATE INDEX` | запрещает запись | `CREATE INDEX CONCURRENTLY` |
| `ALTER COLUMN TYPE` | обычно да | новая колонка |
| внешний ключ | проверка строк | `NOT VALID`, затем `VALIDATE CONSTRAINT` |

## Несколько экземпляров и `CONCURRENTLY`

```rust
use sqlx::PgPool;
use sqlx::migrate::Migrator;
use std::fs;

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql("DROP TABLE _sqlx_migrations, products").execute(&pool).await?;

    let dir = std::env::temp_dir().join("tea-migrations");
    let _ = fs::remove_dir_all(&dir);
    fs::create_dir(&dir)?;
    fs::write(dir.join("1_products.sql"), "CREATE TABLE products (id bigserial, name text);")?;
    fs::write(
        dir.join("2_index.sql"),
        "-- no-transaction\nCREATE INDEX CONCURRENTLY products_name ON products (name);",
    )?;

    let migrator = Migrator::new(dir.as_path()).await?;
    let (a, b, c) = tokio::join!(migrator.run(&pool), migrator.run(&pool), migrator.run(&pool));
    println!("{} {} {}", a.is_ok(), b.is_ok(), c.is_ok());

    let indexes: Vec<String> =
        sqlx::query_scalar("SELECT indexname::text FROM pg_indexes WHERE tablename = 'products'")
            .fetch_all(&pool)
            .await?;
    println!("{indexes:?}");
    fs::remove_dir_all(&dir)?;
    Ok(())
}
```

```text
true true true
["products_name"]
```

- Три одновременных запуска завершились успешно: sqlx берёт в PostgreSQL рекомендательную блокировку (advisory lock), и миграции выполняет один, а остальные ждут и видят готовый журнал.
- `CREATE INDEX CONCURRENTLY` запрещён внутри транзакции. Первая строка `-- no-transaction` отключает её для этого файла. Держите в таком файле один оператор: при ошибке откатывать нечего, а прерванное построение оставляет недействительный индекс, который удаляют вручную.

## Справочник `Migrator`

| Метод | Действие |
|---|---|
| `run` | применить недостающие |
| `run_to(version, …)` | применить до версии включительно |
| `undo(…, version)` | откатить до версии |
| `skip` | отметить применёнными, не выполняя: для уже существующей базы |
| `set_ignore_missing(true)` | не считать ошибкой записи без файлов |
| `set_locking(false)` | без рекомендательной блокировки, например для CockroachDB |

## Подвохи

- После ошибки `run` не снимает рекомендательную блокировку: она живёт, пока открыто соединение. Повторный `run` в том же пуле может взять другое соединение и ждать бесконечно. Правильная реакция на ошибку миграции — завершить процесс. Опыт из продвинутой теории обходит это пулом из одного соединения: повторный захват в том же сеансе проходит.
- Git на Windows может заменить переводы строк, и контрольная сумма разойдётся с сервером. Закрепите `*.sql text eol=lf` в `.gitattributes`.
- Две ветки с одинаковым номером миграции конфликтуют. `sqlx migrate add` по умолчанию использует метку времени.
- Прокси PgBouncer в режиме транзакций несовместим с сессионными рекомендательными блокировками: миграции запускают в обход него.
- Долгий перенос данных внутри миграции держит блокировки и задерживает запуск сервиса.
- Проверка запросов `query!` требует, чтобы база разработчика имела ту же схему: сначала миграции, затем сборка.

## Вопросы с собеседований

<details>
<summary>Как sqlx узнаёт, что миграция применена?</summary>


По версии в таблице `_sqlx_migrations`.


</details>

<details>
<summary>Зачем контрольная сумма?</summary>


Обнаружить изменение уже применённого файла.


</details>

<details>
<summary>Что будет при ошибке в середине файла?</summary>


В PostgreSQL файл откатится целиком.


</details>

<details>
<summary>Когда `migrate!()` читает файлы?</summary>


При компиляции.


</details>

<details>
<summary>Как добавить индекс, не останавливая запись?</summary>


`CREATE INDEX CONCURRENTLY` в миграции без транзакции.


</details>

<details>
<summary>Почему опасен `ALTER TABLE` при долгом отчёте?</summary>


Он ждёт отчёт, а новые запросы ждут его.


</details>

<details>
<summary>Как переименовать колонку без простоя?</summary>


Добавить новую, писать в обе, перенести данные, удалить старую.


</details>

<details>
<summary>Что если сервис запускается в трёх экземплярах?</summary>


Рекомендательная блокировка пропускает миграции по одной.


</details>

<details>
<summary>Почему откат не панацея?</summary>


Удалённые данные он не вернёт.


</details>

<details>
<summary>Где лучше применять миграции в большой системе?</summary>


Отдельным шагом поставки с отдельными правами.


</details>

## Чек-лист code review

- Добавлен новый файл, старые не изменены.
- Схема совместима с кодом, который ещё работает.
- Нет долгих блокировок на больших таблицах; задан `lock_timeout`.
- Перенос данных вынесен и идёт порциями.
- `CONCURRENTLY` стоит один в файле без транзакции.

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)

## Источники

- [Migrator](https://docs.rs/sqlx/0.9/sqlx/migrate/struct.Migrator.html)
- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [CREATE INDEX CONCURRENTLY](https://www.postgresql.org/docs/17/sql-createindex.html#SQL-CREATEINDEX-CONCURRENTLY)
