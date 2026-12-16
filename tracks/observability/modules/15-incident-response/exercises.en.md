---
title: "Exercises: incident response"
lang: en
track: observability
kind: module
doc: exercises
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
status: draft
updated: 2026-12-16
---

# Exercises: incident response

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A window

Count the error share before 14:17 and after.

<details><summary>Hint</summary>

A filter by time.

</details>

<details><summary>Solution</summary>

```python
before = [r for r in records if r["time"][:5] < "14:17"]
print(sum(r["status"] == 500 for r in before) / len(before))
```

</details>

## 2. A runbook

Sketch a runbook for an error share alert.

<details><summary>Hint</summary>

Checks and actions.

</details>

<details><summary>Solution</summary>

Open the error dashboard; split by version and endpoint; check the last rollout; if it matches, roll back with the release command; confirm by the SLI.

</details>

## 3. A postmortem

Which action prevents a repeat?

<details><summary>Hint</summary>

Where could it have been caught?

</details>

<details><summary>Solution</summary>

A gradual rollout with automatic rollback by error share and a test for the `NullReferenceException` found.

</details>
