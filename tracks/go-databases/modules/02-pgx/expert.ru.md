---
title: "02 · pgx: экспертная теория"
lang: ru
track: go-databases
kind: module
doc: expert
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 02 · pgx: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Режимы выполнения запросов

| `QueryExecMode` | Что делает |
|---|---|
| `CacheStatement` (по умолчанию) | готовит запрос и кэширует его на соединении |
| `CacheDescribe` | кэширует только описание типов |
| `DescribeExec` | описывает перед каждым выполнением |
| `Exec` | без подготовки, типы выводятся из аргументов |
| `SimpleProtocol` | простой протокол, значения подставляет клиент |

Режим задают в `default_query_exec_mode` строки подключения. Прокси-пулеры в режиме транзакций (PgBouncer до поддержки подготовленных запросов) требуют `Exec` или `SimpleProtocol`.

## Подвох: изменение схемы

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
)

func main() {
	ctx := context.Background()
	const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"
	conn, _ := pgx.Connect(ctx, dsn)
	defer conn.Close(ctx)
	conn.Exec(ctx, "DROP TABLE IF EXISTS t; CREATE TABLE t (a int); INSERT INTO t VALUES (1)")

	read := func() {
		rows, _ := conn.Query(ctx, "SELECT * FROM t")
		values, err := pgx.CollectRows(rows, pgx.RowToMap)
		fmt.Println(values, err)
	}
	read()
	conn.Exec(ctx, "ALTER TABLE t ADD COLUMN b int DEFAULT 2")
	read()
	read()
}
```

```text
[map[a:1]] <nil>
[] ERROR: cached plan must not change result type (SQLSTATE 0A000)
[map[a:1 b:2]] <nil>
```

Второй вызов использовал запрос, подготовленный до `ALTER TABLE`, и получил ошибку; pgx сбросил кэш, и третий прошёл. Поэтому миграции делают совместимыми, перечисляют столбцы явно и готовы к единичной ошибке после изменения схемы.

## Прочие подвохи

- `*pgx.Conn` не потокобезопасен.
- Пока не закрыты `Rows`, соединение занято: новый запрос на нём даст ошибку `conn busy`.
- Отмена контекста во время запроса по умолчанию закрывает соединение.
- `timestamptz` не хранит часовой пояс: сравнивают моменты времени, а не представления.

## Вопросы с собеседований

<details>
<summary>Чем pgx лучше `database/sql` для PostgreSQL?</summary>


Типы, batch, `COPY`, `LISTEN`, сбор в структуры.


</details>

<details>
<summary>Как собрать строки в структуры?</summary>


`CollectRows` с `RowToStructByName`.


</details>

<details>
<summary>Как передать массив?</summary>


Срезом Go.


</details>

<details>
<summary>Атомарен ли batch?</summary>


Без явной транзакции команды выполняются в неявной и отменяются вместе.


</details>

<details>
<summary>Когда `COPY` лучше `INSERT`?</summary>


При массовой загрузке без разрешения конфликтов.


</details>

<details>
<summary>Что такое кэш подготовленных запросов?</summary>


pgx готовит каждый текст запроса один раз на соединение.


</details>

<details>
<summary>Почему после миграции возникает «cached plan must not change result type»?</summary>


Подготовленный запрос описывал старый набор столбцов.


</details>

<details>
<summary>Надёжен ли `NOTIFY`?</summary>


Нет: без слушателя сообщение теряется.


</details>

<details>
<summary>Что проверить при PgBouncer?</summary>


Режим пулера и режим выполнения запросов.


</details>

<details>
<summary>Как получить код ошибки?</summary>


`errors.AsType[*pgconn.PgError]`.


</details>

## Чек-лист code review

- Ошибка сборщика проверяется.
- Столбцы перечислены явно.
- Соединение не разделяется между горутинами.
- Batch закрывают и проверяют `Close`.
- Для `LISTEN` есть переподключение.

## Связанные материалы

- [database/sql](../01-database-sql/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [Обобщения и итераторы](../../../golang/modules/08-generics-and-iterators/overview.ru.md)

## Источники

- [QueryExecMode](https://pkg.go.dev/github.com/jackc/pgx/v5#QueryExecMode)
- [pgconn](https://pkg.go.dev/github.com/jackc/pgx/v5/pgconn)
- [PgBouncer features](https://www.pgbouncer.org/features.html)
