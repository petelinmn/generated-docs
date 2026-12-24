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
updated: 2026-12-24
---

# 03 · Functions, structs and methods: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The slices and maps from [module 02](../02-slices-maps-strings/basics.en.md) hold data but the program cannot yet structure behavior. The module shows how to extract a repeated action into a function, group data into a struct and bind methods to it, and explains why Go needs pointers. By the end of the module the reader can:

- write functions with several results and a variable number of arguments;
- describe structs and methods with a value and with a pointer receiver;
- explain the difference between passing by value and by pointer;
- use `defer` and closures.

## The model: data separately, behavior separately

Go has no classes. A **struct** is a set of named fields; a **method** is a function with a **receiver** written before the name: `func (a *Account) Deposit(v int)`. An analogy: a personal file (a struct) and a list of operations allowed on the file (methods). Any pass to a function copies the value: the function gets a copy of a number or a struct. To let a function change the original it is given a **pointer** — the address of a value (`&x`) — and reads and writes through it with `*p`. A **closure** is a function together with the variables it captured.

```mermaid
flowchart LR
  subgraph VR["value receiver"]
    V1["a Account (copy)"] -.->|"changes are lost"| X1[original]
  end
  subgraph PR["pointer receiver"]
    P1["a *Account (address)"] -->|"changes are visible"| X2[original]
  end
```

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

## A scenario: closures and `defer`

A function in Go is a value that remembers its environment and `defer` postpones a call until the function exits. The program shows independent counters, the order of deferred calls and a loop variable.

```go
package main

import "fmt"

// counter returns a closure that keeps its own n.
func counter() func() int {
	n := 0
	return func() int {
		n++
		return n
	}
}

func work() (result string) {
	defer fmt.Println("deferred 1")
	defer func() { result += " (cleaned up)" }() // may change the named result
	x := 10
	defer fmt.Println("x at defer time:", x) // arguments are evaluated now
	x = 20
	return fmt.Sprint("x=", x)
}

func main() {
	a, b := counter(), counter()
	fmt.Println(a(), a(), b())

	fmt.Println(work())

	var funcs []func() int
	for i := range 3 {
		funcs = append(funcs, func() int { return i })
	}
	for _, f := range funcs {
		fmt.Print(f(), " ")
	}
	fmt.Println()
}
```

```text
1 2 1
x at defer time: 10
deferred 1
x=20 (cleaned up)
0 1 2
```

### Walkthrough

- `a` and `b` have their own `n`: every call of `counter` creates a new environment and the closure keeps it alive. Hence `1 2` and then `1`.
- Deferred calls run in reverse order (LIFO) when `work` exits. The arguments of `defer fmt.Println("x at defer time:", x)` are evaluated at once, at the moment of `defer`, so `10` is printed and not `20`.
- A deferred closure sees the named result `result` and changes it: the return `x=20` became `x=20 (cleaned up)`. This is the basis of the "close a resource and complete an error" pattern.
- Since Go 1.22 each loop iteration has its own variable `i`: the closures returned `0 1 2` and not `3 3 3` as in earlier versions.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a method reads data and does not change it | a value receiver `(a Account)` | a pointer (extra indirection if the struct is small) |
| a method changes state or the struct is large | a pointer receiver `(a *Account)` | a value (changes are lost) |
| a function returns a result and an error indicator | several results `(T, error)` | exceptions (there are none in Go) |
| finish work with a resource on any exit | `defer file.Close()` | a call at the end of the function (skipped on an early `return`) |
| mandatory initialization | a `NewType` function | a constructor (not in the language) |

Comparison with analogues: In [C#](../../../csharp/modules/05-interfaces-structs-records/overview.en.md) structs and classes are different types and behavior is bound to a type; in Go any named type can have methods and copying is always explicit. Closures are close to [Python](../../../python/modules/10-decorators-and-closures/overview.en.md) but `defer` replaces `try/finally`. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the program print: the method `func (a Account) Deposit(v int) { a.balance += v }`, then `a.Deposit(100); fmt.Println(a.Balance())`?
2. In which order do `defer fmt.Println(1); defer fmt.Println(2); defer fmt.Println(3)` run?
3. What does `sum()` return for `func sum(values ...int) (total int)` without arguments?

<details>
<summary>Answers</summary>

1. `0`: a value receiver gets a copy of the struct and the addition is lost; the method must be declared with the receiver `*Account`.
2. `3`, `2`, `1`: deferred calls run in reverse order (LIFO) when the function exits.
3. `0`: the variadic argument turns into an empty (`nil`) slice, the loop does not run and the named result `total` stays at the zero value.

</details>

## Summary

- A function is a value: it is passed, returned and stored; there is no overloading and no default values.
- Several results `(T, error)` are the basis of error handling; `...T` accepts a variable number of arguments.
- A method with a pointer receiver changes the original and with a value receiver works with a copy; lowercase fields are visible only in their package.
- A pointer is the address of a value without arithmetic; returning the address of a local variable is safe.
- `defer` runs on function exit in LIFO order and its arguments are evaluated at once; a closure captures variables and in a loop each iteration has its own variable.

**Next:** how to describe behavior independent of a type — interfaces and implicit implementation — in [module 04](../04-interfaces/basics.en.md).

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
