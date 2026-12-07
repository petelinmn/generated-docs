---
title: "19 · Проектирование и идиомы"
lang: ru
track: golang
kind: module
doc: overview
slug: 19-design-and-idioms
part: 3
levels: [1, 2, 3, 4]
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-04
---

# 19 · Проектирование и идиомы

🌐 **Русский** · [English](overview.en.md)

> Идиоматичный Go прямолинеен: небольшие пакеты с понятными именами, интерфейсы на стороне потребителя, явные зависимости и ошибки.

## Коротко

Пример структуры проекта, тест без библиотеки моков, функциональные опции и частые ошибки проверены запуском на Go 1.27.

## Ключевые идеи

- Начинайте просто: один пакет, пока он не мешает.
- Пакет называют по тому, что он даёт.
- Зависимости передают в конструктор.
- Интерфейс объявляет тот, кто им пользуется.
- Абстракцию вводят при реальной потребности.

## Минимальный пример

`internal/orders/service.go`:

```go
package orders

import (
	"errors"
	"fmt"
)

var ErrEmpty = errors.New("orders: empty order")

type Order struct {
	ID    string
	Total int
}

// Store is declared by the consumer and lists only what the service needs.
type Store interface {
	Save(Order) error
}

type Service struct{ store Store }

func NewService(store Store) *Service { return &Service{store: store} }

func (s *Service) Place(o Order) error {
	if o.Total <= 0 {
		return ErrEmpty
	}
	if err := s.store.Save(o); err != nil {
		return fmt.Errorf("save order %s: %w", o.ID, err)
	}
	return nil
}
```

`internal/memory/store.go`:

```go
package memory

import "learn/internal/orders"

type Store struct{ Saved []orders.Order }

func (s *Store) Save(o orders.Order) error {
	s.Saved = append(s.Saved, o)
	return nil
}
```

`cmd/shop/main.go`:

```go
package main

import (
	"fmt"

	"learn/internal/memory"
	"learn/internal/orders"
)

func main() {
	store := &memory.Store{} // the only place that knows concrete types
	service := orders.NewService(store)

	fmt.Println(service.Place(orders.Order{ID: "A1", Total: 100}))
	fmt.Println(service.Place(orders.Order{ID: "A2"}))
	fmt.Println(len(store.Saved))
}
```

```console
$ go run ./cmd/shop
<nil>
orders: empty order
1
```

## Когда использовать и когда нет

| Размер | Структура |
|---|---|
| Утилита | `main.go` и несколько файлов |
| Библиотека | пакет в корне модуля |
| Сервис | `cmd/<имя>`, `internal/<область>` |
| Несколько программ | несколько каталогов в `cmd` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | структура проекта, зависимости |
| [2. Продвинутая теория](advanced.ru.md) | API пакетов, частые ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 19-design-and-idioms level 5` |
| 6. Тесты | пока не создан — `/learn golang 19-design-and-idioms level 6` |

## Связанные материалы

- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [05 · Ошибки](../../modules/05-errors/overview.ru.md)
- [06 · Пакеты и модули](../../modules/06-packages-and-modules/overview.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)
- [Архитектура в C#](../../../csharp/modules/21-architecture/overview.ru.md)
- [Проектирование и идиомы Rust](../../../rust/modules/20-design-and-idioms/overview.ru.md)
