---
title: "07 · Тестирование: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 07-testing
part: 1
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 07 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Код из предыдущих модулей проверялся запуском и чтением вывода. Для программы, которая меняется, этого недостаточно: нужен повторяемый способ убедиться, что правки ничего не сломали. В [модуле 05](../05-errors/basics.ru.md) функции возвращали ошибки, а тесты как раз проверяют и результат, и ошибку. Модуль показывает встроенные средства Go: пакет `testing` и команду `go test`. К концу модуля читатель умеет:

- писать табличные тесты с подтестами и проверять ошибки через `errors.Is`;
- читать отчёт о падении и использовать `t.Helper`, `t.Error`, `t.Fatal`;
- готовить временные ресурсы через `t.TempDir`, `t.Setenv`, `t.Cleanup`;
- запускать подмножество тестов, смотреть покрытие и бенчмарки.

## Модель: контрольный список, который проверяется сам

**Тест** — функция, которая вызывает проверяемый код с известными входными данными и сравнивает результат с ожидаемым. Аналогия: контрольный список перед полётом, который выполняется одной командой, а не вручную. В Go тест — функция `TestXxx(t *testing.T)` в файле `*_test.go` рядом с кодом; никакого отдельного фреймворка не нужно. **Табличный тест (table test)** — один цикл по таблице случаев: добавление случая — одна строка. **Подтест (subtest)** — `t.Run(name, ...)`: имя подтеста можно выбрать флагом `-run`. **Бенчмарк** измеряет время и выделения памяти, **фаззинг** подбирает входные данные сам.

```mermaid
flowchart LR
  C["price.go"] --- T["price_test.go: TestXxx, BenchmarkXxx, FuzzXxx"]
  T -->|"go test"| R{"PASS / FAIL"}
  R -->|"-cover"| COV[coverage]
  R -->|"-bench"| B[ns/op, allocs/op]
  R -->|"-fuzz"| F[testdata/fuzz]
```

## Табличный тест

`price.go`:

```go
package learn

import "errors"

var ErrNegative = errors.New("negative amount")

// Discount returns the price after a percentage discount.
func Discount(cents, percent int) (int, error) {
	if cents < 0 {
		return 0, ErrNegative
	}
	return cents - cents*percent/100, nil
}
```

`price_test.go`:

```go
package learn

import (
	"errors"
	"testing"
)

func TestDiscount(t *testing.T) {
	tests := []struct {
		name    string
		cents   int
		percent int
		want    int
		wantErr error
	}{
		{name: "no discount", cents: 100, percent: 0, want: 100},
		{name: "half", cents: 100, percent: 50, want: 50},
		{name: "negative", cents: -1, wantErr: ErrNegative},
	}
	for _, tt := range tests {
		t.Run(tt.name, func(t *testing.T) {
			got, err := Discount(tt.cents, tt.percent)
			if !errors.Is(err, tt.wantErr) {
				t.Fatalf("error = %v, want %v", err, tt.wantErr)
			}
			if got != tt.want {
				t.Errorf("Discount(%d, %d) = %d, want %d", tt.cents, tt.percent, got, tt.want)
			}
		})
	}
}
```

```console
$ go test -count=1 -v
=== RUN   TestDiscount
=== RUN   TestDiscount/no_discount
=== RUN   TestDiscount/half
=== RUN   TestDiscount/negative
--- PASS: TestDiscount (0.00s)
    --- PASS: TestDiscount/no_discount (0.00s)
    --- PASS: TestDiscount/half (0.00s)
    --- PASS: TestDiscount/negative (0.00s)
PASS
ok      learn    0.423s
```

Тест лежит в том же пакете в файле `*_test.go`. Запустить часть: `go test -run 'TestDiscount/half'`.

## Провал и помощники

`over_test.go`:

```go
package learn

import "testing"

func assertPrice(t *testing.T, cents, percent, want int) {
	t.Helper() // report the caller's line, not this one
	got, err := Discount(cents, percent)
	if err != nil {
		t.Fatal(err)
	}
	if got != want {
		t.Errorf("Discount(%d, %d) = %d, want %d", cents, percent, got, want)
	}
}

func TestDiscountOverHundred(t *testing.T) {
	assertPrice(t, 100, 150, 0)
}
```

```console
$ go test -count=1
--- FAIL: TestDiscountOverHundred (0.00s)
    over_test.go:17: Discount(100, 150) = -50, want 0
FAIL
exit status 1
FAIL    learn    0.437s
```

Тест нашёл настоящую ошибку: скидка больше 100% даёт отрицательную цену. `t.Error` и `t.Errorf` помечают провал и продолжают, `t.Fatal` и `t.Fatalf` прекращают этот тест. Библиотеки утверждений необязательны.

## Подготовка и уборка

`store_test.go`:

```go
package learn

import (
	"os"
	"path/filepath"
	"testing"
)

func newStore(t *testing.T) string {
	t.Helper()
	dir := t.TempDir() // removed automatically
	path := filepath.Join(dir, "data.txt")
	if err := os.WriteFile(path, []byte("seed"), 0o600); err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() { t.Log("cleanup") })
	return path
}

func TestStore(t *testing.T) {
	t.Setenv("APP_MODE", "test") // restored after the test
	path := newStore(t)
	data, err := os.ReadFile(path)
	if err != nil {
		t.Fatal(err)
	}
	t.Log("read:", string(data), os.Getenv("APP_MODE"))
}
```

```console
$ go test -count=1 -v
=== RUN   TestStore
    store_test.go:27: read: seed test
    store_test.go:16: cleanup
--- PASS: TestStore (0.00s)
PASS
ok      learn    0.457s
```

## Сценарий: покрытие, бенчмарк и фаззинг

