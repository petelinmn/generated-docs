---
title: "jq"
lang: en
track: linux
kind: library
doc: overview
slug: jq
part: 1
levels: [1, 2, 3, 4]
tags: [jq, json, data-processing]
versions: "jq (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# jq

🌐 [Русский](overview.ru.md) · **English**

> Tool: jq — filtering and transforming JSON on the command line.

## In short

**jq** is a small language for JSON. A jq program is a filter: it takes a value and yields zero, one or several values; filters are joined with `|` like shell commands. The path `.a.b`, array iteration `.[]`, `select`, `map` and building new objects are enough to take apart API responses and logs.

## Key ideas

- `.` is the input as is; `.a.b` a path; `.[]` every element.
- `|` passes results on, `,` concatenates streams.
- `select(condition)` filters, `map(f)` transforms an array.
- `-r` prints strings without quotes, `-c` compact JSON.
- Pass shell values with `--arg`, not by string concatenation.
- `//` supplies a default.

## Minimal example

```console
$ jq -c '.orders | map({id, total: (.items | map(.qty * .price) | add)})' orders.json
[{"id":1,"total":20},{"id":2,"total":25},{"id":3,"total":55}]
$ jq '[.orders[].items[] | .qty * .price] | add' orders.json
100
```

## When to use and when not

| Task | Tool |
|---|---|
| Parse an API response or `--output json` | jq |
| JSON Lines logs | jq |
| Complex business logic | Python |
| YAML | yq |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | field paths, arrays, filtering, raw output |
| [2. Advanced theory](advanced.en.md) | transforming, grouping, variables, errors and streams |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux jq level 5` |
| 6. Tests | not created yet — `/learn linux jq level 6` |

## Related materials

- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)
- [curl](../curl/overview.en.md)
