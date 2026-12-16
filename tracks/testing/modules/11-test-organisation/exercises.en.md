---
title: "Exercises: test organisation"
lang: en
track: testing
kind: module
doc: exercises
slug: 11-test-organisation
part: 2
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
status: draft
updated: 2026-12-16
---

# Exercises: test organisation

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A user builder

Write `a_user(**overrides)`.

<details><summary>Hint</summary>

`dataclasses.replace`.

</details>

<details><summary>Solution</summary>

```python
def a_user(**overrides):
    return replace(User(name="Ada", active=True), **overrides)
```

</details>

## 2. A mark

Mark integration tests and exclude them locally by default.

<details><summary>Hint</summary>

`addopts`.

</details>

<details><summary>Solution</summary>

```ini
[pytest]
addopts = --strict-markers -m "not integration"
markers =
    integration: needs external services
```

</details>

## 3. A folder per process

Give every xdist process its own directory.

<details><summary>Hint</summary>

`tmp_path_factory` and `worker_id`.

</details>

<details><summary>Solution</summary>

```python
@pytest.fixture(scope="session")
def data_dir(tmp_path_factory, worker_id):
    return tmp_path_factory.mktemp(f"data-{worker_id}")
```

</details>
