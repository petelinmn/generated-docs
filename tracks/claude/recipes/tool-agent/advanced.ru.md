---
title: "Агент с инструментами: продвинутая теория"
lang: ru
track: claude
kind: recipe
doc: advanced
slug: tool-agent
part: 2
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Агент с инструментами: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Несколько вызовов и ошибки

```python
from agent import run_agent
from fake import FakeAPI, message, text, tool_use

api = FakeAPI(
    message([tool_use("t1", "get_stock", {"sku": "A1"}), tool_use("t2", "get_stock", {"sku": "ZZ"})],
            stop_reason="tool_use"),
    message([text("A1: 3. ZZ does not exist.")]))
answer, _ = run_agent(api.client(), "Stock of A1 and ZZ?")
for result in api.requests[1]["messages"][-1]["content"]:
    print(result)
print(answer)
```

```text
{'type': 'tool_result', 'tool_use_id': 't1', 'content': '{"sku": "A1", "in_stock": 3}'}
{'type': 'tool_result', 'tool_use_id': 't2', 'content': "ValueError: unknown sku 'ZZ'", 'is_error': True}
A1: 3. ZZ does not exist.
```

Оба результата отправлены одним сообщением; неудачный помечен `is_error`.

## Проверка аргументов

Схема не гарантирует разумные значения, поэтому функция проверяет сама:

```python
from agent import run_agent
from fake import FakeAPI, message, text, tool_use

api = FakeAPI(
    message([tool_use("t1", "create_order", {"sku": "A1", "qty": 500})], stop_reason="tool_use"),
    message([text("I can order at most 10 units.")]))
answer, _ = run_agent(api.client(), "Order 500 of A1", approve=lambda n, a: True)
print(api.requests[1]["messages"][-1]["content"][0])
print(answer)
```

```text
{'type': 'tool_result', 'tool_use_id': 't1', 'content': 'ValueError: qty must be between 1 and 10', 'is_error': True}
I can order at most 10 units.
```

Режим `strict: true` в определении инструмента гарантирует соответствие схеме, но не бизнес-правилам.

> ⚠️ Проверить: `strict: true` здесь не проверялся (поведение на стороне API).

## Подтверждение опасных действий

```python
from agent import run_agent
from fake import FakeAPI, message, text, tool_use

def script():
    return FakeAPI(
        message([tool_use("t1", "create_order", {"sku": "B2", "qty": 5})], stop_reason="tool_use"),
        message([text("done")]))

for decision in (False, True):
    api = script()
    run_agent(api.client(), "Order 5 of B2", approve=lambda name, args: decision)
    print(decision, "->", api.requests[1]["messages"][-1]["content"][0]["content"])
```

```text
False -> PermissionError: the user rejected this action
True -> {"ordered": 5, "sku": "B2"}
```

Отказ возвращается модели как ошибка инструмента, и она может объяснить это пользователю.

## Лимит шагов

```python
from agent import run_agent
from fake import FakeAPI, message, tool_use

loop = message([tool_use("t", "get_stock", {"sku": "A1"})], stop_reason="tool_use")
api = FakeAPI(*[loop] * 10)
try:
    run_agent(api.client(), "loop forever", max_steps=3)
except RuntimeError as e:
    print(e, "after", len(api.requests), "requests")
```

```text
step limit reached after 3 requests
```

## Tool runner

SDK может вести цикл сам: схема строится из сигнатуры и docstring.

```python
from anthropic import beta_tool
from fake import FakeAPI, message, text, tool_use

@beta_tool
def get_stock(sku: str) -> str:
    """Return how many units of a product are in stock.

    Args:
        sku: Product code.
    """
    return "3"

api = FakeAPI(message([tool_use("t1", "get_stock", {"sku": "A1"})], stop_reason="tool_use"),
              message([text("3 units")]))
runner = api.client().beta.messages.tool_runner(
    model="claude-sonnet-5-5", max_tokens=1024, tools=[get_stock],
    messages=[{"role": "user", "content": "A1?"}])
final = runner.until_done()
print(final.content[0].text)
print(api.requests[0]["tools"][0]["input_schema"])
```

```text
3 units
{'additionalProperties': False, 'properties': {'sku': {'description': 'Product code.', 'title': 'Sku', 'type': 'string'}}, 'required': ['sku'], 'type': 'object'}
```

Это beta-интерфейс. Свой цикл нужен, когда требуется особая логика подтверждений, логирования или остановки.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · Tool use](../../modules/07-tool-use/overview.ru.md)
- [12 · Агенты и subagents](../../modules/12-agents/overview.ru.md)
- [16 · Security и compliance](../../modules/16-security/overview.ru.md)
- [Чат с Claude](../chat-with-history/overview.ru.md)

## Источники

- [Tool use overview](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview)
- [Define tools](https://platform.claude.com/docs/en/agents-and-tools/tool-use/define-tools)
- [Handle tool calls](https://platform.claude.com/docs/en/agents-and-tools/tool-use/handle-tool-calls)
- [Python SDK helpers](https://github.com/anthropics/anthropic-sdk-python/blob/main/helpers.md)
