---
title: "14 · Логи и конфигурация: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 14-logging-and-configuration
part: 2
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-08
---

# 14 · Логи и конфигурация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Логи, флаги и окружение.

## Структурные логи

```go
package main

import (
	"errors"
	"log/slog"
	"os"
	"time"
)

func main() {
	opts := &slog.HandlerOptions{ReplaceAttr: noTime}
	text := slog.New(slog.NewTextHandler(os.Stdout, opts))
	text.Info("user created", "id", 42, "name", "Ann Lee")
	text.Debug("not printed: the default level is Info")

	jsonLog := slog.New(slog.NewJSONHandler(os.Stdout, opts))
	jsonLog.Error("payment failed", "order", 7, "error", errors.New("card declined"))

	request := jsonLog.With("requestId", "abc") // attributes added to every record
	request.Warn("slow", slog.Group("db", slog.String("table", "users"), slog.Duration("took", 2*time.Second)))
}

// noTime drops the timestamp to keep the example output stable.
func noTime(groups []string, a slog.Attr) slog.Attr {
	if a.Key == slog.TimeKey && len(groups) == 0 {
		return slog.Attr{}
	}
	return a
}
```

```text
level=INFO msg="user created" id=42 name="Ann Lee"
{"level":"ERROR","msg":"payment failed","order":7,"error":"card declined"}
{"level":"WARN","msg":"slow","requestId":"abc","db":{"table":"users","took":2000000000}}
```

Функция `noTime` убирает метку времени, чтобы вывод примеров не менялся; в настоящем сервисе она не нужна.

## Пары ключ-значение

```go
package main

import (
	"log/slog"
	"os"
)

func main() {
	logger := slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{ReplaceAttr: noTime}))
	logger.Info("missing value", "id")
}

// noTime drops the timestamp to keep the example output stable.
func noTime(groups []string, a slog.Attr) slog.Attr {
	if a.Key == slog.TimeKey && len(groups) == 0 {
		return slog.Attr{}
	}
	return a
}
```

```text
level=INFO msg="missing value" !BADKEY=id
```

Потерянное значение не вызывает ошибки компиляции, но `go vet` его находит:

`main.go`:

```go
package main

import "log/slog"

func main() {
	slog.Info("missing value", "id")
}
```

```console
$ go vet .
main.go:6:2: call to slog.Info missing a final value
```

`slog.String`, `slog.Int` и другие конструкторы `Attr` исключают такую ошибку.

## Флаги

`main.go`:

```go
package main

import (
	"flag"
	"fmt"
	"time"
)

func main() {
	addr := flag.String("addr", ":8000", "listen address")
	timeout := flag.Duration("timeout", 5*time.Second, "request timeout")
	verbose := flag.Bool("v", false, "verbose output")
	flag.Parse()

	fmt.Println(*addr, *timeout, *verbose, flag.Args())
}
```

```console
$ go run . -addr :9000 --timeout=2s -v file.txt -late
:9000 2s true [file.txt -late]
```

Разбор флагов заканчивается на первом обычном аргументе: `-late` остался в `Args()`.

## Переменные окружения

```go
package main

import (
	"fmt"
	"os"
	"strings"
)

func main() {
	os.Setenv("EMPTY", "")
	os.Unsetenv("ABSENT")
	for _, name := range []string{"EMPTY", "ABSENT"} {
		value, ok := os.LookupEnv(name)
		fmt.Printf("%s %q set=%v\n", name, value, ok)
	}
	fmt.Println(os.Expand("${A}-$B", func(k string) string { return strings.ToLower(k) }))
}
```

```text
EMPTY "" set=true
ABSENT "" set=false
a-b
```

`os.Getenv` не отличает пустую переменную от отсутствующей; `os.LookupEnv` отличает.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [06 · Пакеты и модули](../../modules/06-packages-and-modules/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Конфигурация и логи в .NET](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)

## Источники

- [log/slog](https://pkg.go.dev/log/slog)
- [Structured logging with slog](https://go.dev/blog/slog)
- [flag](https://pkg.go.dev/flag)
- [os](https://pkg.go.dev/os#LookupEnv)
- [Command go: build flags](https://pkg.go.dev/cmd/go#hdr-Compile_packages_and_dependencies)
- [Command link](https://pkg.go.dev/cmd/link)
