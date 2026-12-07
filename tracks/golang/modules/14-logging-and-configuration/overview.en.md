---
title: "14 · Logging and configuration"
lang: en
track: golang
kind: module
doc: overview
slug: 14-logging-and-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-07
---

# 14 · Logging and configuration

🌐 [Русский](overview.ru.md) · **English**

> Structured logs (`log/slog`), configuration from flags and the environment, and a build into a single static file — all in the standard Go distribution.

## In short

The `slog` handlers, flags, configuration loading and version injection at build time were checked by running Go 1.27.

## Key ideas

- A log record is a message plus key-value pairs.
- The handler picks the format: text or JSON.
- Configuration is read and validated once at startup.
- Secrets are never logged.
- A build produces one executable.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| Service logs | `slog` with a JSON handler to stdout |
| A simple tool | `flag`, `fmt` to stderr |
| Subcommands and a rich CLI | `cobra` |
| Metrics and tracing | OpenTelemetry, Prometheus |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | slog, flags, environment variables |
| [2. Advanced theory](advanced.en.md) | custom handlers, secrets, building and shipping |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 14-logging-and-configuration level 5` |
| 6. Tests | not created yet — `/learn golang 14-logging-and-configuration level 6` |

## Related materials

- [12 · HTTP services](../../modules/12-http-services/overview.en.md)
- [06 · Packages and modules](../../modules/06-packages-and-modules/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [Configuration and logging in .NET](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Observability and SLO](../../../system-design/modules/14-observability-and-slo/overview.en.md)
