---
title: "Log analysis"
lang: en
track: linux
kind: recipe
doc: overview
slug: log-analysis
part: 2
levels: [1, 2, 3, 4]
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Log analysis

🌐 [Русский](overview.ru.md) · **English**

> Recipe: answer typical questions about logs right in the terminal.

## In short

Most questions about logs are "who the most", "how many of which errors", "when did it start" and "what is slow". A pipeline answers them: **select** (`grep`, `awk`) → **extract a field** → **group** (`sort | uniq -c`) → **sort** (`sort -rn`). For JSON logs use `jq`, for the systemd journal `journalctl`, for old compressed files `zgrep`. These are investigation tools; continuous analysis is the job of log collection systems.

## Key ideas

- `sort | uniq -c | sort -rn` is "top N".
- `awk` counts and groups in one pass.
- First look at a few lines and the field numbers.
- For latency look at percentiles, not the average.
- Normalise the variable parts of messages before grouping.

## Minimal example

```console
$ awk '{print $1}' access.log | sort | uniq -c | sort -rn | head -3
    211 203.0.113.9
    128 198.51.100.1
     74 198.51.100.2
```

## When to use and when not

| Task | Tool |
|---|---|
| A one-off investigation on a server | these commands |
| Search across many machines | Loki, OpenSearch |
| Metrics and alerts | Prometheus |
| A nice access log report | GoAccess |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | top addresses, status codes, errors in a period |
| [2. Advanced theory](advanced.en.md) | percentiles, grouping by time, compressed and JSON logs, journalctl |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux log-analysis level 5` |
| 6. Tests | not created yet — `/learn linux log-analysis level 6` |

## Related materials

- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [jq](../../tools/jq/overview.en.md)
- [ripgrep](../../tools/ripgrep/overview.en.md)
- [15 · Performance and troubleshooting](../../modules/15-performance-troubleshooting/overview.en.md)
