---
title: "Упражнения: 08 · Тестирование"
lang: ru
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

# Упражнения: 08 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Граница скидки

**Задача:** добавьте случай 1001 и объясните, почему важны именно 999 и 1000.

<details>
<summary>Решение</summary>


`(1001, 100)`: целочисленное деление отбрасывает остаток. 999 и 1000 стоят по обе стороны условия: ошибка `>` вместо `>=` видна только на них.


</details>

## 2. Чужой заказ

**Задача:** у заказа появился владелец. Проверьте, что другой пользователь получает 404.

<details>
<summary>Решение</summary>


```python
def test_a_stranger_sees_404(self):
    owner = User.objects.create_user("anna")
    order = Order.objects.create(owner=owner, email="anna@example.com", total=500)
    self.client.force_login(User.objects.create_user("boris"))
    self.assertEqual(self.client.get(f"/orders/{order.pk}/").status_code, 404)
```


</details>

## 3. Ненадёжный тест

**Задача:** тест «заказ за сегодня попадает в отчёт» иногда падает около полуночи. Почему и как исправить?

<details>
<summary>Подсказка</summary>


Когда создан заказ и когда построен отчёт?


</details>

<details>
<summary>Решение</summary>


Между созданием и отчётом меняется дата, а ещё различаются часовой пояс базы и `localdate()`. Передавайте день параметром: `report(day)`, и создавайте заказ с явным временем внутри этого дня.


</details>
