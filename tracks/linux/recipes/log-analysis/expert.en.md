---
title: "Log analysis: expert"
lang: en
track: linux
kind: recipe
doc: expert
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Log analysis: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Technique reference

| Task | Command |
|---|---|
| Context around an error | `grep -B5 -A10 'ERROR'` |
| The first occurrence | `grep -m1 -n 'ERROR'` |
| Follow new lines | `tail -F app.log \| grep --line-buffered ERROR` |
| A time range | `awk '/10:30/,/10:45/'` |
| Unique values | `sort -u`, `awk '!seen[$0]++'` |
| Sum of a field | `awk '{s+=$N} END {print s}'` |
| In file A but not B | `comm -23 <(sort A) <(sort B)` |
| Many files in parallel | `find … -print0 \| xargs -0 -P4 zgrep` |
| Faster on large files | `LC_ALL=C grep -F` |

`tail -F` keeps following after rotation, `-f` does not.

> ⚠️ Check: the following, `comm`, `xargs -P` and `LC_ALL=C` techniques are from the documentation and were not run here.

## Multiline records

A stack trace spans several lines; line-based `grep` loses them. `awk` can remember which record a line belongs to:

```console
$ printf '%s\n' '10:00 ERROR boom' '  at A.run()' '  at B.call()' '10:01 INFO ok' > trace.log
$ grep -c ERROR trace.log
1
$ awk '/^[0-9]/ {p = /ERROR/} p' trace.log
10:00 ERROR boom
  at A.run()
  at B.call()
```

## Gotchas

- **`uniq` merges adjacent lines only** — `sort` first.
- **`sort` without `-n`** compares as strings:

```console
$ printf '%s\n' 100 9 25 > n.txt
$ sort n.txt | tr '\n' ' '; echo
100 25 9 
$ sort -n n.txt | tr '\n' ' '; echo
9 25 100 
```

- **`grep` in a pipeline buffers** when following — `--line-buffered`.
- **`awk` fields shift** if values contain spaces (User-Agent).
- **Time zones:** the log is UTC while you ask in local time.
- **Logs contain personal data:** do not copy them around carelessly.

## At scale

With many files and machines manual digging does not scale: you need structured (JSON) logs with a `trace_id`, central collection, indexes, dashboards and metric alerts. Rotation is configured with `logrotate` or journald limits so logs do not fill the disk.

## Interview questions

<details><summary>1. How to get the top values of a field?</summary>

`sort | uniq -c | sort -rn | head`.

→ [basics](basics.en.md#who-the-most)

</details>

<details><summary>2. How to select server errors?</summary>

`awk '$9 >= 500'`.

→ [basics](basics.en.md#status-codes)

</details>

<details><summary>3. How to find when a failure started?</summary>

Group errors into time buckets.

→ [basics](basics.en.md#when-it-started)

</details>

<details><summary>4. A sign of password guessing?</summary>

Many 401s on login from one address.

→ [basics](basics.en.md#a-suspicious-client)

</details>

<details><summary>5. Why are percentiles better than the average?</summary>

The average hides rare slow requests.

→ [advanced](advanced.en.md#latency)

</details>

<details><summary>6. How to search `.gz` files?</summary>

`zgrep`, `zcat -f`.

→ [advanced](advanced.en.md#compressed-and-rotated-logs)

</details>

<details><summary>7. Why normalise messages?</summary>

So identical errors group together.

→ [advanced](advanced.en.md#grouping-similar-messages)

</details>

<details><summary>8. How to show only errors from the journal?</summary>

`journalctl -p err`.

→ [advanced](advanced.en.md#journalctl)

</details>

<details><summary>9. Why does `grep ERROR` lose the stack trace?</summary>

It works line by line.

→ [expert](expert.en.md#multiline-records)

</details>

<details><summary>10. Why `sort` before `uniq`?</summary>

`uniq` merges only adjacent lines.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. How does `tail -F` differ from `-f`?</summary>

It reopens the file after rotation.

→ [expert](expert.en.md#technique-reference)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [jq](../../tools/jq/overview.en.md)
- [ripgrep](../../tools/ripgrep/overview.en.md)
- [15 · Performance and troubleshooting](../../modules/15-performance-troubleshooting/overview.en.md)

## Sources

- [GNU awk manual](https://www.gnu.org/software/gawk/manual/gawk.html)
- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [sort invocation](https://www.gnu.org/software/coreutils/manual/html_node/sort-invocation.html)
- [journalctl(1)](https://www.freedesktop.org/software/systemd/man/latest/journalctl.html)
- [jq manual](https://jqlang.org/manual/)
