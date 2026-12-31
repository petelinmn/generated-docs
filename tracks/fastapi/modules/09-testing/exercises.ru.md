---
title: "Упражнения: 09 · Тестирование"
lang: ru
track: fastapi
kind: module
doc: exercises
slug: 09-testing
part: 2
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Упражнения: 09 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Последняя пачка

**Задача:** проверьте, что второй покупатель не получит товар, который забрал первый.

<details>
<summary>Решение</summary>


```python
def test_the_last_pack(client):
    assert client.post("/orders", json={"tea": "Sencha", "count": 5}).json()["left"] == 0
    assert client.post("/orders", json={"tea": "Sencha", "count": 1}).status_code == 409
```

Одновременность этот тест не проверяет: для неё нужны потоки и настоящая база.


</details>

## 2. Медленный сервис

**Задача:** проверьте, что при превышении времени ожидания курса клиент получает `503`.

<details>
<summary>Подсказка</summary>


Ответчик `MockTransport` может бросить исключение.


</details>

<details>
<summary>Решение</summary>


```python
def too_slow(request):
    raise httpx.ReadTimeout("too slow", request=request)
```

Добавьте случай `(too_slow, 503, {"detail": "the rate is unknown"})`: `ReadTimeout` — потомок `HTTPError`.


</details>

## 3. Все адреса защищены

**Задача:** напишите тест, который найдёт адрес без входа, если его забудут защитить.

<details>
<summary>Решение</summary>


```python
PUBLIC = {("POST", "/token"), ("GET", "/health")}


def test_everything_else_needs_a_login():
    client = TestClient(app)
    for path, operations in app.openapi()["paths"].items():
        for method in operations:
            if (method.upper(), path) not in PUBLIC:
                url = re.sub(r"\{\w+\}", "1", path)
                assert client.request(method, url).status_code == 401, (method, path)
```

Новый адрес проверяется сам, а публичный нужно назвать явно.


</details>
