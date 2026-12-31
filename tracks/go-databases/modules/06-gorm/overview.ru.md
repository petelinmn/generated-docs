---
title: "06 · GORM"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 06-gorm
part: 2
levels: [1, 2, 3, 4]
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · GORM

🌐 **Русский** · [English](overview.en.md)

> GORM — ORM для Go: запросы строятся из структур. Удобство оплачивается тем, что SQL не виден в коде.

## Коротко

Модуль разбирает модели, основные операции, связи, транзакции, хуки и неочевидные запросы.

## Ключевые идеи

- Структура описывает таблицу по соглашениям об именах.
- Обновление структурой пропускает нулевые значения.
- Связи не загружаются, пока не попросят.
- Хуки и мягкое удаление меняют поведение незаметно.
- Включённый журнал SQL показывает, что происходит на самом деле.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| много однотипного CRUD | GORM |
| сложные запросы, предсказуемый SQL | pgx, sqlc |
| схема в production | миграции, а не `AutoMigrate` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модели, `Create`, `First`, `Where`, `Update` |
| [2. Продвинутая теория](advanced.ru.md) | связи, `Preload`, транзакции, нулевые значения |
| [3. Экспертная теория](expert.ru.md) | хуки, мягкое удаление, скрытые запросы, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 06-gorm level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 06-gorm level 6` |

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Стратегии загрузки в SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
- [06 · SeaORM (Rust databases)](../../../rust-databases/modules/06-sea-orm/overview.ru.md)
