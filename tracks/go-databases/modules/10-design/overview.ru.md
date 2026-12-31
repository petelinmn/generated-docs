---
title: "10 · Слой доступа к данным"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 10-design
part: 3
levels: [1, 2, 3, 4]
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Слой доступа к данным

🌐 **Русский** · [English](overview.en.md)

> Правило «скидка от десяти пачек» не должно знать, как называется таблица. А SQL не должен знать о скидках.

## Коротко

Модуль отделяет правила заказа от PostgreSQL: маленький интерфейс, транзакция через функцию, перевод ошибок и сообщения, которые не теряются.

## Ключевые идеи

- Интерфейс объявляет тот, кто им пользуется, и только нужные методы.
- Транзакция — граница операции, а не одного запроса.
- `pgx.ErrNoRows` не выходит за пределы пакета хранилища.
- Правила проверяются подделкой, SQL — настоящей базой.
- Сообщение другому сервису сохраняется в той же транзакции.

## Минимальный пример

```go
// Package orders knows the rules of the stall and nothing about SQL.
package orders

import (
	"context"
	"errors"
	"fmt"
)

var (
	ErrNoTea   = errors.New("no such tea")
	ErrSoldOut = errors.New("not enough stock")
)

type Tea struct {
	ID    int64
	Name  string
	Price int
	Stock int
}

// Store lists only what this package needs.
type Store interface {
	Tea(ctx context.Context, id int64) (Tea, error)
	TakeStock(ctx context.Context, id int64, quantity int) error
	SaveOrder(ctx context.Context, teaID int64, quantity, total int) (int64, error)
}

// Transactor runs fn so that everything done through its Store is saved together or not at all.
type Transactor interface {
	InTx(ctx context.Context, fn func(Store) error) error
}

type Service struct{ tx Transactor }

func NewService(tx Transactor) *Service { return &Service{tx} }

func (s *Service) Place(ctx context.Context, teaID int64, quantity int) (order int64, err error) {
	if quantity < 1 {
		return 0, fmt.Errorf("quantity %d: must be positive", quantity)
	}
	err = s.tx.InTx(ctx, func(store Store) error {
		tea, err := store.Tea(ctx, teaID)
		if err != nil {
			return err
		}
		if err := store.TakeStock(ctx, teaID, quantity); err != nil {
			return err
		}
		total := tea.Price * quantity
		if quantity >= 10 {
			total = total * 90 / 100 // the rule lives here, not in SQL
		}
		order, err = store.SaveOrder(ctx, teaID, quantity, total)
		return err
	})
	return order, err
}
```

Реализация и запуск — в [базовой теории](basics.ru.md).

## Когда использовать и когда нет

| Программа | Устройство |
|---|---|
| утилита, пять запросов | функции с пулом |
| простое чтение и запись | [sqlc](../05-sqlc/overview.ru.md) прямо в обработчиках |
| правила, несколько таблиц в операции | хранилище и сервис |
| сложная предметная область | [DDD](../../../software-design/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | интерфейс, хранилище, транзакция операции |
| [2. Продвинутая теория](advanced.ru.md) | исходящий ящик, чтение, фильтры |
| [3. Экспертная теория](expert.ru.md) | способы передать транзакцию, долгие операции, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 10-design level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 10-design level 6` |

## Связанные материалы

- [Транзакции](../04-transactions/overview.ru.md)
- [sqlc](../05-sqlc/overview.ru.md)
- [Хранилища в Rust](../../../rust-databases/modules/07-repositories/overview.ru.md)
- [Проектирование программ](../../../software-design/overview.ru.md)
