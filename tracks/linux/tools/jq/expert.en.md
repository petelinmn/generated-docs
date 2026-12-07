---
title: "jq: expert"
lang: en
track: linux
kind: library
doc: expert
slug: jq
part: 1
tags: [jq, json, data-processing]
versions: "jq (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# jq: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

| Group | Functions |
|---|---|
| Types | `type`, `tostring`, `tonumber`, `arrays`, `objects`, `strings`, `numbers` |
| Objects | `keys`, `has`, `to_entries`, `from_entries`, `with_entries`, `paths`, `getpath` |
| Arrays | `length`, `add`, `sort_by`, `group_by`, `unique_by`, `min_by`, `max_by`, `flatten`, `reverse`, `first`, `last`, `limit`, `index` |
| Strings | `split`, `join`, `test`, `match`, `capture`, `sub`, `gsub`, `ascii_downcase`, `ltrimstr`, `startswith` |
| Streams | `..`, `recurse`, `walk`, `reduce`, `foreach`, `inputs` |
| Control | `if-then-elif-else-end`, `and`, `or`, `not`, `try-catch`, `?`, `def`, `as $x` |
| Dates | `now`, `todate`, `fromdate`, `strftime` |
| Options | `-r`, `-j`, `-c`, `-S`, `-n`, `-s`, `-R`, `-e`, `-f`, `--arg`, `--argjson`, `--slurpfile`, `--rawfile`, `--stream`, `--indent`, `--tab` |

> ⚠️ Check: the table follows the jq manual; the constructs used in the examples were run.

## Reduction and user functions

```console
$ jq -c 'reduce .orders[] as $o ({}; .[$o.user] += 1)' orders.json
{"ann":2,"bob":1}
$ jq -c '[paths(numbers)] | length' orders.json
11
$ jq -c 'def total: map(.qty * .price) | add; .orders[] | [.id, (.items | total)]' orders.json
[1,20]
[2,25]
[3,55]
```

## Logs and large inputs

`-R` reads lines as text; `fromjson?` skips broken ones; `-s` collects all values into an array.

```console
$ printf '%s\n' '{"level":"info","ms":12}' '{"level":"error","ms":350}' 'oops' '{"level":"error","ms":90}' > app.log
$ jq -R -r 'fromjson? | select(.level == "error") | .ms' app.log
350
90
$ jq -R 'fromjson? | .ms' app.log | jq -s '{count: length, max: max}'
{
  "count": 3,
  "max": 350
}
```

`-s` keeps everything in memory. For large files use `inputs` with `reduce`, or `--stream`.

## Internals

jq compiles the program to byte code and runs it for every input value. Everything is a generator: an expression may return several results and the surrounding operations apply to each (so `{a: .[]}` creates several objects). Values are immutable: `.a = 1` builds a new document.

## Gotchas

**Big numbers:** the original text is preserved until arithmetic is done.

```console
$ echo '{"id": 12345678901234567890}' | jq .
{
  "id": 12345678901234567890
}
$ echo '{"id": 12345678901234567890}' | jq '.id + 0'
12345678901234567000
$ jq -n '0.1 + 0.2'
0.30000000000000004
```

- **`> file` onto the input** truncates it before reading.
- **`select` without `[ ]`** yields a stream, not an array.
- **`.[]` on `null`** is an error; write `.items[]?`.
- **Double-quoted programs** let the shell expand `$`; use single quotes.
- **`group_by` and `unique` sort**, losing the original order.

## Alternatives

- **yq** does the same for YAML.
- **gojq, jaq** are Go and Rust implementations with small differences.
- **JMESPath** (`aws --query`) is built into some CLIs.
- **Python** `json` when the logic stops being readable.

## Interview questions

<details><summary>1. What does `-r` do?</summary>

Prints strings without quotes.

→ [basics](basics.en.md#paths)

</details>

<details><summary>2. What does `.[]` mean?</summary>

Emit every element separately.

→ [basics](basics.en.md#arrays)

</details>

<details><summary>3. How to filter elements?</summary>

`select(condition)`.

→ [basics](basics.en.md#filtering)

</details>

<details><summary>4. How does `map(f)` differ from `.[] | f`?</summary>

`map` returns an array.

→ [basics](basics.en.md#transforming-and-sums)

</details>

<details><summary>5. How to pass a shell variable safely?</summary>

`--arg` or `--argjson`.

→ [advanced](advanced.en.md#parameters-from-the-shell)

</details>

<details><summary>6. How does `=` differ from `|=`?</summary>

`|=` computes the new value from the old.

→ [advanced](advanced.en.md#updating-a-document)

</details>

<details><summary>7. When does `//` fire?</summary>

On `null`, `false` and no value.

→ [advanced](advanced.en.md#missing-values-and-errors)

</details>

<details><summary>8. How to read a log with broken lines?</summary>

`-R` and `fromjson?`.

→ [expert](expert.en.md#logs-and-large-inputs)

</details>

<details><summary>9. Why does `{a: .[]}` yield several objects?</summary>

`.[]` is a generator and the construction applies to each result.

→ [expert](expert.en.md#internals)

</details>

<details><summary>10. Why is `jq . f > f` dangerous?</summary>

The file is truncated before reading.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)

## Sources

- [jq manual](https://jqlang.org/manual/)
- [jq FAQ](https://github.com/jqlang/jq/wiki/FAQ)
- [jq cookbook](https://github.com/jqlang/jq/wiki/Cookbook)
