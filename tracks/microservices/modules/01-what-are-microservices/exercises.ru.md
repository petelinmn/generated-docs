---
title: "Упражнения: что такое микросервисы"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 01-what-are-microservices
part: 1
tags: [microservices, availability, coupling, exercises]
status: draft
updated: 2026-12-23
---

# Упражнения: что такое микросервисы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Длина цепочки под цель по доступности

**Задача:** напишите функцию `max_chain(target, per_service)`, которая возвращает наибольшее число последовательно вызываемых сервисов, при котором доступность цепочки не ниже `target`. Проверьте на парах `(0.999, 0.9995)`, `(0.995, 0.999)`, `(0.99, 0.999)`.

**Ожидаемый результат:**

```text
2
5
10
```

<details><summary>Подсказка</summary>

Доступность цепочки из `n` сервисов — `per_service ** n`. Нужно найти наибольшее `n`, для которого она не меньше `target`: решите неравенство с логарифмами.

</details>

<details><summary>Решение</summary>

```python
import math

def max_chain(target: float, per_service: float) -> int:
    """Longest chain of sequential services that still meets the target availability."""
    return math.floor(math.log(target) / math.log(per_service) + 1e-9)

print(max_chain(0.999, 0.9995))
print(max_chain(0.995, 0.999))
print(max_chain(0.99, 0.999))
```

Вывод:

```text
2
5
10
```

Неравенство `per_service^n ≥ target` даёт `n ≤ ln(target) / ln(per_service)`; берётся целая часть. Добавка `1e-9` защищает от ошибки округления, когда результат ровно целое число.

</details>

## 2. 🟡 Найти «звёзды» графа

**Задача:** по графу синхронных вызовов найдите сервисы, от которых зависит больше всего других. Такие сервисы — точки отказа и узкие места.

**Ожидаемый результат** для графа из решения:

```text
customers 3
catalog 2
orders 1
stock 1
payment 1
```

<details><summary>Подсказка</summary>

Сложите все списки зависимостей и посчитайте, сколько раз встречается каждый сервис. Подойдёт `collections.Counter`.

</details>

<details><summary>Решение</summary>

```python
from collections import Counter

GRAPH = {
    "gateway": ["orders", "catalog", "customers"],
    "orders": ["stock", "payment", "customers"],
    "stock": ["catalog"],
    "payment": ["customers"],
    "customers": [],
    "catalog": [],
}

def dependents(graph):
    """How many services call each service directly."""
    return Counter(dep for deps in graph.values() for dep in deps)

for name, count in dependents(GRAPH).most_common():
    print(name, count)
```

Вывод:

```text
customers 3
catalog 2
orders 1
stock 1
payment 1
```

Сервис `customers` вызывают три других: его недоступность затронет всех. Это кандидат на кэш данных у потребителей или на разделение на «чтение» и «изменение» (подробнее в модуле о данных).

</details>

## 3. 🔴 Классифицировать связанность

**Задача:** для каждой ситуации назовите вид связанности из экспертного уровня (runtime, deploy, data, temporal, semantic, организационная) и предложите способ ослабить.

1. Сервис заказов падает, когда недоступен сервис рекомендаций.
2. Два сервиса используют одну библиотеку с классами `Order` и `Customer`; обновление библиотеки требует релиза обоих.
3. Сервис доставки читает таблицу `orders` из базы сервиса заказов.
4. Две команды согласуют каждый релиз на общей встрече по пятницам.

<details><summary>Подсказка</summary>

Спросите себя, что именно мешает независимости: отказ во время работы, выпуск версии, данные, смысл полей или люди.

</details>

<details><summary>Решение</summary>

1. **Runtime.** Рекомендации опциональны: добавить таймаут и запасной ответ (пустой список), сделать вызов необязательным (устойчивость).
2. **Deploy и семантическая.** Общая доменная модель сцепляет релизы. Вместо библиотеки определить контракты каждого сервиса отдельно и версионировать их.
3. **Data.** Чтение чужой таблицы. Вместо этого получать данные через API владельца или подписаться на события и хранить собственную копию.
4. **Организационная.** Согласование релизов говорит о связанности, которую не видно в коде: чаще всего это признак общих данных или нестабильных контрактов. Решать нужно причину, а не вводить регулярные встречи.

</details>
