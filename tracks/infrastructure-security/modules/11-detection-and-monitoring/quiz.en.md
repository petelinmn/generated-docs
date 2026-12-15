---
title: "Quiz: detection and monitoring"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 11-detection-and-monitoring
part: 3
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
status: draft
updated: 2026-12-15
---

# Quiz: detection and monitoring

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where to keep security logs?

- A) only on the host
- B) separately from the host
- C) nowhere
- D) in code

<details><summary>Answer</summary>

**B.** An attacker erases local ones.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is critical in our log?

- A) any sign-in
- B) any failure
- C) any sudo
- D) success after password guessing

<details><summary>Answer</summary>

**D.** `critical` in the model.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is a SIEM?

- A) a system for collecting and correlating events
- B) an antivirus
- C) encryption
- D) a network

<details><summary>Answer</summary>

**A.** Plus alerts.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does precision measure?

- A) speed
- B) volume
- C) the share of true positives
- D) the number of rules

<details><summary>Answer</summary>

**C.** TP/(TP+FP).
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Why NTP for logs?

- A) for encryption
- B) for correlation by time
- C) for speed
- D) not needed

<details><summary>Answer</summary>

**B.** A common time scale.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What is Falco?

- A) an image scanner
- B) a build system
- C) a runtime behavior detector
- D) a firewall

<details><summary>Answer</summary>

**C.** System calls.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does mapping to ATT&CK give?

- A) a map of coverage gaps
- B) encryption
- C) patches
- D) a network

<details><summary>Answer</summary>

**A.** By tactics.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to do with a noisy rule?

- A) disable
- B) ignore
- C) delete the log
- D) narrow the condition and measure precision

<details><summary>Answer</summary>

**D.** Do not disable.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does every alert need?

- A) a nice colour
- B) an owner, a deadline and a runbook
- C) a picture
- D) a licence

<details><summary>Answer</summary>

**B.** Otherwise it gets lost.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What is EDR?

- A) a language
- B) a protocol
- C) observation and isolation of endpoints
- D) a key type

<details><summary>Answer</summary>

**C.** Agents on hosts.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does precision 0.33 show?

- A) a perfect rule
- B) no alerts
- C) no noise
- D) two false for one true

<details><summary>Answer</summary>

**D.** Verified on `R2`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does the rule "≥5 failures" lack in reality?

- A) a time window and exceptions
- B) a threshold
- C) a source
- D) a log

<details><summary>Answer</summary>

**A.** Otherwise false positives.
→ [Expert](expert.en.md)

</details>
