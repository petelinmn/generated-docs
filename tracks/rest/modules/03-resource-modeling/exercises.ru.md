---
title: "Упражнения: 03 · Ресурсы и URI"
lang: ru
track: rest
kind: module
doc: exercises
slug: 03-resource-modeling
part: 1
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 03 · Ресурсы и URI

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения 2 и 3 выполняются на сервере из [базовой теории](basics.ru.md).

## 1. 🟢 Составить адреса

**Задача:** покупатель оставляет отзывы о товарах. Составьте адреса: отзывы товара, один отзыв, добавить отзыв.

<details><summary>Подсказка</summary>

Отзыв не имеет смысла без товара, но имеет собственный идентификатор.

</details>

<details><summary>Решение</summary>

```text
GET  /products/{id}/reviews    list
POST /products/{id}/reviews    create
GET  /reviews/{reviewId}       one review
```

Создание идёт в коллекцию товара, потому что там известна принадлежность; у готового отзыва короткий адрес.

</details>

## 2. 🟡 404 для несуществующего покупателя

**Задача:** добавьте список покупателей `{5, 9, 11}` и верните `404`, если покупателя нет; `200` с пустым списком — если нет только заказов.

<details><summary>Подсказка</summary>

Условие проверяется в охранном выражении `case`.

</details>

<details><summary>Решение</summary>

```python
customers = {5, 9, 11}

            case ["customers", customer, "orders"], _ if customer.isdigit() and int(customer) in customers:
                self.send_json(200, [o for o in orders.values() if o["customer"] == int(customer)])
```

`/customers/11/orders` даёт `[]`, `/customers/404/orders` — `404`.

</details>

## 3. 🔴 Перенаправление после переименования

**Задача:** товар `black-assam` переименован в `assam-gold`. Старый адрес должен отвечать `308` с `Location`.

<details><summary>Подсказка</summary>

Нужна таблица «старый slug — новый» и проверка до поиска товара.

</details>

<details><summary>Решение</summary>

```python
products["assam-gold"] = products.pop("black-assam")
renamed = {"black-assam": "assam-gold"}

            case ["products", slug], _ if slug in renamed:
                target = f"/products/{renamed[slug]}"
                self.send_json(308, {"location": target}, [("Location", target)])
```

`curl -L` перейдёт по новому адресу.

</details>
