---
title: "Упражнения: Организация и закон Конвея"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Организация и закон Конвея

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Передачи работы

**Задача:** Для 5 функций и трёх слоёв (по команде на слой) посчитайте число передач между командами, если каждая функция касается всех слоёв; сравните с командами по функциональности.

**Ожидаемый результат:**

handoffs: 10 vs 0

<details><summary>Подсказка</summary>

Передач на функцию на одну меньше числа команд.

</details>

<details><summary>Решение</summary>

```python
features, layers = 5, 3
layered = features * (layers - 1)      # each feature crosses every layer team
owned = features * 0                   # one team owns the whole feature
print(f"handoffs: {layered} vs {owned}")
```

```text
handoffs: 10 vs 0
```

Каждая функция при команде по слоям проходит через три команды, то есть две передачи.

</details>

## 2. 🟡 Предел нагрузки

**Задача:** Напишите функцию `max_services(team_size, per_service=2.5, limit=3)`, возвращающую наибольшее число сервисов, при котором нагрузка на человека не превышает порог. Проверьте для команды из 5 человек.

**Ожидаемый результат:**

6

<details><summary>Подсказка</summary>

load = services * per_service / team_size; решите неравенство.

</details>

<details><summary>Решение</summary>

```python
def max_services(team_size, per_service=2.5, limit=3):
    return int(limit * team_size // per_service)

print(max_services(5))
```

```text
6
```

При 6 сервисах нагрузка равна 6 × 2,5 / 5 = 3,0; седьмой уже перегрузит команду. Числа условные: настоящую нагрузку измеряют по инцидентам и изменениям.

</details>

## 3. 🔴 Границы команд

**Задача:** Интернет-магазин: заказы, оплата, склад, доставка, отзывы. Предложите команды и обоснуйте, какие сервисы объединить в одной команде.

<details><summary>Подсказка</summary>

Подумайте, что меняется вместе.

</details>

<details><summary>Решение</summary>

Например, две-три команды потока ценности: **Checkout** (заказы и оплата: меняются вместе, общий бизнес-процесс и согласованность, [07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)), **Fulfilment** (склад и доставка: общая логистика), **Engagement** (отзывы и рассылки: слабо связаны с остальным, подходят для первого выноса, [13 · Миграция с монолита](../13-migration/overview.ru.md)). Платформенная команда даёт конвейер, наблюдаемость и безопасность ([09 · Наблюдаемость](../09-observability/overview.ru.md), [10 · Безопасность](../10-security/overview.ru.md), [12 · Развёртывание и релизы](../12-deployment/overview.ru.md)). Границы совпадают с ограниченными контекстами ([02 · Декомпозиция](../02-decomposition/overview.ru.md)): типичные изменения затрагивают одну команду.

</details>
