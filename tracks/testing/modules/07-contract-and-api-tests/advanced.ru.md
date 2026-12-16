---
title: "Контрактные и API-тесты: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 07-contract-and-api-tests
part: 2
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
versions: "Python 3.15, FastAPI 0.168, jsonschema 4.26"
status: draft
updated: 2026-12-16
---

# Контрактные и API-тесты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Consumer-driven contracts

В Pact потребитель пишет тест против мок-сервера; из взаимодействий получается файл контракта; поставщик воспроизводит эти запросы у себя. **Pact Broker** хранит контракты и результаты, а `can-i-deploy` отвечает, можно ли выкатывать версию.

```python
# Pact idea, simplified pseudo-code
(pact.upon_receiving("a paid order")
     .given("order 7 exists")
     .with_request("GET", "/orders/7")
     .will_respond_with(200)
     .with_body({"id": 7, "status": "paid"}))
```

> ⚠️ Проверить: этот фрагмент не запускался; точные имена методов зависят от версии `pact-python`.

## OpenAPI

FastAPI строит описание из кода:

```python
from provider import app

schema = app.openapi()
print(schema["openapi"])
for path, operations in schema["paths"].items():
    print(path, list(operations))
```

```text
3.1.0
/orders/{order_id} ['get']
```

По схеме генерируют клиентов и проверяют ответы. Schemathesis по OpenAPI сам создаёт запросы.

## Сравнение версий схемы

```python
def breaking_changes(old: dict, new: dict) -> list[str]:
    problems = []
    for name in old["required"]:
        if name not in new["properties"]:
            problems.append(f"removed field: {name}")
        elif new["properties"][name] != old["properties"][name]:
            problems.append(f"changed type: {name}")
    return problems


old = {"required": ["id", "total"], "properties": {"id": "integer", "total": "integer"}}
new = {"properties": {"id": "string", "amount": "integer"}}
print(breaking_changes(old, new))
```

```text
['changed type: id', 'removed field: total']
```

Такую проверку в CI делают готовыми инструментами: `oasdiff` для OpenAPI, `buf breaking` для protobuf.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Pact: How Pact works](https://docs.pact.io/getting_started/how_pact_works)
- [OpenAPI Specification](https://spec.openapis.org/oas/latest.html)
- [jsonschema](https://python-jsonschema.readthedocs.io/en/stable/)
- [Schemathesis](https://schemathesis.readthedocs.io/)
