---
title: "14 · Logging and configuration: advanced"
lang: en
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

# 14 · Logging and configuration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Configuration, handlers and shipping.

## Loading configuration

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

All errors are collected with `errors.Join` so the configuration can be fixed in one go. The program then passes the struct around instead of reading the environment from many places.

## Levels and secrets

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

## A custom handler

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

The third record lost the user: `With` called the embedded handler's method and the wrapper disappeared. The fix:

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

## Building and shipping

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

A build for another platform is chosen with environment variables (here `GOOS=linux`, `GOARCH=arm64`, `CGO_ENABLED=0`):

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

With `CGO_ENABLED=0` the result is a static file that fits a `scratch` or distroless image:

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

> ⚠️ Check: The Dockerfile was not built.

## Related materials

- [Expert theory](expert.en.md)
- [12 · HTTP services](../../modules/12-http-services/overview.en.md)
- [06 · Packages and modules](../../modules/06-packages-and-modules/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [Configuration and logging in .NET](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Observability and SLO](../../../system-design/modules/14-observability-and-slo/overview.en.md)

## Sources

- [log/slog](https://pkg.go.dev/log/slog)
- [Structured logging with slog](https://go.dev/blog/slog)
- [flag](https://pkg.go.dev/flag)
- [os](https://pkg.go.dev/os#LookupEnv)
- [Command go: build flags](https://pkg.go.dev/cmd/go#hdr-Compile_packages_and_dependencies)
- [Command link](https://pkg.go.dev/cmd/link)
