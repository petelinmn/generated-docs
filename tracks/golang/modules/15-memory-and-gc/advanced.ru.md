---
title: "15 · Память и сборщик мусора: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 15 · Память и сборщик мусора: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## GOGC

Сборка запускается, когда куча дорастает до цели:

```text
Target heap memory = Live heap + (Live heap + GC roots) * GOGC / 100
```

По умолчанию `GOGC=100`: примерно удвоение живых данных. Минимальная цель — 4 МиБ.

```go
package main

import (
	"fmt"
	"runtime"
	"runtime/debug"
)

var sink []byte

func cycles(percent int) uint32 {
	debug.SetGCPercent(percent)
	runtime.GC()
	var before, after runtime.MemStats
	runtime.ReadMemStats(&before)
	for range 100_000 {
		sink = make([]byte, 4096) // garbage
	}
	runtime.ReadMemStats(&after)
	return after.NumGC - before.NumGC
}

func main() {
	low, def, high := cycles(25), cycles(100), cycles(400)
	fmt.Println("more cycles with a lower GOGC:", low > def && def > high)
	fmt.Println("with GOGC=off:", cycles(-1)-0)
}
```

```text
more cycles with a lower GOGC: true
with GOGC=off: 0
```

Больше `GOGC` — меньше времени на сборку, но больше памяти. `GOGC=off` отключает сборку, если не задан предел памяти.

## GOMEMLIMIT

```go
package main

import (
	"fmt"
	"math"
	"runtime"
	"runtime/debug"
)

var sink []byte

func allocate() (cycles uint32, heapMB uint64) {
	var before, after runtime.MemStats
	runtime.ReadMemStats(&before)
	for range 2000 {
		sink = make([]byte, 100<<10) // about 200 MB of garbage in total
	}
	runtime.ReadMemStats(&after)
	return after.NumGC - before.NumGC, after.HeapSys >> 20
}

func main() {
	debug.SetGCPercent(-1) // GOGC=off
	debug.SetMemoryLimit(50 << 20)
	cycles, heap := allocate()
	fmt.Println("limit 50 MB: collected:", cycles > 0, "heap under 100 MB:", heap < 100)

	debug.SetMemoryLimit(math.MaxInt64) // no limit
	runtime.GC()
	cycles, heap = allocate()
	fmt.Println("no limit:    collected:", cycles > 0, "heap over 150 MB:", heap > 150)
}
```

```text
limit 50 MB: collected: true heap under 100 MB: true
no limit:    collected: false heap over 150 MB: true
```

Предел мягкий: он считает всю память рантайма, и чтобы не уйти в бесконечную сборку, GC ограничивает себя примерно половиной процессорного времени — предел может быть превышен. В контейнере оставляйте запас 5–10%. Не задавайте его для программ, чьё окружение вы не контролируете (CLI, настольные приложения), и не пытайтесь им спасти программу, которой памяти не хватает по-настоящему.

## Удержание памяти

```go
package main

import (
	"bytes"
	"fmt"
	"runtime"
)

var kept []byte

func heapMB() uint64 {
	runtime.GC()
	var m runtime.MemStats
	runtime.ReadMemStats(&m)
	return m.HeapAlloc >> 20
}

func main() {
	big := make([]byte, 50<<20)
	kept = big[:10] // ten bytes keep all 50 MB alive
	big = nil
	fmt.Println("subslice:", heapMB(), "MB")

	kept = bytes.Clone(kept)
	fmt.Println("clone:   ", heapMB(), "MB")
}
```

```text
subslice: 50 MB
clone:    0 MB
```

Очищенная карта не отдаёт память своих таблиц:

```go
package main

import (
	"fmt"
	"runtime"
)

func heapMB() uint64 {
	runtime.GC()
	var m runtime.MemStats
	runtime.ReadMemStats(&m)
	return m.HeapAlloc >> 20
}

func main() {
	m := map[int][64]byte{}
	for i := range 500_000 {
		m[i] = [64]byte{}
	}
	fmt.Println("full:   ", heapMB(), "MB")

	clear(m)
	fmt.Println("cleared:", heapMB(), "MB")
	runtime.KeepAlive(m) // otherwise m is already dead and gets collected

	m = nil
	fmt.Println("nil:    ", heapMB(), "MB", len(m))
}
```

```text
full:    80 MB
cleared: 80 MB
nil:     0 MB 0
```

Другие частые причины роста: заблокированные горутины, бесконечно растущие кэши, незакрытые тела ответов, подсрез строки от большого текста (`strings.Clone` разрывает связь).

## sync.Pool

```go
package main

import (
	"bytes"
	"fmt"
	"sync"
)

var pool = sync.Pool{New: func() any { return new(bytes.Buffer) }}

func render(name string) string {
	b := pool.Get().(*bytes.Buffer)
	defer pool.Put(b)
	b.Reset() // a pooled object still holds the old data
	b.WriteString("hello, ")
	b.WriteString(name)
	return b.String() // copies, so reusing the buffer is safe
}

func main() {
	a := render("Ann")
	b := render("Bob")
	fmt.Println(a, "|", b)
}
```

```text
hello, Ann | hello, Bob
```

Пул переиспользует временные объекты между сборками. Сборщик может опустошить его в любой момент, поэтому это не кэш и не пул соединений. Класть лучше указатели.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Срезы, отображения, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [Память и GC в .NET](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Ресурсы и пробы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [A Guide to the Go Garbage Collector](https://go.dev/doc/gc-guide)
- [Green Tea GC](https://go.dev/blog/greenteagc)
- [runtime: environment variables](https://pkg.go.dev/runtime#hdr-Environment_Variables)
- [runtime/debug](https://pkg.go.dev/runtime/debug#SetMemoryLimit)
- [weak](https://pkg.go.dev/weak)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
