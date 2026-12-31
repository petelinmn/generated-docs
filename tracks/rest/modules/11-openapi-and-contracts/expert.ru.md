---
title: "11 · OpenAPI и контракт: экспертная теория"
lang: ru
track: rest
kind: module
doc: expert
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 11 · OpenAPI и контракт: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

## Под капотом

С версии 3.1 объект схемы — это JSON Schema 2020-12; в 3.0 был урезанный диалект с `nullable: true`. Последняя линия спецификации — 3.2 (2025): добавлены, в частности, метод `QUERY` и описание потоковых ответов. Поддержка новых версий в инструментах отстаёт, поэтому пример использует 3.1.

## Справочник

| Где параметр | `in` |
|---|---|
| в пути | `path` |
| в строке запроса | `query` |
| в заголовке | `header` |
| в cookie | `cookie` |

| `securitySchemes.type` | Что |
|---|---|
| `http` | `basic`, `bearer` |
| `apiKey` | ключ в заголовке, запросе или cookie |
| `oauth2` | потоки и scope |
| `openIdConnect` | адрес метаданных |
| `mutualTLS` | клиентский сертификат (с 3.1) |

## Подвохи

### Пустой security

`security: []` у операции снимает защиту по умолчанию. Это нужно для публичных адресов и опасно при копировании.

### allOf и additionalProperties

`additionalProperties: false` внутри одной части `allOf` не знает о свойствах другой и отклоняет их. В 3.1 для этого есть `unevaluatedProperties`.

### format не проверяет сам

`format: email` в JSON Schema 2020-12 по умолчанию — пометка: валидатор не обязан отклонять неверную строку.

### YAML подставляет типы

Версия `1.0` без кавычек станет числом, коды ответа лучше писать строками: `"200"`.

## Чек-лист code review

- [ ] У каждой операции есть `operationId` и описанные ошибки.
- [ ] `required` соответствует тому, что сервер действительно присылает.
- [ ] Изменение не ломает клиентов или осознанно выпускается новой версией.
- [ ] Защита не снята случайно.
- [ ] Примеры соответствуют схемам.

## Компромиссы и альтернативы

Design-first даёт раннее обсуждение и требует дисциплины синхронизации. Code-first дешевле и переносит в контракт случайные решения кода. Строгие схемы ловят ошибки и затрудняют эволюцию. Для внутренних систем с одним языком IDL вроде Protocol Buffers даёт более строгий контракт.

## Вопросы с собеседований

**1. Что такое OpenAPI и чем отличается от Swagger?**

<details><summary>Ответ</summary>

OpenAPI — спецификация; Swagger — прежнее название и набор инструментов.

</details>

**2. Design-first или code-first?**

<details><summary>Ответ</summary>

Зависит от того, нужно ли согласование до кода; в обоих случаях контракт проверяют.

</details>

**3. Зачем $ref?**

<details><summary>Ответ</summary>

Одно определение — одно изменение.

</details>

**4. Как заметить ломающее изменение?**

<details><summary>Ответ</summary>

Сравнить описания версий в CI и прогнать контрактные тесты.

</details>

**5. Что проверяет линтер?**

<details><summary>Ответ</summary>

Документ и соглашения, не поведение сервера.

</details>

**6. Необязательное поле и nullable?**

<details><summary>Ответ</summary>

Первое может отсутствовать, второе присутствует со значением `null`.

</details>

**7. Зачем operationId?**

<details><summary>Ответ</summary>

Устойчивое имя для генераторов и ссылок.

</details>

**8. Вопрос с подвохом: добавление поля в required ответа — ломающее изменение?**

<details><summary>Ответ</summary>

Нет: сервер обещает больше. Ломающим оно будет в схеме запроса.

</details>

**9. Что изменилось в 3.1?**

<details><summary>Ответ</summary>

Полная совместимость с JSON Schema 2020-12.

</details>

**10. Где хранить описание?**

<details><summary>Ответ</summary>

В репозитории рядом с кодом или в общем репозитории контрактов, с ревью изменений.

</details>

## Шпаргалка

```text
openapi, info, servers, security, paths → operation → parameters, requestBody, responses
components → schemas, responses, parameters, securitySchemes   (use $ref)
```

## Связанные материалы

- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [OpenAPI Specification, latest](https://spec.openapis.org/oas/latest.html)
- [JSON Schema: unevaluatedProperties](https://json-schema.org/understanding-json-schema/reference/object#unevaluatedproperties)
