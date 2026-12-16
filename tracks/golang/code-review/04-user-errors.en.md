---
title: "04 · Repository errors"
lang: en
track: golang
kind: code-review
doc: task
slug: 04-user-errors
part: 1
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 04 · Repository errors 🟢

🌐 [Русский](04-user-errors.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A data access layer. Requirements:

- `Find` returns a user name; for a missing record it returns an error the caller recognises with `errors.Is(err, ErrNotFound)`.
- `Status` turns an error into an HTTP code: not found is 404, a validation error is 400, anything else 500, no error 200.
- `Validate` returns `nil` for a correct name.

## Code

`usererrors.go`:

```go
package usererrors

import (
	"errors"
	"fmt"
)

var ErrNotFound = errors.New("not found")

type ValidationError struct{ Field string }

func (e *ValidationError) Error() string { return "invalid " + e.Field }

func Find(users map[int]string, id int) (string, error) {
	name, ok := users[id]
	if !ok {
		return "", fmt.Errorf("user %d: %v", id, ErrNotFound)
	}
	return name, nil
}

func Validate(name string) error {
	var problem *ValidationError
	if name == "" {
		problem = &ValidationError{Field: "name"}
	}
	return problem
}

func Status(err error) int {
	if err == ErrNotFound {
		return 404
	}
	if _, ok := err.(*ValidationError); ok {
		return 400
	}
	if err != nil {
		return 500
	}
	return 200
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 17 · blocker · `%v` breaks the error chain**

`%v` inserts the text only. `errors.Is(err, ErrNotFound)` fails and the client gets 500 instead of 404. Wrap with `%w`.

**PR comment:** "Blocker: use `%w`"

</details>

<details><summary>Problem 2</summary>

**Line 27 · blocker · a typed `nil` is not `nil`**

The `error` interface holds a type and a value. A `nil` pointer of type `*ValidationError` gives an interface with a type, so `err != nil`. Every correct name looks like an error. Return a literal `nil`.

**PR comment:** "Blocker: `Validate` always returns an error"

</details>

<details><summary>Problem 3</summary>

**Line 31 · important · `==` does not see wrapped errors**

As soon as somebody adds context with `%w`, the comparison stops working. Use `errors.Is`.

**PR comment:** "`errors.Is` instead of `==`"

</details>

<details><summary>Problem 4</summary>

**Line 34 · important · a type assertion instead of `errors.As`**

A type assertion looks at the outermost error only. `errors.As` walks the whole chain.

**PR comment:** "`errors.As`, or wrapped ones give 500"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 12.** The method is declared on the pointer, so it is `*ValidationError` that implements `error`. This is common practice: `errors.As` receives a pointer to a variable of this type.

</details>

<details><summary>Comments that do not count</summary>

Status codes would be better taken from `net/http` (`http.StatusNotFound`). `ValidationError` does not say what is wrong with the field.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/usererrors/usererrors.go](code/fixed/usererrors/usererrors.go), [code/tests/usererrors/usererrors_test.go](code/tests/usererrors/usererrors_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/usererrors
```

</details>

<details><summary>Related materials</summary>

- [05 · Errors](../modules/05-errors/overview.en.md)
- [04 · Interfaces](../modules/04-interfaces/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Working with Errors in Go 1.13](https://go.dev/blog/go1.13-errors)
- [Why is my nil error value not equal to nil?](https://go.dev/doc/faq#nil_error)

</details>
