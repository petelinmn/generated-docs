---
title: "Quiz: Metrics and troubleshooting"
lang: en
track: cicd
kind: module
doc: quiz
slug: 18-metrics-and-troubleshooting
part: 3
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-04
---

# Quiz: Metrics and troubleshooting

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which DORA metrics are about instability?

- A) Failed deployment recovery time
- B) Change fail rate and deployment rework rate
- C) Deployment frequency and change lead time
- D) Only change fail rate

<details><summary>Answer</summary>

**B.** Recovery time is in the throughput group.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does change lead time measure?

- A) PR review time
- B) The time from a task to a commit
- C) The time from a commit to deployment to production
- D) CI duration

<details><summary>Answer</summary>

**C.** From version control to production.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why is pipeline duration described by the median and p90?

- A) GitHub requires it
- B) The mean cannot be computed
- C) The median is always smaller
- D) The distribution is skewed: rare long runs distort the mean

<details><summary>Answer</summary>

**D.** p90 is the waiting tail.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `echo "::add-mask::$TOKEN"` do?

- A) Replaces the value with `***` in following log lines
- B) Deletes the variable
- C) Encrypts the secret
- D) Hides already printed lines

<details><summary>Answer</summary>

**A.** The mask does not apply backwards.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Where do you write a step's Markdown summary?

- A) Into an artifact
- B) Into the `$GITHUB_STEP_SUMMARY` file
- C) Into `$GITHUB_OUTPUT`
- D) With the `::notice::` command

<details><summary>Answer</summary>

**B.** Up to 1 MiB per step.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Log: `TLS handshake timeout` during `docker push`. What is reasonable?

- A) Raise `timeout-minutes`
- B) Update the lockfile
- C) Rerun; if it repeats — a retry, a mirror, a network check
- D) Fix a test

<details><summary>Answer</summary>

**C.** A network failure is an external cause.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you get only the logs of failed steps?

- A) `gh run list --failed`
- B) `gh run rerun --log`
- C) `gh run watch --errors`
- D) `gh run view <id> --log-failed`

<details><summary>Answer</summary>

**D.** `--log` is the full log.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you enable debug logs for one rerun?

- A) `gh run rerun <id> --debug`
- B) `gh run view --debug`
- C) `::debug::on`
- D) Only through a secret

<details><summary>Answer</summary>

**A.** Permanently — `ACTIONS_STEP_DEBUG`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is passed to `gh run rerun --job`?

- A) The run number
- B) The job's `databaseId` from `gh run view --json jobs`
- C) The job number from the URL
- D) The job name

<details><summary>Answer</summary>

**B.** The documentation warns about this.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 6 of 30 runs turned green on the second attempt. What does it mean?

- A) Not enough runners
- B) A slow cache
- C) Noticeable flakiness of tests or infrastructure
- D) Everything is fine

<details><summary>Answer</summary>

**C.** Count separately and investigate.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 You fixed the workflow and clicked Re-run. Why does it fail again?

- A) The cache was not cleared
- B) `--debug` is needed
- C) GitHub did not apply the changes immediately
- D) A rerun uses the workflow from the original commit

<details><summary>Answer</summary>

**D.** The same `GITHUB_SHA`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 A step prints a PR file containing a `::add-mask::…` line. Why is it dangerous and what to do?

- A) The line runs as a command; use `::stop-commands::`
- B) Not at all
- C) The log gets truncated
- D) `--debug` is needed

<details><summary>Answer</summary>

**A.** Commands are recognized in stdout.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 How long can a job without `timeout-minutes` run by default?

- A) 24 hours
- B) 360 minutes
- C) 60 minutes
- D) Unlimited

<details><summary>Answer</summary>

**B.** Set a limit explicitly.
→ [Expert theory](expert.en.md)

</details>
