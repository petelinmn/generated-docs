---
title: "Упражнения: property-based тесты"
lang: ru
track: testing
kind: module
doc: exercises
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
status: draft
updated: 2026-12-16
---

# Упражнения: property-based тесты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Реверс

Напишите свойства для переворота списка.

<details><summary>Подсказка</summary>

Два переворота и первый элемент.

</details>

<details><summary>Решение</summary>

```python
@given(st.lists(st.integers()))
def test_reverse(items):
    reversed_ = items[::-1]
    assert reversed_[::-1] == items
    assert len(reversed_) == len(items)
```

</details>

## 2. Исправление

Исправьте `total` из примера и убедитесь, что свойство проходит.

<details><summary>Подсказка</summary>

Уберите фильтр.

</details>

<details><summary>Решение</summary>

```python
def total(numbers):
    return sum(numbers)
```

</details>

## 3. Стек

Исправьте ошибку в `Stack.pop`.

<details><summary>Подсказка</summary>

`pop()` без аргумента.

</details>

<details><summary>Решение</summary>

```python
def pop(self):
    return self.items.pop() if self.items else None
```

</details>
