---
title: "Practicum: text processing"
lang: en
track: linux
kind: module
doc: practice
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-28
---

# Practicum: text processing

🌐 [Русский](practice.ru.md) · **English**

grep, cut, sort, uniq, sed, awk and jq on a web server log and a CSV file. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq jq > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Part 1. The data

```bash
cat > access.log <<'LOG'
10.0.0.1 GET /index.html 200 512
10.0.0.2 GET /api/users 200 2048
10.0.0.1 POST /api/login 401 128
10.0.0.3 GET /index.html 200 512
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
LOG
cat > users.csv <<'CSV'
name,dept,salary
ann,dev,100
bob,ops,80
cid,dev,120
dan,ops,90
CSV
```

## Part 2. grep: selecting lines

```bash
grep -c GET access.log
grep -n 404 access.log
grep -v GET access.log
grep -E " (401|404|500) " access.log
grep -o "^[0-9.]*" access.log | head -2
```

```text
5
6:10.0.0.1 GET /missing 404 0
10.0.0.1 POST /api/login 401 128
10.0.0.1 POST /api/login 401 128
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
10.0.0.1
10.0.0.2
```

## Part 3. cut, sort, uniq: columns and counting

```bash
cut -d, -f1,3 users.csv
cut -d' ' -f1 access.log | sort | uniq -c
cut -d' ' -f1 access.log | sort | uniq -c | sort -rn | head -1
sort -t, -k3 -n -r users.csv | head -2
```

```text
name,salary
ann,100
bob,80
cid,120
dan,90
      3 10.0.0.1
      2 10.0.0.2
      1 10.0.0.3
      3 10.0.0.1
cid,dev,120
ann,dev,100
```

## Part 4. sed: stream editing

```bash
sed -n '2,3p' access.log
sed 's/^10\.0\.0\./client-/' access.log | head -2
sed '/ 200 /d' access.log
sed -i.bak 's/ops/operations/' users.csv && grep operations users.csv; ls users.csv*
```

```text
10.0.0.2 GET /api/users 200 2048
10.0.0.1 POST /api/login 401 128
client-1 GET /index.html 200 512
client-2 GET /api/users 200 2048
10.0.0.1 POST /api/login 401 128
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
bob,operations,80
dan,operations,90
users.csv
users.csv.bak
```

## Part 5. awk: calculations on fields

```bash
awk '{bytes[$1] += $5} END {for (ip in bytes) print ip, bytes[ip]}' access.log | sort
awk '$4 >= 400 {print $1, $3, $4}' access.log
awk '$4 == 200 {s += $5; n++} END {printf "%.1f\n", s/n}' access.log
awk -F, 'NR > 1 {sum[$2] += $3} END {for (d in sum) print d, sum[d]}' users.csv | sort
```

```text
10.0.0.1 640
10.0.0.2 2112
10.0.0.3 512
10.0.0.1 /api/login 401
10.0.0.2 /api/users 500
10.0.0.1 /missing 404
1024.0
dev 220
operations 170
```

## Part 6. jq: JSON

```bash
echo '[{"name":"ann","dept":"dev","salary":100},{"name":"bob","dept":"ops","salary":80}]' > users.json
jq -r '.[].name' users.json
jq '.[] | select(.salary > 90)' users.json
jq '[.[].salary] | add' users.json
jq -c 'group_by(.dept) | map({dept: .[0].dept, n: length})' users.json
```

```text
ann
bob
{
  "name": "ann",
  "dept": "dev",
  "salary": 100
}
180
[{"dept":"dev","n":1},{"dept":"ops","n":1}]
```

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
