---
title: "07 · Контракт и OpenAPI: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# 07 · Контракт и OpenAPI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-requests-and-responses/basics.ru.md), [модуль 05](../05-validation-and-errors/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Мобильное приложение лавки пишет другая команда. Она спрашивает: какие есть адреса, какие поля обязательны, что придёт при ошибке? Страница в вики устаревает через неделю. К концу модуля читатель умеет:

- описать API файлом OpenAPI;
- создать из него сервер и клиента;
- объяснить, что проверяет компилятор, а что нет.

## Модель: чертёж и две мастерские

Дверь делает одна мастерская, коробку — другая. Подойдут они друг к другу, только если обе работают по одному **чертежу**. Здесь чертёж — файл OpenAPI: адреса, параметры, тела, ответы. Его называют **спецификацией**. Порядок важен: сначала чертёж, потом пилить. Такой подход называется **спецификация первой** (spec-first).

```mermaid
flowchart LR
  S[openapi.yaml] --> G[oapi-codegen]
  G --> I[server interface]
  G --> C[client]
  I --> H[your handlers]
  S --> D[documentation]
  S --> V[request validation]
```

## Подготовка

В проекте Go:

```bash
go get -tool github.com/oapi-codegen/oapi-codegen/v2/cmd/oapi-codegen@latest
go get github.com/oapi-codegen/runtime
```

Первая команда записывает генератор в `go.mod`: у всей команды одна версия. Запускают его так: `go tool oapi-codegen`.

## Спецификация

Файл `api/openapi.yaml`:

```yaml
openapi: "3.0.3"
info: {title: Tea Stall, version: "1.0.0"}
paths:
  /teas:
    get:
      operationId: listTeas
      parameters:
        - name: max_price
          in: query
          schema: {type: integer, minimum: 1}
      responses:
        "200":
          description: Teas sorted by name
          content:
            application/json:
              schema: {type: array, items: {$ref: "#/components/schemas/Tea"}}
    post:
      operationId: createTea
      requestBody:
        required: true
        content:
          application/json:
            schema: {$ref: "#/components/schemas/NewTea"}
      responses:
        "201":
          description: Created
          content:
            application/json:
              schema: {$ref: "#/components/schemas/Tea"}
        "409":
          description: The name is taken
          content:
            application/problem+json:
              schema: {$ref: "#/components/schemas/Problem"}
components:
  schemas:
    NewTea:
      type: object
      additionalProperties: false
      required: [name, price]
      properties:
        name: {type: string, minLength: 2, maxLength: 50}
        price: {type: integer, minimum: 1, description: Price in cents}
        origin: {type: string}
    Tea:
      allOf:
        - $ref: "#/components/schemas/NewTea"
        - type: object
          required: [id]
          properties:
            id: {type: integer, format: int64}
    Problem:
      type: object
      required: [title, status]
      properties:
        title: {type: string}
        status: {type: integer}
```

Разбор:

- `operationId` станет именем метода в Go.
- `required` перечисляет обязательные поля. Остальные в Go будут указателями: отсутствие отличимо от пустой строки.
- `$ref` ссылается на **схему** — описание одного типа, чтобы не повторять его.
- `allOf` складывает схемы: чай — это новый чай и номер.
- Ошибка 409 описана наравне с успехом: клиент заранее знает, что придёт.

## Генерация

Файл `api/config.yaml` выбирает, что создавать:

```yaml
package: api
output: api.gen.go
generate:
  models: true
  std-http-server: true
  strict-server: true
  client: true
  embedded-spec: true
```

```bash
oapi-codegen -config config.yaml openapi.yaml
grep -A12 "^type NewTea struct" api.gen.go
grep -A8 "^type StrictServerInterface interface" api.gen.go
```

```text
type NewTea struct {
	Name   string  `json:"name"`
	Origin *string `json:"origin,omitempty"`

	// Price Price in cents
	Price int `json:"price"`
}

// Problem defines model for Problem.
type Problem struct {
	Status int    `json:"status"`
	Title  string `json:"title"`
}
type StrictServerInterface interface {

	// (GET /teas)
	ListTeas(ctx context.Context, request ListTeasRequestObject) (ListTeasResponseObject, error)

	// (POST /teas)
	CreateTea(ctx context.Context, request CreateTeaRequestObject) (CreateTeaResponseObject, error)
}
```

`strict-server` даёт методы, которые принимают готовую структуру и возвращают один из описанных ответов. Разбор JSON и запись статуса — внутри созданного кода. Файл `api.gen.go` хранят в Git и не правят.

## Сервер и клиент

