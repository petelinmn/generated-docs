---
title: "Quiz: product analytics"
lang: en
track: clickhouse
kind: recipe
doc: quiz
slug: product-analytics
part: 2
tags: [clickhouse, product-analytics]
status: draft
updated: 2026-12-10
---

# Quiz: product analytics

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Label: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you compute DAU?

- A) `SELECT toDate(ts), count() FROM events GROUP BY 1`
- B) `SELECT toDate(ts), uniqExact(user_id) FROM events GROUP BY 1`
- C) `SELECT toDate(ts), sum(user_id) FROM events GROUP BY 1`
- D) `SELECT count(DISTINCT toDate(ts)) FROM events`

<details><summary>Answer</summary>

**B.** DAU is unique users per day. `count()` counts events, not people.
→ [Basics](basics.en.md#active-users)

</details>

## 2. 🟢 What does `windowFunnel(3600)(ts, c1, c2, c3)` return for a user?

- A) The number of events matching the conditions
- B) The number of the last step of a chain completed in order within an hour
- C) The time it took to complete the funnel
- D) An array of flags for each step

<details><summary>Answer</summary>

**B.** For example, 2 means the user met the first two conditions in order, and the third did not happen or happened after the window.
→ [Basics](basics.en.md#funnel)

</details>

## 3. 🟢 The funnel returned levels: 1 — 131, 2 — 187, 3 — 205, 4 — 477 users. How many reached at least step 3?

- A) 205
- B) 682
- C) 477
- D) 1000

<details><summary>Answer</summary>

**B.** "At least step 3" means levels 3 and 4: 205 + 477 = 682.
→ [Basics](basics.en.md#funnel)

</details>

## 4. 🟢 What does `retention(c1, c2, c3)` return?

<details><summary>Answer</summary>

An array of three flags: whether c1 held, whether c2 held together with c1, whether c3 held together with c1. Summing the flags over users gives the cohort size and the number who returned.
→ [Basics](basics.en.md#retention)

</details>

## 5. 🟢 How do you count paying users in the same pass as the total number of users?

- A) Two queries and a `JOIN`
- B) `uniqExactIf(user_id, event = 'purchase')`
- C) `countIf(event = 'purchase')`
- D) `uniqExact(user_id) WHERE event = 'purchase'` in the same `SELECT`

<details><summary>Answer</summary>

**B.** The `-If` combinator makes an aggregate conditional. `countIf` counts purchases, not buyers.
→ [Basics](basics.en.md#conversion-and-revenue)

</details>

## 6. 🟡 How do you detect the start of a new session from events?

- A) Every event is a new session
- B) A pause since the user's previous event longer than a threshold (say, 30 minutes) — via `lagInFrame`
- C) A new day is a new session
- D) Only by the client's session number

<details><summary>Answer</summary>

**B.** A "pause longer than the threshold" flag and a running sum of the flags per user give the session number.
→ [Advanced](advanced.en.md#sessions)

</details>

## 7. 🟡 A summary table stores `uniqState(user_id)` per day. How do you get the uniques for a week?

- A) `sum(uniqMerge(users))` over the days
- B) `uniqMerge(users)` filtered to the week, without grouping by day
- C) Impossible, raw data is needed
- D) `max(uniqMerge(users))`

<details><summary>Answer</summary>

**B.** States are combined: `uniqMerge` over all days of the week gives the uniques for the week.
→ [Advanced](advanced.en.md#summary-table-for-dashboards)

</details>

## 8. 🟡 When is `uniq` preferable to `uniqExact`? (several correct)

- A) A dashboard over billions of events
- B) Reconciling revenue with accounting
- C) An aggregate in a summary table with limited memory per state
- D) Counting 10 users in a test

<details><summary>Answer</summary>

**A and C.** `uniq` uses bounded memory and errs by a fraction of a percent. Reconciliation needs exactness, and small sets gain nothing.
→ [Advanced](advanced.en.md#approximate-uniques)

</details>

## 9. 🟡 `sequenceMatch('(?1)(?2)')(ts, event = 'add_to_cart', event = 'purchase')`, and there was a `checkout` event between the cart and the purchase. Does the pattern match?

<details><summary>Answer</summary>

Yes. The function considers only events that match at least one condition; `checkout` is skipped, and the purchase is the next considered event.
→ [Advanced](advanced.en.md#sequences)

</details>

## 10. 🔴 DAU over 7 days: 397, 358, 327, 247, 230, 192, 179. What is WAU?

- A) 1930
- B) 397
- C) It cannot be computed from these numbers
- D) 276 (the average)

<details><summary>Answer</summary>

**C.** One user appears on several days; WAU is computed over raw data or from `uniqState` states. In the example it is 881.
→ [Expert](expert.en.md#1-the-sum-of-dau-is-not-wau)

</details>

## 11. 🔴 Day-1 retention came out as 100% of all users. The first `retention` condition is `event = 'signup'`. What is wrong?

<details><summary>Answer</summary>

The first condition does not set the signup date, so the cohort became all users, and "returned" became everyone active on the given day, including those who signed up that day. You need `event = 'signup' AND toDate(ts) = '…'`.
→ [Expert](expert.en.md#2-the-first-retention-condition-defines-the-cohort)

</details>

## 12. 🔴 Two funnel events were recorded in the same second. How do you guarantee a step counts only with strictly increasing time?

- A) `windowFunnel(3600, 'strict_increase')`
- B) Enlarge the window
- C) `windowFunnel(0)`
- D) It is impossible

<details><summary>Answer</summary>

**A.** By default events with equal timestamps can advance the funnel; `strict_increase` requires strictly increasing time.
→ [Expert](expert.en.md#3-equal-timestamps-and-the-window-in-a-funnel)

</details>
