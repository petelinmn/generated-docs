---
title: "Exercises: contract and API tests"
lang: en
track: testing
kind: module
doc: exercises
slug: 07-contract-and-api-tests
part: 2
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
status: draft
updated: 2026-12-16
---

# Exercises: contract and API tests

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Status

Add the `shipped` status to the response and explain what happens at the consumer.

<details><summary>Hint</summary>

The enum in the contract.

</details>

<details><summary>Solution</summary>

Validation fails: the value is not in the `enum`. First the consumer must learn to accept the new value, then the provider starts sending it.

</details>

## 2. Errors

Add a contract for the 404 response.

<details><summary>Hint</summary>

Check the `detail` field.

</details>

<details><summary>Solution</summary>

```python
def test_404_shape():
    response = TestClient(app).get("/missing")
    assert response.status_code == 404
    assert "detail" in response.json()
```

</details>

## 3. Compatibility

Extend `breaking_changes`: a new required request field is a problem too.

<details><summary>Hint</summary>

Compare the `required` sets.

</details>

<details><summary>Solution</summary>

```python
def new_required(old, new):
    return sorted(set(new.get("required", [])) - set(old.get("required", [])))
```

</details>
