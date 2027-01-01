---
title: "09 · Модель памяти и атомарные операции: экспертная теория"
lang: ru
track: go-concurrency
kind: module
doc: expert
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · Модель памяти и атомарные операции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Правила модели памяти

| Действие | Происходит раньше, чем |
|---|---|
| `go f()` | начало `f` |
| отправка в канал | завершение соответствующего получения |
| закрытие канала | получение, вернувшее признак закрытия |
| получение из канала **без буфера** | завершение отправки |
| k-е получение из канала с буфером C | завершение (k+C)-й отправки |
| `Unlock` | последующий `Lock` |
| завершение `f` в `once.Do(f)` | возврат любого `once.Do` |
| атомарная запись | атомарное чтение, увидевшее её |
| `wg.Done` | возврат `Wait`, который он разблокировал |
| завершение горутины | **ни с чем**: нужен канал или `WaitGroup` |

Правило о (k+C)-й отправке и делает канал с буфером семафором.

**Главная гарантия:** программа без гонок ведёт себя так, как будто все горутины выполняются по очереди на одном процессоре. Атомарные операции Go последовательно согласованы: все горутины видят их в одном общем порядке. Ослабленных вариантов, как в C++ или [Rust](../../../rust/overview.ru.md), нет.

## Что бывает при гонке

Поведение ограничено: чтение значения размером до машинного слова вернёт что-то действительно записанное, а не выдумку. Но значения из нескольких слов — интерфейсы, срезы, строки — могут оказаться собраны из двух записей: указатель от одной, длина от другой. Дальше — порча памяти. Безобидных гонок нет.

## Структура без блокировок

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type node[T any] struct {
	value T
	next  *node[T]
}

// Stack is the Treiber stack.
type Stack[T any] struct{ head atomic.Pointer[node[T]] }

func (s *Stack[T]) Push(value T) {
	n := &node[T]{value: value} // always a new node
	for {
		n.next = s.head.Load()
		if s.head.CompareAndSwap(n.next, n) {
			return
		}
	}
}

func (s *Stack[T]) Pop() (T, bool) {
	for {
		top := s.head.Load()
		if top == nil {
			var zero T
			return zero, false
		}
		if s.head.CompareAndSwap(top, top.next) {
			return top.value, true
		}
	}
}

func main() {
	var stack Stack[int]
	var wg sync.WaitGroup
	for i := range 1000 {
		wg.Go(func() { stack.Push(i) })
	}
	wg.Wait()
	var sum, count atomic.Int64
	for range 8 {
		wg.Go(func() {
			for value, ok := stack.Pop(); ok; value, ok = stack.Pop() {
				sum.Add(int64(value))
				count.Add(1)
			}
		})
	}
	wg.Wait()
	fmt.Println(count.Load(), sum.Load())
}
```

```text
1000 499500
```

Стек Трайбера: вершина меняется обменом. В языках с ручным освобождением памяти здесь подстерегает **проблема ABA**: вершина та же по адресу, но узел уже другой. В Go узел не освободят, пока на него есть ссылка, и каждый раз создаётся новый — поэтому код верен.

На практике такой стек редко обгоняет срез с мьютексом: каждый `Push` выделяет память, а все горутины бьются за одну вершину. «Без блокировок» — гарантия продвижения, а не скорости.

## Справочник sync/atomic

| Тип | Методы |
|---|---|
| `Int32`, `Int64`, `Uint32`, `Uint64`, `Uintptr` | `Load`, `Store`, `Add`, `Swap`, `CompareAndSwap`, `And`, `Or` |
| `Bool` | `Load`, `Store`, `Swap`, `CompareAndSwap` |
| `Pointer[T]` | `Load`, `Store`, `Swap`, `CompareAndSwap` |
| `Value` | любой тип, но всегда один и тот же |

## Подвохи

```go
package main

import (
	"fmt"
	"sync/atomic"
	"unsafe"
)

type Limits struct {
	on    atomic.Bool
	total atomic.Int64
}

func main() {
	var n atomic.Int64
	n.Store(5)
	n.Store(n.Load() + 1) // two atomic steps, not one
	fmt.Println(n.Load(), "swap returns the old value:", n.Swap(0))

	var flags atomic.Uint32
	old := flags.Or(0b100)
	fmt.Printf("%b -> %b\n", old, flags.Load())

	var v atomic.Value
	v.Store("text")
	func() {
		defer func() { fmt.Println(recover()) }()
		v.Store(42)
	}()
	fmt.Println("the field is aligned to", unsafe.Offsetof(Limits{}.total))
}
```

```text
6 swap returns the old value: 6
0 -> 100
sync/atomic: store of inconsistently typed value into Value
the field is aligned to 8
```

- `atomic.Value` паникует при смене типа; `Pointer[T]` проверяется при компиляции.
- `atomic.Int64` сам выровнен на 8 байт и на 32-битных системах; обычный `int64` с функциями `atomic.AddInt64` — нет.
- Атомарные типы нельзя копировать: `go vet` предупредит.
- Дробных атомарных чисел нет: `math.Float64bits` и `Uint64` с циклом обмена.

## Вопросы с собеседований

<details>
<summary>Что такое «происходит раньше»?</summary>


Частичный порядок действий: если запись раньше чтения и между ними нет другой записи, чтение обязано её увидеть.


</details>

<details>
<summary>Безопасно ли читать `int`, пока его пишут?</summary>


Нет. Это гонка: компилятор может не перечитывать значение.


</details>

<details>
<summary>Видна ли после `wg.Wait()` запись, сделанная горутиной?</summary>


Да: `Done` раньше возврата `Wait`.


</details>

<details>
<summary>Когда атомарная операция хуже мьютекса?</summary>


Когда значений несколько или решение сложное; и при сильном соперничестве с долгим циклом.


</details>

<details>
<summary>Что такое ABA и почему в Go она редка?</summary>


Значение вернулось к прежнему, и обмен ошибочно удался. Сборщик мусора не переиспользует адрес живого узла. С числами и собственным пулом узлов проблема возможна.


</details>

<details>
<summary>Почему двойная проверка с обычным флагом неверна?</summary>


Флаг может стать виден раньше данных. Нужен атомарный флаг или `sync.Once`.


</details>

<details>
<summary>Чем снимок через `atomic.Pointer` лучше `RWMutex`?</summary>


Читатели ничего не пишут в общую память и не ждут писателя.


</details>

<details>
<summary>Гарантирует ли завершение горутины видимость её записей?</summary>


Нет, нужна синхронизация.


</details>

<details>
<summary>Есть ли в Go ослабленный порядок?</summary>


Нет, все атомарные операции последовательно согласованы.


</details>

<details>
<summary>Как доказать верность кода без блокировок?</summary>


Найти для каждого чтения цепочку «происходит раньше», проверить под `-race` и нагрузкой. Если цепочки нет — взять мьютекс.


</details>

## Чек-лист code review

- Для каждого общего чтения названа синхронизация.
- Используются типы `atomic.Int64`, а не функции над `int64`.
- Опубликованный объект не меняется.
- Связанные поля не разнесены по двум атомарным.
- Нет ожидания в цикле.
- Свой алгоритм без блокировок оправдан измерением.

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [Go: планировщик и модель памяти](../../../golang/modules/16-scheduler-and-memory-model/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [The Go Memory Model](https://go.dev/ref/mem)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [Updating the Go Memory Model](https://research.swtch.com/gomm)
