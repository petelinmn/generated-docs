---
title: "Упражнения: 11 · OpenAPI и контракт"
lang: ru
track: rest
kind: module
doc: exercises
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 11 · OpenAPI и контракт

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения дополняют файл из [базовой теории](basics.ru.md) и проверяются линтером.

## 1. 🟢 Ещё один ответ

**Задача:** опишите `401` для `GET /products/{id}`.

<details><summary>Подсказка</summary>

Используйте готовый ответ из `components`.

</details>

<details><summary>Решение</summary>

```yaml
        "401":
          $ref: "#/components/responses/Problem"
```

</details>

## 2. 🟡 Модель ввода

**Задача:** схема нового товара: имя и цена обязательны, цена положительная, лишние поля запрещены.

<details><summary>Подсказка</summary>

`required`, `minimum`, `additionalProperties`.

</details>

<details><summary>Решение</summary>

```yaml
    NewProduct:
      type: object
      additionalProperties: false
      required: [name, price]
      properties:
        name:
          type: string
          minLength: 1
        price:
          type: integer
          minimum: 1
```

</details>

## 3. 🔴 Операция создания

**Задача:** добавьте `POST /products` с ответами `201` (с `Location`) и `422`.

<details><summary>Подсказка</summary>

`requestBody` ссылается на `NewProduct`.

</details>

<details><summary>Решение</summary>

```yaml
  /products:
    post:
      operationId: createProduct
      summary: Create a product
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: "#/components/schemas/NewProduct"
      responses:
        "201":
          description: Created
          headers:
            Location:
              schema:
                type: string
          content:
            application/json:
              schema:
                $ref: "#/components/schemas/Product"
        "422":
          $ref: "#/components/responses/Problem"
```

Вместе со схемой из упражнения 2 линтер принимает документ.

</details>
