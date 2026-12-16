---
title: "Упражнения: spanner и NewSQL"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
status: draft
updated: 2026-12-16
---

# Упражнения: spanner и NewSQL

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Половина ожидания

Что будет, если ждать только `ε` вместо `2ε`? Проверьте на модели.

<details><summary>Подсказка</summary>

Уменьшите `done` на `eps`.

</details>

<details><summary>Решение</summary>

При `done = s1 - e1` появляются нарушения: ожидание должно гарантировать `earliest > s`, а не просто приблизиться к метке. Число нарушений выведет `run` после правки.

</details>

## 2. Три группы

Оцените задержку 2PC по трём группам, если их лидеры работают параллельно.

<details><summary>Подсказка</summary>

Фаза длится столько, сколько самый медленный участник.

</details>

<details><summary>Решение</summary>

Prepare идёт параллельно: берётся максимум задержек групп, затем добавляется фиксация решения в группе координатора. Число групп влияет через максимум, а не сумму.

</details>

## 3. Повтор с паузой

Добавьте в `transfer` экспоненциальную паузу с джиттером.

<details><summary>Подсказка</summary>

Паузу передайте функцией, чтобы тест не спал.

</details>

<details><summary>Решение</summary>

Добавьте параметр `sleep` и вызывайте `sleep(random.uniform(0, base * 2 ** attempt))` после конфликта. В тесте передайте функцию, записывающую паузы в список.

</details>
