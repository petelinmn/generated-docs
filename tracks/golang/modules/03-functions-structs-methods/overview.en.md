---
title: "03 · Functions, structs and methods"
lang: en
track: golang
kind: module
doc: overview
slug: 03-functions-structs-methods
part: 1
levels: [1, 2, 3, 4]
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-04
---

# 03 · Functions, structs and methods

🌐 [Русский](overview.ru.md) · **English**

> Functions return several values, structs group data, and methods are functions with a receiver. There are no classes or inheritance: there is composition.

## In short

Passing by value, `defer`, closures and method receivers are shown with programs run on Go 1.27.

## Key ideas

- Everything is passed by value, structs included.
- An error is an ordinary return value, last by convention.
- `defer` postpones a call until the function exits.
- A pointer receiver is needed to modify the object.
- Embedding promotes methods, but it is not inheritance.

## Minimal example

```go
package main

import "fmt"

type Account struct {
	Owner   string
	balance int
}

// A value receiver gets a copy.
func (a Account) Balance() int { return a.balance }

// A pointer receiver can change the original.
func (a *Account) Deposit(v int) { a.balance += v }

func NewAccount(owner string) *Account { return &Account{Owner: owner} }

func main() {
	a := NewAccount("Ann")
	a.Deposit(100)
	fmt.Println(a.Balance())

	copied := *a // a struct is copied by assignment
	copied.Deposit(1)
	fmt.Println(a.Balance(), copied.Balance())
	fmt.Printf("%+v\n", copied)
}
```

```text
100
100 101
{Owner:Ann balance:101}
```

## When to use and when not

| Question | Answer |
|---|---|
| The method changes the struct | a pointer receiver |
| The struct contains a `sync.Mutex` | a pointer receiver |
| A small immutable value | a value receiver |
| Many optional settings | a config struct or functional options |
| Releasing a resource | `defer` right after acquiring it |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | functions, structs, pointers, methods |
| [2. Advanced theory](advanced.en.md) | defer, closures, receivers, embedding |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 03-functions-structs-methods level 5` |
| 6. Tests | not created yet — `/learn golang 03-functions-structs-methods level 6` |

## Related materials

- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# control flow and methods](../../../csharp/modules/03-control-flow-and-methods/overview.en.md)
- [C# interfaces, structs, records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [Python decorators and closures](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [Go interfaces](../04-interfaces/overview.en.md)
- [Go errors](../05-errors/overview.en.md)
- [Rust structs, enums and patterns](../../../rust/modules/03-structs-enums-and-patterns/overview.en.md)
