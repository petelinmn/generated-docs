---
title: "Упражнения: нестабильные и детерминированные тесты"
lang: ru
track: testing
kind: module
doc: exercises
slug: 10-flaky-and-deterministic-tests
part: 2
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
status: draft
updated: 2026-12-16
---

# Упражнения: нестабильные и детерминированные тесты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Дата

Сделайте функцию `is_weekend` тестируемой без реального времени.

<details><summary>Подсказка</summary>

Параметр даты.

</details>

<details><summary>Решение</summary>

```python
def is_weekend(today):
    return today.weekday() >= 5


def test_saturday():
    assert is_weekend(date(2026, 1, 3))
```

</details>

## 2. Ожидание

Перепишите `time.sleep(2)` перед проверкой файла на `wait_until`.

<details><summary>Подсказка</summary>

Условие — файл существует.

</details>

<details><summary>Решение</summary>

```python
wait_until(path.exists)
```

</details>

## 3. Порядок

Тест сравнивает `list(set_of_names) == ["a", "b"]`. Исправьте.

<details><summary>Подсказка</summary>

Сортировка.

</details>

<details><summary>Решение</summary>

```python
assert sorted(set_of_names) == ["a", "b"]
```

</details>
