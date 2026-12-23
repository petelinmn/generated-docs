---
title: "Exercises: Decomposition"
lang: en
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

# Exercises: Decomposition

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Assess a cut

**Task:** Add an operation `refund` with the entities `{"order", "payment", "stock_item"}` to the basics model and count how many services it touches under the capability cut.

**Expected result:**

3

<details><summary>Hint</summary>

Map each entity to a service using the `BY_CAPABILITY` table and count the unique values.

</details>

<details><summary>Solution</summary>

```python
BY_CAPABILITY = {"order": "sales", "payment": "billing", "stock_item": "warehouse"}
refund = {"order", "payment", "stock_item"}
print(len({BY_CAPABILITY[e] for e in refund}))
```

```text
3
```

A refund touches sales, billing and the warehouse: one more chain operation, so it needs a saga (07 · Sagas and consistency).

</details>

## 2. 🟡 A threshold for change coupling

**Task:** Extend the calculation from the basics level: ignore pairs with fewer than five joint changes.

**Expected result:**

orders+payment: 5 together, 100%

<details><summary>Hint</summary>

Filter `together.most_common()` by `n >= 5` before printing.

</details>

<details><summary>Solution</summary>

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

The threshold cuts off single coincidences (`catalog+search`, `orders+stock`): only regularities remain.

</details>

## 3. 🔴 Identify contexts

**Task:** For the words "order", "customer" and "product" name the shop contexts in which they mean different things and list the key fields in each.

<details><summary>Hint</summary>

Think of sales, delivery, billing and the warehouse: what does each need to know about an order, a customer and a product.

</details>

<details><summary>Solution</summary>

- **Order.** Sales: composition and status. Warehouse: a list of items to pick. Billing: the amount and payment details. Delivery: the address and a delivery window.
- **Customer.** Sales: profile and history. Billing: the payer and details. Delivery: the recipient and phone.
- **Product.** Catalog: description and price. Warehouse: weight, dimensions, a shelf. Billing: the tax class.

What is shared across contexts is identifiers (`order_id`, `customer_id`, `sku`): they link the models, and all other fields belong to each context.

</details>
