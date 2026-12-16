---
title: "Контрактные и API-тесты"
lang: ru
track: testing
kind: module
doc: overview
slug: 07-contract-and-api-tests
part: 2
levels: [1, 2, 3, 4]
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
versions: "Python 3.15, FastAPI 0.168, jsonschema 4.26"
status: draft
updated: 2026-12-16
---

# Контрактные и API-тесты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Два сервиса могут проходить свои тесты и ломаться вместе. **Контракт** описывает, что потребитель (consumer) ждёт от поставщика (provider). Поставщик проверяет контракт в своём CI и узнаёт о поломке до релиза.

## Ключевые идеи

- Проверяйте стык без всей системы
- Контракт — только используемое
- Добавлять безопасно, удалять опасно
- Проверяет поставщик в CI
- Схема — общий источник

## Минимальный пример

```python
from fastapi.testclient import TestClient
from jsonschema import validate

from contract import ORDER_V1
from provider import app


def test_provider_keeps_the_consumer_contract():
    response = TestClient(app).get("/orders/7")
    assert response.status_code == 200
    validate(response.json(), ORDER_V1)  # extra fields such as "note" are allowed
```

```text
.                                                                        [100%]
1 passed in 1.05s
```

## Когда это нужно

- **Нужно:** несколько сервисов и команд, независимые релизы.
- **Излишне:** один сервис с клиентом, релизящиеся вместе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | контракт и проверка поставщика |
| [2. Продвинутая](advanced.ru.md) | Pact, OpenAPI, сравнение версий |
| [3. Экспертная](expert.ru.md) | правила совместимости |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: property-based тесты](../08-property-based-testing/overview.ru.md)
- [gRPC и Protobuf](../../../grpc-and-protobuf/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Валидация схемы и её эволюция](../../../mongodb/modules/10-schema-validation/overview.ru.md)
