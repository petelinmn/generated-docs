---
title: "Извлечение структурированных данных"
lang: ru
track: claude
kind: recipe
doc: overview
slug: structured-extraction
part: 2
levels: [1, 2, 3, 4]
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Извлечение структурированных данных

🌐 **Русский** · [English](overview.en.md)

> Рецепт: превратить свободный текст в проверенный объект с нужными полями.

## Коротко

**Structured outputs** заставляют ответ соответствовать JSON-схеме; в Python SDK схему задают pydantic-моделью, а `messages.parse()` возвращает готовый объект. Но схема гарантирует **форму**, а не **правду**: суммы, даты и ссылки на документ проверяет ваш код, сомнительные случаи уходят на ручную проверку, а качество измеряют на размеченной выборке. Примеры выполнены настоящим SDK с заранее заданными ответами.

## Ключевые идеи

- Схема в коде — один источник истины для запроса и проверки.
- Разрешайте `null`, чтобы модели не пришлось выдумывать.
- Проверяйте `stop_reason`: обрезанный JSON не разобрать.
- Бизнес-правила — отдельной функцией.
- Одна повторная попытка с описанием проблемы, затем человек.
- Измеряйте точность по полям.

## Минимальный пример

```python
import json
from schema import Invoice
from fake import FakeAPI, message, text

DOC = "Invoice INV-7 dated 2026-11-03. 2 x Keyboard at 40.00 EUR. Total 80.00 EUR."
answer = {"number": "INV-7", "issued": "2026-11-03", "currency": "EUR",
          "lines": [{"name": "Keyboard", "qty": 2, "price": 40.0}], "total": 80.0, "due": None}

api = FakeAPI(message([text(json.dumps(answer))]))
reply = api.client().messages.parse(
    model="claude-sonnet-5-5", max_tokens=2048, output_format=Invoice,
    messages=[{"role": "user", "content": f"Extract the invoice.\n<document>{DOC}</document>"}])
invoice = reply.parsed_output
print(type(invoice).__name__, invoice.number, invoice.issued, invoice.total)
sent = api.requests[0]["output_config"]["format"]
print(sent["type"], sent["schema"]["required"], sent["schema"]["additionalProperties"])
```

```text
Invoice INV-7 2026-11-03 80.0
json_schema ['number', 'issued', 'currency', 'lines', 'total', 'due'] False
```

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| Поля из писем, счетов, анкет | structured outputs |
| Строго формальный формат | обычный парсер, без модели |
| Нужны ссылки на источник | citations (отдельно от structured outputs) |
| Тысячи документов не срочно | Message Batches |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схема, structured outputs, проверка результата |
| [2. Продвинутая теория](advanced.ru.md) | валидация правил, повтор, citations, пакетная обработка, оценка качества |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn claude structured-extraction level 5` |
| 6. Тесты | пока не создан — `/learn claude structured-extraction level 6` |

## Связанные материалы

- [04 · Structured outputs](../../modules/04-structured-output/overview.ru.md)
- [06 · Работа с документами](../../modules/06-documents-and-citations/overview.ru.md)
- [14 · Batch, evals и надёжность](../../modules/14-evals/overview.ru.md)
