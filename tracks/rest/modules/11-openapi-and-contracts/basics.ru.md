---
title: "11 · OpenAPI и контракт: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 11 · OpenAPI и контракт: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [05 · Представления](../05-representations/basics.ru.md), [06 · Ошибки](../06-errors/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Мобильная команда «Лавки чая» спрашивает: цена — число или строка? Что придёт, если товара нет? Ответы в переписке устаревают через неделю. К концу модуля читатель умеет читать и писать описание OpenAPI и проверять его инструментом.

## Подготовка

Нужен Node.js. Линтер Redocly CLI запускается без установки через `npx`; проверено с версией 2.99.0.

## Модель: чертёж

Строители, электрики и заказчик смотрят в один чертёж, а не пересказывают друг другу дом. **OpenAPI** — такой чертёж для HTTP API.

```mermaid
flowchart LR
  S["openapi.yaml"] --> D["documentation"]
  S --> C["client code"]
  S --> M["mock server"]
  S --> T["contract tests"]
  S --> L["linter"]
```

## Описание одного адреса

Сохраните в `openapi.yaml`:

```yaml
openapi: 3.1.0
info:
  title: Tea shop API
  version: 1.0.0
  license:
    name: MIT
    identifier: MIT
servers:
  - url: https://api.tea.example
security:
  - bearer: []
paths:
  /products/{id}:
    get:
      operationId: getProduct
      summary: Get one product
      parameters:
        - name: id
          in: path
          required: true
          schema:
            type: integer
            minimum: 1
      responses:
        "200":
          description: The product
          content:
            application/json:
              schema:
                $ref: "#/components/schemas/Product"
        "404":
          $ref: "#/components/responses/Problem"
components:
  securitySchemes:
    bearer:
      type: http
      scheme: bearer
  schemas:
    Product:
      type: object
      required: [id, name, price]
      properties:
        id:
          type: integer
        name:
          type: string
        price:
          type: integer
          description: Price in cents
    Problem:
      type: object
      properties:
        type:
          type: string
        title:
          type: string
        status:
          type: integer
  responses:
    Problem:
      description: Error
      content:
        application/problem+json:
          schema:
            $ref: "#/components/schemas/Problem"
```

Что здесь что:

| Раздел | Содержимое |
|---|---|
| `openapi` | версия самой спецификации |
| `info` | название и версия вашего API |
| `servers` | базовые адреса |
| `paths` | адреса и операции над ними |
| `components` | переиспользуемые схемы, ответы, схемы защиты |
| `security` | какая защита действует по умолчанию |

`{id}` в пути объявляется параметром с `in: path` и обязательно `required: true`. `schema` описывает форму данных на языке **JSON Schema**: тип, обязательные поля, ограничения. `$ref` — ссылка на часть документа, чтобы не повторять её. `operationId` — имя операции; генераторы делают из него имена методов.

## Проверка

```bash
npx @redocly/cli lint openapi.yaml
```

```text
openapi.yaml: validated in 62ms

Woohoo! Your API description is valid. 🎉
```

Теперь испортите файл: уберите строку с `operationId`, добавьте `stock` в `required`, а в ссылке напишите `Produkt` вместо `Product`. Линтер находит одну ошибку и три предупреждения:

| Правило | Что значит |
|---|---|
| `no-unresolved-refs` (ошибка) | ссылка ведёт в никуда |
| `operation-operationId` | у операции нет имени |
| `no-required-schema-properties-undefined` | обязательное поле не описано |
| `no-unused-components` | схема `Product` больше не используется |

Линтер проверяет описание, а не сервер: правильный документ может не соответствовать тому, что сервер отвечает на деле. Это проверяют **контрактные тесты**: шлют запросы и сверяют ответы со схемой.

## С какой стороны начинать

**Design-first:** команды согласуют описание, потом пишут код; клиент работает с заглушкой, не дожидаясь сервера. **Code-first:** описание строится из кода и аннотаций; оно не отстаёт от кода, но обсуждать интерфейс до реализации труднее. В обоих случаях описание хранят в репозитории и проверяют автоматически.

## Когда использовать

| Формат | Для чего |
|---|---|
| OpenAPI | HTTP API запрос-ответ |
| AsyncAPI | сообщения и события |
| [Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md) | gRPC, код из описания обязателен |
| [Схема GraphQL](../../../graphql/overview.ru.md) | GraphQL |
| Страница в вики | только объяснения, не контракт |

## Попробуйте сами

<details>
<summary>Уберите required: true у параметра id. Что скажет линтер?</summary>

Лишь предупреждение, а документ назовёт корректным — хотя спецификация требует `required: true` у параметра пути. Уровни правил настраиваются, и это правило стоит сделать ошибкой.

</details>

<details>
<summary>Замените type: integer у price на type: string. Заметит ли линтер?</summary>

Нет: документ остаётся верным. Что цена на самом деле число, узнает только контрактный тест или клиент.

</details>

<details>
<summary>Добавьте необязательное поле description в Product. Сломает ли это клиентов?</summary>

Клиентов, игнорирующих незнакомые поля, нет. Подробнее — в [следующем модуле](../12-versioning-and-evolution/basics.ru.md).

</details>

## Ошибки новичка

- ❌ Описаны только успешные ответы → ✅ и ошибки.
- ❌ Копии одной схемы в разных местах → ✅ `$ref`.
- ❌ Описание пишут один раз и забывают → ✅ проверка в CI.
- ❌ «Линтер прошёл — API соответствует» → ✅ нужны тесты.

## Итоги

- OpenAPI описывает адреса, данные и защиту в машиночитаемом виде.
- `components` и `$ref` убирают повторы.
- Линтер проверяет документ, контрактные тесты — сервер.
- Начинать можно с описания или с кода, но проверять нужно всегда.

**Дальше:** контракт есть, а требования меняются: цене нужна валюта. Как менять API, не ломая клиентов, — в модуле [12 · Версионирование и эволюция](../12-versioning-and-evolution/basics.ru.md).

## Связанные материалы

- [OpenAPI и версионирование в ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/basics.ru.md)

## Источники

- [OpenAPI Specification 3.1.1](https://spec.openapis.org/oas/v3.1.1.html)
- [Redocly CLI: lint](https://redocly.com/docs/cli/commands/lint)
