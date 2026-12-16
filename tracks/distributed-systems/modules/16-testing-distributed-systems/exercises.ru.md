---
title: "Упражнения: тестирование распределённых систем"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
status: draft
updated: 2026-12-16
---

# Упражнения: тестирование распределённых систем

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Потеря ответа отдельно

Уберите из симуляции дубликаты. Нарушается ли инвариант без дедупликации?

<details><summary>Подсказка</summary>

Поставьте вес `duplicate` равным 0.

</details>

<details><summary>Решение</summary>

Да: `lost_reply` применяет инкремент, а повтор применяет его ещё раз. Дубликаты сети и повторы клиента — два пути к одной ошибке.

</details>

## 2. Живость

Что произойдёт с `simulate`, если сеть теряет все ответы? Как это проверить?

<details><summary>Подсказка</summary>

Ограничьте число попыток.

</details>

<details><summary>Решение</summary>

Цикл `while True` не завершится. Добавьте лимит попыток и проверяйте, что каждый запрос получил ответ за конечное число шагов при условии, что сеть в конце концов доставляет.

</details>

## 3. Три процесса

Расширьте `explore` на три процесса.

<details><summary>Подсказка</summary>

Кортеж `pcs` и цикл по `range(n)`.

</details>

<details><summary>Решение</summary>

Замените `range(2)` на `range(n)`, а условие нарушения — на «в `critical` два или более». Число состояний растёт быстро: это взрыв пространства состояний.

</details>
