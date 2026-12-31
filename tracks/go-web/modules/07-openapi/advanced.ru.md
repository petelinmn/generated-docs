---
title: "07 · Контракт и OpenAPI: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# 07 · Контракт и OpenAPI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [middleware](../03-middleware/basics.ru.md) · **Время:** ~1 ч

## Проверка запросов по контракту

```go
package main

import (
	"context"
	"encoding/json"
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"
	"strings"

	middleware "github.com/oapi-codegen/nethttp-middleware"

	"demo/api"
)

type Shop struct{}

func (Shop) ListTeas(context.Context, api.ListTeasRequestObject) (api.ListTeasResponseObject, error) {
	return api.ListTeas200JSONResponse{}, nil
}

func (Shop) CreateTea(_ context.Context, r api.CreateTeaRequestObject) (api.CreateTeaResponseObject, error) {
	return api.CreateTea201JSONResponse{Id: 1, Name: r.Body.Name, Price: r.Body.Price}, nil
}

func send(handler http.Handler, body string) {
	r := httptest.NewRequest("POST", "/teas", strings.NewReader(body))
	r.Header.Set("Content-Type", "application/json")
	w := httptest.NewRecorder()
	handler.ServeHTTP(w, r)
	fmt.Println(w.Code, strings.TrimSpace(w.Body.String()))
}

func main() {
	plain := api.Handler(api.NewStrictHandler(Shop{}, nil))
	spec, err := api.GetSpec()
	if err != nil {
		log.Fatal(err)
	}
	spec.Servers = nil // match by the path only, whatever the host is
	checked := middleware.OapiRequestValidatorWithOptions(spec, &middleware.Options{
		ErrorHandler: func(w http.ResponseWriter, message string, status int) {
			w.Header().Set("Content-Type", "application/problem+json")
			w.WriteHeader(status)
			first, _, _ := strings.Cut(message, "\n")
			json.NewEncoder(w).Encode(api.Problem{Title: first, Status: status})
		},
	})(plain)

	for _, body := range []string{`{"name":"x","price":-5}`, `{"name":"Sencha","price":450,"colour":"green"}`} {
		send(plain, body)
		send(checked, body)
	}
}
```

```text
201 {"id":1,"name":"x","price":-5}
400 {"status":400,"title":"request body has an error: doesn't match schema #/components/schemas/NewTea: Error at \"/name\": minimum string length is 2"}
201 {"id":1,"name":"Sencha","price":450}
400 {"status":400,"title":"request body has an error: doesn't match schema #/components/schemas/NewTea: property \"colour\" is unsupported"}
```

Без middleware прошли и цена `-5`, и незнакомое поле: созданный код только разобрал JSON. Middleware сверяет путь, параметры и тело со схемой до обработчика. Правила, для которых нужна база («имя занято»), остаются в обработчике.

`spec.Servers = nil` нужен, если в файле указан адрес сервера: иначе запрос с другим `Host` получит 404.

## Ломающие изменения

Поле `origin` сделали обязательным:

```bash
sed 's/required: \[name, price\]/required: [name, price, origin]/' openapi.yaml > next.yaml
oasdiff breaking openapi.yaml next.yaml --format singleline --color never || true
```

```text
1 changes: 1 error, 0 warning, 0 info
error at next.yaml, in API POST /teas the request property `origin` became required [request-property-became-required].
```

Старое приложение его не отправляет и сломается. Проверка сравнивает файл из ветки с файлом из `main` в CI; с `--fail-on ERR` она завершится ошибкой.

| Изменение | Для запроса | Для ответа |
|---|---|---|
| новое необязательное поле | можно | можно, если клиент терпит незнакомое |
| новое обязательное поле | ломает | можно |
| удалить поле | обычно можно | ломает |
| сузить пределы | ломает | можно |
| новое значение `enum` | можно | может сломать |

## Созданный код не отстаёт

В CI создайте код заново и проверьте, что ничего не изменилось:

```bash
go generate ./...
git diff --exit-code
```

В пакете `api` для этого стоит строка `//go:generate go tool oapi-codegen -config config.yaml openapi.yaml`.

## Связанные материалы

- [Валидация и ошибки](../05-validation-and-errors/overview.ru.md)
- [OpenAPI в Rust](../../../rust-web/modules/07-openapi/overview.ru.md)

## Источники

- [nethttp-middleware](https://github.com/oapi-codegen/nethttp-middleware)
- [oasdiff: breaking changes](https://github.com/oasdiff/oasdiff/blob/main/docs/BREAKING-CHANGES.md)
