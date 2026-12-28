---
title: "Exercises: Decomposition"
lang: en
track: microservices
kind: module
doc: exercises
slug: 02-decomposition
part: 1
tags: [decomposition, bounded-context, business-capability, ddd, change-coupling]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Decomposition

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Assess a cut

**Task:** the shop gets a "refund an order" operation that touches the order, the payment and the stock level. How many services does it involve under the capability cut from the basics, and what follows?

<details><summary>Hint</summary>

Map each entity to a service and count the distinct services.

</details>

<details><summary>Solution</summary>

| Entity | Service |
|---|---|
| order | sales |
| payment | billing |
| stock level | warehouse |

Three services. This is one more chain operation, so it needs a saga ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).

</details>


## 2. 🟡 A threshold for change coupling

**Task:** the quarter had these changes: orders and payment changed together six times (once together with stock), catalog alone once, catalog together with search once. Which pairs remain if only those changed together at least five times count?

<details><summary>Hint</summary>

First list all pairs with the number of joint changes, then apply the threshold.

</details>

<details><summary>Solution</summary>

| Pair | Together | Passes the threshold |
|---|---|---|
| orders + payment | 6 | yes, 100% |
| orders + stock | 1 | no |
| payment + stock | 1 | no |
| catalog + search | 1 | no |

The threshold cuts off one-off coincidences: what remains are patterns.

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
