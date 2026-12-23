---
title: "Упражнения: Декомпозиция"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 02-decomposition
part: 1
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Декомпозиция

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Оценить разрез

**Задача:** Добавьте в модель из базового уровня операцию `refund` с сущностями `{"order", "payment", "stock_item"}` и посчитайте, сколько сервисов она затрагивает при разрезе по возможностям.

**Ожидаемый результат:**

3

<details><summary>Подсказка</summary>

Сопоставьте каждую сущность сервису по таблице `BY_CAPABILITY` и посчитайте уникальные значения.

</details>

<details><summary>Решение</summary>

```python
BY_CAPABILITY = {"order": "sales", "payment": "billing", "stock_item": "warehouse"}
refund = {"order", "payment", "stock_item"}
print(len({BY_CAPABILITY[e] for e in refund}))
```

```text
3
```

Возврат затрагивает продажи, биллинг и склад: это ещё одна операция-цепочка, поэтому для неё нужна сага (07 · Саги и согласованность).

</details>

## 2. 🟡 Порог для change coupling

**Задача:** Расширьте расчёт из базового уровня: игнорируйте пары, у которых меньше пяти совместных изменений.

**Ожидаемый результат:**

orders+payment: 5 together, 100%

<details><summary>Подсказка</summary>

Отфильтруйте `together.most_common()` по `n >= 5` перед печатью.

</details>

<details><summary>Решение</summary>

```python
from collections import Counter
from itertools import combinations

CHANGES = [{"orders", "payment"}] * 5 + [{"orders", "payment", "stock"}, {"catalog"}, {"catalog", "search"}]
together, alone = Counter(), Counter()
for change in CHANGES:
    alone.update(change)
    together.update(combinations(sorted(change), 2))

MIN_CHANGES = 5
for (a, b), n in together.most_common():
    if n >= MIN_CHANGES:
        print(f"{a}+{b}: {n} together, {n / min(alone[a], alone[b]):.0%}")
```

```text
orders+payment: 6 together, 100%
```

Порог отсекает единичные совпадения (`catalog+search`, `orders+stock`): остаются закономерности.

</details>

## 3. 🔴 Определить контексты

**Задача:** Для слов «заказ», «клиент» и «товар» назовите контексты магазина, в которых они означают разное, и перечислите ключевые поля в каждом.

<details><summary>Подсказка</summary>

Подумайте о продажах, доставке, биллинге и складе: что каждому из них нужно знать о заказе, клиенте и товаре.

</details>

<details><summary>Решение</summary>

- **Заказ.** Продажи: состав и статус. Склад: список позиций для сборки. Биллинг: сумма и платёжные реквизиты. Доставка: адрес и окно получения.
- **Клиент.** Продажи: профиль и история. Биллинг: плательщик и реквизиты. Доставка: получатель и телефон.
- **Товар.** Каталог: описание и цена. Склад: вес, габариты, ячейка. Биллинг: налоговый класс.

Общее во всех контекстах — идентификаторы (`order_id`, `customer_id`, `sku`): они связывают модели, а остальные поля у каждого контекста свои.

</details>
