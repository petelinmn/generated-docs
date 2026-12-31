---
title: "Exercises: 05 · Validation and errors"
lang: en
track: go-web
kind: module
doc: exercises
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# Exercises: 05 · Validation and errors

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A bounded parameter

**Task:** a function reading a numeric query parameter with a default and bounds.

<details>
<summary>Hint</summary>


`url.Values.Get` and `strconv.Atoi`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"net/url"
	"strconv"
)

func intParam(q url.Values, name string, def, min, max int) (int, error) {
	raw := q.Get(name)
	if raw == "" {
		return def, nil
	}
	n, err := strconv.Atoi(raw)
	if err != nil || n < min || n > max {
		return 0, fmt.Errorf("%s must be a number from %d to %d", name, min, max)
	}
	return n, nil
}

func main() {
	for _, query := range []string{"", "limit=50", "limit=500", "limit=ten"} {
		q, _ := url.ParseQuery(query)
		n, err := intParam(q, "limit", 20, 1, 100)
		fmt.Printf("%-10q %d %v\n", query, n, err)
	}
}
```

```text
""         20 <nil>
"limit=50" 50 <nil>
"limit=500" 0 limit must be a number from 1 to 100
"limit=ten" 0 limit must be a number from 1 to 100
```


</details>

## 2. A conflict

**Task:** add an "out of stock" error with status 409 to the `handler` type.

<details>
<summary>Solution</summary>


```go
var ErrOutOfStock = errors.New("out of stock")

case errors.Is(err, ErrOutOfStock):
	body = map[string]any{"status": 409, "title": "Out of stock"}
```


</details>

## 3. Duplicate lines

**Task:** forbid two lines with one product in an order with `validator`.

<details>
<summary>Solution</summary>


```go
Lines []Line `json:"lines" validate:"required,min=1,unique=Product,dive"`
```


</details>
