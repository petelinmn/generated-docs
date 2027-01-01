---
title: "Упражнения: 10 · Тестирование"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Образец события

**Задача:** закрепите форму события `order_created` файлом и убедитесь, что переименование поля роняет тест.

<details>
<summary>Подсказка</summary>


Флаг `-update` записывает файл.


</details>

<details>
<summary>Решение</summary>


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

Новое **необязательное** поле тоже изменит образец — и это хорошо: решение примет человек на ревью.


</details>

## 2. Что проверять и чем

**Задача:** распределите проверки: скидка 10% от трёх пачек; два покупателя берут последнюю пачку; банк отвечает 402 при нехватке денег; заказ создаётся на настоящем сайте; повтор через 30 минут.

<details>
<summary>Подсказка</summary>


Какой самый дешёвый тест поймает ошибку?


</details>

<details>
<summary>Решение</summary>

| Проверка | Тест |
|---|---|
| скидка | обычный, таблица случаев |
| последняя пачка | с базой, две горутины |
| 402 | контрактный |
| заказ на сайте | сквозной, один |
| повтор через 30 минут | `synctest` |

</details>

## 3. Удаление поля

**Задача:** склад хочет убрать поле `comment` из ответа. Как узнать, что можно?

<details>
<summary>Подсказка</summary>


Кто его читает?


</details>

<details>
<summary>Решение</summary>

1. Собрать контракты всех потребителей. Поле нигде не названо — склад вправе его убрать.
2. Проверить потребителей без контрактов: журнал, поиск по коду.
3. Пометить устаревшим, выпустить, подождать и убрать.

Для этого контракт и пишет потребитель: в нём только то, что действительно нужно.

</details>
