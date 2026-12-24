---
title: "15 · Память и сборщик мусора: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 15 · Память и сборщик мусора: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Сервис из [модуля 14](../14-logging-and-configuration/basics.ru.md) работает долго, и вопрос «куда уходит память» становится практическим. В Go память освобождает сборщик мусора, но то, сколько выделений программа делает, зависит от кода. Модуль объясняет, где живут значения, как считать выделения и как работает сборщик. К концу модуля читатель умеет:

- отличать стек от кучи и читать вывод `-gcflags=-m` (анализ побега);
- считать выделения через `testing.AllocsPerRun`;
- сокращать выделения: ёмкость заранее, `strings.Builder`, меньше значений в `any`;
- настраивать `GOGC` и `GOMEMLIMIT` и понимать, почему удержанные ссылки текут.

## Модель: стол и склад

**Стек (stack)** — рабочий стол функции: значения кладутся при входе и исчезают при выходе, это дёшево и не нагружает сборщик. **Куча (heap)** — склад: значения живут, пока на них кто-то ссылается; освобождает их **сборщик мусора (garbage collector, GC)**, который периодически находит недостижимые объекты. Что куда положить, решает компилятор: **анализ побега (escape analysis)** проверяет, может ли значение пережить функцию; если может, оно «убегает» в кучу. `new` и `&` сами по себе кучу не означают. Чем меньше выделений в куче, тем реже работает сборщик.

```mermaid
flowchart LR
  F["function call"] -->|"value does not outlive it"| S["stack: freed on return"]
  F -->|"value escapes (returned pointer, any, closure)"| H["heap"]
  H -->|"unreachable"| GC["GC cycle frees it"]
  H -->|"still referenced"| L["stays: leak if forgotten"]
```

## Стек и куча

У каждой горутины свой стек: память на нём освобождается при возврате из функции и не нагружает сборщик. Значение попадает в кучу, если компилятор не может доказать, что оно не переживёт функцию. `new` и `&` сами по себе кучу не означают.

`main.go`:

```go
package main

import "fmt"

type Point struct{ X, Y int }

func byValue() Point { return Point{1, 2} }

func byPointer() *Point { return &Point{3, 4} }

func local() int {
	p := &Point{5, 6} // a pointer that never leaves the function
	return p.X
}

func main() {
	v := byValue()
	p := byPointer()
	fmt.Println(v.X, p.X, local())
}
```

```console
$ go build "-gcflags=-m -l" .
./main.go:9:34: &Point{...} escapes to heap
./main.go:12:7: &Point{...} does not escape
./main.go:19:13: ... argument does not escape
./main.go:19:15: v.X escapes to heap
./main.go:19:20: p.X escapes to heap
./main.go:19:29: local() escapes to heap
```

Флаг `-l` отключает встраивание функций, чтобы вывод был короче. `byPointer` убегает в кучу, `local` — нет. Аргументы `fmt.Println` тоже убегают: функция принимает `any`.

## Подсчёт аллокаций

```go
package main

import (
	"fmt"
	"slices"
	"strings"
	"testing"
)

var (
	sinkSlice []int
	sinkText  string
	sinkAny   any
)

func grow(n int, prealloc bool) {
	var s []int
	if prealloc {
		s = make([]int, 0, n)
	}
	for i := range n {
		s = append(s, i)
	}
	sinkSlice = s
}

func main() {
	allocs := func(name string, f func()) { fmt.Printf("%-16s %v\n", name, testing.AllocsPerRun(100, f)) }
	words := slices.Repeat([]string{"go"}, 100)
	n := 1000

	allocs("append", func() { grow(1000, false) })
	allocs("preallocated", func() { grow(1000, true) })
	allocs("s += w", func() {
		s := ""
		for _, w := range words {
			s += w
		}
		sinkText = s
	})
	allocs("strings.Builder", func() {
		var b strings.Builder
		b.Grow(200)
		for _, w := range words {
			b.WriteString(w)
		}
		sinkText = b.String()
	})
	allocs("int to any", func() { n++; sinkAny = n })
}
```

```text
append           12
preallocated     1
s += w           99
strings.Builder  1
int to any       1
```

Главные приёмы: заранее задавать ёмкость, собирать строки через `strings.Builder`, не плодить интерфейсные значения в горячих циклах. Оптимизируют то, что показал профиль, а не всё подряд.

## Сценарий: сборщик мусора и ссылки

Сборщик мусора освобождает только недостижимую память. Программа выделяет 50 МиБ, показывает рост кучи, сбрасывает единственную ссылку и проверяет, что память вернулась. Затем читает настройки `GOGC` и лимита памяти.

