---
title: "Log analysis: advanced"
lang: en
track: linux
kind: recipe
doc: advanced
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Log analysis: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same data.

## Latency

The average hides the tail:

```console
$ awk '{s += $11; n++; if ($11 > m) m = $11} END {printf "avg=%.0f max=%d\n", s/n, m}' access.log
avg=81 max=1075
$ awk '{print $11}' access.log | sort -n | awk '{a[NR]=$1} END {printf "p50=%d p95=%d p99=%d\n", a[int(NR*0.50)], a[int(NR*0.95)], a[int(NR*0.99)]}'
p50=33 p95=230 p99=951
```

## A report by path

One `awk` pass counts requests, mean duration and error share:

```console
$ awk '{n[$7]++; s[$7] += $11; if ($9 >= 500) e[$7]++}
>      END {for (p in n) printf "%s %d %.0f %.1f%%\n", p, n[p], s[p]/n[p], 100*e[p]/n[p]}' access.log | sort -k4 -rn | column -t -N path,requests,avg_ms,errors
path            requests  avg_ms  errors
/api/orders     70        246     22.9%
/               79        95      5.1%
/static/app.js  79        61      2.5%
/api/users      91        55      1.1%
/login          281       49      0.7%
```

## Compressed and rotated logs

```console
$ cp access.log access.log.1 && gzip access.log.1
$ zgrep -c ' 500 ' access.log.1.gz
25
$ zcat -f access.log access.log.1.gz | wc -l
1200
```

`zcat -f` reads both compressed and plain files.

## JSON logs

```console
$ head -1 app.jsonl
{"time": "2026-12-07T10:05:00Z", "level": "error", "path": "/login", "msg": "db timeout"}
$ jq -r '.msg' app.jsonl | sort | uniq -c | sort -rn
     18 db timeout
      7 null reference
$ jq -r 'select(.msg == "db timeout") | .path' app.jsonl | sort | uniq -c | sort -rn | head -2
     12 /api/orders
      2 /login
```

## Grouping similar messages

Identifiers and numbers make identical errors look different. Replace them:

```console
$ printf '%s\n' 'user 17 not found (req a1f3)' 'user 99 not found (req 77bc)' 'disk 91% full' > msgs.txt
$ sed -E 's/req [0-9a-f]+/req <id>/; s/[0-9]+/N/g' msgs.txt | sort | uniq -c | sort -rn
      2 user N not found (req <id>)
      1 disk N% full
```

## journalctl

```console
$ echo 'payment failed: card declined' | systemd-cat -t shop -p err
$ echo 'order created' | systemd-cat -t shop -p info
$ sleep 1
$ journalctl -t shop -o cat --no-pager
payment failed: card declined
order created
$ journalctl -t shop -p err -o cat --no-pager
payment failed: card declined
$ journalctl -t shop -o json --no-pager | jq -r '[.PRIORITY, .MESSAGE] | @tsv'
3	payment failed: card declined
6	order created
$ journalctl -t shop --since '1 hour ago' --no-pager | wc -l
2
```

Handy: `-u unit`, `-b` (since boot), `-f` (follow), `--since`/`--until`, `-g pattern`, `-o json`.

## Related materials

- [Expert theory](expert.en.md)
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
