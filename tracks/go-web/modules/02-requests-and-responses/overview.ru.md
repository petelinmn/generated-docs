---
title: "02 · Запросы и ответы"
lang: ru
track: go-web
kind: module
doc: overview
slug: 02-requests-and-responses
part: 1
levels: [1, 2, 3, 4]
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · Запросы и ответы

🌐 **Русский** · [English](overview.en.md)

> Обработчик читает вход из пути, строки запроса, заголовков и тела, а отвечает статусом, заголовками и телом. Всё это — явный код, и лимиты с проверками пишутся вместе с ним.

## Коротко

Модуль разбирает чтение параметров, JSON, форм и файлов, а затем защиту от больших и неверных тел, проверку данных, единый формат ошибок и потоковые ответы.

## Ключевые идеи

- Тело — поток `io.Reader`, читается один раз.
- JSON разбирают в структуру; неизвестные поля по умолчанию пропускаются.
- Размер тела ограничивает `MaxBytesReader`.
- Проверку значений пишут отдельно от разбора.
- Ошибки отдают в одном формате.

## Минимальный пример

```go
package main

import (
	"encoding/json"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

type Order struct {
	Product  string `json:"product"`
	Quantity int    `json:"quantity"`
	Note     string `json:"note,omitempty"`
}

func createOrder(w http.ResponseWriter, r *http.Request) {
	var order Order
	if err := json.NewDecoder(r.Body).Decode(&order); err != nil {
		http.Error(w, "bad json: "+err.Error(), http.StatusBadRequest)
		return
	}
	w.Header().Set("Content-Type", "application/json")
	w.WriteHeader(http.StatusCreated)
	json.NewEncoder(w).Encode(order)
}

func main() {
	for _, body := range []string{
		`{"product":"sencha","quantity":2}`,
		`{"product":"sencha","quantity":"2"}`,
		`{"product":`,
	} {
		rec := httptest.NewRecorder()
		createOrder(rec, httptest.NewRequest("POST", "/orders", strings.NewReader(body)))
		fmt.Printf("%d %s", rec.Code, rec.Body.String())
	}
}
```

```text
201 {"product":"sencha","quantity":2}
400 bad json: json: cannot unmarshal string into Go struct field Order.quantity of type int
400 bad json: unexpected EOF
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| API | JSON |
| HTML-форма | `PostFormValue` |
| Загрузка файла | multipart |
| Длинный поток событий | Server-Sent Events |
| Строгий контракт между сервисами | [gRPC](../../../grpc-and-protobuf/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | параметры, JSON, формы, файлы |
| [2. Продвинутая теория](advanced.ru.md) | лимиты, строгий разбор, проверка данных, формат ошибок, потоковые ответы |
| [3. Экспертная теория](expert.ru.md) | `encoding/json`, подвохи разбора, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 02-requests-and-responses level 5` |
| 6. Тесты | пока не создан — `/learn go-web 02-requests-and-responses level 6` |

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Ввод-вывод и кодирование](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Ошибки](../../../golang/modules/05-errors/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
