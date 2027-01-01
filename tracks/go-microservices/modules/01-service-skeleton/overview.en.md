---
title: "01 · Service skeleton"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 01-service-skeleton
part: 1
levels: [1, 2, 3, 4]
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Service skeleton

🌐 [Русский](overview.ru.md) · **English**

> A skeleton is the part of a service that is written once: read the settings, start, answer "alive" and "ready", finish what was begun and exit.

## In brief

The module builds a skeleton of the order service: settings from the environment, two health checks, a graceful shutdown.

## Key ideas

- Settings come from environment variables; all errors are reported at once, at the start.
- `main` is one line: all the work is in `run(ctx, …)`, which can be tested.
- "Alive" and "ready" are different questions.
- On the SIGTERM signal the service stops being ready, finishes the requests and exits.

## Minimal example

The settings:

`config.go`:

```go
package main

import (
	"errors"
	"fmt"
	"strconv"
	"time"
)

type Config struct {
	Port        int
	StockURL    string
	StopTimeout time.Duration
}

func LoadConfig(getenv func(string) string) (Config, error) {
	cfg := Config{Port: 8080, StopTimeout: 10 * time.Second}
	var problems []error

	if text := getenv("PORT"); text != "" {
		port, err := strconv.Atoi(text)
		if err != nil || port < 1 || port > 65535 {
			problems = append(problems, fmt.Errorf("PORT: %q is not a port", text))
		}
		cfg.Port = port
	}
	if cfg.StockURL = getenv("STOCK_URL"); cfg.StockURL == "" {
		problems = append(problems, errors.New("STOCK_URL: is required"))
	}
	if text := getenv("STOP_TIMEOUT"); text != "" {
		timeout, err := time.ParseDuration(text)
		if err != nil {
			problems = append(problems, fmt.Errorf("STOP_TIMEOUT: %q is not a duration", text))
		}
		cfg.StopTimeout = timeout
	}
	return cfg, errors.Join(problems...)
}
```

The whole program is in the [basic theory](basics.en.md).

## When to use it and when not

| Situation | What to choose |
|---|---|
| a service in a container | this skeleton |
| a utility that did its work and exited | `main` and exit codes |
| dozens of similar services | a common internal package, but a small one |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | configuration, health checks, graceful shutdown |
| [2. Advanced](advanced.en.md) | several components, the version, folder structure |
| [3. Expert](expert.en.md) | long requests at shutdown, the order of stopping, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 01-service-skeleton level 5` |
| 6. Tests | not created yet — `/learn go-microservices 01-service-skeleton level 6` |

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
- [Reliability of a Go web service](../../../go-web/modules/11-reliability/overview.en.md)
- [Deploying microservices](../../../microservices/modules/12-deployment/overview.en.md)
