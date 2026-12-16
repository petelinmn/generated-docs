---
title: "Упражнения: мутационное тестирование"
lang: ru
track: testing
kind: module
doc: exercises
slug: 09-mutation-testing
part: 2
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
status: draft
updated: 2026-12-16
---

# Упражнения: мутационное тестирование

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Новый мутант

Добавьте мутацию `// 10` → `* 10` и предскажите результат.

<details><summary>Подсказка</summary>

Тест на 200.

</details>

<details><summary>Решение</summary>

Мутант будет убит: `price(200)` вернёт -1800 вместо 180.

</details>

## 2. Граница

Какие тесты убьют мутанты для условия `age >= 18`?

<details><summary>Подсказка</summary>

Два значения.

</details>

<details><summary>Решение</summary>

```python
def test_adult_boundary():
    assert is_adult(18)
    assert not is_adult(17)
```

</details>

## 3. Порог

Настройте Stryker так, чтобы сборка падала при оценке ниже 70%.

<details><summary>Подсказка</summary>

`--break-at`.

</details>

<details><summary>Решение</summary>

```bash
dotnet stryker --break-at 70
```

</details>
