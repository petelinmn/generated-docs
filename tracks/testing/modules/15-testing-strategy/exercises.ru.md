---
title: "Упражнения: стратегия тестирования"
lang: ru
track: testing
kind: module
doc: exercises
slug: 15-testing-strategy
part: 3
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
status: draft
updated: 2026-12-16
---

# Упражнения: стратегия тестирования

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Пробелы

Допишите тесты `billing` до 100% ветвей.

<details><summary>Подсказка</summary>

Две ветви.

</details>

<details><summary>Решение</summary>

```python
def test_unsupported_currency():
    with pytest.raises(ValueError):
        charge(10, "GBP")


def test_needs_approval():
    assert charge(10_001, "EUR") == "needs approval"
```

</details>

## 2. Риски

Оцените три области своего проекта.

<details><summary>Подсказка</summary>

Вероятность × ущерб.

</details>

<details><summary>Решение</summary>

Составьте таблицу как в `risk.py` и для каждой области назовите типы тестов и этап CI.

</details>

## 3. Этапы

Разложите тесты своего проекта по этапам.

<details><summary>Подсказка</summary>

Таблица из advanced.

</details>

<details><summary>Решение</summary>

Быстрые — на PR, E2E и нагрузочные — на main или по расписанию; цель по времени PR — не больше 10 минут.

</details>
