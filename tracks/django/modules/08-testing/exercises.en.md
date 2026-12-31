---
title: "Exercises: 08 · Testing"
lang: en
track: django
kind: module
doc: exercises
slug: 08-testing
part: 2
tags: [django, testing, pytest, test-data, integration-tests]
versions: "Django 6.1, pytest-django 4.14, factory_boy 3.3; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. The discount border

**Task:** add the case 1001 and explain why exactly 999 and 1000 matter.

<details>
<summary>Solution</summary>


`(1001, 100)`: integer division drops the remainder. 999 and 1000 stand on both sides of the condition: the error `>` instead of `>=` is visible only on them.


</details>

## 2. Someone else's order

**Task:** an order got an owner. Check that another user gets a 404.

<details>
<summary>Solution</summary>


```python
def test_a_stranger_sees_404(self):
    owner = User.objects.create_user("anna")
    order = Order.objects.create(owner=owner, email="anna@example.com", total=500)
    self.client.force_login(User.objects.create_user("boris"))
    self.assertEqual(self.client.get(f"/orders/{order.pk}/").status_code, 404)
```


</details>

## 3. An unreliable test

**Task:** the test "today's order gets into the report" sometimes fails around midnight. Why, and how to fix it?

<details>
<summary>Hint</summary>


When is the order created and when is the report built?


</details>

<details>
<summary>Solution</summary>


The date changes between the creation and the report, and the time zone of the database differs from `localdate()`. Pass the day as a parameter: `report(day)`, and create the order with an explicit time within that day.


</details>
