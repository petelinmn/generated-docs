---
title: "07 · Контракт и OpenAPI: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# 07 · Контракт и OpenAPI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Что создаёт генератор

| Параметр `generate` | Результат |
|---|---|
| `models` | структуры схем и параметров |
| `std-http-server` | маршруты для `ServeMux` |
| `chi-server`, `gin-server`, `echo-server` | то же для фреймворков |
| `strict-server` | методы «структура на входе, ответ на выходе» |
| `client` | клиент; `…WithResponse` разбирает тела |
| `embedded-spec` | спецификация внутри программы, `GetSpec()` |

Расширения в YAML: `x-go-type` подставляет свой тип, `x-go-name` — имя, `x-oapi-codegen-extra-tags` добавляет теги.

## Как типы попадают в Go

| OpenAPI | Go |
|---|---|
| обязательное поле | значение |
| необязательное | указатель и `omitempty` |
| `nullable` | указатель; отсутствие и `null` не различаются без настройки `nullable-type` |
| `format: int64`, `uuid`, `date-time` | `int64`, `openapi_types.UUID`, `time.Time` |
| `oneOf` | структура с методами `As…`, `From…` |
| `additionalProperties: true` | `map` в поле `AdditionalProperties` |

## Версии API

- Совместимые изменения версии не требуют.
- Несовместимые: новый путь `/v2` или новая операция рядом со старой.
- Старую отмечают `deprecated: true`, срок сообщают заголовками `Deprecation` и `Sunset` и следят, кто ею пользуется.

## Подвохи

- Генератор читает 3.0 полнее, чем 3.1: проверяйте поддержку до выбора версии.
- `required` не запрещает пустую строку: нужен `minLength: 1`.
- `additionalProperties: false` вместе с `allOf` отклоняет поля соседней схемы: объект не должен описывать «только мои поля», если его расширяют. Здесь это касается `Tea` при проверке ответов.
- Обработчик `strict` не видит `http.Request`: заголовки, IP и пользователя передают через `context` или параметры контракта.
- Проверка ответов дорога: включайте её в тестах.
- Открытая спецификация показывает внутренние адреса: держите их в отдельном файле.

## Вопросы с собеседований

<details>
<summary>Чем spec-first отличается от code-first?</summary>


Источник правды — файл, согласованный до кода, а не аннотации.


</details>

<details>
<summary>Что проверяет `oapi-codegen` сам?</summary>


Типы и наличие обязательных параметров; ограничения схем — нет.


</details>

<details>
<summary>Как не дать спецификации отстать?</summary>


Создавать код в CI и сравнивать с Git, проверять ответы в тестах.


</details>

<details>
<summary>Какие изменения ломают клиентов?</summary>


Новое обязательное поле запроса, удаление поля ответа, сужение пределов.


</details>

<details>
<summary>Хранить ли созданный код в Git?</summary>


Да: сборка не требует генератора, изменения видны в PR.


</details>

<details>
<summary>Почему необязательное поле — указатель?</summary>


Чтобы отличить отсутствие от нулевого значения.


</details>

<details>
<summary>Когда лучше gRPC?</summary>


Внутренние сервисы, потоки, строгие типы, много языков.


</details>

<details>
<summary>Как описать ошибки?</summary>


Общая схема `application/problem+json` для всех операций.


</details>

<details>
<summary>Как протестировать клиента без сервера?</summary>


Созданный интерфейс сервера реализовать заглушкой или поднять mock по файлу.


</details>

<details>
<summary>Как убрать старую операцию?</summary>


Пометить, измерить использование, предупредить, удалить.


</details>

## Чек-лист code review

- Изменён YAML, а не созданный код.
- Описаны все ответы с ошибками.
- Есть пределы длины и размера.
- Проверка ломающих изменений прошла.
- `operationId` понятны и постоянны.

## Связанные материалы

- [Валидация и ошибки](../05-validation-and-errors/overview.ru.md)
- [OpenAPI в Rust](../../../rust-web/modules/07-openapi/overview.ru.md)

## Источники

- [oapi-codegen: configuration](https://github.com/oapi-codegen/oapi-codegen/blob/main/README.md)
- [RFC 8594: Sunset](https://www.rfc-editor.org/rfc/rfc8594)
