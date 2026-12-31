---
title: "Exercises: 09 · Testing"
lang: en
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

# Exercises: 09 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. The last pack

**Task:** check that the second customer does not get the goods taken by the first.

<details>
<summary>Solution</summary>


```python
def test_the_last_pack(client):
    assert client.post("/orders", json={"tea": "Sencha", "count": 5}).json()["left"] == 0
    assert client.post("/orders", json={"tea": "Sencha", "count": 1}).status_code == 409
```

This test does not check simultaneity: that needs threads and a real database.


</details>

## 2. A slow service

**Task:** check that when waiting for the rate times out, the client gets a `503`.

<details>
<summary>Hint</summary>


The responder of `MockTransport` may raise an exception.


</details>

<details>
<summary>Solution</summary>


```python
def too_slow(request):
    raise httpx.ReadTimeout("too slow", request=request)
```

Add the case `(too_slow, 503, {"detail": "the rate is unknown"})`: `ReadTimeout` is a descendant of `HTTPError`.


</details>

## 3. All addresses are protected

**Task:** write a test that finds an address without a login if someone forgets to protect it.

<details>
<summary>Solution</summary>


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

A new address is checked by itself, and a public one must be named explicitly.


</details>
