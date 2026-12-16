---
title: "Quiz: incident response"
lang: en
track: observability
kind: module
doc: quiz
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
status: draft
updated: 2026-12-16
---

# Quiz: incident response

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What to do before seeking the cause?

- A) Write the postmortem
- B) Switch alerts off
- C) Mitigate the impact
- D) Rewrite the code

<details><summary>Answer</summary>

**C.** Users matter more.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 When did the errors begin in the example?

- A) 14:00
- B) 14:29
- C) 13:17
- D) 14:17

<details><summary>Answer</summary>

**D.** From the output.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which version is at fault?

- A) 1.9.0
- B) 1.8.2
- C) Both equally
- D) Unknown

<details><summary>Answer</summary>

**A.** 35% against 1%.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which action is proposed?

- A) Wait
- B) Roll the version back
- C) Add memory
- D) Restart everything

<details><summary>Answer</summary>

**B.** Fast mitigation.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why compare with 1.8.2?

- A) It is newer
- B) To delete logs
- C) It is a control group
- D) For looks

<details><summary>Answer</summary>

**C.** Otherwise the difference is invisible.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the commander do?

- A) Writes the fix
- B) Repairs the network
- C) Stays silent
- D) Coordinates

<details><summary>Answer</summary>

**D.** The role.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What must a postmortem have?

- A) Actions with owners
- B) The culprit's name
- C) A full database dump
- D) Passwords

<details><summary>Answer</summary>

**A.** Otherwise it repeats.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why are simultaneous changes bad?

- A) They are not
- B) It is unclear what helped
- C) They cure faster
- D) They are cheaper

<details><summary>Answer</summary>

**B.** Testing hypotheses.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is confirmation bias here?

- A) Duplicate alerts
- B) A clock failure
- C) Looking only for arguments for your version
- D) A PromQL error

<details><summary>Answer</summary>

**C.** Disproving checks are needed.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is MTTR alone not enough?

- A) It is always 0
- B) It cannot be computed
- C) It is only for networks
- D) A mean hides the spread

<details><summary>Answer</summary>

**D.** Look at the distribution.
→ [Expert](expert.en.md)

</details>
