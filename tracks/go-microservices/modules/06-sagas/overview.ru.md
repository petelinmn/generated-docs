---
title: "06 · Саги"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 06-sagas
part: 2
levels: [1, 2, 3, 4]
tags: [go, microservices, saga, distributed-transactions, compensation]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 06 · Саги

🌐 **Русский** · [English](overview.en.md)

> Общей транзакции на три сервиса нет. Сага делает шаги по очереди, а при отказе отменяет сделанное обратными действиями.

## Коротко

Модуль оформляет заказ через склад, банк и доставку так, чтобы отказ в конце не оставил покупателя без денег и без чая.

## Ключевые идеи

- Шаг саги — обычная транзакция одного сервиса.
- У шага есть **компенсация**: действие, которое его отменяет по смыслу.
- Отказ («нет денег») — отменять; сбой («банк молчит») — повторять.
- Состояние саги хранится в базе: после падения она продолжится.

## Минимальный пример

```go
package main

import (
	"context"
	"errors"
	"fmt"
)

type Step struct {
	Name string
	Do   func(ctx context.Context) error
	Undo func(ctx context.Context) error // nil: nothing to undo
}

func Run(ctx context.Context, steps []Step) error {
	for i, step := range steps {
		if err := step.Do(ctx); err != nil {
			fmt.Printf("%s: %v\n", step.Name, err)
			failure := fmt.Errorf("%s: %w", step.Name, err)
			undoCtx := context.WithoutCancel(ctx) // undoing must go on even if the customer left
			for _, done := range reversed(steps[:i]) {
				if done.Undo == nil {
					continue
				}
				if err := done.Undo(undoCtx); err != nil {
					failure = errors.Join(failure, fmt.Errorf("undo %s: %w", done.Name, err))
				}
				fmt.Println("undone:", done.Name)
			}
			return failure
		}
		fmt.Println("done:", step.Name)
	}
	return nil
}

func reversed(steps []Step) []Step {
	var result []Step
	for i := len(steps) - 1; i >= 0; i-- {
		result = append(result, steps[i])
	}
	return result
}

func main() {
	ok := func(context.Context) error { return nil }
	order := []Step{
		{"reserve the goods", ok, ok},
		{"take the money", ok, ok},
		{"call the courier", func(context.Context) error { return errors.New("no free couriers") }, nil},
	}
	fmt.Println("result:", Run(context.Background(), order))
}
```

```text
done: reserve the goods
done: take the money
call the courier: no free couriers
undone: take the money
undone: reserve the goods
result: call the courier: no free couriers
```

## Когда применять и когда нет

| Ситуация | Что выбрать |
|---|---|
| данные в одной базе | обычная транзакция |
| два-три сервиса, нужна отмена | сага с оркестратором |
| соседи просто узнают новость | [события](../04-messaging/overview.ru.md) |
| десятки шагов, ожидание днями | готовый движок (Temporal) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | шаги и компенсации |
| [2. Продвинутая теория](advanced.ru.md) | состояние в базе, продолжение после сбоя, хореография |
| [3. Экспертная теория](expert.ru.md) | повторы, видимость промежуточного, Temporal, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 06-sagas level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 06-sagas level 6` |

## Связанные материалы

- [Данные и outbox](../05-data-and-outbox/overview.ru.md)
- [Устойчивость](../07-resilience/overview.ru.md)
- [Саги и согласованность](../../../microservices/modules/07-sagas-and-consistency/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
