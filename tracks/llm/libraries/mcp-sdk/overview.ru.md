---
title: "MCP SDK"
lang: ru
track: llm
kind: library
doc: overview
slug: mcp-sdk
part: 2
levels: [1, 2, 3, 4]
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# MCP SDK

🌐 **Русский** · [English](overview.en.md)

> Официальные SDK Model Context Protocol: написать сервер инструментов один раз и подключать его к разным приложениям и моделям.

## Коротко

MCP SDK берёт на себя протокол: объявление инструментов, ресурсов и промптов, схемы из аннотаций типов, транспорты stdio и Streamable HTTP, клиентскую сторону. Здесь Python SDK 2.3.0; все примеры выполнены, вместо модели — функция-заглушка. Устройство протокола — в [модуле 09](../../modules/09-mcp/overview.ru.md), подробный разбор SDK для Claude — в треке Claude.

## Ключевые идеи

- Один сервер — много клиентов.
- Схема инструмента строится из сигнатуры, описание — из docstring.
- Ошибка инструмента возвращается результатом с `is_error`.
- Инструменты MCP переводятся в формат любой модели.
- Права и подтверждения — обязанность приложения-хоста.

## Минимальный пример

```python
from mcp.server import MCPServer

mcp = MCPServer("demo")

@mcp.tool()
def add(a: int, b: int) -> int:
    """Add two numbers."""
    return a + b

mcp.run()
```

## Когда использовать и когда нет

| Ситуация | Нужен MCP? |
|---|---|
| Инструменты для чужих клиентов (IDE, ассистенты) | да |
| Общие инструменты нескольких приложений | да |
| Две функции внутри одного сервиса | нет, обычный tool use |
| Публичный API для программ | обычный HTTP API |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сервер и клиент на Python SDK |
| [2. Продвинутая теория](advanced.ru.md) | инструменты MCP в цикле любой модели, ошибки, тесты, транспорты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm mcp-sdk level 5` |
| 6. Тесты | пока не создан — `/learn llm mcp-sdk level 6` |

## Связанные материалы

- [09 · Model Context Protocol](../../modules/09-mcp/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)
- [Свой MCP-сервер](../../recipes/mcp-server/overview.ru.md)
- [MCP SDK для Claude](../../../claude/libraries/mcp-sdk/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