```go
package main

import (
	"fmt"
	"runtime"
	"runtime/debug"
)

func heapMB() uint64 {
	var m runtime.MemStats
	runtime.ReadMemStats(&m)
	return m.HeapAlloc >> 20
}

func main() {
	runtime.GC()
	before := heapMB()

	data := make([][]byte, 0, 50)
	for range 50 {
		data = append(data, make([]byte, 1<<20)) // 50 MiB in total
	}
	held := heapMB()
	fmt.Println("holding data: at least 50 MiB more:", held >= before+50)

	var stats debug.GCStats
	debug.ReadGCStats(&stats)
	gcBefore := stats.NumGC

	data = nil // drop the only reference
	runtime.GC()
	freed := heapMB()
	debug.ReadGCStats(&stats)
	fmt.Println("after dropping the reference: heap is small again:", freed < before+5)
	fmt.Println("a collection ran:", stats.NumGC > gcBefore)

	old := debug.SetGCPercent(50) // collect more often: a smaller heap, more CPU
	fmt.Println("default GOGC:", old)
	fmt.Println("memory limit unset:", debug.SetMemoryLimit(-1) > 1<<60)
	runtime.KeepAlive(data)
}
```

```text
holding data: at least 50 MiB more: true
after dropping the reference: heap is small again: true
a collection ran: true
default GOGC: 100
memory limit unset: true
```

### Разбор

- `HeapAlloc` — живая память кучи. Пока срез `data` ссылается на пятьдесят блоков по 1 МиБ, куча выросла минимум на 50 МиБ.
- После `data = nil` блоки недостижимы, и `runtime.GC()` освобождает их: куча вернулась к исходному размеру, а счётчик циклов `NumGC` вырос. Если оставить ссылку (например, в глобальной переменной или забытом кеше), память не вернётся: утечки в Go почти всегда — удержанные ссылки.
- `GOGC=100` по умолчанию: следующий цикл начинается, когда живая куча вырастет вдвое. `SetGCPercent(50)` собирает чаще и держит кучу меньше ценой процессорного времени.
- Мягкий лимит `GOMEMLIMIT` (`SetMemoryLimit`) заставляет собирать чаще при приближении к границе; по умолчанию он не задан. В контейнерах его выставляют чуть ниже лимита памяти контейнера.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| известный размер среза | `make([]T, 0, n)` | рост через `append` (несколько выделений) |
| сборка строки в цикле | `strings.Builder` с `Grow` | `s += x` (выделение на каждой итерации) |
| горячий цикл с `fmt` и `any` | конкретные типы, `strconv` | значения в `any` (выделение) |
| сервис в контейнере с лимитом памяти | `GOMEMLIMIT` чуть ниже лимита | нет настройки (OOM-kill) |
| искать, что течёт | профиль кучи ([модуль 17](../17-performance-and-profiling/basics.ru.md)) | догадки |

Сравнение с аналогами: В [C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md) разделение на типы-значения и ссылочные задаёт язык, а в Go решает компилятор по анализу побега. Сборщик Go не уплотняет кучу и рассчитан на низкие паузы, а не на максимальную пропускную способность. Лимиты контейнера и их связь с `GOMEMLIMIT` — в [Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Уходит ли в кучу `p := &Point{5, 6}`, если указатель не покидает функцию?
2. Почему после `data = nil` память вернулась только после `runtime.GC()`?
3. Что произойдёт с памятью, если срезы хранятся в глобальной карте и никогда не удаляются?

<details>
<summary>Ответы</summary>

1. Нет: компилятор показывает `does not escape` и размещает значение на стеке; `&` сам по себе не означает кучу (в разделе про стек и кучу).
2. Освобождение происходит при очередном цикле сборщика, а не в момент потери ссылки; `runtime.GC()` запускает цикл принудительно. В обычной работе цикл начнётся сам, когда куча вырастет по правилу `GOGC`.
3. Память растёт без предела: сборщик освобождает только недостижимое, а карта держит ссылки; утечка в Go — это удержанные ссылки, и ищется профилем кучи.

</details>

## Итоги

- Значения живут на стеке (дёшево, освобождается при выходе) или в куче (освобождает сборщик); решение принимает компилятор по анализу побега.
- `go build -gcflags=-m` показывает, что убегает в кучу; `new` и `&` сами по себе кучу не означают.
- Выделения считают `testing.AllocsPerRun`: ёмкость заранее и `strings.Builder` сокращают их с десятков до единиц.
- Сборщик освобождает только недостижимое: удержанные ссылки — основная причина утечек.
- `GOGC` задаёт частоту циклов, `GOMEMLIMIT` — мягкий предел памяти; оптимизируют то, что показал профиль.

**Дальше:** как планировщик Go раскладывает горутины по потокам и что гарантирует модель памяти — в [модуле 16](../16-scheduler-and-memory-model/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
