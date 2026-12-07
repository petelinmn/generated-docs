---
title: "Упражнения: 05 · Ошибки"
lang: ru
track: golang
kind: module
doc: exercises
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 05 · Ошибки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Разбор конфигурации

**Задача:** соберите все ошибки разбора строк `k=v` с номерами строк.

**Ожидаемый результат:** Две ошибки: для строк 2 и 4.

<details><summary>Подсказка</summary>

`errors.Join` и `strings.Cut`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"errors"
	"fmt"
	"strings"
)

func check(lines []string) error {
	var errs []error
	for i, line := range lines {
		if _, _, ok := strings.Cut(line, "="); !ok {
			errs = append(errs, fmt.Errorf("line %d: missing '=' in %q", i+1, line))
		}
	}
	return errors.Join(errs...)
}

func main() {
	fmt.Println(check([]string{"a=1", "b", "c=3", "d"}))
}
```

```text
line 2: missing '=' in "b"
line 4: missing '=' in "d"
```

</details>

## 2. Повторы

**Задача:** повторяйте операцию до трёх раз только для временной ошибки.

**Ожидаемый результат:** `attempts: 3 <nil>`, `attempts: 1 gave up: forbidden`.

<details><summary>Подсказка</summary>

`errors.Is(err, ErrTemporary)`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"errors"
	"fmt"
)

var (
	ErrTemporary = errors.New("temporary")
	ErrForbidden = errors.New("forbidden")
)

func retry(op func(attempt int) error) (int, error) {
	var err error
	for attempt := 1; attempt <= 3; attempt++ {
		if err = op(attempt); err == nil {
			return attempt, nil
		}
		if !errors.Is(err, ErrTemporary) {
			return attempt, fmt.Errorf("gave up: %w", err)
		}
	}
	return 3, err
}

func main() {
	n, err := retry(func(a int) error {
		if a < 3 {
			return fmt.Errorf("call: %w", ErrTemporary)
		}
		return nil
	})
	fmt.Println("attempts:", n, err)

	n, err = retry(func(int) error { return ErrForbidden })
	fmt.Println("attempts:", n, err)
}
```

```text
attempts: 3 <nil>
attempts: 1 gave up: forbidden
```

</details>

## 3. Паника в ошибку

**Задача:** обёртка `must` паникует при ошибке, `catch` превращает панику обратно в ошибку, сохраняя причину.

**Ожидаемый результат:** `true`.

<details><summary>Подсказка</summary>

Если восстановленное значение — `error`, оберните его через `%w`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"errors"
	"fmt"
	"io"
)

func must(err error) {
	if err != nil {
		panic(err)
	}
}

func catch(f func()) (err error) {
	defer func() {
		switch r := recover().(type) {
		case nil:
		case error:
			err = fmt.Errorf("recovered: %w", r)
		default:
			err = fmt.Errorf("recovered: %v", r)
		}
	}()
	f()
	return nil
}

func main() {
	err := catch(func() { must(io.ErrUnexpectedEOF) })
	fmt.Println(errors.Is(err, io.ErrUnexpectedEOF))
}
```

```text
true
```

</details>
