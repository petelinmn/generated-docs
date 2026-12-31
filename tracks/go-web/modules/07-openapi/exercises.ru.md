---
title: "Упражнения: 07 · Контракт и OpenAPI"
lang: ru
track: go-web
kind: module
doc: exercises
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# Упражнения: 07 · Контракт и OpenAPI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Нужен пакет `api` из [базовой теории](basics.ru.md).

## 1. Раздать спецификацию

**Задача:** сервер отвечает на `GET /openapi.json` тем файлом, из которого создан.

<details>
<summary>Подсказка</summary>


`embedded-spec: true` и `api.GetSpec()`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"encoding/json"
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"

	"demo/api"
)

func main() {
	spec, err := api.GetSpec()
	if err != nil {
		log.Fatal(err)
	}
	document, err := json.Marshal(spec)
	if err != nil {
		log.Fatal(err)
	}
	mux := http.NewServeMux()
	mux.HandleFunc("GET /openapi.json", func(w http.ResponseWriter, _ *http.Request) {
		w.Header().Set("Content-Type", "application/json")
		w.Write(document)
	})
	w := httptest.NewRecorder()
	mux.ServeHTTP(w, httptest.NewRequest("GET", "/openapi.json", nil))
	var read struct {
		OpenAPI string
		Paths   map[string]any
	}
	json.Unmarshal(w.Body.Bytes(), &read)
	fmt.Println(w.Code, read.OpenAPI, len(read.Paths), "path")
}
```

```text
200 3.0.3 1 path
```


</details>

## 2. Постраничный список

**Задача:** добавьте в `listTeas` параметры `limit` (1–100, по умолчанию 20) и `after`, в ответ — курсор следующей страницы. Совместимо ли это?

<details>
<summary>Решение</summary>


```yaml
parameters:
  - {name: limit, in: query, schema: {type: integer, minimum: 1, maximum: 100, default: 20}}
  - {name: after, in: query, schema: {type: string}}
```

Параметры совместимы: они необязательны. А вот превратить массив ответа в объект `{items, next}` — ломающее изменение: нужна новая операция или заголовок `Link` с адресом следующей страницы.


</details>

## 3. Проверить ответы в тестах

**Задача:** придумайте тест, который заметит, что сервер отвечает не по контракту.

<details>
<summary>Подсказка</summary>


`openapi3filter.ValidateResponse` из kin-openapi.


</details>

<details>
<summary>Решение</summary>


В тесте найти маршрут по спецификации (`gorillamux.NewRouter(spec)`, `FindRoute`), выполнить обработчик через `httptest`, передать статус, заголовки и тело в `ValidateResponse`. Обернуть этим все тесты обработчиков: тогда проверяется каждый полученный в них ответ.


</details>
