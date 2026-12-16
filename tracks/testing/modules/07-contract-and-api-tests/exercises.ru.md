---
title: "Упражнения: контрактные и API-тесты"
lang: ru
track: testing
kind: module
doc: exercises
slug: 07-contract-and-api-tests
part: 2
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
status: draft
updated: 2026-12-16
---

# Упражнения: контрактные и API-тесты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Статус

Добавьте в ответ статус `shipped` и объясните, что произойдёт у потребителя.

<details><summary>Подсказка</summary>

enum в контракте.

</details>

<details><summary>Решение</summary>

Валидация не пройдёт: значения нет в `enum`. Сначала потребитель должен научиться принимать новое значение, затем поставщик начинает его отдавать.

</details>

## 2. Ошибки

Добавьте контракт для ответа 404.

<details><summary>Подсказка</summary>

Проверьте поле `detail`.

</details>

<details><summary>Решение</summary>

```python
def test_404_shape():
    response = TestClient(app).get("/missing")
    assert response.status_code == 404
    assert "detail" in response.json()
```

</details>

## 3. Совместимость

Расширьте `breaking_changes`: новое обязательное поле запроса тоже проблема.

<details><summary>Подсказка</summary>

Сравните множества `required`.

</details>

<details><summary>Решение</summary>

```python
def new_required(old, new):
    return sorted(set(new.get("required", [])) - set(old.get("required", [])))
```

</details>
