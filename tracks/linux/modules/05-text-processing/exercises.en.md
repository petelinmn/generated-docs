---
title: "Exercises: Text processing"
lang: en
track: linux
kind: module
doc: exercises
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-03
---

# Exercises: Text processing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Top clients

**Task:** find the IP address with the most requests in `access.log`.

**Expected result:** `      3 10.0.0.1`.

<details><summary>Hint</summary>

`cut`, `sort`, `uniq -c`, `sort -rn`, `head`.

</details>

<details><summary>Solution</summary>

```bash
cut -d' ' -f1 access.log | sort | uniq -c | sort -rn | head -1
```

</details>

## 2. 🟢 Errors

**Task:** print line numbers and lines with codes 401, 404 and 500.

**Expected result:** three lines numbered 3, 5, 6.

<details><summary>Hint</summary>

`grep -nE`.

</details>

<details><summary>Solution</summary>

```bash
grep -nE ' (401|404|500) ' access.log
```

</details>

## 3. 🟡 Salary by department

**Task:** sum `salary` by `dept` from `users.csv`.

**Expected result:** `dev 220` and `ops 170`.

<details><summary>Hint</summary>

`awk -F,`, an array, `END`, `NR>1`.

</details>

<details><summary>Solution</summary>

```bash
awk -F, 'NR>1 {sum[$2]+=$3} END {for (d in sum) print d, sum[d]}' users.csv | sort
```

</details>

## 4. 🟡 A safe edit

**Task:** replace `dev` with `eng` in a copy of `users.csv` with a backup and show both files.

**Expected result:** `u2.csv` has `eng`, `u2.csv.bak` has `dev`.

<details><summary>Hint</summary>

`sed -i.bak`.

</details>

<details><summary>Solution</summary>

```bash
cp users.csv u2.csv
sed -i.bak 's/dev/eng/' u2.csv
cat u2.csv
cat u2.csv.bak
```

</details>

## 5. 🔴 Names with spaces

**Task:** create `my file.txt` and list it through `xargs` without breaking the name.

**Expected result:** `./my file.txt`.

<details><summary>Hint</summary>

`find -print0` and `xargs -0`.

</details>

<details><summary>Solution</summary>

```bash
touch 'my file.txt'
find . -name '*.txt' -print0 | xargs -0 ls
```

</details>
