---
title: "05 · Ошибки: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 05 · Ошибки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Объединение ошибок

```go
package main

import (
	"errors"
	"fmt"
	"strings"
)

var (
	ErrName  = errors.New("name is required")
	ErrEmail = errors.New("email is invalid")
)

func validate(name, email string) error {
	var errs []error
	if name == "" {
		errs = append(errs, ErrName)
	}
	if !strings.Contains(email, "@") {
		errs = append(errs, ErrEmail)
	}
	return errors.Join(errs...) // nil when there are none
}

func main() {
	err := validate("", "x")
	fmt.Println(err)
	fmt.Println(errors.Is(err, ErrName), errors.Is(err, ErrEmail))
	fmt.Println(validate("a", "a@b") == nil)
}
```

```text
name is required
email is invalid
true true
true
```

То же даёт `fmt.Errorf` с несколькими `%w`.

## panic и recover

```go
package main

import "fmt"

func safe(f func()) (err error) {
	defer func() {
		if r := recover(); r != nil {
			err = fmt.Errorf("recovered: %v", r)
		}
	}()
	f()
	return nil
}

func main() {
	fmt.Println(safe(func() {
		var items []int
		_ = items[3]
	}))
	fmt.Println(safe(func() {
		var m map[string]int
		m["a"] = 1
	}))
	fmt.Println(safe(func() {}))
}
```

```text
recovered: runtime error: index out of range [3] with length 0
recovered: assignment to entry in nil map
<nil>
```

Необработанная паника завершает программу с кодом 2 и трассировкой стека (`go run` сообщает `exit status 2`):

```go
package main

import "fmt"

func main() {
	defer fmt.Println("deferred calls still run")
	panic("configuration is missing")
}
```

```text
deferred calls still run
panic: configuration is missing
exit status 2
```

Паника уместна при ошибке программиста или невозможности стартовать. Библиотеки не должны выпускать панику через свой API.

## recover не пересекает горутины

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	defer func() { fmt.Println("recovered:", recover()) }()

	done := make(chan struct{})
	go func() {
		defer close(done)
		panic("in another goroutine")
	}()
	<-done
	time.Sleep(time.Second)
}
```

```text
panic: in another goroutine
exit status 2
```

`recover` в `main` не поймал панику другой горутины, и процесс завершился. Каждая запущенная горутина сама отвечает за свои паники.

## Не терять ошибки

```go
package main

import (
	"errors"
	"fmt"
	"io"
)

type failing struct{}

func (failing) Close() error { return errors.New("flush failed") }

func write(c io.Closer) (err error) {
	defer func() {
		err = errors.Join(err, c.Close()) // do not lose the Close error
	}()
	return nil
}

func main() {
	fmt.Println(write(failing{}))
}
```

```text
flush failed
```

Игнорировать ошибку `Close` при записи опасно: данные могли не сброситься. При чтении это обычно не важно.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [03 · Функции, структуры, методы](../../modules/03-functions-structs-methods/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)
- [Исключения в Python](../../../python/modules/06-exceptions-and-context-managers/overview.ru.md)

## Источники

- [errors package](https://pkg.go.dev/errors)
- [Working with errors in Go 1.13](https://go.dev/blog/go1.13-errors)
- [Error handling and Go](https://go.dev/blog/error-handling-and-go)
- [Handling panics](https://go.dev/ref/spec#Handling_panics)
- [Defer, panic and recover](https://go.dev/blog/defer-panic-and-recover)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
