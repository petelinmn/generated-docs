---
title: "Упражнения: Миграция с монолита"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Миграция с монолита

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Процентный фасад

**Задача:** Реализуйте фасад, отправляющий в новый сервис заданный процент запросов (по хешу идентификатора пользователя), остальные — в монолит. Для 1000 пользователей и 10 % выведите число запросов к новому сервису.

**Ожидаемый результат:**

new service: 108 of 1000

<details><summary>Подсказка</summary>

Используйте md5 идентификатора по модулю 100.

</details>

<details><summary>Решение</summary>

```python
import hashlib

def route(user_id, percent):
    bucket = int(hashlib.md5(user_id.encode()).hexdigest(), 16) % 100
    return "new" if bucket < percent else "monolith"

users = [f"user{i}" for i in range(1000)]
n = sum(route(u, 10) == "new" for u in users)
print(f"new service: {n} of {len(users)}")
```

```text
new service: 108 of 1000
```

Один и тот же пользователь всегда попадает в один и тот же обработчик, поэтому поведение не «мигает».

</details>

## 2. 🟡 Слой перевода

**Задача:** Напишите `from_legacy(row)` для строки `{"ORD_ST": "P", "AMT_C": 2599}`: статус `P` — оплачен, `N` — новый; сумма в копейках переводится в число с двумя знаками.

**Ожидаемый результат:**

paid 25.99

<details><summary>Подсказка</summary>

Словарь соответствия статусов и деление на 100.

</details>

<details><summary>Решение</summary>

```python
STATUS = {"P": "paid", "N": "new"}

def from_legacy(row):
    return STATUS[row["ORD_ST"]], row["AMT_C"] / 100

status, amount = from_legacy({"ORD_ST": "P", "AMT_C": 2599})
print(status, amount)
```

```text
paid 25.99
```

Знание кодов и масштаба лежит в одном месте.

</details>

## 3. 🔴 План миграции

**Задача:** В монолите интернет-магазина есть заказы, склад, оплата, отзывы и рассылки. Предложите порядок выноса первых двух частей и обоснуйте.

<details><summary>Подсказка</summary>

Границы, частота изменений, риск.

</details>

<details><summary>Решение</summary>

Сначала **отзывы** или **рассылки**: чёткие границы, мало связей с ядром, низкий риск, хороший полигон для фасада, наблюдаемости и выпусков ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md), [09 · Наблюдаемость](../09-observability/overview.ru.md), [12 · Развёртывание и релизы](../12-deployment/overview.ru.md)). Затем **склад** (отдельные требования к масштабу и собственные данные), с теневым режимом расчёта остатков и синхронизацией по событиям ([07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)). Заказы и оплату, как ядро бизнеса, оставляют на потом, когда инфраструктура и опыт команды готовы.

</details>
