---
title: "Упражнения: секционирование и хеширование"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
status: draft
updated: 2026-12-16
---

# Упражнения: секционирование и хеширование

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Удаление узла

Измерьте долю переездов при переходе с 5 узлов на 4 на кольце.

<details><summary>Подсказка</summary>

Используйте `make_ring` и сравните владельцев.

</details>

<details><summary>Решение</summary>

```python
print(sum(ring_owner(k, r5) != ring_owner(k, r4) for k in keys) / len(keys))
```

Результат совпадает с долей при добавлении — это те же два кольца: переезжают только ключи исчезнувшего узла.

</details>

## 2. Веса узлов

Дайте одному узлу кольца вдвое большую долю.

<details><summary>Подсказка</summary>

Число точек пропорционально весу.

</details>

<details><summary>Решение</summary>

В `make_ring` передавайте словарь `{узел: вес}` и создавайте `vnodes * вес` точек. Доля ключей станет примерно пропорциональна весу.

</details>

## 3. Реплики

Напишите функцию, возвращающую 3 разных узла для ключа на кольце.

<details><summary>Подсказка</summary>

Идите по кольцу и пропускайте уже выбранные узлы.

</details>

<details><summary>Решение</summary>

Начните с `bisect`, двигайтесь по индексам по модулю длины кольца и добавляйте владельца, если его ещё нет в списке, пока не наберётся 3. Если узлов меньше трёх, цикл надо ограничить.

</details>
