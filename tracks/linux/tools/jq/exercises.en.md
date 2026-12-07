---
title: "Exercises: jq"
lang: en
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

# Exercises: jq

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Revenue by status

**Task:** compute the total of paid orders.

**Expected result:** the number 75.

<details><summary>Hint</summary>

`select`, `add`.

</details>

<details><summary>Solution</summary>

```console
$ jq '[.orders[] | select(.status == "paid") | .items[] | .qty * .price] | add' orders.json
75
```

</details>

## 2. A CSV of users

**Task:** print unique users one per line.

**Expected result:** `ann` and `bob`.

<details><summary>Hint</summary>

`unique` and `-r`.

</details>

<details><summary>Solution</summary>

```console
$ jq -r '[.orders[].user] | unique[]' orders.json
ann
bob
```

</details>

## 3. An index by id

**Task:** turn the orders into an `id → user` object.

**Expected result:** an object with three keys.

<details><summary>Hint</summary>

`from_entries` or `reduce`.

</details>

<details><summary>Solution</summary>

```console
$ jq -c '.orders | map({key: (.id | tostring), value: .user}) | from_entries' orders.json
{"1":"ann","2":"bob","3":"ann"}
```

</details>
