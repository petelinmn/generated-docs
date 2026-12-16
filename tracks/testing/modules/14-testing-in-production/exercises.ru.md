---
title: "Упражнения: тестирование в production"
lang: ru
track: testing
kind: module
doc: exercises
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
status: draft
updated: 2026-12-16
---

# Упражнения: тестирование в production

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Свой процент

Включите функцию 25% пользователей и проверьте долю.

<details><summary>Подсказка</summary>

`enabled(u, "x", 25)`.

</details>

<details><summary>Решение</summary>

```python
print(sum(enabled(u, "x", 25) for u in users))  # close to 250
```

</details>

## 2. Задержка

Добавьте в `verdict` сравнение p95.

<details><summary>Подсказка</summary>

Порог относительного роста.

</details>

<details><summary>Решение</summary>

```python
def slower(base_p95, canary_p95, factor=1.2):
    return canary_p95 > base_p95 * factor
```

</details>

## 3. Расхождения

Исправьте `new_price`, чтобы теневой запуск не нашёл различий.

<details><summary>Подсказка</summary>

Граница и округление.

</details>

<details><summary>Решение</summary>

```python
def new_price(total):
    return total - total // 10 if total >= 100 else total
```

</details>
