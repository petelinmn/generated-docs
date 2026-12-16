---
title: "Упражнения: тесты для унаследованного кода"
lang: ru
track: testing
kind: module
doc: exercises
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
status: draft
updated: 2026-12-16
---

# Упражнения: тесты для унаследованного кода

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Пороги

Добавьте входы вокруг 1000 и объясните разницу.

<details><summary>Подсказка</summary>

1000 и 1000.01.

</details>

<details><summary>Решение</summary>

```python
carts += [[("a", 1, 1000)], [("a", 1, 1000.01)]]
```

Скидка 50 применяется только если сумма строго больше 1000.

</details>

## 2. Шов

Сделайте дату параметром `make_invoice`, не ломая вызовы.

<details><summary>Подсказка</summary>

Значение по умолчанию `None`.

</details>

<details><summary>Решение</summary>

```python
def make_invoice(c, items, today=None):
    today = today or datetime.date.today()
```

</details>

## 3. Рефакторинг

Замените индексы `c[1]` именами и проверьте golden-тестом.

<details><summary>Подсказка</summary>

`NamedTuple`.

</details>

<details><summary>Решение</summary>

```python
class Customer(NamedTuple):
    name: str
    kind: str
```

Кортеж остаётся кортежем, поэтому старые вызовы работают; golden-тест должен остаться зелёным.

</details>
