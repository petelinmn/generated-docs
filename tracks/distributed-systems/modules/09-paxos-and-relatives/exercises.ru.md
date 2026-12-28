---
title: "Упражнения: paxos и родственные протоколы"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
status: draft
updated: 2026-12-28
---

# Упражнения: paxos и родственные протоколы

🌐 **Русский** · [English](exercises.en.md)

Задачи на проектирование и разбор; ответы — под спойлерами.

## 1. Фаза 2 без фазы 1

Покажите, к чему приводит пропуск фазы 1 в однозначном Paxos.

<details><summary>Подсказка</summary>

Принимающий принимает любое `accept(n, v)` при `n ≥ promised`.

</details>

<details><summary>Решение</summary>

Две стороны могут записать разные значения под непересекающимися большинствами; безопасность нарушена.

</details>

## 2. Три узла, один отказ

Покажите, что 3 принимающих переживают один отказ, а два — нет.

<details><summary>Подсказка</summary>

Большинство из 3 — 2.

</details>

<details><summary>Решение</summary>

С 2 живыми из 3 решение принимается; с 1 — нет.

</details>

## 3. Случайная пауза

Предлагающие стали ждать перед повтором случайное число шагов от 0 до k. Что изменится в «злом» расписании?

<details><summary>Подсказка</summary>

Паузы разрывают симметрию.

</details>

<details><summary>Решение</summary>

Решение принимается за несколько шагов: симметрия нарушена так же, как случайными таймаутами в Raft.

</details>

## 4. Множество значений

Пусть на каждый индекс 1…5 работает свой экземпляр Paxos, а из результатов собирается журнал. Чем это отличается от Raft?

<details><summary>Подсказка</summary>

Экземпляры независимы.

</details>

<details><summary>Решение</summary>

Индексы могут решаться в любом порядке и с «дырами», а Raft гарантирует журнал без дыр и порядок.

</details>
