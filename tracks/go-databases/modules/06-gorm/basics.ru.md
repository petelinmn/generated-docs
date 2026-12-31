---
title: "06 · GORM: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 06-gorm
part: 2
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · GORM: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-database-sql/basics.ru.md), [модуль 04](../04-transactions/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Административная часть «Лавки чая» — это формы над таблицами: создать товар, найти, изменить, удалить. **ORM** (object-relational mapping) избавляет от SQL и `Scan` для таких операций: таблицу описывают структурой. К концу модуля читатель умеет:

- описать модель и выполнить основные операции;
- увидеть, какой SQL при этом отправлен;
- не попасться на нулевые значения.

## Модель: переводчик

Программа говорит структурами, база — SQL. GORM переводит.

```mermaid
flowchart LR
  A["Go struct Product"] --> G[GORM] --> Q["INSERT / SELECT / UPDATE products"]
  Q --> D[(PostgreSQL)]
```

Соглашения: тип `Product` — таблица `products`, поле `ID` — первичный ключ, поле `CustomerID` — внешний ключ на `Customer`.

## Подготовка

Нужен тот же PostgreSQL на порту 55432, что и в [модуле 01](../01-database-sql/basics.ru.md).

## Основные операции

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"gorm.io/driver/postgres"
	"gorm.io/gorm"
	"gorm.io/gorm/logger"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Product struct {
	ID    uint
	Name  string `gorm:"not null;unique"`
	Price int
	Stock int
}

func main() {
	ctx := context.Background()
	db, err := gorm.Open(postgres.Open(dsn), &gorm.Config{Logger: logger.Default.LogMode(logger.Silent)})
	if err != nil {
		log.Fatal(err)
	}
	db.Exec("DROP TABLE IF EXISTS products")
	if err := db.AutoMigrate(&Product{}); err != nil {
		log.Fatal(err)
	}

	sencha := Product{Name: "Sencha", Price: 450, Stock: 5}
	if err := gorm.G[Product](db).Create(ctx, &sencha); err != nil {
		log.Fatal(err)
	}
	fmt.Println("id after create:", sencha.ID)

	found, err := gorm.G[Product](db).Where("name = ?", "Sencha").First(ctx)
	fmt.Println(found.Name, found.Price, err)

	_, err = gorm.G[Product](db).Where("name = ?", "Puer").First(ctx)
	fmt.Println("not found:", errors.Is(err, gorm.ErrRecordNotFound))

	rows, err := gorm.G[Product](db).Where("id = ?", sencha.ID).Update(ctx, "price", 500)
	fmt.Println("updated:", rows, err)

	all, err := gorm.G[Product](db).Where("price > ?", 100).Order("id").Find(ctx)
	fmt.Println(len(all), all[0].Price, err)

	rows, err = gorm.G[Product](db).Where("id = ?", sencha.ID).Delete(ctx)
	fmt.Println("deleted:", rows, err)
}
```

```text
id after create: 1
Sencha 450 <nil>
not found: true
updated: 1 <nil>
1 500 <nil>
deleted: 1 <nil>
```

Разбор:

- `gorm.G[Product](db)` — обобщённый интерфейс: принимает `context` и возвращает типизированный результат с ошибкой. В старом коде встречается `db.First(&p)` с проверкой `.Error`.
- `?` в условии — параметр запроса; подставлять значения строкой нельзя.
- `First` без результата возвращает `ErrRecordNotFound`; `Find` — пустой срез без ошибки.
- `AutoMigrate` создаёт и дополняет таблицы; для примеров удобно, в production используют миграции.

## Какой SQL получается

`DryRun` строит запрос, не выполняя его.

```go
package main

import (
	"fmt"

	"gorm.io/driver/postgres"
	"gorm.io/gorm"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Product struct {
	ID    uint
	Name  string
	Price int
	Stock int
}

func main() {
	db, err := gorm.Open(postgres.Open(dsn), &gorm.Config{DryRun: true})
	if err != nil {
		panic(err)
	}
	show := func(tx *gorm.DB) {
		fmt.Println(db.Dialector.Explain(tx.Statement.SQL.String(), tx.Statement.Vars...))
	}

	var p Product
	show(db.First(&p, 7))
	show(db.Where(&Product{Name: "Sencha", Price: 0}).Find(&[]Product{}))
	show(db.Model(&Product{ID: 7}).Updates(Product{Price: 500, Stock: 0}))
	show(db.Model(&Product{ID: 7}).Updates(map[string]any{"price": 500, "stock": 0}))
	show(db.Save(&Product{ID: 7, Name: "Sencha"}))
}
```

```text
SELECT * FROM "products" WHERE "products"."id" = 7 ORDER BY "products"."id" LIMIT 1
SELECT * FROM "products" WHERE "products"."name" = 'Sencha'
UPDATE "products" SET "price"=500 WHERE "id" = 7
UPDATE "products" SET "price"=500,"stock"=0 WHERE "id" = 7
UPDATE "products" SET "name"='Sencha',"price"=0,"stock"=0 WHERE "id" = 7
```

- Условие структурой пропустило `Price: 0`.
- `Updates` структурой пропустил `Stock: 0`, а картой — записал.
- `Save` обновляет **все** столбцы, включая пустые.

Это самая частая ошибка с GORM: «обнулить остаток не получается». Для нулевых значений берут `map`, `Select("stock")` или `Update` одного столбца.

## Когда использовать

| Критерий | GORM | sqlc | pgx |
|---|---|---|---|
| простой CRUD | мало кода | пишется SQL | пишется всё |
| SQL виден | нет | да | да |
| ошибки в запросе | во время выполнения | при генерации | во время выполнения |
| динамические фильтры | удобно | неудобно | вручную |

## Попробуйте сами

<details>
<summary>Что выведет строка с `Where(&Product{Price: 0})`, если искать бесплатные товары?</summary>


Условия не будет совсем: вернутся все товары. Нужно `Where("price = ?", 0)`.


</details>

<details>
<summary>Что изменится в `crud`, если убрать `Where` перед `Delete`?</summary>


GORM вернёт `ErrMissingWhereClause`: удаление всей таблицы без условия запрещено по умолчанию.


</details>

## Ошибки новичка

- ❌ Не проверять ошибку операции → ✅ проверять каждую.
- ❌ `Updates(struct)` для обнуления → ✅ `map` или `Select`.
- ❌ `fmt.Sprintf` в `Where` → ✅ параметры `?`.
- ❌ `AutoMigrate` на боевой базе → ✅ миграции.

## Итоги

- Структуры и соглашения заменяют типовой SQL.
- Нулевые значения в структуре «невидимы» для условий и `Updates`.
- Отсутствие записи — ошибка только у `First`, `Take`, `Last`.
- SQL полезно смотреть.

**Дальше:** схема меняется вместе с кодом, и `AutoMigrate` для этого мало: [модуль 07 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Стратегии загрузки в SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)

## Источники

- [GORM: the generics way](https://gorm.io/docs/the_generics_way.html)
- [Update](https://gorm.io/docs/update.html)
- [Query](https://gorm.io/docs/query.html)
