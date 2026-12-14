---
title: "17 · Производительность и профилирование: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 17 · Производительность и профилирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Бенчмарки и первый профиль.

## Бенчмарки

`join_test.go`:

```go
package join

import (
	"strconv"
	"strings"
	"testing"
)

func Concat(n int) string {
	s := ""
	for i := range n {
		s += strconv.Itoa(i)
	}
	return s
}

func Build(n int) string {
	var b strings.Builder
	for i := range n {
		b.WriteString(strconv.Itoa(i))
	}
	return b.String()
}

func BenchmarkJoin(b *testing.B) {
	for _, bench := range []struct {
		name string
		f    func(int) string
	}{{"concat", Concat}, {"builder", Build}} {
		for _, n := range []int{10, 1000} {
			b.Run(bench.name+"/"+strconv.Itoa(n), func(b *testing.B) {
				for b.Loop() {
					bench.f(n)
				}
			})
		}
	}
}
```

```console
$ go test -bench=. -benchmem
goos: windows
goarch: amd64
BenchmarkJoin/concat/10-12              6276012           181.4 ns/op          64 B/op           9 allocs/op
BenchmarkJoin/concat/1000-12               4300        326162 ns/op     1496911 B/op        1899 allocs/op
BenchmarkJoin/builder/10-12            17463231            74.23 ns/op          24 B/op           2 allocs/op
BenchmarkJoin/builder/1000-12             56019         20700 ns/op       11328 B/op         911 allocs/op
```

`b.Loop()` сам подбирает число итераций и не даёт компилятору выбросить измеряемый вызов. Сравнивайте не только `ns/op`, но и `B/op`, `allocs/op`, и обязательно на нескольких размерах: преимущество `strings.Builder` растёт вместе с `n`.

Один прогон шумит. Для сравнения «до и после» запускают много раз и обрабатывают `benchstat`:

```console
go test -run=^$ -bench=. -count=10 > old.txt
go test -run=^$ -bench=. -count=10 > new.txt
benchstat old.txt new.txt
```

> ⚠️ Проверить: 

## CPU-профиль

```go
package main

import (
	"fmt"
	"os"
	"regexp"
	"runtime/pprof"
	"strconv"
)

// compileEveryTime is the deliberate mistake the profile should reveal.
func compileEveryTime(s string) bool {
	return regexp.MustCompile(`^\d+-\d+$`).MatchString(s)
}

func main() {
	f, err := os.Create("cpu.out")
	if err != nil {
		panic(err)
	}
	defer f.Close()
	if err := pprof.StartCPUProfile(f); err != nil {
		panic(err)
	}
	defer pprof.StopCPUProfile()

	count := 0
	for i := range 200_000 {
		if compileEveryTime(strconv.Itoa(i) + "-1") {
			count++
		}
	}
	fmt.Println(count)
}
```

```console
$ go tool pprof -top -cum -nodecount=10 app cpu.out
Type: cpu
Duration: 540.40ms, Total samples = 710ms (131.38%)
Showing nodes accounting for 40ms, 5.63% of 710ms total
Showing top 10 nodes out of 151
      flat  flat%   sum%        cum   cum%
         0     0%     0%      430ms 60.56%  main.compileEveryTime
         0     0%     0%      430ms 60.56%  main.main
         0     0%     0%      430ms 60.56%  runtime.main
         0     0%     0%      410ms 57.75%  regexp.Compile (inline)
         0     0%     0%      410ms 57.75%  regexp.MustCompile
         0     0%     0%      410ms 57.75%  regexp.compile
         0     0%     0%      270ms 38.03%  runtime.systemstack
      30ms  4.23%  4.23%      220ms 30.99%  runtime.mallocgc
         0     0%  4.23%      170ms 23.94%  regexp/syntax.Parse (inline)
      10ms  1.41%  5.63%      170ms 23.94%  regexp/syntax.parse
```

`flat` — время в самой функции, `cum` — вместе с вызванными. Здесь половина всех отсчётов приходится на `regexp.MustCompile`, и заметная часть остального — работа рантайма с выделенной им памятью. Профиль бенчмарка получают флагом `go test -cpuprofile=cpu.out`, а `go tool pprof -http=localhost:0` открывает интерактивный просмотр с flame graph.

## Проверка исправления

`match_test.go`:

```go
package match

import (
	"regexp"
	"testing"
)

var pattern = regexp.MustCompile(`^\d+-\d+$`) // compiled once

func BenchmarkEveryTime(b *testing.B) {
	for b.Loop() {
		regexp.MustCompile(`^\d+-\d+$`).MatchString("123-1")
	}
}

func BenchmarkOnce(b *testing.B) {
	for b.Loop() {
		pattern.MatchString("123-1")
	}
}
```

```console
$ go test -bench=. -benchmem
goos: windows
goarch: amd64
BenchmarkEveryTime-12          485697          2991 ns/op        4018 B/op          45 allocs/op
BenchmarkOnce-12             13483752            83.13 ns/op           0 B/op           0 allocs/op
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
