---
title: "Quiz: optimizer and statistics"
lang: en
track: oracle
kind: module
doc: quiz
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
status: draft
updated: 2026-12-16
---

# Quiz: optimizer and statistics

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the optimizer choose a plan by?

- A) By the order of tables in `FROM`
- B) At random
- C) Alphabetically
- D) By statistics and cost

<details><summary>Answer</summary>

**D.** It is cost based.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a histogram give?

- A) The distribution of column values
- B) A copy of the table
- C) An index
- D) A lock

<details><summary>Answer</summary>

**A.** Needed with skew.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What gathers statistics?

- A) `DBMS_OUTPUT`
- B) `DBMS_STATS`
- C) `VACUUM`
- D) Only `ANALYZE INDEX`

<details><summary>Answer</summary>

**B.** It is the main package.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Two values without a histogram, 100,000 rows. The estimate of an equality?

- A) 1
- B) 100,000
- C) 50,000
- D) 100

<details><summary>Answer</summary>

**C.** `num_rows / num_distinct`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did `city = … AND country = …` give 25,000?

- A) No index
- B) A data error
- C) Too little memory
- D) The conditions were treated as independent

<details><summary>Answer</summary>

**D.** The selectivities were multiplied.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What helps with correlated columns?

- A) `CREATE_EXTENDED_STATS`
- B) `TRUNCATE`
- C) A second primary key
- D) `NOLOGGING`

<details><summary>Answer</summary>

**A.** Statistics on a group.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 When are statistics marked `STALE`?

- A) Never
- B) When a noticeable share of rows changes
- C) Every minute
- D) Only by hand

<details><summary>Answer</summary>

**B.** The default threshold is 10%.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a typo in a hint mean?

- A) The query does not run
- B) Always a full scan
- C) The hint is silently ignored
- D) A compile error

<details><summary>Answer</summary>

**C.** It is a comment.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where to see that a hint was not applied?

- A) `USER_HINTS`
- B) The alert log
- C) Nowhere
- D) `DISPLAY` with `+HINT_REPORT`

<details><summary>Answer</summary>

**D.** The report lists unresolved hints.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is risky about statistics gathered on an empty table before a load?

- A) The plan expects a tiny table
- B) The table will not load
- C) Indexes are dropped
- D) Nothing

<details><summary>Answer</summary>

**A.** A typical cause of nested loops over millions of rows.
→ [Expert](expert.en.md)

</details>
