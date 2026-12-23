---
title: "Тестирование микросервисов: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Тестирование микросервисов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В монолите интеграцию проверяет один запуск. В микросервисах сервисы выпускаются независимо ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)), и поломка чаще возникает на стыке: поставщик переименовал поле, потребитель этого не заметил. Модуль объясняет, как тестировать такую систему быстро и надёжно. К концу модуля читатель умеет:

- распределять тесты по пирамиде;
- объяснить, почему ручные заглушки «стареют»;
- написать контрактный тест потребителя и проверить поставщика.

Из прошлых модулей нужны границы сервисов ([02 · Декомпозиция](../02-decomposition/overview.ru.md)), вызовы между ними ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)) и необходимость независимых выпусков ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)).

## Тестовая пирамида

Аналогия: контроль качества на заводе. Каждую деталь проверяют быстро и дёшево на станке (модульные тесты), узлы — на стенде (интеграционные), готовую машину — на трассе (сквозные). Трассу проходит немногое: это долго и дорого.

```mermaid
flowchart TB
    E[Сквозные: мало, медленные]
    I[Интеграционные и компонентные: средне]
    U[Модульные: много, быстрые]
    E --- I --- U
```

```python
# Test pyramid: many fast unit tests, fewer integration tests, a few end-to-end ones.
tests = [("unit", 0.002)] * 200 + [("integration", 0.3)] * 30 + [("e2e", 12.0)] * 6
total = {}
count = {}
for kind, t in tests:
    total[kind] = total.get(kind, 0) + t
    count[kind] = count.get(kind, 0) + 1
for kind in ("unit", "integration", "e2e"):
    print(f"{kind:12} count={count[kind]:3}  time={total[kind]:6.1f}s")
print(f"total time = {sum(total.values()):.1f}s")
inverted = [("unit", 0.002)] * 6 + [("e2e", 12.0)] * 200
print(f"inverted pyramid time = {sum(t for _, t in inverted):.1f}s")
```

Вывод:

```text
unit         count=200  time=   0.4s
integration  count= 30  time=   9.0s
e2e          count=  6  time=  72.0s
total time = 81.4s
inverted pyramid time = 2400.0s
```

### Разбор

- 200 модульных тестов занимают 0,4 с, 30 интеграционных — 9 с, 6 сквозных — 72 с: всего 81,4 с.
- Сквозные тесты составляют 3 % по числу, но почти 90 % времени. Поэтому их мало.
- «Перевёрнутая пирамида» (200 сквозных и 6 модульных) даёт 2400 с, то есть 40 минут на каждый коммит: обратная связь теряется.
- Модульные тесты проверяют логику сервиса; интеграционные — работу с базой и брокером; сквозные — несколько главных сценариев через всю систему.

## Заглушки стареют

Чтобы тестировать сервис заказов без сервиса клиентов, используют **тестовый двойник** (test double): заглушку, подменяющую зависимость. Опасность: заглушка пишется потребителем по памяти и не меняется вместе с поставщиком.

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

### Разбор

- Поставщик переименовал поле `name` в `full_name`. Заглушка потребителя об этом не знает и продолжает возвращать `name`.
- Тест с заглушкой проходит (`with fake: Hello, Ada Lovelace`), а настоящая интеграция падает (`KeyError 'name'`). Тесты зелёные, система сломана: ложное чувство безопасности.
- Лекарство — проверять заглушку против реального поставщика. Этим занимаются контрактные тесты.

## Контрактные тесты

**Контрактный тест** (contract test) фиксирует ожидания: потребитель описывает, что ему нужно (какие поля и типы); контракт хранится рядом с кодом; поставщик в своей сборке проверяется против контрактов всех потребителей. Подход называют **consumer-driven contracts**.

```python
# Consumer-driven contract: the consumer states what it needs; the provider is verified against it.
CONTRACT = {"endpoint": "get_customer", "needs": {"id": int, "name": str}}

def verify(provider, contract):
    response = getattr(provider, contract["endpoint"])(1)
    problems = []
    for field, typ in contract["needs"].items():
        if field not in response:
            problems.append(f"missing field '{field}'")
        elif not isinstance(response[field], typ):
            problems.append(f"field '{field}' is not {typ.__name__}")
    return problems or ["ok"]

class ProviderV1:
    def get_customer(self, cid): return {"id": cid, "name": "Ada", "vip": True}   # extra field is fine

class ProviderV2:
    def get_customer(self, cid): return {"id": cid, "full_name": "Ada"}           # breaking rename

print("v1:", verify(ProviderV1(), CONTRACT))
print("v2:", verify(ProviderV2(), CONTRACT))
```

