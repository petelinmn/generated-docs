---
title: "Упражнения: jq"
lang: ru
track: linux
kind: library
doc: exercises
slug: jq
part: 1
tags: [jq, json, data-processing]
versions: "jq (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Упражнения: jq

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Выручка по статусу

**Задача:** посчитайте сумму оплаченных заказов.

**Ожидаемый результат:** число 75.

<details><summary>Подсказка</summary>

`select`, `add`.

</details>

<details><summary>Решение</summary>

```console
$ jq '[.orders[] | select(.status == "paid") | .items[] | .qty * .price] | add' orders.json
75
```

</details>

## 2. CSV пользователей

**Задача:** выведите уникальных пользователей по одному в строке.

**Ожидаемый результат:** `ann` и `bob`.

<details><summary>Подсказка</summary>

`unique` и `-r`.

</details>

<details><summary>Решение</summary>

```console
$ jq -r '[.orders[].user] | unique[]' orders.json
ann
bob
```

</details>

## 3. Индекс по id

**Задача:** превратите массив заказов в объект `id → user`.

**Ожидаемый результат:** объект из трёх ключей.

<details><summary>Подсказка</summary>

`from_entries` или `reduce`.

</details>

<details><summary>Решение</summary>

```console
$ jq -c '.orders | map({key: (.id | tostring), value: .user}) | from_entries' orders.json
{"1":"ann","2":"bob","3":"ann"}
```

</details>
