---
title: "Упражнения: византийские сбои"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
status: draft
updated: 2026-12-16
---

# Упражнения: византийские сбои

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Семь узлов

Проверьте, что `n=7, f=2, q=5` безопасно, а `q=4` — нет.

<details><summary>Подсказка</summary>

Вызовите `min_honest_overlap`.

</details>

<details><summary>Решение</summary>

`min_honest_overlap(7, 2, 5)` даёт 1, а `min_honest_overlap(7, 2, 4)` — отрицательное значение (пересечение из 1 узла минус 2 предателя): пересечение может состоять только из предателей.

</details>

## 2. Обнаружение двуличия

Напишите проверку, находящую узел, подписавший два разных значения для одного номера.

<details><summary>Подсказка</summary>

Ключ — тройка (узел, представление, номер).

</details>

<details><summary>Решение</summary>

Храните словарь `(node, view, seq) -> value`. Если пришло другое значение с верной подписью, обе подписи — доказательство неисправности узла.

</details>

## 3. Пересчёт работы

Сколько блоков надо пересчитать после правки блока 0 в цепочке из трёх?

<details><summary>Подсказка</summary>

Каждый блок содержит хеш предыдущего.

</details>

<details><summary>Решение</summary>

Все три: новый хеш блока 0 меняет поле `prev` блока 1, тот — блока 2. Пересчитайте `build` с изменённым списком и сравните хеши.

</details>
