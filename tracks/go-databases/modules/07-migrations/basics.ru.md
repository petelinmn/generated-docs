---
title: "07 · Миграции: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 07-migrations
part: 2
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Миграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-database-sql/basics.ru.md), [модуль 04](../04-transactions/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Разработчик добавил столбец у себя, выложил программу — и она упала: в рабочей базе столбца нет. Кто-то исправил таблицу руками, и теперь никто не знает, чем базы отличаются. К концу модуля читатель умеет:

- описывать изменения файлами;
- применять их командой и из программы;
- не ломать работающую версию.

## Модель: журнал ремонта

У здания есть журнал: «1 — построили, 2 — пробили окно». По нему можно повторить тот же дом в другом месте. База хранит номер последней выполненной записи в особой таблице. **Мигратор** сравнивает номер с папкой файлов и выполняет недостающие. Переписывать старую запись нельзя: в одних домах её уже выполнили.

```mermaid
flowchart LR
  F[files 1, 2, 3] --> M[migrator]
  V[(version table: 1)] --> M
  M -->|runs 2, then 3| D[(database)]
  M -->|saves 3| V
```

## Подготовка

PostgreSQL на порту 55432, как в [модуле 01](../01-database-sql/basics.ru.md), и по базе на каждый опыт (их можно создать любым клиентом):

```bash
for name in migrate_cli migrate_app migrate_dirty migrate_lock; do
  docker exec learn-godb createdb -U postgres "$name"
done
```

Команда goose:

```bash
go get -tool github.com/pressly/goose/v3/cmd/goose@latest
go tool goose --version
```

Ниже команда записана коротко: `goose`.

## Первые миграции

`migrations/00001_create_teas.sql`:

```sql
-- +goose Up
CREATE TABLE teas (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name  text NOT NULL UNIQUE,
    price int  NOT NULL CHECK (price > 0)
);

-- +goose Down
DROP TABLE teas;
```

`migrations/00002_add_origin.sql`:

```sql
-- +goose Up
ALTER TABLE teas ADD COLUMN origin text NOT NULL DEFAULT 'unknown';

-- +goose Down
ALTER TABLE teas DROP COLUMN origin;
```

```bash
export GOOSE_DRIVER=postgres GOOSE_MIGRATION_DIR=migrations
export GOOSE_DBSTRING="postgres://postgres:postgres@127.0.0.1:55432/migrate_cli"
goose up
goose status
goose down
```

```text
OK   00001_create_teas.sql (5ms)
OK   00002_add_origin.sql (5ms)
goose: successfully migrated database to version: 2
    Applied At                  Migration
    =======================================
    Thu Dec 31 12:00:00 2026 -- 00001_create_teas.sql
    Thu Dec 31 12:00:00 2026 -- 00002_add_origin.sql
OK   00002_add_origin.sql (5ms)
```

Разбор:

- Комментарии `-- +goose Up` и `-- +goose Down` делят файл: сделать и отменить.
- `up` выполнил оба файла и запомнил номера в таблице `goose_db_version`.
- Каждый файл — своя транзакция: при ошибке изменения этого файла отменяются.
- `down` отменил последнюю. Это удобно при разработке. В рабочей базе `DROP COLUMN` стирает данные, поэтому там чаще пишут новую миграцию вперёд.
- Новый файл создаёт команда `goose create add_stock sql`; по умолчанию номер — дата и время, и две ветки не займут один номер.

## Запуск из программы

Файлы кладут внутрь программы. `migrations/migrations.go`:

```go
package migrations

import "embed"

//go:embed *.sql
var FS embed.FS
```

```go
package main

import (
	"context"
	"database/sql"
	"fmt"
	"log"
	"sync"

	_ "github.com/jackc/pgx/v5/stdlib"
	"github.com/pressly/goose/v3"
	"github.com/pressly/goose/v3/lock"

	"demo/migrations"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/migrate_app"

func migrate(ctx context.Context, db *sql.DB) ([]*goose.MigrationResult, error) {
	locker, err := lock.NewPostgresSessionLocker() // only one copy migrates, the others wait
	if err != nil {
		return nil, err
	}
	provider, err := goose.NewProvider(goose.DialectPostgres, db, migrations.FS, goose.WithSessionLocker(locker))
	if err != nil {
		return nil, err
	}
	return provider.Up(ctx)
}

func main() {
	ctx := context.Background()
	db, err := sql.Open("pgx", dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()

	var copies sync.WaitGroup
	var mu sync.Mutex
	applied := 0
	for range 3 { // three copies of the program start at the same time
		copies.Go(func() {
			results, err := migrate(ctx, db)
			if err != nil {
				log.Fatal(err)
			}
			mu.Lock()
			defer mu.Unlock()
			applied += len(results)
		})
	}
	copies.Wait()
	fmt.Println("applied by all copies:", applied)

	var version int
	if err := db.QueryRowContext(ctx, "SELECT max(version_id) FROM goose_db_version").Scan(&version); err != nil {
		log.Fatal(err)
	}
	fmt.Println("version:", version)
}
```

```text
applied by all copies: 2
version: 2
```

Разбор:

- `go:embed` вкладывает файлы в исполняемый файл: версия программы и схема не разойдутся.
- Три копии стартовали вместе, а миграции применены один раз. `WithSessionLocker` берёт замок в PostgreSQL: первая копия работает, остальные ждут и находят, что делать нечего.
- Для `database/sql` используется драйвер pgx из [модуля 02](../02-pgx/basics.ru.md).

Запускать при старте просто. Отдельный шаг выкладки надёжнее: у обычной программы нет прав менять схему, а долгая миграция не мешает проверкам запуска.

## Когда использовать

| Критерий | goose | golang-migrate | Atlas |
|---|---|---|---|
| файлы | один на версию | два: `up` и `down` | схема или файлы |
| миграции на Go | да | нет | нет |
| разница ищется сама | нет | нет | да |
| проверка опасных изменений | нет | нет | есть |

## Попробуйте сами

<details>
<summary>Сделайте ошибку во втором файле и выполните `up`.</summary>


Первая миграция останется, вторая отменится целиком, `status` покажет её как `Pending`.


</details>

<details>
<summary>Измените уже применённый файл и снова выполните `up`.</summary>


Ничего не произойдёт: goose сравнивает номера, а не содержимое. Базы молча разойдутся.


</details>

## Ошибки новичка

- ❌ Править применённый файл → ✅ новая миграция.
- ❌ Менять рабочую базу руками → ✅ файл и PR.
- ❌ `NOT NULL` без значения по умолчанию для заполненной таблицы → ✅ `DEFAULT` или три шага из [продвинутой теории](advanced.ru.md).
- ❌ Выложить код раньше схемы → ✅ сначала совместимая миграция.

## Итоги

- Схема живёт в Git, номер версии — в базе.
- Одна миграция — одно изменение, вперёд.
- Замок не даёт копиям мешать друг другу.

**Дальше:** миграции пригодятся и тестам: по ним строится настоящая база для проверки запросов — [модуль 08](../08-testing/overview.ru.md).

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Alembic](../../../sqlalchemy/modules/08-alembic/overview.ru.md)
- [Миграции в Rust](../../../rust-databases/modules/04-migrations/overview.ru.md)

## Источники

- [goose](https://pressly.github.io/goose/)
- [golang-migrate](https://github.com/golang-migrate/migrate)
