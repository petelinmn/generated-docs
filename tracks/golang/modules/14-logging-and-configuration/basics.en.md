---
title: "14 · Logging and configuration: basics"
lang: en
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

# 14 · Logging and configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Logs, flags and the environment.

## Structured logging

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

The `noTime` function removes the timestamp so the example output stays stable; a real service does not need it.

## Key-value pairs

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

A missing value is not a compile error, but `go vet` finds it:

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

`slog.String`, `slog.Int` and the other `Attr` constructors rule the mistake out.

## Flags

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

Flag parsing stops at the first non-flag argument: `-late` stayed in `Args()`.

## Environment variables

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

`os.Getenv` cannot tell an empty variable from a missing one; `os.LookupEnv` can.

## Related materials

- [Advanced theory](advanced.en.md)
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
