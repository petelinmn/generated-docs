---
title: "jq: basics"
lang: en
track: linux
kind: library
doc: basics
slug: jq
part: 1
tags: [jq, json, data-processing]
versions: "jq (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# jq: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

All examples use one file:

`/lab/orders.json`:

```json
{"shop":"demo","orders":[
 {"id":1,"user":"ann","status":"paid","items":[{"sku":"a","qty":2,"price":10}]},
 {"id":2,"user":"bob","status":"new","items":[{"sku":"b","qty":1,"price":25}]},
 {"id":3,"user":"ann","status":"paid","items":[{"sku":"b","qty":2,"price":25},{"sku":"c","qty":1,"price":5}]}
]}
```

## Paths

```console
$ jq --version
jq-1.8.1
$ jq '.shop' orders.json
"demo"
$ jq -r '.shop' orders.json
demo
$ jq '.orders[0].user, .orders[-1].id' orders.json
"ann"
3
```

Without `-r` a string is printed quoted, as JSON.

## Arrays

`.[]` emits elements one by one; later filters apply to each.

```console
$ jq -r '.orders[].user' orders.json
ann
bob
ann
$ jq -c '.orders[] | {id, user}' orders.json
{"id":1,"user":"ann"}
{"id":2,"user":"bob"}
{"id":3,"user":"ann"}
$ jq '.orders | length' orders.json
3
```

## Filtering

```console
$ jq -c '.orders[] | select(.status == "paid") | .id' orders.json
1
3
$ jq -c '[.orders[] | select(.items | length > 1)]' orders.json | cut -c1-80
[{"id":3,"user":"ann","status":"paid","items":[{"sku":"b","qty":2,"price":25},{"
```

Square brackets around an expression collect a stream back into an array.

## Transforming and sums

```console
$ jq -c '.orders | map({id, total: (.items | map(.qty * .price) | add)})' orders.json
[{"id":1,"total":20},{"id":2,"total":25},{"id":3,"total":55}]
$ jq '[.orders[].items[] | .qty * .price] | add' orders.json
100
```

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)

## Sources

- [jq manual](https://jqlang.org/manual/)
- [jq FAQ](https://github.com/jqlang/jq/wiki/FAQ)
- [jq cookbook](https://github.com/jqlang/jq/wiki/Cookbook)
