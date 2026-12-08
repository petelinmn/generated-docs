---
title: "15 · Память и сборщик мусора: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 15-memory-and-gc
part: 3
tags: [golang, memory, garbage-collector, escape-analysis, allocation]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 15 · Память и сборщик мусора: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Как работает сборщик

- Трассирующий, конкурентный mark-sweep; без поколений и без перемещения объектов в куче.
- Работает параллельно с программой; остановки мира (stop-the-world) — короткие, в начале и конце разметки.
- Барьер записи сохраняет корректность, пока программа меняет указатели во время разметки.
- Быстро аллоцирующая горутина помогает размечать (mark assist) — это видно как задержка.
- Объекты без указателей не сканируются.
- С Go 1.26 по умолчанию включён сборщик Green Tea: он сканирует память страницами, а не по объекту; по оценке авторов, затраты CPU на GC в их тестах снизились на 10–40%. Отключить: `GOEXPERIMENT=nogreenteagc` при сборке.

Строка трассировки `GODEBUG=gctrace=1`:

`main.go`:

```go
package main

import (
	"runtime"
	"time"
)

func main() {
	runtime.GC()
	time.Sleep(100 * time.Millisecond) // let the trace line be printed
}
```

```console
$ go run .
gc 1 @0.000s 12%: 0+0.50+0 ms clock, 0+0/1.5/0.50+0 ms cpu, 0->0->0 MB, 4 MB goal, 0 MB stacks, 0 MB globals, 12 P (forced)
```

В ней номер цикла, время от старта, доля CPU на GC, длительности фаз, размер кучи до, после и живой части, цель и число процессоров.

## Распределитель и стеки

- Мелкие объекты округляются до классов размеров; у каждого процессора (P) свой кэш, поэтому большинство аллокаций не берёт общих блокировок. Крупные (больше 32 КиБ) выделяются прямо из кучи страницами.
- Go 1.27 добавил специализированные пути выделения для объектов меньше 80 байт.
- Стек горутины начинается с малого размера (минимум 2 КиБ) и растёт копированием в больший участок; указатели на стек при этом обновляются.
- Порядок полей влияет на размер структуры из-за выравнивания; указатели в начале сокращают объём сканирования.

> ⚠️ Проверить: 

## Слабые ссылки и очистка

```go
package main

import (
	"fmt"
	"runtime"
	"weak"
)

type Image struct{ data [1 << 20]byte }

func main() {
	img := new(Image)
	ref := weak.Make(img) // does not keep the object alive

	cleaned := make(chan string)
	runtime.AddCleanup(img, func(name string) { cleaned <- name }, "image released")

	img.data[0] = 1
	fmt.Println("alive:", ref.Value() != nil)

	img = nil
	runtime.GC()
	fmt.Println("alive:", ref.Value() != nil)
	fmt.Println(<-cleaned)
}
```

```text
alive: true
alive: false
image released
```

`weak.Pointer` — для кэшей и интернирования (`unique.Make` делает последнее готовым). `runtime.AddCleanup` заменяет `SetFinalizer`: не продлевает жизнь объекта. Ни то ни другое не гарантирует, когда освободится ресурс: файлы и соединения закрывают явно.

## Вопросы с собеседований

<details><summary>1. Что решает, где живёт значение?</summary>

Escape analysis компилятора.

→ [основы](basics.ru.md#стек-и-куча)

</details>

<details><summary>2. Всегда ли `new` — это куча?</summary>

Нет.

→ [основы](basics.ru.md#стек-и-куча)

</details>

<details><summary>3. Как уменьшить аллокации при `append`?</summary>

Задать ёмкость через `make`.

→ [основы](basics.ru.md#подсчёт-аллокаций)

</details>

<details><summary>4. Что даёт больший `GOGC`?</summary>

Реже сборка, больше память.

→ [продвинутая](advanced.ru.md#gogc)

</details>

<details><summary>5. Жёсткий ли `GOMEMLIMIT`?</summary>

Нет, мягкий.

→ [продвинутая](advanced.ru.md#gomemlimit)

</details>

<details><summary>6. Почему мал подсрез держит много памяти?</summary>

Он ссылается на весь массив.

→ [продвинутая](advanced.ru.md#удержание-памяти)

</details>

<details><summary>7. Можно ли считать `sync.Pool` кэшем?</summary>

Нет, его опустошает GC.

→ [продвинутая](advanced.ru.md#syncpool)

</details>

<details><summary>8. Перемещает ли GC объекты в куче?</summary>

Нет.

→ [эксперт](expert.ru.md#как-работает-сборщик)

</details>

<details><summary>9. Как растёт стек горутины?</summary>

Копированием в больший участок.

→ [эксперт](expert.ru.md#распределитель-и-стеки)

</details>

<details><summary>10. Когда выполнится очистка `AddCleanup`?</summary>

Неизвестно; после того как объект станет недостижим, если выполнится вовсе.

→ [эксперт](expert.ru.md#слабые-ссылки-и-очистка)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
