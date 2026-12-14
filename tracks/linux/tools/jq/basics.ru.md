---
title: "jq: базовая теория"
lang: ru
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

# jq: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Все примеры используют один файл:

`/lab/orders.json`:

```json
{"shop":"demo","orders":[
 {"id":1,"user":"ann","status":"paid","items":[{"sku":"a","qty":2,"price":10}]},
 {"id":2,"user":"bob","status":"new","items":[{"sku":"b","qty":1,"price":25}]},
 {"id":3,"user":"ann","status":"paid","items":[{"sku":"b","qty":2,"price":25},{"sku":"c","qty":1,"price":5}]}
]}
```

## Пути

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

Без `-r` строка выводится в кавычках, как JSON.

## Массивы

`.[]` выдаёт элементы по одному; дальнейшие фильтры применяются к каждому.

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

## Фильтрация

```console
$ jq -c '.orders[] | select(.status == "paid") | .id' orders.json
1
3
$ jq -c '[.orders[] | select(.items | length > 1)]' orders.json | cut -c1-80
[{"id":3,"user":"ann","status":"paid","items":[{"sku":"b","qty":2,"price":25},{"
```

Квадратные скобки вокруг выражения собирают поток обратно в массив.

## Преобразование и суммы

```console
$ jq -c '.orders | map({id, total: (.items | map(.qty * .price) | add)})' orders.json
[{"id":1,"total":20},{"id":2,"total":25},{"id":3,"total":55}]
$ jq '[.orders[].items[] | .qty * .price] | add' orders.json
100
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [09 · Скрипты Bash](../../modules/09-bash-scripting/overview.ru.md)

## Источники

- [jq manual](https://jqlang.org/manual/)
- [jq FAQ](https://github.com/jqlang/jq/wiki/FAQ)
- [jq cookbook](https://github.com/jqlang/jq/wiki/Cookbook)
