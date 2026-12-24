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
updated: 2026-12-24
---

# 14 · Logging and configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The service from [module 12](../12-http-services/basics.en.md) and [module 13](../13-databases/basics.en.md) so far writes to standard output and keeps settings in code. In operation a log from which events can be searched is needed, and settings that are changed without recompiling. The module shows the standard Go tools. By the end of the module the reader can:

- write a structured log through `log/slog` with levels and fields;
- avoid the mistake of an odd number of arguments (`!BADKEY`);
- parse command-line flags with the `flag` package;
- read environment variables and tell an empty value from a missing one.

## The model: a ship's log and a settings panel

A **structured log** stores an event as a message plus "key — value" pairs (`id=42 name="Ann Lee"`) and not a glued string: such records can be searched and counted, for example "all errors for order 7". A **handler** decides the format: text for people and JSON for collection systems. A **level** is the importance of a record (`Debug`, `Info`, `Warn`, `Error`); records below the threshold are dropped. Settings come from three sources: defaults, **environment variables** and command-line **flags**; the last source wins.

```mermaid
flowchart LR
  D["defaults in code"] --> E["environment APP_ADDR"] --> F["flags -addr"]
  F --> CFG["Config"]
  CFG --> SVC["service"]
  SVC -->|"log.Info(msg, key, value)"| H["slog handler: text or JSON"] --> OUT["stdout / collector"]
```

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

## A scenario: loading settings by priority

A typical service scheme: default values, environment variables over them and command-line flags over those. The function `load` takes the arguments and the function that reads the environment as parameters so it is easy to check without a real environment ([module 07](../07-testing/basics.en.md)).

```go
package main

import (
	"flag"
	"fmt"
	"io"
	"log/slog"
	"os"
	"time"
)

type Config struct {
	Addr    string
	Timeout time.Duration
	Debug   bool
}

// load applies defaults, then the environment, then flags: the last one wins.
func load(args []string, getenv func(string) string) (Config, error) {
	cfg := Config{Addr: ":8000", Timeout: 5 * time.Second}
	if v := getenv("APP_ADDR"); v != "" {
		cfg.Addr = v
	}
	if v := getenv("APP_TIMEOUT"); v != "" {
		d, err := time.ParseDuration(v)
		if err != nil {
			return cfg, fmt.Errorf("APP_TIMEOUT: %w", err)
		}
		cfg.Timeout = d
	}

	fs := flag.NewFlagSet("app", flag.ContinueOnError)
	fs.SetOutput(io.Discard) // the caller prints errors
	fs.StringVar(&cfg.Addr, "addr", cfg.Addr, "listen address")
	fs.DurationVar(&cfg.Timeout, "timeout", cfg.Timeout, "request timeout")
	fs.BoolVar(&cfg.Debug, "debug", cfg.Debug, "debug logging")
	if err := fs.Parse(args); err != nil {
		return cfg, err
	}
	return cfg, nil
}

func main() {
	log := slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{
		ReplaceAttr: func(g []string, a slog.Attr) slog.Attr {
			if a.Key == slog.TimeKey && len(g) == 0 {
				return slog.Attr{}
			}
			return a
		},
	}))
	env := map[string]string{"APP_ADDR": ":9000", "APP_TIMEOUT": "2s"}
	getenv := func(k string) string { return env[k] }

	cfg, err := load(nil, func(string) string { return "" })
	log.Info("defaults", "addr", cfg.Addr, "timeout", cfg.Timeout, "err", err)

	cfg, err = load(nil, getenv)
	log.Info("env", "addr", cfg.Addr, "timeout", cfg.Timeout, "err", err)

	cfg, err = load([]string{"-addr", ":7000", "-debug"}, getenv)
	log.Info("flags", "addr", cfg.Addr, "timeout", cfg.Timeout, "debug", cfg.Debug, "err", err)

	_, err = load([]string{"-timeout", "soon"}, getenv)
	log.Error("bad flag", "err", err)
}
```

```text
level=INFO msg=defaults addr=:8000 timeout=5s err=<nil>
level=INFO msg=env addr=:9000 timeout=2s err=<nil>
level=INFO msg=flags addr=:7000 timeout=2s debug=true err=<nil>
level=ERROR msg="bad flag" err="invalid value \"soon\" for flag -timeout: parse error"
```

### Walkthrough

- The initial values of the flags come from the configuration already assembled (`cfg.Addr`, `cfg.Timeout`) so a flag overrides the environment and the environment overrides the defaults: `:8000` → `:9000` → `:7000`.
- `flag.NewFlagSet` with `ContinueOnError` returns an error instead of ending the program so parsing of settings can be checked by a test; the help output is disabled and the caller prints the error.
- `time.ParseDuration` accepts `2s`, `1h30m`; an invalid value (`soon`) turns into an error with context (`%w`) and `slog` prints it in a structured way.
- The logger is created once and passed explicitly; fields are written as key-value pairs and the time is switched off only to keep the output of the example stable.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a log that programs read | `log/slog` with a JSON handler | `fmt.Println` |
| a log for a developer in a console | `slog` with a text handler | JSON without formatting |
| settings for a run and a container | environment variables | flags (inconvenient to set in a manifest) |
| a command-line utility | `flag` flags | reading the environment |
| secrets (passwords, keys) | environment variables or a secret store | a flag (visible in the process list) |

Comparison with analogues: `slog` corresponds to `ILogger` with message templates in [.NET](../../../csharp/modules/13-di-config-logging/overview.en.md) but fields are passed as pairs; for observability of a system as a whole see [observability in .NET](../../../csharp/modules/22-observability/overview.en.md) and [system design](../../../system-design/modules/14-observability-and-slo/overview.en.md). Building an image with settings is in [Docker](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `slog.Info("missing value", "id")` print and how to catch the error before running?
2. How does `os.Getenv` differ from `os.LookupEnv`?
3. Which address does the service get if `APP_ADDR=:9000` is set and it is started with the flag `-addr :7000`?

<details>
<summary>Answers</summary>

1. A record `... !BADKEY=id`: an odd number of arguments does not break compilation. `go vet` reports `call to slog.Info missing a final value`; the mistake is ruled out by `slog.String`, `slog.Int` and other `Attr` constructors.
2. `Getenv` returns an empty string for both an empty and a missing variable; `LookupEnv` additionally returns `ok` by which they are told apart.
3. `:7000`: the flag is parsed last and overrides the environment (checked in the scenario).

</details>

## Summary

- `log/slog` writes events as a message and "key — value" pairs; a handler chooses the format (text or JSON) and the level drops minor records.
- Arguments after the message go in pairs; an odd number gives `!BADKEY` which `go vet` catches and `slog.String` and other `Attr` rule the mistake out.
- The `flag` package parses flags and stops at the first argument without a flag; `NewFlagSet` with `ContinueOnError` is convenient for checks.
- `os.LookupEnv` tells an empty variable from a missing one; priority: defaults, environment, flags.
- A logger and a configuration are created once and passed explicitly and secrets are not passed by flags.

**Next:** how Go manages memory — the stack, the heap and the garbage collector — in [module 15](../15-memory-and-gc/basics.en.md).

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
