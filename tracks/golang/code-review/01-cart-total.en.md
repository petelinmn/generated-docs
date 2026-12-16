---
title: "01 · A cart and a markup"
lang: en
track: golang
kind: code-review
doc: task
slug: 01-cart-total
part: 1
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 01 · A cart and a markup 🟢

🌐 [Русский](01-cart-total.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An order service. Requirements:

- Prices are integer cents (`int64`). The quantity arrives as a string from a form.
- `Total` returns the sum; a non-numeric or non-positive quantity is an error.
- `ApplyDiscount` reduces the price of **every** item by `percent` percent.
- `Count` returns how many times each SKU occurs.

## Code

`carttotal.go`:

```go
package carttotal

import "strconv"

type Item struct {
	SKU   string
	Price int64
	Qty   string
}

func Total(items []Item) (int64, error) {
	var total int64
	for _, item := range items {
		qty, _ := strconv.Atoi(item.Qty)
		total += item.Price * int64(qty)
	}
	return total, nil
}

func ApplyDiscount(items []Item, percent int) {
	for _, item := range items {
		item.Price -= item.Price * int64(percent/100)
	}
}

func Count(items []Item) map[string]int {
	var counts map[string]int
	for _, item := range items {
		counts[item.SKU]++
	}
	return counts
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 4 blockers. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 14 · blocker · the parse error is discarded**

`_` hides the error: `"two"` becomes `0` and the item goes out for free. A negative quantity is not checked either. Return an error naming the SKU and check that the number is positive.

**PR comment:** "Blocker: the `Atoi` error is ignored, the total is wrong"

</details>

<details><summary>Problem 2</summary>

**Line 22 · blocker · a copy of the element is changed**

The `range` loop variable is a copy of the struct. The discount is applied to it and lost. Index the slice: `items[i].Price`.

**PR comment:** "Blocker: the discount is not stored, use `items[i]`"

</details>

<details><summary>Problem 3</summary>

**Line 22 · blocker · integer division before multiplication**

`percent/100` is `0` for any percentage below 100. Multiply first, divide second: `price * int64(percent) / 100`.

**PR comment:** "The discount is always zero"

</details>

<details><summary>Problem 4</summary>

**Line 27 · blocker · writing to a `nil` map**

A declared but not created map is `nil`: reading works, writing panics. Create it with `make`.

**PR comment:** "Blocker: panics on the first item"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 15.** Using the copy `item` for **reading** is perfectly fine. The explicit `int64(qty)` conversion is required: Go does not mix `int` and `int64` by itself.

</details>

<details><summary>Comments that do not count</summary>

The range of `percent` is not checked. `Qty string` in a domain struct: parsing belongs at the boundary where the form is read.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/carttotal/carttotal.go](code/fixed/carttotal/carttotal.go), [code/tests/carttotal/carttotal_test.go](code/tests/carttotal/carttotal_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/carttotal
```

</details>

<details><summary>Related materials</summary>

- [02 · Slices, maps and strings](../modules/02-slices-maps-strings/overview.en.md)
- [05 · Errors](../modules/05-errors/overview.en.md)

</details>

<details><summary>Sources</summary>

- [For statements with range clause](https://go.dev/ref/spec#For_range)
- [Go maps in action](https://go.dev/blog/maps)

</details>
