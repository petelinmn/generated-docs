---
title: "01 · database/sql: экспертная теория"
lang: ru
track: go-databases
kind: module
doc: expert
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 01 · database/sql: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Устройство *sql.DB

```mermaid
flowchart TB
  Q["query"] --> I{"idle connection?"}
  I -->|"yes"| U["use it"]
  I -->|"no, below limit"| N["open new"]
  I -->|"no, at limit"| W["wait (until ctx is done)"]
  U --> R["release"] --> K{"idle slots free?"}
  K -->|"yes"| IDLE["keep idle"]
  K -->|"no"| X["close"]
```

| Настройка | По умолчанию | Смысл |
|---|---|---|
| `SetMaxOpenConns` | 0 — без ограничения | всего соединений |
| `SetMaxIdleConns` | 2 | держать простаивающими |
| `SetConnMaxLifetime` | 0 — без ограничения | возраст соединения |
| `SetConnMaxIdleTime` | 0 — без ограничения | простой |

`db.Stats()` показывает занятые, простаивающие соединения и ожидание (`WaitCount`, `WaitDuration`).

## Преобразования типов

```go
package main

import (
	"database/sql"
	"fmt"
	"time"

	_ "github.com/jackc/pgx/v5/stdlib"
)

type Status string

func main() {
	db, _ := sql.Open("pgx", "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	defer db.Close()

	var small int8
	fmt.Println(db.QueryRow("SELECT 1000").Scan(&small))

	var status Status
	var at time.Time
	var price string
	var raw any
	err := db.QueryRow("SELECT 'paid', '2026-12-30 10:00:00+00'::timestamptz, 12.50::numeric, 5::bigint").
		Scan(&status, &at, &price, &raw)
	fmt.Println(err, status, at.UTC().Format(time.RFC3339), price)
	fmt.Printf("%T\n", raw)
}
```

```text
sql: Scan error on column index 0, name "?column?": converting driver.Value type int64 ("1000") to a int8: value out of range
<nil> paid 2026-12-30T10:00:00Z 12.50
int64
```

- `Scan` проверяет переполнение.
- Именованный строковый тип читается без дополнительного кода.
- `numeric` читают строкой или типом десятичных чисел; `float64` теряет точность денег.
- В `any` попадает тип, выбранный драйвером.
- Свой тип подключают интерфейсами `sql.Scanner` и `driver.Valuer`.

## Подвохи

- `Scan` у `QueryRow` обязателен: пока он не вызван, соединение не освобождается.
- Отмена контекста запроса может закрыть соединение целиком.
- `db.Exec("BEGIN")` не открывает транзакцию для следующих вызовов: они могут уйти в другое соединение.
- Несколько команд в одной строке работают только без параметров и зависят от драйвера.
- `sql.RawBytes` действителен только до следующего `Next`.

## Вопросы с собеседований

<details>
<summary>Что такое `*sql.DB`?</summary>


Потокобезопасный пул соединений.


</details>

<details>
<summary>Подключается ли `sql.Open`?</summary>


Не обязательно; проверяет `Ping`.


</details>

<details>
<summary>Зачем `rows.Err()`?</summary>


`Next` возвращает `false` и при конце, и при ошибке.


</details>

<details>
<summary>Что вернёт `QueryRow`, если строк нет?</summary>


`Scan` вернёт `sql.ErrNoRows`.


</details>

<details>
<summary>Как читать `NULL`?</summary>


`sql.Null[T]`, `sql.NullString` или указатель.


</details>

<details>
<summary>Почему опасна склейка SQL?</summary>


Данные становятся кодом.


</details>

<details>
<summary>Почему `db.Exec("BEGIN")` — ошибка?</summary>


Разные вызовы могут попасть в разные соединения.


</details>

<details>
<summary>Что будет без `SetMaxOpenConns`?</summary>


Под нагрузкой можно исчерпать `max_connections` сервера.


</details>

<details>
<summary>Зачем `ConnMaxLifetime`?</summary>


Переподключения после переключения сервера и ротации паролей.


</details>

<details>
<summary>Как получить id вставленной строки в PostgreSQL?</summary>


`INSERT … RETURNING`.


</details>

## Чек-лист code review

- Один пул на приложение с лимитами.
- Только параметры.
- `Close` и `Err` у `Rows`.
- Везде варианты с `Context`.
- Внутри транзакции — только `tx`.
- Ошибки базы не уходят клиенту.

## Связанные материалы

- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- [SQL в приложениях](../../../sql/modules/16-sql-in-applications/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [DB.Stats](https://pkg.go.dev/database/sql#DB.Stats)
- [sql.Scanner](https://pkg.go.dev/database/sql#Scanner)
- [Canceling in-progress operations](https://go.dev/doc/database/cancel-operations)
