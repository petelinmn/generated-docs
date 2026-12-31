---
title: "09 · Тестирование: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Замер скорости

```go
package bench

import (
	"encoding/json"
	"net/http"
	"net/http/httptest"
	"testing"
)

type tea struct {
	Name  string `json:"name"`
	Price int    `json:"price"`
}

func list(w http.ResponseWriter, _ *http.Request) {
	teas := make([]tea, 100)
	for i := range teas {
		teas[i] = tea{"Sencha", 450}
	}
	json.NewEncoder(w).Encode(teas)
}

func BenchmarkList(b *testing.B) {
	r := httptest.NewRequest("GET", "/teas", nil)
	b.ReportAllocs()
	for b.Loop() {
		list(httptest.NewRecorder(), r)
	}
}
```

```bash
go test -bench=. . | grep Benchmark
```

```text
BenchmarkList-20    	   29908	     43079 ns/op	    6761 B/op	      12 allocs/op
```

`b.Loop()` сам выбирает число повторов и не даёт компилятору выбросить работу. Одно число мало что значит: сравнивают серии `-count=10` старой и новой версии программой `benchstat`, она покажет, больше ли разница, чем шум.

## Флаги

| Флаг | Смысл |
|---|---|
| `-race` | гонки данных; медленнее в разы, требует cgo |
| `-shuffle=on` | случайный порядок: находит зависимые тесты |
| `-count=1` | не брать результат из кэша |
| `-short` | пропустить долгие (`testing.Short()`) |
| `-coverprofile=c.out` | подробное покрытие, `go tool cover -html=c.out` |
| `-coverpkg=./...` | считать покрытие всех пакетов |
| `-timeout 30s` | остановить зависший тест со стеками |

## Параллельность

`t.Parallel()` запускает тест рядом с другими такими же. Условия: нет общих глобальных переменных, у каждого теста своя подделка, свои данные в базе. `t.Setenv` и `t.Chdir` в параллельном тесте запрещены: они меняют весь процесс.

## Чем заменять соседей

| Замена | Когда |
|---|---|
| fake — простая рабочая версия | по умолчанию |
| stub — готовый ответ | один случай, например ошибка |
| mock — проверка вызовов | важен сам вызов: письмо отправлено один раз |
| настоящая зависимость | запросы SQL, протоколы |

Mock на каждый слой проверяет, что код написан так, как написан, и падает при любой перестройке.

## Подвохи

- `httptest.NewRequest` — для сервера, `http.NewRequest` — для клиента: у первого заполнены `RemoteAddr` и `Host`, а при ошибке он паникует.
- `NewRecorder` без `WriteHeader` показывает 200, как и настоящий сервер.
- `t.Fatal` из другой горутины не остановит тест: передайте ошибку каналом.
- Рекордер не применяет таймауты сервера и ограничения заголовков.
- Тесты разных пакетов идут параллельно и мешают друг другу в общей базе.
- `goleak` или `synctest` находят забытые горутины.

## Вопросы с собеседований

<details>
<summary>Чем `NewRecorder` отличается от `NewServer`?</summary>


Первый вызывает обработчик напрямую, второй открывает порт.


</details>

<details>
<summary>Зачем табличные тесты?</summary>


Общая проверка, дешёвый новый случай, имя в отчёте.


</details>

<details>
<summary>Что даёт фаззинг?</summary>


Входы, о которых автор не подумал; нужны проверяемые свойства.


</details>

<details>
<summary>Как тестировать код с таймерами?</summary>


`testing/synctest` или передаваемые часы.


</details>

<details>
<summary>Говорит ли покрытие 100 % о качестве?</summary>


Нет: строка выполнена, но результат мог не проверяться.


</details>

<details>
<summary>Когда `t.Fatal`, а когда `t.Error`?</summary>


`Fatal` — если дальше нельзя, `Error` — чтобы увидеть все расхождения.


</details>

<details>
<summary>Как найти зависимость тестов друг от друга?</summary>


`-shuffle=on` и запуск по одному.


</details>

<details>
<summary>Fake или mock?</summary>


Fake проверяет результат, mock — способ; по умолчанию первый.


</details>

<details>
<summary>Что делает `t.Cleanup`?</summary>


Выполняет действие после теста и его подтестов, в обратном порядке.


</details>

<details>
<summary>Как сравнить производительность двух версий?</summary>


Несколько прогонов `-count` и `benchstat`.


</details>

## Чек-лист code review

- Проверены ошибки, а не только успех.
- Тест проходит через маршрутизатор и нужную middleware.
- Нет `Sleep` и постоянных портов.
- Найденные фаззингом входы сохранены.
- CI запускает `-race` и `-shuffle=on`.

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Тестирование в Rust](../../../rust-web/modules/09-testing/overview.ru.md)

## Источники

- [testing: B.Loop](https://pkg.go.dev/testing#B.Loop)
- [benchstat](https://pkg.go.dev/golang.org/x/perf/cmd/benchstat)
- [Data race detector](https://go.dev/doc/articles/race_detector)
