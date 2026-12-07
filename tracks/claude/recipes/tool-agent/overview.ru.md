---
title: "Агент с инструментами"
lang: ru
track: claude
kind: recipe
doc: overview
slug: tool-agent
part: 2
levels: [1, 2, 3, 4]
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Агент с инструментами

🌐 **Русский** · [English](overview.en.md)

> Рецепт: агент, который сам решает, какие функции вызвать, а ваш код безопасно их выполняет.

## Коротко

Модель не выполняет код: она **просит** вызвать инструмент блоком `tool_use`. Ваша программа выполняет функцию и возвращает `tool_result`; цикл повторяется, пока модель не ответит текстом. Надёжный агент добавляет: ошибки как `is_error`, проверку аргументов, лимит шагов и подтверждение действий, меняющих данные. Примеры выполнены настоящим SDK против поддельного транспорта: решения «модели» заданы заранее.

## Ключевые идеи

- Инструмент = имя, описание, JSON-схема входа и ваша функция.
- На каждый `tool_use` — ровно один `tool_result` с тем же id.
- Все результаты одного ответа — в одном сообщении `user`.
- Ошибка инструмента — это информация для модели, а не падение программы.
- Лимит шагов защищает от зацикливания и счёта за него.
- Права проверяет код, а не модель.

## Минимальный пример

```python
from agent import run_agent
from fake import FakeAPI, message, text, tool_use

api = FakeAPI(
    message([text("Let me check."), tool_use("t1", "get_stock", {"sku": "A1"})], stop_reason="tool_use"),
    message([text("There are 3 units of A1.")]))
answer, messages = run_agent(api.client(), "How many A1 do we have?")
print(answer)
for m in messages:
    kinds = [b["type"] if isinstance(b, dict) else b.type for b in m["content"]] if isinstance(m["content"], list) else "text"
    print(m["role"], kinds)
print(api.requests[1]["messages"][-1]["content"])
```

```text
There are 3 units of A1.
user text
assistant ['text', 'tool_use']
user ['tool_result']
assistant ['text']
[{'type': 'tool_result', 'tool_use_id': 't1', 'content': '{"sku": "A1", "in_stock": 3}'}]
```

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| Один структурированный ответ | structured outputs |
| Несколько своих функций | этот цикл или tool runner |
| Работа с файлами и командами как в Claude Code | Agent SDK |
| Инструменты нужны многим приложениям | MCP-сервер |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | описание инструментов и цикл tool_use → tool_result |
| [2. Продвинутая теория](advanced.ru.md) | ошибки, параллельные вызовы, ограничения, подтверждения |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn claude tool-agent level 5` |
| 6. Тесты | пока не создан — `/learn claude tool-agent level 6` |

## Связанные материалы

- [07 · Tool use](../../modules/07-tool-use/overview.ru.md)
- [12 · Агенты и subagents](../../modules/12-agents/overview.ru.md)
- [16 · Security и compliance](../../modules/16-security/overview.ru.md)
- [Чат с Claude](../chat-with-history/overview.ru.md)
