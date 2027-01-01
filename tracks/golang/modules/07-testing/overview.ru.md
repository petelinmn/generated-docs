---
title: "07 · Тестирование"
lang: ru
track: golang
kind: module
doc: overview
slug: 07-testing
part: 1
levels: [1, 2, 3, 4]
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 07 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Тесты в Go не требуют фреймворка: файл `_test.go`, функция `TestXxx` и команда `go test`. Там же — бенчмарки, fuzzing, покрытие и виртуальное время для конкурентного кода.

## Коротко

Все тесты, провал, бенчмарк и найденная fuzzing ошибка — настоящие запуски `go test` 1.27.

## Ключевые идеи

- Табличные тесты и подтесты — основной стиль.
- `t.Errorf` продолжает тест, `t.Fatalf` останавливает.
- `t.TempDir`, `t.Setenv`, `t.Cleanup` убирают за собой.
- Fuzzing ищет входы, о которых вы не подумали.
- `synctest` делает тесты со временем мгновенными.

## Минимальный пример

`example_test.go`:

```go
package learn_test

import (
	"fmt"

	"learn"
)

func ExampleDiscount() {
	price, _ := learn.Discount(1000, 25)
	fmt.Println(price)
	// Output: 750
}
```

```console
$ go test -count=1 -v
=== RUN   ExampleDiscount
--- PASS: ExampleDiscount (0.00s)
PASS
ok      learn    0.453s
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Много случаев одной функции | таблица и `t.Run` |
| HTTP-обработчик | `httptest` |
| Таймауты и таймеры | `testing/synctest` |
| Разбор входных данных | fuzzing |
| Сравнить две реализации | бенчмарк |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | go test, табличные тесты, подтесты |
| [2. Продвинутая теория](advanced.ru.md) | бенчмарки, fuzzing, покрытие, synctest, httptest |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 07-testing level 5` |
| 6. Тесты | пока не создан — `/learn golang 07-testing level 6` |

## Связанные материалы

- [05 · Ошибки](../../modules/05-errors/overview.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [Юнит-тесты в C#](../../../csharp/modules/16-testing-unit/overview.ru.md)
- [Тестирование с pytest](../../../python/modules/12-testing-pytest/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)
- [Горутины и каналы Go](../09-goroutines-and-channels/overview.ru.md)
- [Синхронизация и context в Go](../10-synchronization-and-context/overview.ru.md)
- [Производительность и профилирование Go](../17-performance-and-profiling/overview.ru.md)
- [Проектирование и идиомы Go](../19-design-and-idioms/overview.ru.md)
- [Тестирование в Rust](../../../rust/modules/07-testing/overview.ru.md)
- Безопасность приложений: [Безопасная разработка](../../../application-security/modules/14-secure-sdlc/overview.ru.md)
- [09 · Тестирование операторов (Kubernetes operators)](../../../kubernetes-operators/modules/09-testing/overview.ru.md)
- [08 · Тестирование конкурентного кода (Go concurrency)](../../../go-concurrency/modules/08-testing-concurrency/overview.ru.md)
