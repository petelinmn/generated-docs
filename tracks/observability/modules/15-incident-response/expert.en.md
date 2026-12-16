---
title: "Incident response: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Incident response: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The method

Symptom → hypothesis → a check that could disprove it → the next step. Write the timeline as you go: it cannot be restored later.

## Traps

- coincidence in time does not prove a cause (check a control group: here version 1.8.2);
- confirmation bias: looking only for evidence of your own version;
- several changes at once prevent understanding what helped.

## The postmortem

Impact, timeline, causes and contributing factors, what helped and hindered, actions with owners and dates. The wording is about the system, not about people.

## Reference

| Process metric | Meaning |
|---|---|
| time to detect | from the start to the alert |
| time to respond | from the alert to a person |
| time to restore | until the service is back |

| Artifact | Purpose |
|---|---|
| runbook | what to do on a particular alert |
| timeline | what happened and when |
| postmortem | conclusions and tasks |

## Gotchas

### Gotcha 1. Seeking the cause instead of mitigating

Users suffer while debugging goes on.

### Gotcha 2. Everyone changes everything at once

It is unclear what worked, and new breakages appear.

### Gotcha 3. A postmortem with a culprit

Next time the mistake will be kept quiet.

## Code review checklist

- [ ] There is a commander
- [ ] Mitigation first
- [ ] The timeline is written
- [ ] Status is reported regularly
- [ ] Recovery is confirmed by metrics
- [ ] Postmortem actions have owners

## Interview questions

**1. What to do first?**

<details><summary>Answer</summary>

Estimate the impact and mitigate.

</details>

**2. Who is an incident commander?**

<details><summary>Answer</summary>

A coordinator, not the chief debugger.

</details>

**3. What is a runbook?**

<details><summary>Answer</summary>

Instructions for an alert.

</details>

**4. What is a blameless postmortem?**

<details><summary>Answer</summary>

An analysis without looking for culprits.

</details>

**5. Trick: is correlation the cause?**

<details><summary>Answer</summary>

No.

</details>

**6. What to check first?**

<details><summary>Answer</summary>

Recent changes.

</details>

**7. How to make sure everything is fixed?**

<details><summary>Answer</summary>

The SLI is back to normal.

</details>

**8. Why a timeline?**

<details><summary>Answer</summary>

For analysis and handing over duty.

</details>

**9. When to roll back?**

<details><summary>Answer</summary>

If the incident coincided with a rollout and the rollback is safe.

</details>

**10. What is MTTR?**

<details><summary>Answer</summary>

Mean time to restore; it helps to look at the distribution too.

</details>

## Cheat sheet

```text
impact -> commander -> mitigate -> communicate -> root cause -> postmortem
ask: what changed?
hypothesis -> test that could disprove it
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Google SRE Book: Managing Incidents](https://sre.google/sre-book/managing-incidents/)
- [Google SRE Book: Effective Troubleshooting](https://sre.google/sre-book/effective-troubleshooting/)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [Google SRE Book: Being On-Call](https://sre.google/sre-book/being-on-call/)
