---
title: "SDK провайдеров: экспертная теория"
lang: ru
track: llm
kind: library
doc: expert
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# SDK провайдеров: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что настраивается у клиента

| Параметр | Назначение |
|---|---|
| `api_key` | ключ, иначе из окружения |
| `base_url` | другой адрес: шлюз, локальный сервер |
| `max_retries` | число повторов, по умолчанию 2 |
| `timeout` | тайм-аут запроса |
| `default_headers` | заголовки ко всем запросам |
| `http_client` | свой HTTP-клиент: прокси, тестовый транспорт |

Для одного вызова настройки меняет `client.with_options(...)`.

## Исключения

| Класс | Когда |
|---|---|
| `APIConnectionError`, `APITimeoutError` | сеть, тайм-аут |
| `BadRequestError` (400) | неверный запрос |
| `AuthenticationError` (401), `PermissionDeniedError` (403) | ключ и права |
| `NotFoundError` (404) | нет модели или ресурса |
| `RateLimitError` (429) | лимит |
| `InternalServerError` (5xx) | сбой на стороне сервера |

Общий предок ответов с кодом — `APIStatusError`. Логируйте `request_id` для обращения в поддержку.

## Подвохи

- Повторы SDK **умножаются** на ваши собственные: 3 ваших × 3 попытки SDK = 9 запросов.
- Повтор после тайм-аута может оплатить генерацию дважды.
- Поля `usage` называются по-разному: `input_tokens` и `prompt_tokens`.
- Один и тот же промпт на другой модели ведёт себя иначе — смена провайдера требует evals.
- Объекты ответов — pydantic-модели: для JSON используйте `model_dump()`.

## Компромиссы

| Подход | Плюсы | Минусы |
|---|---|---|
| SDK напрямую | все возможности сразу | привязка к провайдеру |
| Своя прослойка | контроль и тестируемость | поддержка вручную |
| Агрегатор | много провайдеров | отстаёт от новых возможностей, ещё одна зависимость |

## Вопросы с собеседований

<details><summary>1. Где задаются системные инструкции у двух провайдеров?</summary>

`system` и `instructions`.

→ [основы](basics.ru.md#один-запрос-в-двух-sdk)

</details>

<details><summary>2. Что значит «OpenAI-совместимый» сервер?</summary>

Он повторяет формат запросов, обычно не полностью.

→ [основы](basics.ru.md#chat-completions)

</details>

<details><summary>3. Что SDK повторяет сам?</summary>

Временные ошибки, но не 400.

→ [продвинутая](advanced.ru.md#повторы-и-тайм-ауты)

</details>

<details><summary>4. Зачем прослойка?</summary>

Не размазывать различия провайдеров по коду и упростить тесты.

→ [продвинутая](advanced.ru.md#тонкая-прослойка)

</details>

<details><summary>5. Как не превысить лимиты при пакетной обработке?</summary>

Ограничить параллелизм семафором.

→ [продвинутая](advanced.ru.md#параллельные-запросы)

</details>

<details><summary>6. Как поменять тайм-аут для одного запроса?</summary>

`with_options(timeout=...)`.

→ [эксперт](expert.ru.md#что-настраивается-у-клиента)

</details>

<details><summary>7. Какой общий класс у ошибок с HTTP-кодом?</summary>

`APIStatusError`.

→ [эксперт](expert.ru.md#исключения)

</details>

<details><summary>8. Чем опасны собственные повторы поверх SDK?</summary>

Попытки перемножаются.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>9. Почему повтор после тайм-аута может стоить дважды?</summary>

Первый запрос мог выполниться на сервере.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Минус агрегаторов?</summary>

Отставание от новых возможностей провайдеров.

→ [эксперт](expert.ru.md#компромиссы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Работа с API](../../modules/03-llm-apis/overview.ru.md)
- [15 · LLM в production](../../modules/15-production/overview.ru.md)
- [Anthropic SDK](../../../claude/libraries/anthropic-sdk/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)

## Источники

- [Anthropic Python SDK](https://github.com/anthropics/anthropic-sdk-python)
- [OpenAI Python SDK](https://github.com/openai/openai-python)
- [Anthropic API errors](https://platform.claude.com/docs/en/api/errors)
- [OpenAI error codes](https://platform.openai.com/docs/guides/error-codes)
- [OpenAI Responses API](https://platform.openai.com/docs/api-reference/responses)
