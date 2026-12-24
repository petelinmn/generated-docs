---
title: "08 · Дженерики и итераторы: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 08-generics-and-iterators
part: 2
tags: [golang, generics, type-parameters, iterators, constraints]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 08 · Дженерики и итераторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 07](../07-testing/basics.ru.md) тестировалась функция для целых чисел. Если нужна такая же логика для строк, раньше приходилось копировать код или принимать `any` и терять проверку типов. Модуль показывает обобщённый код (generics): функции и типы, которые работают с разными типами и проверяются компилятором. К концу модуля читатель умеет:

- писать функции и типы с параметрами типа `[T any]`;
- ограничивать параметры типа: `comparable`, `cmp.Ordered`, собственные ограничения с `~`;
- описывать обобщённые структуры (`Set[T]`);
- писать и использовать итераторы `iter.Seq` в цикле `for range`.

## Модель: шаблон с пропуском

**Параметр типа (type parameter)** — пропуск в шаблоне функции: `func Map[T, U any](in []T, f func(T) U) []U`. При вызове компилятор подставляет типы (обычно выводит сам: `Map([]int{1}, strconv.Itoa)`) и проверяет, что код корректен для них. Аналогия: форма для выпечки: одна форма, разная начинка. **Ограничение (constraint)** — интерфейс, который описывает, какие типы допустимы и какие операции с ними можно делать: `any` разрешает всё, но только присваивание; `comparable` добавляет `==`; `cmp.Ordered` — сравнение `<`. **Итератор** — функция-последовательность, по которой ходит `for range`.

```mermaid
flowchart LR
  G["func Map[T, U any]"] -->|"T=int, U=string"| I1["Map[int,string]"]
  G -->|"T=string, U=int"| I2["Map[string,int]"]
  C["constraint: cmp.Ordered"] -->|"checks at compile time"| G
```

## Параметры типа

Параметры типа пишут в квадратных скобках.

```go
package main

import (
	"fmt"
	"strconv"
)

func Map[T, U any](in []T, f func(T) U) []U {
	out := make([]U, 0, len(in))
	for _, v := range in {
		out = append(out, f(v))
	}
	return out
}

type Number interface {
	~int | ~int64 | ~float64 // ~ includes types defined on top of these
}

func Sum[T Number](values ...T) (total T) {
	for _, v := range values {
		total += v
	}
	return
}

type Cents int

func main() {
	fmt.Println(Map([]int{1, 2, 3}, strconv.Itoa))
	fmt.Println(Sum(1, 2, 3), Sum(1.5, 2), Sum[Cents](10, 20))
}
```

```text
[1 2 3]
6 3.5 30
```

## Ограничения

Ограничение — это интерфейс. `any` разрешает только то, что можно делать с любым значением; `comparable` добавляет `==`, `cmp.Ordered` — `<`.

```go
package main

import (
	"cmp"
	"fmt"
)

func Index[T comparable](s []T, target T) int { // comparable allows ==
	for i, v := range s {
		if v == target {
			return i
		}
	}
	return -1
}

func Largest[T cmp.Ordered](s []T) (best T, ok bool) { // Ordered allows <
	for i, v := range s {
		if i == 0 || v > best {
			best = v
		}
	}
	return best, len(s) > 0
}

func main() {
	fmt.Println(Index([]string{"a", "b"}, "b"))
	fmt.Println(Largest([]string{"pear", "apple"}))
	fmt.Println(Largest([]float64{}))
}
```

```text
1
pear true
0 false
```

```go
package main

import "fmt"

func Add[T any](a, b T) T { return a + b }

func main() {
	fmt.Println(Add(1, 2))
}
```

```text
.\main.go:5:36: invalid operation: operator + not defined on a (variable of type T constrained by any)
```

## Обобщённые типы

```go
package main

import "fmt"

type Set[T comparable] struct{ items map[T]struct{} }

func NewSet[T comparable](values ...T) *Set[T] {
	s := &Set[T]{items: map[T]struct{}{}}
	for _, v := range values {
		s.Add(v)
	}
	return s
}

func (s *Set[T]) Add(v T)           { s.items[v] = struct{}{} }
func (s *Set[T]) Contains(v T) bool { _, ok := s.items[v]; return ok }
func (s *Set[T]) Len() int          { return len(s.items) }

func main() {
	s := NewSet("a", "b", "a")
	fmt.Println(s.Len(), s.Contains("a"), s.Contains("z"))
}
```

```text
2 true false
```

## Сценарий: итераторы `iter.Seq`

Начиная с Go 1.23 `for range` умеет работать с функциями. Итератор — функция, которая вызывает переданную ей `yield` для каждого элемента. Тип `iter.Seq[T]` — это `func(yield func(T) bool)`. Программа строит ленивый конвейер из генератора и обобщённого фильтра.

