---
title: "Упражнения: mongoDB в приложениях"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
status: draft
updated: 2026-12-16
---

# Упражнения: mongoDB в приложениях

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Upsert вместо вставки

Сделайте регистрацию устройства идемпотентной без исключений.

<details><summary>Подсказка</summary>

`upsert=True` и `$setOnInsert`.

</details>

<details><summary>Решение</summary>

```python
db.devices.update_one({"_id": device_id}, {"$setOnInsert": {"created": now}}, upsert=True)
```

</details>

## 2. Повтор при конфликте

Напишите цикл обновления с версией и тремя попытками.

<details><summary>Подсказка</summary>

Перечитывать внутри цикла.

</details>

<details><summary>Решение</summary>

```python
for _ in range(3):
    doc = db.stock.find_one({"_id": "tea"})
    result = db.stock.update_one({"_id": "tea", "version": doc["version"]},
                                 {"$set": {"count": doc["count"] - 1}, "$inc": {"version": 1}})
    if result.modified_count == 1:
        break
else:
    raise RuntimeError("conflict")
```

</details>

## 3. Фильтр в C#

Выберите заказы Ann дороже 50.

<details><summary>Подсказка</summary>

`&` у фильтров.

</details>

<details><summary>Решение</summary>

```csharp
var f = Builders<Order>.Filter;
var found = await orders.Find(f.Eq(o => o.Customer, "Ann") & f.Gt(o => o.Total, 50m)).ToListAsync();
```

</details>
