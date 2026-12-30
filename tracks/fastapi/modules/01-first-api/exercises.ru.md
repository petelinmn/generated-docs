---
title: "Упражнения: 01 · Первое API"
lang: ru
track: fastapi
kind: module
doc: exercises
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 01 · Первое API

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Здоровье сервиса

**Задача:** добавьте `GET /health`, отвечающий `{"status": "ok"}` и не попадающий в документацию.

<details>
<summary>Подсказка</summary>


Параметр декоратора `include_in_schema`.


</details>

<details>
<summary>Решение</summary>


```python
@app.get("/health", include_in_schema=False)
def health():
    return {"status": "ok"}
```


</details>

## 2. Удаление товара

**Задача:** `DELETE /products/{product_id}`: 204 при успехе, 404 для отсутствующего.

**Ожидаемый результат:** первый вызов — 204, повторный — 404.

<details>
<summary>Подсказка</summary>


`dict.pop` и `HTTPException`.


</details>

<details>
<summary>Решение</summary>


```python
from fastapi import FastAPI, HTTPException, Response
from fastapi.testclient import TestClient

app = FastAPI()
PRODUCTS = {1: "Sencha"}


@app.delete("/products/{product_id}", status_code=204)
def delete_product(product_id: int):
    if PRODUCTS.pop(product_id, None) is None:
        raise HTTPException(404, "Product not found")
    return Response(status_code=204)


client = TestClient(app)
print(client.delete("/products/1").status_code)
response = client.delete("/products/1")
print(response.status_code, response.json())
```

```text
204
404 {'detail': 'Product not found'}
```


</details>

## 3. Поиск

**Задача:** `GET /products/search?q=…` возвращает товары, в названии которых есть подстрока. Маршрут не должен конфликтовать с `/products/{product_id}`.

<details>
<summary>Подсказка</summary>


Порядок объявления.


</details>

<details>
<summary>Решение</summary>


```python
# declare BEFORE /products/{product_id}
@app.get("/products/search")
def search(q: str):
    return [name for name in PRODUCTS.values() if q.lower() in name.lower()]
```


</details>

## 4. Дешёвый HEAD

**Задача:** `HEAD /products` должен отдавать заголовок `X-Total-Count`, не строя список.

<details>
<summary>Подсказка</summary>


Отдельный обработчик `app.head` и объект `Response`.


</details>

<details>
<summary>Решение</summary>


```python
from fastapi import Response


@app.head("/products")
def count_products():
    return Response(headers={"X-Total-Count": str(len(PRODUCTS))})
```


</details>
