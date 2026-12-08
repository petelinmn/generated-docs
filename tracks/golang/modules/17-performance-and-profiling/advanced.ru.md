---
title: "17 · Производительность и профилирование: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 17 · Производительность и профилирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Профиль кучи

```go
package main

import (
	"os"
	"runtime"
	"runtime/pprof"
	"strings"
)

var keep []string

func load() {
	for range 2000 {
		keep = append(keep, strings.Repeat("x", 10_000))
	}
}

func main() {
	runtime.MemProfileRate = 1 // record every allocation (for a small demo only)
	load()
	runtime.GC()

	f, err := os.Create("mem.out")
	if err != nil {
		panic(err)
	}
	defer f.Close()
	if err := pprof.WriteHeapProfile(f); err != nil {
		panic(err)
	}
}
```

```console
$ go tool pprof -top -nodecount=5 -sample_index=inuse_space app mem.out
Type: inuse_space
Showing nodes accounting for 19.57MB, 99.86% of 19.60MB total
Showing top 5 nodes out of 7
      flat  flat%   sum%        cum   cum%
   19.53MB 99.66% 99.66%    19.53MB 99.66%  internal/bytealg.MakeNoZero
    0.04MB   0.2% 99.86%    19.57MB 99.86%  main.load (inline)
         0     0% 99.86%    19.57MB 99.86%  main.main
         0     0% 99.86%    19.57MB 99.86%  runtime.main
         0     0% 99.86%    19.53MB 99.66%  strings.(*Builder).Grow
```

Память выделяется внутри стандартной библиотеки (`flat`), а виновника в своём коде показывает `cum`: `main.load`.

| Индекс | Что показывает | Для чего |
|---|---|---|
| `inuse_space` | живые байты | утечки и размер кучи |
| `inuse_objects` | живые объекты | нагрузка на разметку |
| `alloc_space` | все выделенные байты | частота сборок |
| `alloc_objects` | все выделения | число аллокаций |

Профиль кучи выборочный: по умолчанию записывается примерно одно выделение на 512 КиБ (`runtime.MemProfileRate`).

## Профили работающего сервиса

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/http/pprof"
	"strings"
)

func main() {
	// A separate mux for debugging, served on a private address only.
	debug := http.NewServeMux()
	debug.HandleFunc("/debug/pprof/", pprof.Index)
	debug.HandleFunc("/debug/pprof/profile", pprof.Profile)
	debug.HandleFunc("/debug/pprof/trace", pprof.Trace)

	server := httptest.NewServer(debug)
	defer server.Close()

	res, err := http.Get(server.URL + "/debug/pprof/goroutine?debug=1")
	if err != nil {
		panic(err)
	}
	defer res.Body.Close()
	body, _ := io.ReadAll(res.Body)
	first, _, _ := strings.Cut(string(body), "\n")
	fmt.Println(res.StatusCode, strings.HasPrefix(first, "goroutine profile: total"))
}
```

```text
200 true
```

Импорт `_ "net/http/pprof"` регистрирует те же адреса в `DefaultServeMux`. Никогда не открывайте их наружу: они раскрывают внутренности и позволяют нагрузить сервис.

```console
go tool pprof http://localhost:6060/debug/pprof/profile?seconds=30
go tool pprof http://localhost:6060/debug/pprof/heap
```

> ⚠️ Проверить: 

## Трассировка выполнения

CPU-профиль не показывает ожидание. Трассировка записывает события горутин, процессоров и GC во времени:

```console
go test -trace=trace.out ./...
go tool trace trace.out
```

В коде — `runtime/trace.Start` и `Stop`; `trace.FlightRecorder` (Go 1.25) держит в памяти последние секунды и сохраняет их, когда случилось что-то интересное. Профили `block` и `mutex` показывают ожидание на синхронизации; их включают `runtime.SetBlockProfileRate` и `SetMutexProfileFraction`.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [15 · Память и сборщик мусора](../../modules/15-memory-and-gc/overview.ru.md)
- [16 · Планировщик и модель памяти](../../modules/16-scheduler-and-memory-model/overview.ru.md)
- [Производительность в .NET](../../../csharp/modules/19-performance/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [Profiling Go programs](https://go.dev/blog/pprof)
- [Diagnostics](https://go.dev/doc/diagnostics)
- [testing: benchmarks](https://pkg.go.dev/testing#hdr-Benchmarks)
- [net/http/pprof](https://pkg.go.dev/net/http/pprof)
- [Profile-guided optimization](https://go.dev/doc/pgo)
- [Execution tracer](https://go.dev/blog/execution-traces-2024)
