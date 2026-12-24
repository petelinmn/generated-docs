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
updated: 2026-12-24
---

# 17 · Производительность и профилирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 15](../15-memory-and-gc/basics.ru.md) выделения считались вручную, а в [модуле 07](../07-testing/basics.ru.md) бенчмарк лишь упоминался. Теперь цель — найти, что именно замедляет программу, не гадая. Модуль показывает рабочий цикл оптимизации: измерить, посмотреть профиль, исправить, измерить снова. К концу модуля читатель умеет:

- писать бенчмарки с `b.Loop()` и читать `ns/op`, `B/op`, `allocs/op`;
- сравнивать результаты разных размеров входных данных;
- снимать профиль процессора через `pprof` и читать `flat` и `cum`;
- проверять исправление повторным бенчмарком.

## Модель: врач, а не гадалка

**Профилирование (profiling)** — измерение того, где программа тратит время или память. Аналогия: прежде чем лечить, врач делает анализы, а не гадает. **Бенчмарк** отвечает «сколько стоит эта операция», а **профиль** — «где внутри неё уходит время». **Профилировщик CPU (`pprof`)** несколько раз в секунду запоминает стек вызовов; места, в которых он чаще всего попадается, и есть горячие. В отчёте `flat` — время в самой функции, `cum` — вместе с вызываемыми. Правило: оптимизируют то, что показал профиль, и сразу проверяют бенчмарком.

```mermaid
flowchart LR
  B["benchmark: ns/op, allocs/op"] --> P["CPU profile: where is the time?"]
  P --> F["fix the hot spot"]
  F --> B2["benchmark again: faster?"]
  B2 -->|"no"| P
```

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

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сравнить два варианта функции | бенчмарк `b.Loop()` и `-benchmem` | замер времени вручную |
| понять, где тормозит работающая программа | CPU-профиль `pprof` | оптимизация наугад |
| выделяется слишком много памяти | профиль памяти `-memprofile` | только `allocs/op` |
| убедиться, что разница не шум | `-count=10` и `benchstat` | один запуск |
| спорное ускорение усложняет код | оставить простой код | оптимизация без измерения |

Сравнение с аналогами: Встроенные `testing` и `pprof` заменяют сторонние профилировщики из [C#](../../../csharp/modules/19-performance/overview.ru.md) и [Python](../../../python/modules/18-performance/overview.ru.md): ничего устанавливать не нужно, профиль снимается из теста или кода. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему сравнение `strings.Builder` и `+=` нужно проводить для нескольких размеров, а не одного?
2. Чем `flat` отличается от `cum` в отчёте `pprof -top`?
3. Как получить CPU-профиль бенчмарка?

<details>
<summary>Ответы</summary>

1. Выигрыш `Builder` растёт с размером: при `n=10` разница в 2,4 раза по времени, при `n=1000` — в 16 раз (181 против 74 нс и 326 против 21 мкс); одним размером это не показать, и на малых входах выигрыш может не стоить усложнения.
2. `flat` — время в самой функции, `cum` — время вместе со всеми вызванными функциями; поэтому `main.main` имеет большой `cum` и нулевой `flat`, а причину ищут по строкам с большим `flat` или по ветке `cum`.
3. `go test -run '^$' -bench . -cpuprofile cpu.out`: тест создаёт файл `cpu.out` и оставляет исполняемый файл теста, который передают в `go tool pprof -top <файл-теста> cpu.out`.

</details>

## Итоги

- Бенчмарк `b.Loop()` сам выбирает число повторений; читают `ns/op`, `B/op`, `allocs/op` на нескольких размерах входа.
- Один запуск шумит: для сравнения «до и после» запускают много раз (`-count=10`) и обрабатывают `benchstat`.
- `pprof` показывает горячие места: `flat` — сама функция, `cum` — с вызываемыми.
- Типичная находка — лишняя работа в цикле (здесь `regexp.MustCompile` на каждой итерации): вынос за цикл ускорил операцию в 36 раз (2991 против 83 нс).
- Цикл оптимизации: измерить, профилировать, исправить, измерить снова.

**Дальше:** как заглянуть под капот: рефлексия, пакет `unsafe` и кодогенерация — в [модуле 18](../18-reflection-unsafe-and-codegen/basics.ru.md).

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
