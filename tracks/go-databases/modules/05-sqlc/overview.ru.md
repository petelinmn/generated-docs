---
title: "05 · sqlc"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 05-sqlc
part: 2
levels: [1, 2, 3, 4]
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · sqlc

🌐 **Русский** · [English](overview.en.md)

> sqlc читает схему и SQL-запросы и порождает типизированный код Go. SQL пишется руками, `Scan` — нет.

## Коротко

Модуль разбирает настройку sqlc, аннотации запросов, сгенерированные типы, транзакции и необязательные фильтры.

## Ключевые идеи

- Источник правды — SQL: схема и запросы.
- Комментарий `-- name:` задаёт имя метода и вид результата.
- Ошибка в имени столбца обнаруживается при генерации.
- Обнуляемые столбцы получают отдельные типы.
- Сгенерированный код хранят в репозитории и не правят.

## Минимальный пример

```sql
-- name: CreateProduct :one
INSERT INTO products (name, price, stock)
VALUES ($1, $2, $3)
RETURNING *;

-- name: GetProduct :one
SELECT * FROM products WHERE id = $1;

-- name: ListProducts :many
SELECT name, price FROM products
WHERE price <= sqlc.arg(max_price)
  AND (sqlc.narg(search)::text IS NULL OR name ILIKE '%' || sqlc.narg(search) || '%')
ORDER BY name;

-- name: TakeStock :execrows
UPDATE products SET stock = stock - sqlc.arg(quantity)
WHERE id = sqlc.arg(id) AND stock >= sqlc.arg(quantity);
```

```bash
sqlc generate
ls db
grep "^func" db/query.sql.go
```

```text
db.go
models.go
querier.go
query.sql.go
func (q *Queries) CreateProduct(ctx context.Context, arg CreateProductParams) (Product, error) {
func (q *Queries) GetProduct(ctx context.Context, id int64) (Product, error) {
func (q *Queries) ListProducts(ctx context.Context, arg ListProductsParams) ([]ListProductsRow, error) {
func (q *Queries) TakeStock(ctx context.Context, arg TakeStockParams) (int64, error) {
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| известный заранее набор запросов | sqlc |
| запрос, собираемый из частей во время работы | построитель запросов или pgx |
| простой CRUD без желания писать SQL | ORM |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схема и запросы в SQL, генерация, вызов кода |
| [2. Продвинутая теория](advanced.ru.md) | `NULL`, необязательные фильтры, транзакции, JOIN |
| [3. Экспертная теория](expert.ru.md) | настройки генерации, проверка в CI, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 05-sqlc level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 05-sqlc level 6` |

## Связанные материалы

- [pgx](../02-pgx/overview.ru.md)
- [Транзакции](../04-transactions/overview.ru.md)
- [GORM](../06-gorm/overview.ru.md)
- [Генерация кода в Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.ru.md)
- [02 · Проверка запросов при компиляции (Rust databases)](../../../rust-databases/modules/02-checked-queries/overview.ru.md)
- [05 · Diesel (Rust databases)](../../../rust-databases/modules/05-diesel/overview.ru.md)
- [07 · Миграции (Go databases)](../07-migrations/overview.ru.md)
