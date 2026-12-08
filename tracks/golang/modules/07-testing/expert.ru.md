---
title: "07 · Тестирование: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 07-testing
part: 1
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 07 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Параллельные подтесты

`par_test.go`:

```go
package learn

import (
	"testing"
	"time"
)

func TestAll(t *testing.T) {
	for _, name := range []string{"a", "b", "c"} {
		t.Run(name, func(t *testing.T) {
			t.Parallel()
			time.Sleep(time.Second)
		})
	}
	t.Log("the loop is done, parallel subtests have not run yet")
}
```

```console
$ go test -count=1 -v
=== RUN   TestAll
=== RUN   TestAll/a
=== PAUSE TestAll/a
=== RUN   TestAll/b
=== PAUSE TestAll/b
=== RUN   TestAll/c
=== PAUSE TestAll/c
=== NAME  TestAll
    par_test.go:15: the loop is done, parallel subtests have not run yet
=== CONT  TestAll/a
=== CONT  TestAll/b
=== CONT  TestAll/c
--- PASS: TestAll (0.00s)
    --- PASS: TestAll/c (1.00s)
    --- PASS: TestAll/b (1.00s)
    --- PASS: TestAll/a (1.00s)
PASS
ok      learn    1.419s
```

`t.Parallel` приостанавливает подтест до окончания тела родителя; затем подтесты идут одновременно. Поэтому очистку общего ресурса делают в `t.Cleanup`, а не `defer` в родителе. Пакеты тестируются параллельно между собой (`-p`), тесты внутри пакета — последовательно, пока не вызван `t.Parallel`.

## Флаги и приёмы

| Флаг | Действие |
|---|---|
| `-v` | подробный вывод |
| `-run`, `-bench`, `-fuzz` | отбор по регулярному выражению |
| `-count=1` | не использовать кэш результатов |
| `-race` | детектор гонок |
| `-short` | тесты сами пропускают долгое (`testing.Short()`) |
| `-timeout` | предел на пакет, по умолчанию 10 минут |
| `-shuffle=on` | случайный порядок |
| `-failfast` | остановиться на первом провале |
| `-json` | машинный вывод |

- Пакет `price_test` (внешний) видит только экспортируемое и проверяет API.
- `TestMain(m *testing.M)` — общая подготовка пакета.
- Интеграционные тесты отделяют build tag (`//go:build integration`) или `t.Skip` без нужной переменной окружения.
- Для тестовых данных — папка `testdata/`: инструменты `go` её игнорируют.
- `t.Context()` отменяется перед выполнением функций `Cleanup`.

> ⚠️ Проверить: 

## Подделки вместо моков

Благодаря неявным интерфейсам двойник — это маленький тип в тесте. Предпочитайте проверять результат и состояние, а не порядок вызовов. Для внешней базы данных полезнее тест с настоящим сервером в контейнере, чем имитация SQL.

## Вопросы с собеседований

<details><summary>1. Как называется файл с тестами?</summary>

`*_test.go`.

→ [основы](basics.ru.md#табличный-тест)

</details>

<details><summary>2. `Errorf` против `Fatalf`?</summary>

Продолжить или остановить тест.

→ [основы](basics.ru.md#провал-и-помощники)

</details>

<details><summary>3. Зачем `t.Helper`?</summary>

Ошибка укажет на строку вызывающего.

→ [основы](basics.ru.md#провал-и-помощники)

</details>

<details><summary>4. Зачем `b.Loop`?</summary>

Подбирает итерации и не даёт выбросить код.

→ [продвинутая](advanced.ru.md#бенчмарки)

</details>

<details><summary>5. Что делает fuzzer с найденной ошибкой?</summary>

Сохраняет вход в `testdata`.

→ [продвинутая](advanced.ru.md#fuzzing)

</details>

<details><summary>6. Значит ли 100% покрытия отсутствие ошибок?</summary>

Нет.

→ [продвинутая](advanced.ru.md#покрытие)

</details>

<details><summary>7. Что даёт `synctest`?</summary>

Виртуальное время и детерминизм.

→ [продвинутая](advanced.ru.md#время-и-synctest)

</details>

<details><summary>8. Когда выполняются параллельные подтесты?</summary>

После тела родителя.

→ [эксперт](expert.ru.md#параллельные-подтесты)

</details>

<details><summary>9. Как отключить кэш тестов?</summary>

`-count=1`.

→ [эксперт](expert.ru.md#флаги-и-приёмы)

</details>

<details><summary>10. Как подменить зависимость?</summary>

Маленьким интерфейсом и подделкой.

→ [эксперт](expert.ru.md#подделки-вместо-моков)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