Вывод:

```text
v1: ['ok']
v2: ["missing field 'name'"]
```

### Разбор

- Контракт говорит: потребителю нужны `id` (целое) и `name` (строка).
- Поставщик v1 возвращает ещё поле `vip`: лишнее поле контракт не нарушает, результат `ok`.
- Поставщик v2 переименовал `name`: проверка находит нарушение (`missing field 'name'`) в сборке поставщика, до выпуска. Поломка поймана без запуска всей системы.
- Контракт описывает только то, что реально использует потребитель. Поставщик волен менять всё остальное.

## Другие виды тестов

| Вид | Что проверяет | Скорость |
|---|---|---|
| модульный | логику функции или класса | мс |
| компонентный | один сервис целиком, соседи заменены | секунды |
| контрактный | совместимость на стыке | секунды |
| интеграционный | работу с реальной базой, брокером | секунды |
| сквозной | сценарий через всю систему | минуты |

## Когда использовать

| Ситуация | Подход |
|---|---|
| проверить логику | модульные тесты |
| проверить работу сервиса без соседей | компонентный тест с заглушками |
| сервис вызывает другой, выпуски независимы | контрактные тесты |
| проверить главный бизнес-сценарий целиком | несколько сквозных тестов |
| не подходит: сквозные тесты на каждую мелочь | долго и хрупко |

Сравнение подходов:

| Критерий | Только сквозные | Заглушки без контрактов | Пирамида с контрактами |
|---|---|---|---|
| скорость обратной связи | низкая | высокая | высокая |
| ловит поломки на стыках | да | нет | да |
| хрупкость | высокая | низкая | низкая |
| независимость выпусков | нет | кажущаяся | да |

## Попробуйте сами

1. Добавьте в контракт поле `vip` (булево). Что покажет проверка для v1 и v2?
2. В модели пирамиды увеличьте число сквозных тестов с 6 до 10. Каково общее время?
3. Исправьте заглушку в модели дрейфа на `full_name`. Пройдёт ли тест потребителя?

<details><summary>Ответы</summary>

1. Для v1 `ok` (поле есть), для v2 два замечания: нет `name` и нет `vip`.
2. 10 × 12 с = 120 с; всего 0,4 + 9 + 120 = 129,4 с.
3. Нет: потребитель по-прежнему читает `name`, получит `KeyError`. Тест выявит, что потребитель нужно обновить: это польза проверки против реальной формы.

</details>

## Типичные ошибки новичков

- ❌ Заменять всё сквозными тестами.
- ❌ Писать заглушки по памяти и не сверять их с поставщиком.
- ❌ Делать тесты зависимыми от порядка и общего стенда.
- ❌ Контракт, описывающий всё, а не нужное потребителю.
- ❌ Ждать «зелёной» среды из десятка сервисов ради каждого коммита.

## Итоги

- Пирамида: много быстрых модульных тестов, мало сквозных.
- Заглушки без проверки стареют и дают ложное спокойствие.
- Контрактные тесты ловят поломки на стыках без запуска всей системы.
- Контракт описывает то, что нужно потребителю; остальное поставщик меняет свободно.
- Компонентные тесты проверяют сервис целиком с заменёнными соседями.

**Дальше:** как безопасно выпускать проверенные сервисы — в модуле 12 · Развёртывание и релизы.

## Связанные материалы

- [Предыдущий модуль: безопасность](../10-security/overview.ru.md)
- Следующий модуль: 12 · Развёртывание и релизы
- [Software design: тестирование](../../../software-design/overview.ru.md)
- [Наблюдаемость](../09-observability/overview.ru.md)

## Источники

- [Martin Fowler. Testing Strategies in a Microservice Architecture](https://martinfowler.com/articles/microservice-testing/)
- [Pact. Documentation](https://docs.pact.io/)
- [Martin Fowler. The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
- [Microsoft. Testing microservices](https://learn.microsoft.com/dotnet/architecture/microservices/multi-container-microservice-net-applications/implement-resilient-applications/)