К функции `Discount` из этого модуля добавлен файл `price_test.go` с тремя видами проверок: обычный тест, бенчмарк (`b.Loop`, Go 1.24+) и фаззинг.

```go
package learn

import "testing"

func TestDiscountHalf(t *testing.T) {
	got, err := Discount(100, 50)
	if err != nil || got != 50 {
		t.Fatalf("got %d, %v", got, err)
	}
}

func BenchmarkDiscount(b *testing.B) {
	for b.Loop() {
		Discount(12345, 15)
	}
}

func FuzzDiscount(f *testing.F) {
	f.Add(100, 50)
	f.Fuzz(func(t *testing.T, cents, percent int) {
		got, err := Discount(cents, percent)
		if err == nil && percent >= 0 && percent <= 100 && cents >= 0 && (got < 0 || got > cents) {
			t.Fatalf("Discount(%d, %d) = %d", cents, percent, got)
		}
	})
}
```

Покрытие и кеш результатов:

```console
$ go test -count=1 -cover
PASS
coverage: 66.7% of statements
$ go test ./...
ok  	learn	2.373s
$ go test ./...
ok  	learn	(cached)
```

Бенчмарк и фаззинг (значения зависят от машины):

```console
$ go test -run '^$' -bench . -benchmem
BenchmarkDiscount-20    	1000000000	         0.8625 ns/op	       0 B/op	       0 allocs/op
$ go test -run '^$' -fuzz FuzzDiscount -fuzztime 3s
fuzz: elapsed: 3s, execs: 809839 (269866/sec), new interesting: 1 (total: 2)
PASS
```

### Разбор

- Покрытие 66,7% показывает, что не выполнена ветка `cents < 0`: тест `TestDiscountHalf` её не касается. Покрытие указывает на непроверенный код, но не доказывает, что проверенный код верен.
- Результат пакета кешируется, если запускать `go test ./...`: второй запуск выдал `(cached)`. Флаг `-count=1` отключает кеш; в режиме `go test` без аргументов кеш не работает.
- `b.Loop()` повторяет тело, пока не наберётся достаточно времени; `-benchmem` добавляет число байтов и выделений памяти на операцию (здесь 0). Флаг `-run '^$'` отключает обычные тесты.
- Фаззинг подбирает входные данные, сохраняя те, что расширяют покрытие (`new interesting`), и проверяет свойство: цена не отрицательна и не превышает исходную. Найденный сбой сохраняется в `testdata/fuzz` и повторяется как обычный тест.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| функция с несколькими входными и выходными случаями | табличный тест с подтестами | копия теста на каждый случай |
| общее состояние тестов (файлы, переменные окружения) | `t.TempDir`, `t.Setenv`, `t.Cleanup` | глобальные файлы и ручная очистка |
| сравнить два варианта по скорости | бенчмарк `b.Loop`, `-benchmem` | замер `time.Now()` в тесте |
| код принимает произвольные входные данные | фаззинг и свойства | примеры «на глаз» |
| взаимодействие с внешней системой (база, сеть) | интеграционный тест, пропускаемый без среды | юнит-тест с настоящей базой |

Сравнение с аналогами: Встроенный `testing` проще, чем xUnit в [C#](../../../csharp/modules/16-testing-unit/overview.ru.md) или pytest в [Python](../../../python/modules/12-testing-pytest/overview.ru.md): нет атрибутов и фикстур, есть обычные функции и `t.Cleanup`. Библиотеки проверок необязательны. Общая теория тестирования — в [треке testing](../../../testing/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Чем `t.Error` отличается от `t.Fatal`?
2. Почему второй запуск `go test ./...` показывает `(cached)`, а `go test -count=1 ./...` — нет?
3. Что покажет покрытие, если тест `negative` убрать из таблицы?

<details>
<summary>Ответы</summary>

1. `t.Error` отмечает тест упавшим и продолжает, `t.Fatal` останавливает текущий тест; `Fatal` нужен, когда дальше проверять нечего (например, не открылся файл).
2. Go кеширует результат пакета, если код и входные данные не изменились; `-count=1` требует выполнить тесты заново. В режиме `go test` без аргументов кеширования нет (проверено в сценарии).
3. Покрытие упадёт: ветка `cents < 0` и возврат `ErrNegative` перестанут выполняться (в сценарии без такого теста — 66,7%).

</details>

## Итоги

- Тест — функция `TestXxx(t *testing.T)` в файле `*_test.go`; запускает `go test`.
- Табличный тест с `t.Run` делает добавление случая одной строкой, а ошибки сравнивают через `errors.Is`.
- `t.Helper` относит сообщение к строке вызывающего; `t.Error` продолжает тест, `t.Fatal` останавливает.
- `t.TempDir`, `t.Setenv`, `t.Cleanup` создают и убирают ресурсы автоматически.
- `-run` выбирает тесты, `-cover` показывает покрытие, `-bench` и `-fuzz` запускают бенчмарки и фаззинг; результат кешируется в режиме списка пакетов.

**Дальше:** как писать обобщённый код — типовые параметры, ограничения и итераторы — в [модуле 08](../08-generics-and-iterators/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Ошибки](../../modules/05-errors/overview.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [Юнит-тесты в C#](../../../csharp/modules/16-testing-unit/overview.ru.md)
- [Тестирование с pytest](../../../python/modules/12-testing-pytest/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [testing package](https://pkg.go.dev/testing)
- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [Fuzzing](https://go.dev/doc/security/fuzz/)
- [Table-driven tests](https://go.dev/wiki/TableDrivenTests)
- [Coverage](https://go.dev/blog/cover)
- [testing.B.Loop](https://go.dev/blog/testing-b-loop)
- [httptest](https://pkg.go.dev/net/http/httptest)
- [go test flags](https://pkg.go.dev/cmd/go#hdr-Testing_flags)
