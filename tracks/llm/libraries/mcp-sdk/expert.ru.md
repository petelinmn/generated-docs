---
title: "MCP SDK: экспертная теория"
lang: ru
track: llm
kind: library
doc: expert
slug: mcp-sdk
part: 2
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# MCP SDK: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что объявляет сервер

| Примитив | Декоратор | Кто выбирает |
|---|---|---|
| Tool | `@mcp.tool()` | модель |
| Resource | `@mcp.resource(uri)` | приложение |
| Prompt | `@mcp.prompt()` | пользователь |

Клиент в свою очередь может предоставлять серверу возможности, например запрос данных у пользователя (elicitation).

## Транспорты

| Транспорт | Где | Аутентификация |
|---|---|---|
| stdio | локальный процесс на той же машине | права процесса, секреты через окружение |
| Streamable HTTP | удалённый сервер | по спецификации авторизации MCP (OAuth) |
| in-process | тесты | не нужна |

Более ранний транспорт HTTP+SSE считается устаревшим.

> ⚠️ Проверить: Streamable HTTP и авторизация здесь не запускались.

## Подвохи

- `print` в stdio-сервере ломает протокол.
- Описания инструментов чужого сервера попадают в контекст модели и могут содержать инструкции (tool poisoning).
- Много инструментов расходуют контекст и путают выбор.
- Относительные пути в конфигурации сервера зависят от того, откуда его запустил клиент.
- Основные версии SDK несовместимы по именам (в 2.x — `MCPServer`, в 1.x — `FastMCP`): фиксируйте версию.

## Безопасность хоста

1. Подключайте только проверенные серверы и фиксируйте их версии.
2. Показывайте пользователю вызов перед действием с последствиями.
3. Проверяйте аргументы на стороне сервера, даже если схема есть.
4. Результат инструмента — недоверенные данные.
5. Давайте серверу минимальные права и отдельные ключи.

## Вопросы с собеседований

<details><summary>1. Откуда берётся схема инструмента?</summary>

Из аннотаций типов и docstring.

→ [основы](basics.ru.md#сервер)

</details>

<details><summary>2. Зачем in-process клиент?</summary>

Тестировать сервер без процесса и сети.

→ [основы](basics.ru.md#клиент)

</details>

<details><summary>3. Как клиент узнаёт об ошибке инструмента?</summary>

По `is_error` в результате.

→ [основы](basics.ru.md#ошибки)

</details>

<details><summary>4. Что нужно, чтобы отдать MCP-инструмент модели?</summary>

Переложить имя, описание и схему в формат API.

→ [продвинутая](advanced.ru.md#инструменты-mcp-в-формате-модели)

</details>

<details><summary>5. Кто выполняет вызов инструмента?</summary>

Приложение-хост.

→ [продвинутая](advanced.ru.md#агентный-цикл)

</details>

<details><summary>6. Куда писать логи stdio-сервера?</summary>

В stderr.

→ [продвинутая](advanced.ru.md#stdio-транспорт)

</details>

<details><summary>7. Кто выбирает resources?</summary>

Приложение.

→ [эксперт](expert.ru.md#что-объявляет-сервер)

</details>

<details><summary>8. Какой транспорт для удалённого сервера?</summary>

Streamable HTTP.

→ [эксперт](expert.ru.md#транспорты)

</details>

<details><summary>9. Что такое tool poisoning?</summary>

Вредные инструкции в описании инструмента.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Зачем проверять аргументы при наличии схемы?</summary>

Клиент и модель недоверенны, схема не проверяет права и смысл.

→ [эксперт](expert.ru.md#безопасность-хоста)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [09 · Model Context Protocol](../../modules/09-mcp/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)
- [Свой MCP-сервер](../../recipes/mcp-server/overview.ru.md)
- [MCP SDK для Claude](../../../claude/libraries/mcp-sdk/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)

## Источники

- [MCP specification](https://modelcontextprotocol.io/specification)
- [MCP Python SDK](https://github.com/modelcontextprotocol/python-sdk)
- [Build an MCP server](https://modelcontextprotocol.io/docs/develop/build-server)
- [Security best practices](https://modelcontextprotocol.io/docs/tutorials/security/security_best_practices)
