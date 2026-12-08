---
title: "07 · Тестирование: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 07-testing
part: 1
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 07 · Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Бенчмарки

`join_test.go`:

```go
package learn

import (
	"slices"
	"testing"
)

var parts = slices.Repeat([]string{"go"}, 200)

func BenchmarkConcat(b *testing.B) {
	for b.Loop() {
		Concat(parts)
	}
}

func BenchmarkBuild(b *testing.B) {
	for b.Loop() {
		Build(parts)
	}
}
```

```console
$ go test -run=NONE -bench=. -benchmem
goos: windows
goarch: amd64
pkg: learn
BenchmarkConcat-12          104490         11567 ns/op       42160 B/op         199 allocs/op
BenchmarkBuild-12          1452283           812.1 ns/op        1016 B/op           7 allocs/op
PASS
ok      learn    2.852s
```

Цикл `for b.Loop()` сам подбирает число итераций и не даёт компилятору выбросить измеряемый код. Числа зависят от машины: сравнивайте несколько запусков (`-count=10`) утилитой `benchstat`.

> ⚠️ Проверить: 

## Fuzzing

`reverse.go`:

```go
package learn

// Reverse is wrong for non-ASCII text: it reverses bytes.
func Reverse(s string) string {
	b := []byte(s)
	for i, j := 0, len(b)-1; i < j; i, j = i+1, j-1 {
		b[i], b[j] = b[j], b[i]
	}
	return string(b)
}
```

`reverse_test.go`:

```go
package learn

import (
	"testing"
	"unicode/utf8"
)

func FuzzReverse(f *testing.F) {
	f.Add("hello") // seed corpus
	f.Fuzz(func(t *testing.T, s string) {
		r := Reverse(s)
		if back := Reverse(r); back != s {
			t.Errorf("double reverse of %q gave %q", s, back)
		}
		if utf8.ValidString(s) && !utf8.ValidString(r) {
			t.Errorf("reverse of %q is not valid UTF-8: %q", s, r)
		}
	})
}
```

```console
$ go test -run=NONE -fuzz=FuzzReverse -fuzztime=20s
fuzz: elapsed: 0s, gathering baseline coverage: 0/1 completed
fuzz: elapsed: 0s, gathering baseline coverage: 1/1 completed, now fuzzing with 12 workers
fuzz: elapsed: 0s, execs: 1900 (7919/sec), new interesting: 10 (total: 11)
--- FAIL: FuzzReverse (0.24s)
    --- FAIL: FuzzReverse (0.00s)
        reverse_test.go:16: reverse of "\u05cc0" is not valid UTF-8: "0\x8c\xd7"
    
    Failing input written to testdata\fuzz\FuzzReverse\2ea6155ad3e1bb7f
    To re-run:
    go test -run=FuzzReverse/2ea6155ad3e1bb7f
FAIL
exit status 1
FAIL    learn    0.834s
```

Найденный вход сохраняется в `testdata/fuzz/` и дальше проверяется обычным `go test` как регрессионный. Сообщение и вход при повторном запуске могут быть другими.

## Покрытие

`p_test.go`:

```go
package learn

import "testing"

func TestPositive(t *testing.T) {
	if got, _ := Discount(200, 10); got != 180 {
		t.Fatal(got)
	}
}
```

```console
$ go test -count=1 -cover
PASS
coverage: 66.7% of statements
ok      learn    0.539s
```

Подробный отчёт: `go test -coverprofile=coverage.out`, затем `go tool cover -html=coverage.out`. Процент показывает, что выполнялось, а не что проверено.

## Время и synctest

`wait.go`:

```go
package learn

import (
	"context"
	"time"
)

// Fetch gives up after one minute.
func Fetch(ctx context.Context, slow <-chan string) (string, error) {
	ctx, cancel := context.WithTimeout(ctx, time.Minute)
	defer cancel()
	select {
	case v := <-slow:
		return v, nil
	case <-ctx.Done():
		return "", ctx.Err()
	}
}
```

`wait_test.go`:

```go
package learn

import (
	"context"
	"errors"
	"testing"
	"testing/synctest"
	"time"
)

func TestFetchTimesOut(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		start := time.Now()
		_, err := Fetch(context.Background(), make(chan string))
		if !errors.Is(err, context.DeadlineExceeded) {
			t.Fatal(err)
		}
		t.Log("fake time passed:", time.Since(start))
	})
}
```

```console
$ go test -count=1 -v
=== RUN   TestFetchTimesOut
    wait_test.go:18: fake time passed: 1m0s
--- PASS: TestFetchTimesOut (0.00s)
PASS
ok      learn    0.418s
```

Внутри `synctest.Test` время виртуальное и сдвигается, когда все горутины «пузыря» заблокированы: минутный таймаут проходит мгновенно и точно. `synctest.Wait` ждёт, пока остальные горутины не заблокируются.

## HTTP-обработчики

`api_test.go`:

```go
package learn

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"testing"
)

func hello(w http.ResponseWriter, r *http.Request) {
	fmt.Fprintf(w, "hello, %s", r.URL.Query().Get("name"))
}

func TestHandlerDirectly(t *testing.T) {
	rec := httptest.NewRecorder()
	hello(rec, httptest.NewRequest("GET", "/?name=Ann", nil))
	t.Log(rec.Code, rec.Body.String())
}

func TestThroughNetwork(t *testing.T) {
	server := httptest.NewServer(http.HandlerFunc(hello))
	defer server.Close()
	res, err := http.Get(server.URL + "?name=Bob")
	if err != nil {
		t.Fatal(err)
	}
	defer res.Body.Close()
	body, _ := io.ReadAll(res.Body)
	t.Log(res.StatusCode, string(body))
}
```

```console
$ go test -count=1 -v
=== RUN   TestHandlerDirectly
    api_test.go:18: 200 hello, Ann
--- PASS: TestHandlerDirectly (0.00s)
=== RUN   TestThroughNetwork
    api_test.go:30: 200 hello, Bob
--- PASS: TestThroughNetwork (0.00s)
PASS
ok      learn    0.848s
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