```go
package main

import (
	"fmt"
	"iter"
	"slices"
)

// Count yields 0..n-1 and stops as soon as the consumer breaks out.
func Count(n int) iter.Seq[int] {
	return func(yield func(int) bool) {
		for i := 0; i < n; i++ {
			fmt.Println("  produce", i)
			if !yield(i) {
				return
			}
		}
	}
}

// Filter is generic over the element type.
func Filter[T any](seq iter.Seq[T], keep func(T) bool) iter.Seq[T] {
	return func(yield func(T) bool) {
		for v := range seq {
			if keep(v) && !yield(v) {
				return
			}
		}
	}
}

func main() {
	even := func(n int) bool { return n%2 == 0 }

	for v := range Filter(Count(10), even) {
		fmt.Println("got", v)
		if v >= 2 {
			break // the producer stops too
		}
	}

	fmt.Println(slices.Collect(Filter(Count(5), even)))
}
```

```text
  produce 0
got 0
  produce 1
  produce 2
got 2
  produce 0
  produce 1
  produce 2
  produce 3
  produce 4
[0 2 4]
```

### Разбор

- Элементы производятся по требованию: строка `produce` печатается только перед тем, как значение нужно потребителю. Когда цикл вышел по `break`, `yield` вернул `false`, и генератор остановился на `produce 2`: оставшиеся семь значений не создавались.
- `Filter` обобщён по типу элемента: один код работает для `iter.Seq[int]`, `iter.Seq[string]` и любого другого типа.
- `slices.Collect` собирает последовательность в срез; `maps.Keys`, `slices.Values` и подобные функции стандартной библиотеки тоже возвращают итераторы.
- Если `yield` вернул `false`, итератор обязан вернуться: иначе при следующем вызове `yield` произойдёт паника.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| одна и та же логика для разных типов (`Map`, `Filter`, `Set`) | обобщённая функция или тип | копирование кода |
| контейнер с проверкой типов | `Set[T]`, `Stack[T]` | `[]any` и приведения |
| нужен разный код для каждого типа | интерфейс или `switch` по типу | обобщения (одна реализация для всех) |
| последовательность без хранения всех элементов | `iter.Seq` | возврат среза с миллионом значений |
| маленькая функция в одном месте | обычная функция | обобщение «на вырост» |

Сравнение с аналогами: Обобщения Go проще, чем в [C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md): нет вариантности и ограничений по конструкторам, зато ограничения задаются интерфейсами с объединением типов. Итераторы `iter.Seq` аналогичны генераторам [Python](../../../python/modules/07-iterators-and-generators/overview.ru.md) и LINQ из [C#](../../../csharp/modules/07-linq/overview.ru.md), но реализованы функцией, а не специальным типом. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему `Add[T any](a, b T) T { return a + b }` не компилируется и как исправить?
2. Что вернёт `Largest([]float64{})` и почему?
3. Что произойдёт, если итератор продолжит вызывать `yield` после того, как тот вернул `false`?

<details>
<summary>Ответы</summary>

1. Ограничение `any` не гарантирует оператор `+`: сообщение `operator + not defined on a (variable of type T constrained by any)`. Нужно ограничение вроде `Number` с `~int | ~float64` или `cmp.Ordered` (подходит и для строк).
2. `0 false`: для пустого среза возвращаются нулевое значение типа и признак `false`.
3. Паника времени выполнения: цикл уже вышел, и вызывать `yield` нельзя; итератор обязан вернуться, когда `yield` вернул `false`.

</details>

## Итоги

- Параметры типа записывают в квадратных скобках; компилятор обычно выводит их из аргументов.
- Ограничение — интерфейс: `any`, `comparable`, `cmp.Ordered` или своё с объединением (`~int | ~float64`); `~` включает типы, определённые на основе базового.
- Обобщённые типы (`Set[T]`) объявляются с параметром типа, и методы повторяют его.
- Итератор `iter.Seq[T]` — функция, вызывающая `yield` для каждого элемента; цикл `for range` умеет его обходить.
- Итераторы ленивы: после `break` производитель останавливается, а `slices.Collect` собирает результат в срез.

**Дальше:** как выполнять код параллельно — горутины и каналы — в [модуле 09](../09-goroutines-and-channels/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Коллекции и дженерики в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Итераторы и генераторы в Python](../../../python/modules/07-iterators-and-generators/overview.ru.md)
- [LINQ](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [Type parameters](https://go.dev/ref/spec#Type_parameter_declarations)
- [Generics tutorial](https://go.dev/doc/tutorial/generics)
- [When to use generics](https://go.dev/blog/when-generics)
- [iter package](https://pkg.go.dev/iter)
- [Range over function types](https://go.dev/blog/range-functions)
- [cmp package](https://pkg.go.dev/cmp)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
