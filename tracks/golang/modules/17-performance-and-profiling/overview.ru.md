---
title: "17 · Производительность и профилирование"
lang: ru
track: golang
kind: module
doc: overview
slug: 17-performance-and-profiling
part: 3
levels: [1, 2, 3, 4]
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 17 · Производительность и профилирование

🌐 **Русский** · [English](overview.en.md)

> Сначала измеряют, потом меняют. В Go всё нужное встроено: бенчмарки в `go test`, профили `pprof`, трассировка выполнения и оптимизация по профилю.

## Коротко

Бенчмарки, CPU-профиль и профиль кучи получены запуском на Go 1.27 (windows/amd64, 12 потоков). Числа на другой машине будут другими.

## Ключевые идеи

- Бенчмарк отвечает «насколько быстро», профиль — «где».
- Смотрят и время, и аллокации.
- Сначала алгоритм, потом микрооптимизации.
- Профиль снимают под реалистичной нагрузкой.
- После изменения измеряют снова.

## Минимальный пример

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

## Когда использовать и когда нет

| Вопрос | Инструмент |
|---|---|
| Какой вариант быстрее? | бенчмарк, `benchstat` |
| Куда уходит процессор? | CPU-профиль |
| Что занимает или выделяет память? | профиль кучи |
| Почему задержки при простаивающем CPU? | трассировка, профили блокировок |
| Ускорить без изменения кода? | PGO |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | измерения и бенчмарки, pprof |
| [2. Продвинутая теория](advanced.ru.md) | профили в сервисе, trace, PGO |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 17-performance-and-profiling level 5` |
| 6. Тесты | пока не создан — `/learn golang 17-performance-and-profiling level 6` |

## Связанные материалы

- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [15 · Память и сборщик мусора](../../modules/15-memory-and-gc/overview.ru.md)
- [16 · Планировщик и модель памяти](../../modules/16-scheduler-and-memory-model/overview.ru.md)
- [Производительность в .NET](../../../csharp/modules/19-performance/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Производительность и память в Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [11 · Производительность и отказоустойчивость (Kubernetes operators)](../../../kubernetes-operators/modules/11-performance-and-ha/overview.ru.md)
- [11 · Производительность (Go concurrency)](../../../go-concurrency/modules/11-performance/overview.ru.md)
