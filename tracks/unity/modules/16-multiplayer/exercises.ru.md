---
title: "Упражнения: сетевая игра"
lang: ru
track: unity
kind: module
doc: exercises
slug: 16-multiplayer
part: 3
tags: [unity, multiplayer, netcode, server-authority, prediction]
status: draft
updated: 2026-12-16
---

# Упражнения: сетевая игра

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Проверка

Что проверить в запросе урона?

<details><summary>Подсказка</summary>

Диапазоны.

</details>

<details><summary>Решение</summary>

Величину, дальность, перезарядку и то, что отправитель владеет оружием.

</details>

## 2. Состояние

Дверь открыта: переменная или RPC?

<details><summary>Подсказка</summary>

Опоздавшие.

</details>

<details><summary>Решение</summary>

`NetworkVariable<bool>`: новый игрок увидит текущее значение.

</details>

## 3. Модель

Что изменится при задержке 0?

<details><summary>Подсказка</summary>

Очереди.

</details>

<details><summary>Решение</summary>

Подтверждение придёт в том же тике, расхождение исправится сразу и незаметно.

</details>