```go
package main

import (
	"cmp"
	"context"
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"
	"slices"
	"sync"

	"demo/api"
)

type Shop struct {
	mu   sync.Mutex
	teas []api.Tea
}

// The compiler checks that every operation of the contract is implemented.
var _ api.StrictServerInterface = (*Shop)(nil)

func (s *Shop) ListTeas(_ context.Context, r api.ListTeasRequestObject) (api.ListTeasResponseObject, error) {
	s.mu.Lock()
	defer s.mu.Unlock()
	found := api.ListTeas200JSONResponse{}
	for _, tea := range s.teas {
		if r.Params.MaxPrice == nil || tea.Price <= *r.Params.MaxPrice {
			found = append(found, tea)
		}
	}
	slices.SortFunc(found, func(a, b api.Tea) int { return cmp.Compare(a.Name, b.Name) })
	return found, nil
}

func (s *Shop) CreateTea(_ context.Context, r api.CreateTeaRequestObject) (api.CreateTeaResponseObject, error) {
	s.mu.Lock()
	defer s.mu.Unlock()
	for _, tea := range s.teas {
		if tea.Name == r.Body.Name {
			return api.CreateTea409ApplicationProblemPlusJSONResponse{Title: "name is taken", Status: 409}, nil
		}
	}
	tea := api.Tea{Id: int64(len(s.teas) + 1), Name: r.Body.Name, Price: r.Body.Price, Origin: r.Body.Origin}
	s.teas = append(s.teas, tea)
	return api.CreateTea201JSONResponse(tea), nil
}

func main() {
	handler := api.Handler(api.NewStrictHandler(&Shop{}, nil))
	server := httptest.NewServer(handler)
	defer server.Close()

	client, err := api.NewClientWithResponses(server.URL)
	if err != nil {
		log.Fatal(err)
	}
	ctx := context.Background()
	for _, tea := range []api.NewTea{{Name: "Sencha", Price: 450}, {Name: "Assam", Price: 300}, {Name: "Sencha", Price: 500}} {
		answer, err := client.CreateTeaWithResponse(ctx, tea)
		if err != nil {
			log.Fatal(err)
		}
		switch {
		case answer.JSON201 != nil:
			fmt.Println("created", answer.JSON201.Id, answer.JSON201.Name)
		case answer.ApplicationproblemJSON409 != nil:
			fmt.Println("refused:", answer.ApplicationproblemJSON409.Title)
		}
	}
	limit := 400
	cheap, err := client.ListTeasWithResponse(ctx, &api.ListTeasParams{MaxPrice: &limit})
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println(cheap.StatusCode(), len(*cheap.JSON200), (*cheap.JSON200)[0].Name)

	raw, _ := http.Get(server.URL + "/teas?max_price=cheap")
	fmt.Println("wrong type of a parameter:", raw.StatusCode)
}
```

```text
created 1 Sencha
created 2 Assam
refused: name is taken
200 1 Assam
wrong type of a parameter: 400
```

Разбор:

- `var _ api.StrictServerInterface = (*Shop)(nil)` — проверка при сборке: реализованы все операции.
- Ответ с кодом, которого нет в контракте, вернуть нельзя: для него нет типа.
- Клиент создан из того же файла: `JSON201` и `ApplicationproblemJSON409` — разобранные тела, заполнено одно.
- `max_price=cheap` отклонён до обработчика: параметр не число.

Если забыть операцию, программа не соберётся:

```text
main.go:16:27: cannot use Shop{} (value of struct type Shop) as api.StrictServerInterface value in argument to api.NewStrictHandler: Shop does not implement api.StrictServerInterface (missing method CreateTea)
```

## Когда использовать

| Критерий | Спецификация первой | Описание из кода (swag, Huma) | gRPC |
|---|---|---|---|
| обсуждение до кода | да | нет | да |
| источник правды | файл | код | файл `.proto` |
| клиент в браузере | да | да | через посредника |
| ручная работа | YAML | аннотации | описание сообщений |

## Попробуйте сами

<details>
<summary>Добавьте в спецификацию `DELETE /teas/{id}` с ответами 204 и 404 и создайте код.</summary>


Сборка сломается, пока у `Shop` нет метода `DeleteTea`. Список работ составил компилятор.


</details>

<details>
<summary>Отправьте чай с ценой `-5`.</summary>


Он будет создан: генератор проверяет типы, а `minimum` — нет. Это исправляет [продвинутая теория](advanced.ru.md).


</details>

## Ошибки новичка

- ❌ Править `api.gen.go` → ✅ менять YAML и создавать заново.
- ❌ Описывать только ответ 200 → ✅ все коды, которые возвращает сервер.
- ❌ Считать ограничения проверенными → ✅ middleware проверки.
- ❌ Не хранить спецификацию в репозитории → ✅ рядом с кодом, правки через PR.

## Итоги

- Контракт — общий чертёж для сервера и клиентов.
- Генератор берёт на себя разбор, типы и клиента.
- Компилятор проверяет полноту, но не ограничения значений.

**Дальше:** созданный клиент пользуется `http.Client`. Как настроить его, чтобы чужой сбой не стал вашим, — [модуль 08](../08-http-client/overview.ru.md).

## Связанные материалы

- [Валидация и ошибки](../05-validation-and-errors/overview.ru.md)
- [OpenAPI в Rust](../../../rust-web/modules/07-openapi/overview.ru.md)

## Источники

- [oapi-codegen](https://github.com/oapi-codegen/oapi-codegen)
- [OpenAPI 3.0.3](https://spec.openapis.org/oas/v3.0.3.html)
