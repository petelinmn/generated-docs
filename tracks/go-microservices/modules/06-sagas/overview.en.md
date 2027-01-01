---
title: "06 · Sagas"
lang: en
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

# 06 · Sagas

🌐 [Русский](overview.ru.md) · **English**

> There is no common transaction for three services. A saga does the steps one by one and, on a refusal, undoes what was done with reverse actions.

## In brief

The module places an order through the warehouse, the bank and delivery so that a refusal at the end does not leave the customer without money and without tea.

## Key ideas

- A step of a saga is an ordinary transaction of one service.
- A step has a **compensation**: an action that undoes it in meaning.
- A refusal ("no money") means undoing; a failure ("the bank is silent") means repeating.
- The state of a saga is stored in a database: after a fall it goes on.

## Minimal example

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

## When to use it and when not

| Situation | What to choose |
|---|---|
| the data are in one database | an ordinary transaction |
| two or three services, undoing is needed | a saga with an orchestrator |
| the neighbours simply learn the news | [events](../04-messaging/overview.en.md) |
| dozens of steps, waiting for days | a ready engine (Temporal) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | steps and compensations |
| [2. Advanced](advanced.en.md) | state in a database, going on after a failure, choreography |
| [3. Expert](expert.en.md) | repeats, visible intermediate states, Temporal, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 06-sagas level 5` |
| 6. Tests | not created yet — `/learn go-microservices 06-sagas level 6` |

## Related materials

- [Data and the outbox](../05-data-and-outbox/overview.en.md)
- [Resilience](../07-resilience/overview.en.md)
- [Sagas and consistency](../../../microservices/modules/07-sagas-and-consistency/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
