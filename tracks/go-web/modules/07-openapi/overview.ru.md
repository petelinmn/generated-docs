---
title: "07 · Контракт и OpenAPI"
lang: ru
track: go-web
kind: module
doc: overview
slug: 07-openapi
part: 2
levels: [1, 2, 3, 4]
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# 07 · Контракт и OpenAPI

🌐 **Русский** · [English](overview.en.md)

> Контракт — файл, в котором записано, что API принимает и что отвечает. Если из него создаётся код, разойтись с сервером ему трудно.

## Коротко

Модуль описывает API лавки в OpenAPI, создаёт из файла сервер и клиента на Go и проверяет запросы по тому же файлу.

## Ключевые идеи

- Спецификация пишется первой, её обсуждают до кода.
- `oapi-codegen` создаёт типы, интерфейс сервера и клиента.
- Пропущенную операцию находит компилятор.
- Ограничения (`minimum`, `minLength`) проверяет отдельная middleware.
- Ломающие изменения ищет программа, а не внимательный коллега.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Подход |
|---|---|
| API для другой команды или мобильного приложения | OpenAPI, спецификация первой |
| внутренний вызов между своими сервисами | OpenAPI или [gRPC](../../../grpc-and-protobuf/overview.ru.md) |
| клиент сам выбирает поля | [GraphQL](../../../graphql/overview.ru.md) |
| страница с HTML от того же сервера | контракт не нужен |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | спецификация, генерация, сервер и клиент |
| [2. Продвинутая теория](advanced.ru.md) | проверка запросов, ломающие изменения, CI |
| [3. Экспертная теория](expert.ru.md) | параметры генератора, типы, версии, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 07-openapi level 5` |
| 6. Тесты | пока не создан — `/learn go-web 07-openapi level 6` |

## Связанные материалы

- [Валидация и ошибки](../05-validation-and-errors/overview.ru.md)
- [OpenAPI в Rust](../../../rust-web/modules/07-openapi/overview.ru.md)
