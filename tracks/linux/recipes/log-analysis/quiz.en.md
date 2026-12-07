---
title: "Quiz: Log analysis"
lang: en
track: linux
kind: recipe
doc: quiz
slug: log-analysis
part: 2
tags: [logs, awk, grep, journalctl, one-liners]
versions: "Ubuntu 26.04, coreutils, awk"
status: draft
updated: 2026-12-07
---

# Quiz: Log analysis

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `uniq -c` do?

- A) Compresses a file
- B) Counts consecutive identical lines
- C) Counts all uniques in any order
- D) Removes empty lines

<details><summary>Answer</summary>

**B.** Hence `sort` before it.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `awk '{print $1}'` print?

- A) The first character
- B) The file name
- C) The first field of each line
- D) The first line

<details><summary>Answer</summary>

**C.** Fields are split on whitespace.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to sort numbers descending?

- A) `sort -r`
- B) `sort -d`
- C) `uniq -r`
- D) `sort -rn`

<details><summary>Answer</summary>

**D.** `-n` compares numerically.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to read one systemd service's logs?

- A) `journalctl -u name`
- B) `dmesg -u`
- C) always `cat /var/log/name`
- D) `systemctl logs`

<details><summary>Answer</summary>

**A.** Services' stdout goes to the journal.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 p95 = 300 ms means:

- A) The maximum is 300 ms
- B) 95% of requests took at most 300 ms
- C) The average is 300 ms
- D) 95 requests of 300 ms

<details><summary>Answer</summary>

**B.** The other 5% are slower.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 "user 1 not found" and "user 2 not found" count separately. The fix?

- A) `uniq -i`
- B) `grep -w`
- C) Replace numbers with a placeholder before grouping
- D) `sort -n`

<details><summary>Answer</summary>

**C.** `sed -E 's/[0-9]+/N/g'`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `tail -f app.log | grep X | tee out` shows lines late. Why?

- A) tail is slow
- B) tee drops lines
- C) The disk is full
- D) grep buffers output into a pipe

<details><summary>Answer</summary>

**D.** `--line-buffered`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to read `app.log` and `app.log.1.gz` together?

- A) `zcat -f app.log app.log.1.gz`
- B) `cat *`
- C) `gzip app.log`
- D) `head -z`

<details><summary>Answer</summary>

**A.** `cat` would output binary data.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Fields after the User-Agent are shifted. Why?

- A) Rotation
- B) The value contains spaces
- C) awk is limited to 10 fields
- D) Encoding

<details><summary>Answer</summary>

**B.** Split on quotes or use JSON logs.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why did `sort` output `100 25 9`?

- A) Always a locale bug
- B) `uniq` is needed
- C) String comparison
- D) It is reverse sorting

<details><summary>Answer</summary>

**C.** Use `-n`.
→ [Expert theory](expert.en.md)

</details>
