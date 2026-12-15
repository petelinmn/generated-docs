---
title: "Упражнения: cAP и PACELC"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
status: draft
updated: 2026-12-15
---

# Упражнения: cAP и PACELC

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Свой разрыв

Измените `Cluster`: разделите сеть на `{A,B}`, `{C}`, `{D,E}`. Какая сторона примет запись в CP?

<details><summary>Подсказка</summary>

Большинство — 3 из 5.

</details>

<details><summary>Решение</summary>

Ни одна: ни у одной стороны нет 3 узлов — вся система недоступна для записи, но согласована.

</details>

## 2. Версии вместо LWW

Измените `heal()` в AP: сохраните обе версии (сиблинги) вместо выбора победителя.

<details><summary>Подсказка</summary>

Список значений вместо одного.

</details>

<details><summary>Решение</summary>

Результат — `[x1, y1]`: ничего не потеряно, но клиент обязан разрешить конфликт; цена — сложность логики.

</details>

## 3. Чтение при разрыве

Добавьте операцию чтения в CP: что вернёт узел меньшинства?

<details><summary>Подсказка</summary>

Чтение должно подтвердиться большинством.

</details>

<details><summary>Решение</summary>

Ошибку (нет большинства): иначе он вернул бы устаревшее значение и нарушил C.

</details>

## 4. Цена кворума в географии

Для реплик 5/30/80/150/200 мс найдите задержки записи при `W = 1…5` и выберите `W` под требование «≤ 100 мс при согласованном большинстве».

<details><summary>Подсказка</summary>

`W` в большинстве — 3.

</details>

<details><summary>Решение</summary>

`W=3` даёт 80 мс (третий по скорости) — подходит; `W=4` — 150 мс — нет.

</details>
