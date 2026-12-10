---
title: "15 · Память и сборщик мусора"
lang: ru
track: golang
kind: module
doc: overview
slug: 15-memory-and-gc
part: 3
levels: [1, 2, 3, 4]
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 15 · Память и сборщик мусора

🌐 **Русский** · [English](overview.en.md)

> Память в Go освобождает сборщик мусора, но число аллокаций зависит от вашего кода: где значение живёт — на стеке или в куче — решает компилятор.

## Коротко

Escape analysis, число аллокаций, действие `GOGC` и `GOMEMLIMIT`, удержание памяти и слабые ссылки проверены запуском на Go 1.27.

## Ключевые идеи

- Стек дёшев, куча стоит работы сборщику.
- `-gcflags=-m` показывает, что убежало в кучу.
- `GOGC` меняет процессорное время на память.
- `GOMEMLIMIT` — мягкий предел.
- Утечка — это лишняя живая ссылка.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Действие |
|---|---|
| Всё работает достаточно быстро | ничего не менять |
| Много времени в GC | профиль аллокаций, затем `GOGC` |
| Сервис в контейнере с лимитом памяти | `GOMEMLIMIT` чуть ниже лимита |
| Память растёт без конца | профиль кучи и горутин |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стек и куча, escape analysis, аллокации |
| [2. Продвинутая теория](advanced.ru.md) | GOGC, GOMEMLIMIT, утечки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 15-memory-and-gc level 5` |
| 6. Тесты | пока не создан — `/learn golang 15-memory-and-gc level 6` |

## Связанные материалы

- [02 · Срезы, отображения, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [Память и GC в .NET](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Ресурсы и пробы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Планировщик и модель памяти Go](../16-scheduler-and-memory-model/overview.ru.md)
- [Производительность и профилирование Go](../17-performance-and-profiling/overview.ru.md)
- [Умные указатели в Rust](../../../rust/modules/11-smart-pointers/overview.ru.md)
- Теория: [среда выполнения и сборка мусора](../../../compilers/modules/09-runtime-and-gc/overview.ru.md) — трёхцветная маркировка и барьеры
