---
title: "Упражнения: организация тестов"
lang: ru
track: testing
kind: module
doc: exercises
slug: 11-test-organisation
part: 2
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
status: draft
updated: 2026-12-16
---

# Упражнения: организация тестов

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Билдер пользователя

Напишите `a_user(**overrides)`.

<details><summary>Подсказка</summary>

`dataclasses.replace`.

</details>

<details><summary>Решение</summary>

```python
def a_user(**overrides):
    return replace(User(name="Ada", active=True), **overrides)
```

</details>

## 2. Маркер

Пометьте интеграционные тесты и исключите их локально по умолчанию.

<details><summary>Подсказка</summary>

`addopts`.

</details>

<details><summary>Решение</summary>

```ini
[pytest]
addopts = --strict-markers -m "not integration"
markers =
    integration: needs external services
```

</details>

## 3. Порт на процесс

Дайте каждому xdist-процессу свой каталог.

<details><summary>Подсказка</summary>

`tmp_path_factory` и `worker_id`.

</details>

<details><summary>Решение</summary>

```python
@pytest.fixture(scope="session")
def data_dir(tmp_path_factory, worker_id):
    return tmp_path_factory.mktemp(f"data-{worker_id}")
```

</details>
