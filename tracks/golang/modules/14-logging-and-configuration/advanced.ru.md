---
title: "14 · Логи и конфигурация: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 14-logging-and-configuration
part: 2
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-08
---

# 14 · Логи и конфигурация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Загрузка конфигурации

```go
package main

import (
	"cmp"
	"errors"
	"flag"
	"fmt"
	"strconv"
	"time"
)

type Config struct {
	Addr    string
	Timeout time.Duration
	Workers int
}

// load takes getenv as a parameter so that tests need no real environment.
func load(args []string, getenv func(string) string) (Config, error) {
	var errs []error
	cfg := Config{Addr: cmp.Or(getenv("APP_ADDR"), ":8000")}

	d, err := time.ParseDuration(cmp.Or(getenv("APP_TIMEOUT"), "5s"))
	if err != nil {
		errs = append(errs, fmt.Errorf("APP_TIMEOUT: %w", err))
	}
	cfg.Timeout = d

	n, err := strconv.Atoi(cmp.Or(getenv("APP_WORKERS"), "4"))
	if err != nil || n < 1 {
		errs = append(errs, fmt.Errorf("APP_WORKERS: want a positive integer, got %q", getenv("APP_WORKERS")))
	}
	cfg.Workers = n

	set := flag.NewFlagSet("app", flag.ContinueOnError)
	set.StringVar(&cfg.Addr, "addr", cfg.Addr, "listen address") // a flag overrides the environment
	if err := set.Parse(args); err != nil {
		errs = append(errs, err)
	}
	return cfg, errors.Join(errs...)
}

func main() {
	env := map[string]string{"APP_ADDR": ":7000", "APP_TIMEOUT": "2s"}
	cfg, err := load([]string{"-addr", ":9000"}, func(k string) string { return env[k] })
	fmt.Printf("%+v %v\n", cfg, err)

	bad := map[string]string{"APP_TIMEOUT": "5", "APP_WORKERS": "0"}
	_, err = load(nil, func(k string) string { return bad[k] })
	fmt.Println(err)
}
```

```text
{Addr::9000 Timeout:2s Workers:4} <nil>
APP_TIMEOUT: time: missing unit in duration "5"
APP_WORKERS: want a positive integer, got "0"
```

Все ошибки собираются через `errors.Join`, чтобы исправить конфигурацию за один раз. Дальше по программе передают структуру, а не читают окружение из разных мест.

## Уровни и секреты

```go
package main

import (
	"log/slog"
	"os"
)

type Secret string

// LogValue is called by slog instead of formatting the value itself.
func (Secret) LogValue() slog.Value { return slog.StringValue("***") }

func main() {
	var level slog.LevelVar // can be changed while the program runs
	logger := slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{Level: &level, ReplaceAttr: noTime}))

	logger.Debug("first")
	level.Set(slog.LevelDebug)
	logger.Debug("second")
	logger.Info("login", "password", Secret("hunter2"))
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
level=DEBUG msg=second
level=INFO msg=login password=***
```

## Свой обработчик

```go
package main

import (
	"context"
	"log/slog"
	"os"
)

type userKey struct{}

// ctxHandler adds values from the context to every record.
type ctxHandler struct{ slog.Handler }

func (h ctxHandler) Handle(ctx context.Context, r slog.Record) error {
	if user, ok := ctx.Value(userKey{}).(string); ok {
		r.AddAttrs(slog.String("user", user))
	}
	return h.Handler.Handle(ctx, r)
}

func main() {
	base := slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{ReplaceAttr: noTime})
	logger := slog.New(ctxHandler{base})
	ctx := context.WithValue(context.Background(), userKey{}, "ann")

	logger.InfoContext(ctx, "with context")
	logger.Info("without context")
	logger.With("a", 1).InfoContext(ctx, "after With") // the wrapper is lost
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
level=INFO msg="with context" user=ann
level=INFO msg="without context"
level=INFO msg="after With" a=1
```

В третьей записи пользователь пропал: `With` вызвал метод встроенного обработчика, и обёртка исчезла. Исправление:

```go
package main

import (
	"context"
	"log/slog"
	"os"
)

type userKey struct{}

type ctxHandler struct{ slog.Handler }

func (h ctxHandler) Handle(ctx context.Context, r slog.Record) error {
	if user, ok := ctx.Value(userKey{}).(string); ok {
		r.AddAttrs(slog.String("user", user))
	}
	return h.Handler.Handle(ctx, r)
}

// Without these two methods the embedded handler returns itself, unwrapped.
func (h ctxHandler) WithAttrs(a []slog.Attr) slog.Handler { return ctxHandler{h.Handler.WithAttrs(a)} }
func (h ctxHandler) WithGroup(n string) slog.Handler      { return ctxHandler{h.Handler.WithGroup(n)} }

func main() {
	base := slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{ReplaceAttr: noTime})
	ctx := context.WithValue(context.Background(), userKey{}, "ann")
	slog.New(ctxHandler{base}).With("a", 1).InfoContext(ctx, "after With")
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
level=INFO msg="after With" a=1 user=ann
```

## Сборка и поставка

`main.go`:

```go
package main

import (
	"fmt"
	"runtime"
)

var version = "dev" // overwritten by the linker

func main() {
	fmt.Println(version, runtime.Version())
}
```

```console
$ go run -ldflags "-X main.version=1.2.3" .
1.2.3 go1.27.0
```

Сборка для другой платформы задаётся переменными окружения (здесь `GOOS=linux`, `GOARCH=arm64`, `CGO_ENABLED=0`):

`main.go`:

```go
package main

import (
	"fmt"
	"runtime"
)

func main() { fmt.Println(runtime.GOOS, runtime.GOARCH) }
```

```console
$ go build -trimpath -o app .
```

С `CGO_ENABLED=0` получается статический файл, который можно положить в образ `scratch` или distroless:

```dockerfile
FROM golang:1.27 AS build
WORKDIR /src
COPY go.mod go.sum ./
RUN go mod download
COPY . .
RUN CGO_ENABLED=0 go build -trimpath -ldflags="-s -w" -o /app .

FROM gcr.io/distroless/static-debian12:nonroot
COPY --from=build /app /app
ENTRYPOINT ["/app"]
```

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
