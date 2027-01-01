---
title: "10 · Тестирование: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Сколько каких тестов

Пирамида: много быстрых, мало медленных. В микросервисах логики в одном сервисе часто немного, зато много соединений, и середина — контракты и база — толще. Это называют «сотами» (honeycomb). Форма не важна, важны два вопроса: что ловит этот тест и сколько стоит его ждать.

## События — тоже контракт

У события нет ответа 400: подписчик просто прочитает ноль. Поэтому форму закрепляют образцом (golden file):

`event_test.go`:

```go
package orders

import (
	"encoding/json"
	"flag"
	"os"
	"path/filepath"
	"testing"
)

type OrderCreated struct {
	Number int64  `json:"number"`
	SKU    string `json:"sku"`
	Count  int    `json:"count"`
}

var update = flag.Bool("update", false, "rewrite the golden files")

func TestEventKeepsItsForm(t *testing.T) {
	got, err := json.MarshalIndent(OrderCreated{1001, "sencha", 2}, "", "  ")
	if err != nil {
		t.Fatal(err)
	}
	file := filepath.Join("testdata", "order_created.v1.json")
	if *update {
		os.MkdirAll("testdata", 0o755)
		if err := os.WriteFile(file, got, 0o644); err != nil {
			t.Fatal(err)
		}
	}
	want, err := os.ReadFile(file)
	if err != nil {
		t.Fatal(err)
	}
	if string(got) != string(want) {
		t.Errorf("the event changed:\n%s\nwas:\n%s", got, want)
	}
}
```

```bash
go test . -update
sed -i 's/json:"sku"/json:"article"/' event_test.go        # a careless rename
go test .
```

```text
ok  	shop
--- FAIL: TestEventKeepsItsForm
    event_test.go:36: the event changed:
        {
          "number": 1001,
          "article": "sencha",
          "count": 2
        }
        was:
        {
          "number": 1001,
          "sku": "sencha",
          "count": 2
        }
FAIL
FAIL	shop
FAIL
```

Небрежное переименование поймано. Флаг `-update` переписывает образец, и правка видна на ревью отдельным файлом. Подписчик проверяет, что читает **все** старые образцы: в журнале событий лежат сообщения прошлых лет.

## Кто может выпускаться

Контракты отвечают на вопрос «можно ли выпустить эту версию склада сейчас?». В Pact Broker записано, какие версии потребителей работают и с какими контрактами они проверены: `can-i-deploy` сверяет таблицу. Без брокера то же даёт правило: проверять против контрактов из главной ветки **и** из рабочей версии каждого потребителя.

## Сбои нарочно

| Что сломать | Чем | Что должно быть |
|---|---|---|
| сосед молчит | обработчик, ждущий `r.Context().Done()` | отказ в срок |
| сеть медленная | Toxiproxy | [предохранитель](../07-resilience/overview.ru.md) открылся |
| ответ потерян | выполнить и закрыть соединение | повтор без второго списания |
| сообщение дважды | отправить дважды | один результат |
| процесс убит | `kill -9` в середине | после запуска докончено |

## Проверка в рабочей среде

Тестовая среда никогда не равна рабочей. Поэтому дополняют:

- **Канарейка** — [модуль 11](../11-delivery/overview.ru.md).
- **Проверочный заказ** каждую минуту: особый покупатель, отчёты его не считают.
- **Теневая нагрузка:** копия запросов идёт в новую версию, ответы сравниваются и выбрасываются. Записи при этом отключены.

## Нестабильные тесты

Тест, падающий раз в пятьдесят запусков, приучает не верить красному. При 200 таких тестах почти каждый прогон красный: 1 − 0,98²⁰⁰ ≈ 98%.

Найти: `go test -run Имя -count=200 -race -shuffle=on`. Частые причины: ожидание временем, общий порядок, обход `map`, текущая дата. Чинят или удаляют, но не повторяют «пока не позеленеет».

## Подвохи

- **Кэш `go test`:** «(cached)» не запускал тест. Для тестов с базой — `-count=1`.
- **`t.Fatal` из другой горутины** не остановит тест: используйте `t.Error` и канал.
- **`t.Context()`** отменяется перед `Cleanup`: в уборке нужен свой контекст.
- **Покрытие 100%** не говорит, что проверено: строка выполнена, а результат не сравнен.
- **Контракт проверяет форму:** склад может ответить 201 и ничего не зарезервировать.

## Вопросы с собеседований

<details>
<summary>Чем контрактный тест отличается от интеграционного?</summary>


Стороны проверяются порознь против общего файла.


</details>

<details>
<summary>Кто пишет контракт?</summary>


Потребитель: он знает, какие поля использует.


</details>

<details>
<summary>Почему подделка опасна?</summary>


Она повторяет наши предположения, а не поведение соседа.


</details>

<details>
<summary>Когда нужна настоящая база?</summary>


Когда важны SQL, ключи, блокировки.


</details>

<details>
<summary>Как проверить повторы за час?</summary>


Поддельным временем: `synctest` или часы параметром.


</details>

<details>
<summary>Почему мало сквозных тестов?</summary>


Медленны, хрупки, не показывают место поломки.


</details>

<details>
<summary>Что делать с нестабильным тестом?</summary>


Найти причину или удалить; не повторять.


</details>

<details>
<summary>Как проверить, что событие не сломали?</summary>


Образцом и чтением старых образцов.


</details>

<details>
<summary>Тест пропущен в CI. Что плохого?</summary>


Никто не заметит, что проверки нет.


</details>

<details>
<summary>Как проверить идемпотентность?</summary>


Вызвать дважды, в том числе одновременно, и сравнить состояние.


</details>

## Чек-лист code review

- Проверены отказ и молчание соседа.
- Изменённый ответ или событие отражены в контракте.
- Нет `time.Sleep`, фиксированных портов и общих данных.
- База в тестах — той же версии.
- Пропуски в CI запрещены.
- Тест падает, если убрать исправление.

## Связанные материалы

- [Контракты](../03-contracts/overview.ru.md)
- [Поставка](../11-delivery/overview.ru.md)
- [Тесты с базой на Go](../../../go-databases/modules/08-testing/overview.ru.md)
- [Тестирование микросервисов](../../../microservices/modules/11-testing/overview.ru.md)

## Источники

- [Pact: can-i-deploy](https://docs.pact.io/pact_broker/can_i_deploy)
- [Go: testing flags](https://pkg.go.dev/cmd/go#hdr-Testing_flags)
- [Testing of microservices (honeycomb)](https://engineering.atspotify.com/2018/01/testing-of-microservices)
