---
title: "03 · Functions, structs and methods: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 03-functions-structs-methods
part: 1
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 03 · Functions, structs and methods: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Functions, structs and pointers.

## Functions

```go
package main

import (
	"errors"
	"fmt"
)

func divide(a, b int) (int, int, error) {
	if b == 0 {
		return 0, 0, errors.New("division by zero")
	}
	return a / b, a % b, nil
}

func sum(values ...int) (total int) {
	for _, v := range values {
		total += v
	}
	return
}

func apply(f func(int) int, v int) int { return f(v) }

func main() {
	q, r, err := divide(17, 5)
	fmt.Println(q, r, err)
	_, _, err = divide(1, 0)
	fmt.Println(err)

	fmt.Println(sum(), sum(1, 2, 3), sum([]int{4, 5}...))
	fmt.Println(apply(func(x int) int { return x * x }, 7))
}
```

```text
3 2 <nil>
division by zero
0 6 9
49
```

A function is an ordinary value: it can be passed and returned. There is no overloading and there are no default parameter values.

## Structs and methods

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

There are no constructors: by convention you write a `NewType` function. It is good when the zero value of a struct is already usable.

## Pointers

```go
package main

import "fmt"

func byValue(n int)    { n++ }
func byPointer(n *int) { *n++ }

func main() {
	x := 1
	byValue(x)
	fmt.Println(x)
	byPointer(&x)
	fmt.Println(x)

	var p *int
	fmt.Println(p == nil)

	age := new(30) // since Go 1.26 new accepts a value
	fmt.Println(*age)
}
```

```text
1
2
true
30
```

There is no pointer arithmetic. It is safe to return the address of a local variable: the compiler places it on the heap.

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Slices, maps and strings](../../modules/02-slices-maps-strings/overview.en.md)
- [C# control flow and methods](../../../csharp/modules/03-control-flow-and-methods/overview.en.md)
- [C# interfaces, structs, records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [Python decorators and closures](../../../python/modules/10-decorators-and-closures/overview.en.md)

## Sources

- [Function types](https://go.dev/ref/spec#Function_types)
- [Method sets](https://go.dev/ref/spec#Method_sets)
- [Defer statements](https://go.dev/ref/spec#Defer_statements)
- [Defer, panic and recover](https://go.dev/blog/defer-panic-and-recover)
- [Effective Go: embedding](https://go.dev/doc/effective_go#embedding)
- [Loop variables in Go 1.22](https://go.dev/blog/loopvar-preview)
