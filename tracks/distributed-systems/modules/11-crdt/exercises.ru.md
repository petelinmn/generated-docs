---
title: "Упражнения: CRDT и разрешение конфликтов"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
status: draft
updated: 2026-12-16
---

# Упражнения: CRDT и разрешение конфликтов

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. 2P-Set

Реализуйте 2P-Set и покажите, что удалённый элемент нельзя добавить снова.

<details><summary>Подсказка</summary>

Два множества: `added` и `removed`; значение — разность.

</details>

<details><summary>Решение</summary>

```python
class TwoPSet:
    def __init__(self): self.a, self.r = set(), set()
    def add(self, x): self.a.add(x)
    def remove(self, x):
        if x in self.a: self.r.add(x)
    def merge(self, o): self.a |= o.a; self.r |= o.r
    def value(self): return self.a - self.r
```

После `add`, `remove`, `add` значение пустое: элемент остаётся в `removed`.

</details>

## 2. Квота вместо общего остатка

Два магазина продают 10 единиц товара без связи. Как не уйти в минус?

<details><summary>Подсказка</summary>

Разделите право на продажу заранее.

</details>

<details><summary>Решение</summary>

Выдайте каждой реплике квоту (например, 5 и 5) и разрешайте продавать только в её пределах. Передача квоты между репликами — отдельная операция, требующая связи. Это escrow: инвариант держится без координации на каждой продаже.

</details>

## 3. Проверка законов

Напишите проверку трёх законов для слияния OR-Set на случайных состояниях.

<details><summary>Подсказка</summary>

Состояние — пара множеств; слияние — объединение по компонентам.

</details>

<details><summary>Решение</summary>

Объединение множеств коммутативно, ассоциативно и идемпотентно, значит и пара объединений тоже: все три счётчика нарушений должны быть нулевыми.

</details>
