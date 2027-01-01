---
title: "03 · Контракты и эволюция: продвинутая теория"
lang: ru
track: go-microservices
kind: module
doc: advanced
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Контракты и эволюция: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Незнакомые поля в JSON

```go
package main

import (
	"encoding/json"
	"fmt"
	"strings"
)

type OrderV1 struct {
	Number int64  `json:"number"`
	City   string `json:"city"`
}

func main() {
	fromNewVersion := `{"number":1001,"city":"Omsk","gift":true}`

	var order OrderV1
	fmt.Println(json.Unmarshal([]byte(fromNewVersion), &order), order)

	strict := json.NewDecoder(strings.NewReader(fromNewVersion))
	strict.DisallowUnknownFields()
	fmt.Println(strict.Decode(&order))

	back, _ := json.Marshal(order)
	fmt.Println("passed on:", string(back)) // the gift is lost
}
```

```text
<nil> {1001 Omsk}
json: unknown field "gift"
passed on: {"number":1001,"city":"Omsk"}
```

- Обычный `Unmarshal` незнакомое пропускает: прямая совместимость есть даром.
- `DisallowUnknownFields` делает любое добавленное поле поломкой. Он уместен для файла настроек, но не для соседа.
- Сервис, который читает сообщение и **передаёт дальше**, теряет незнакомое: подарок исчез.

Отсюда правило: посредник хранит исходные байты или передаёт их как есть.

## «Ноль» и «не прислали»

```go
package main

import (
	"encoding/json"
	"fmt"
)

type Patch struct {
	Count *int    `json:"count"`
	City  *string `json:"city"`
}

func main() {
	for _, body := range []string{`{}`, `{"count":0}`, `{"count":3}`} {
		var patch Patch
		if err := json.Unmarshal([]byte(body), &patch); err != nil {
			fmt.Println(err)
			continue
		}
		if patch.Count == nil {
			fmt.Println(body, "→ the count was not sent")
		} else {
			fmt.Println(body, "→ count", *patch.Count)
		}
	}
}
```

```text
{} → the count was not sent
{"count":0} → count 0
{"count":3} → count 3
```

Новое поле у старого отправителя отсутствует. Для `int` это выглядит как 0, и «не сказали, сколько» превращается в «ноль штук». Указатель различает. В protobuf то же делает слово `optional`: появляется метод `HasCount()` или указатель.

## События: версия навсегда

Запрос живёт секунду, а событие лежит в брокере месяцами. Читатель получит версии за всё это время. Приведём их к одной форме на входе:

```go
package main

import (
	"encoding/json"
	"fmt"
)

type OrderCreated struct { // the only form the business code knows
	Number int64
	City   string
	Cents  int64
}

func Decode(version int, data []byte) (OrderCreated, error) {
	switch version {
	case 1: // price in roubles, no city
		var v1 struct {
			Number int64 `json:"number"`
			Price  int64 `json:"price"`
		}
		err := json.Unmarshal(data, &v1)
		return OrderCreated{Number: v1.Number, City: "unknown", Cents: v1.Price * 100}, err
	case 2:
		var v2 struct {
			Number int64  `json:"number"`
			City   string `json:"city"`
			Cents  int64  `json:"cents"`
		}
		err := json.Unmarshal(data, &v2)
		return OrderCreated(v2), err
	default:
		return OrderCreated{}, fmt.Errorf("version %d is not supported", version)
	}
}

func main() {
	fmt.Println(Decode(1, []byte(`{"number":1001,"price":900}`)))
	fmt.Println(Decode(2, []byte(`{"number":1002,"city":"Omsk","cents":90050}`)))
	fmt.Println(Decode(3, nil))
}
```

```text
{1001 unknown 90000} <nil>
{1002 Omsk 90050} <nil>
{0  0} version 3 is not supported
```

Весь код после `Decode` знает только последнюю форму. Незнакомая версия — ошибка, а не догадка: сообщение откладывают и разбираются.

Номер версии кладут в заголовок сообщения или в имя типа (`orders.created.v2`), но не выводят из наличия полей.

## OpenAPI

`v1.yaml`:

```yaml
openapi: 3.0.3
info: {title: orders, version: "1"}
paths:
  /orders/{id}:
    get:
      parameters:
        - {name: id, in: path, required: true, schema: {type: integer}}
      responses:
        "200":
          description: order
          content:
            application/json:
              schema:
                type: object
                required: [number, city]
                properties:
                  number: {type: integer}
                  city: {type: string}
```

```bash
sed -e 's/required: \[number, city\]/required: [number]/' -e '/city: {type/d' v1.yaml > v2.yaml   # the city is removed
oasdiff breaking v1.yaml v2.yaml --fail-on ERR --color never || echo "exit code $?"
```

```text
1 changes: 1 error, 0 warning, 0 info
error	[response-required-property-removed] at v1.yaml
	in API GET /orders/{id}
		removed the required property `city` from the response with the `200` status


exit code 1
```

Из ответа убрали город — `oasdiff` нашёл и назвал место. Если описание создаётся из кода, в CI сравнивают созданный файл с файлом главной ветки.

## Большая перемена: версия рядом

Адрес из строки превращается в структуру. Одним полем не обойтись:

1. В пакете `v2` — новый контракт; `v1` работает.
2. Сервер внутри хранит новую форму и умеет отдавать обе.
3. Соседи переходят по одному. Счётчик вызовов `v1` по имени вызывающего показывает, кто остался.
4. Счётчик на нуле две недели — `v1` удаляют.

Третий шаг длится месяцами. Договоритесь о дате заранее.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| общая Go-структура в общем пакете | обновлять всех вместе | контракт — схема, код у каждого свой |
| `v2` ради одного поля | две версии на годы | добавить поле |
| строка вместо перечисления | опечатки | перечисление с `UNSPECIFIED` |
| деньги в `double` | копейки теряются | целое число копеек и валюта |
| время без пояса | сдвиг на часы | `Timestamp`, RFC 3339 |

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Брокеры сообщений](../04-messaging/overview.ru.md)
- [Версии и эволюция микросервисов](../../../microservices/modules/15-versioning-and-evolution/overview.ru.md)
- [Эволюция схем protobuf](../../../grpc-and-protobuf/modules/06-schema-evolution/overview.ru.md)

## Источники

- [encoding/json: Decoder.DisallowUnknownFields](https://pkg.go.dev/encoding/json#Decoder.DisallowUnknownFields)
- [Protocol Buffers: field presence](https://protobuf.dev/programming-guides/field_presence/)
- [oasdiff: breaking changes](https://github.com/oasdiff/oasdiff/blob/main/docs/BREAKING-CHANGES.md)
