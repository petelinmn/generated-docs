---
title: "jq: advanced"
lang: en
track: linux
kind: library
doc: advanced
slug: jq
part: 1
tags: [jq, json, data-processing]
versions: "jq (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# jq: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same `orders.json` file.

## Grouping

```console
$ jq -c '.orders | group_by(.user)[] | {user: .[0].user, orders: length}' orders.json
{"user":"ann","orders":2}
{"user":"bob","orders":1}
$ jq -c '[.orders[].items[].sku] | unique' orders.json
["a","b","c"]
$ jq -c '.orders | max_by(.items | length) | .id' orders.json
3
```

`group_by` sorts by the key and returns an array of groups.

## Strings, TSV and CSV

Interpolation `\(…)` and the formats `@tsv`, `@csv`, `@json`, `@sh`, `@uri`, `@base64`:

```console
$ jq -r '.orders[] | "\(.id): \(.user) [\(.status)]"' orders.json
1: ann [paid]
2: bob [new]
3: ann [paid]
$ jq -r '.orders[] | [.id, .user, .status] | @tsv' orders.json
1	ann	paid
2	bob	new
3	ann	paid
$ jq -r '.orders[] | [.user, .status] | @csv' orders.json
"ann","paid"
"bob","new"
"ann","paid"
```

## Parameters from the shell

`--arg` is always a string, `--argjson` a JSON value; quotes in the data break nothing:

```console
$ name='ann"; drop'
$ jq -n --arg u "$name" --argjson n 5 '{user: $u, limit: $n}'
{
  "user": "ann\"; drop",
  "limit": 5
}
$ jq -c --arg u ann '.orders[] | select(.user == $u) | .id' orders.json
1
3
```

## Updating a document

`=` assigns, `|=` updates in place, `del` removes; the output is a whole new document:

```console
$ jq -c '.orders[1].status = "paid" | .orders[1]' orders.json
{"id":2,"user":"bob","status":"paid","items":[{"sku":"b","qty":1,"price":25}]}
$ jq -c '(.orders[].items[].price) |= . * 2 | .orders[0].items' orders.json
[{"sku":"a","qty":2,"price":20}]
$ jq -c 'del(.orders) | . + {updated: true}' orders.json
{"shop":"demo","updated":true}
```

The file is unchanged. To save: `jq … f.json > tmp && mv tmp f.json`.

## Missing values and errors

```console
$ echo '{"a":null,"b":false,"c":0}' > m.json
$ jq -c '[.a // "d", .b // "d", .c // "d", .zzz // "d"]' m.json
["d","d",0,"d"]
$ jq -c '[has("a"), has("zzz")]' m.json
[true,false]
$ jq '.a.b.c' m.json
null
$ echo '{"a":5}' | jq '.a.b'; echo "exit=$?"
jq: error (at <stdin>:1): Cannot index number with string "b"
exit=5
$ echo '{"a":5}' | jq '.a.b?'; echo "exit=$?"
exit=0
```

`//` fires on both `null` and `false`. For exit codes in scripts use `-e`:

```console
$ echo '{"ok":false}' | jq -e '.ok'; echo "exit=$?"
false
exit=1
$ echo 'not json' | jq .; echo "exit=$?"
jq: parse error: Invalid numeric literal at line 1, column 4
exit=5
```

## Related materials

- [Expert theory](expert.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)

## Sources

- [jq manual](https://jqlang.org/manual/)
- [jq FAQ](https://github.com/jqlang/jq/wiki/FAQ)
- [jq cookbook](https://github.com/jqlang/jq/wiki/Cookbook)
