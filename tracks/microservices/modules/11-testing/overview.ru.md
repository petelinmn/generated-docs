---
title: "Тестирование микросервисов"
lang: ru
track: microservices
kind: module
doc: overview
slug: 11-testing
part: 2
levels: [1, 2, 3, 4]
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Тестирование микросервисов

🌐 **Русский** · [English](overview.en.md)

## Коротко

В микросервисах главный риск — не ошибка внутри сервиса, а несовместимость на стыках. Тестовая пирамида остаётся основой: много быстрых модульных тестов, меньше интеграционных, несколько сквозных. Для границ между сервисами добавляют контрактные тесты: потребитель фиксирует, что ему нужно от поставщика, и поставщик проверяется против этого контракта без запуска всей системы.

## Ключевые идеи

- Пирамида тестов: много модульных, меньше интеграционных, совсем мало сквозных.
- Тест с ручной заглушкой стареет: поставщик изменился, а заглушка продолжает «проходить».
- Контрактный тест фиксирует ожидания потребителя и проверяет поставщика отдельно.
- Компонентный тест запускает один сервис целиком с заглушками соседей.
- Сквозные тесты медленные и хрупкие: их мало и только для главных сценариев.
- Тестирование в промышленной среде (канареечные релизы, синтетические проверки) дополняет предпродажное.
- Изменение поставщика безопасно, если контракт потребителей проходит.

## Минимальный пример

```python
# Why mocks drift: a hand-written fake keeps passing after the real provider changes.
class RealCustomers:                      # provider v2: field renamed to full_name
    def get(self, cid):
        return {"id": cid, "full_name": "Ada Lovelace"}

class FakeCustomers:                      # consumer's stale assumption
    def get(self, cid):
        return {"id": cid, "name": "Ada Lovelace"}

def greeting(customers, cid):
    return "Hello, " + customers.get(cid)["name"]

print("with fake:", greeting(FakeCustomers(), 1))
try:
    print("with real:", greeting(RealCustomers(), 1))
except KeyError as e:
    print("with real: KeyError", e)
```

Вывод:

```text
with fake: Hello, Ada Lovelace
with real: KeyError 'name'
```

## Когда применять, а когда нет

- ✅ Сервисы развёртываются независимо: нужны контрактные тесты на стыках.
- ✅ Нужна быстрая обратная связь: модульные и компонентные тесты.
- ❌ Не заменять всё сквозными тестами: медленно и нестабильно.
- ❌ Не полагаться на заглушки без проверки против реального поставщика.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | пирамида, дрейф заглушек, контрактный тест на моделях |
| [2. Продвинутая](advanced.ru.md) | компонентные тесты, виды контрактов, тестовые двойники, тесты в промышленной среде |
| [3. Экспертная](expert.ru.md) | хрупкость сквозных тестов, данные, подвохи, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: безопасность](../10-security/overview.ru.md)
- Следующий модуль: [12 · Развёртывание и релизы](../12-deployment/overview.ru.md)
- [Software design: тестирование](../../../software-design/overview.ru.md)
- [Наблюдаемость](../09-observability/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
