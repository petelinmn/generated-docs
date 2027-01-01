---
title: "Упражнения: 03 · Контракты и эволюция"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 03-contracts
part: 1
tags: [go, microservices, api-contract, schema-evolution, protobuf, openapi]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · Контракты и эволюция

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Не потерять незнакомое

**Задача:** сервис меняет город в JSON и передаёт заказ дальше. Сохраните поля, которых он не знает.

<details>
<summary>Подсказка</summary>


Сохраните всё в `map[string]json.RawMessage`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"encoding/json"
	"fmt"
)

type Order struct {
	Number int64  `json:"number"`
	City   string `json:"city"`

	extra map[string]json.RawMessage // what we do not understand but must not lose
}

func (o *Order) UnmarshalJSON(data []byte) error {
	type plain Order // without this method
	if err := json.Unmarshal(data, (*plain)(o)); err != nil {
		return err
	}
	if err := json.Unmarshal(data, &o.extra); err != nil {
		return err
	}
	delete(o.extra, "number")
	delete(o.extra, "city")
	return nil
}

func (o Order) MarshalJSON() ([]byte, error) {
	all := map[string]any{"number": o.Number, "city": o.City}
	for key, value := range o.extra {
		all[key] = value
	}
	return json.Marshal(all)
}

func main() {
	var order Order
	fmt.Println(json.Unmarshal([]byte(`{"number":1001,"city":"Omsk","gift":true}`), &order))
	order.City = "Tomsk"
	data, _ := json.Marshal(order)
	fmt.Println(string(data))
}
```

```text
<nil>
{"city":"Tomsk","gift":true,"number":1001}
```

Вспомогательный тип `plain` не имеет методов `Order`, поэтому разбор не уходит в бесконечную рекурсию.


</details>

## 2. Оценить изменения

**Задача:** какие из них можно выпустить сразу? Контракт — protobuf, часть соседей читает JSON.

1. Поле `string phone = 5` добавлено в ответ.
2. `int32 count` стало `int64 count`.
3. Поле `sku` переименовано в `article`.
4. Метод `Reserve` теперь требует `city`.
5. Предел длины комментария уменьшен с 500 до 200.

<details>
<summary>Подсказка</summary>


Подумайте и о двоичном виде, и о JSON, и о смысле.


</details>

<details>
<summary>Решение</summary>

1. Можно.
2. В двоичном виде совместимо, но большое число старый читатель обрежет, а в JSON `int64` станет строкой. Лучше новое поле.
3. Нет: JSON сломается.
4. Нет: старые клиенты города не шлют. Сначала необязательное поле с разумным значением.
5. Нет, хотя схема та же: вчерашние запросы начнут отклоняться.

</details>

## 3. План перехода

**Задача:** поле `string address` надо заменить структурой `Address {city, street, house}`. Событие читают три сервиса, хранится оно 30 дней. Составьте план.

<details>
<summary>Подсказка</summary>


Писать оба поля. Когда можно перестать?


</details>

<details>
<summary>Решение</summary>

1. Добавить `Address address_v2 = 7`; писать **оба** поля.
2. Читатели переходят по одному: есть `address_v2` — берут его, иначе разбирают строку.
3. Когда перешли все три и прошло 30 дней, сообщений без нового поля не осталось: разбор строки удаляют.
4. Перестать писать `address`, проверить метрики.
5. Удалить поле, занять номер и имя.

Откат возможен на каждом шаге: соседние шаги совместимы.

</details>
