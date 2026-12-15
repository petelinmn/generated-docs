---
title: "Detection and monitoring: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 11-detection-and-monitoring
part: 3
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
versions: "Python 3.14 (модель / model); Falco, SIEM (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Detection and monitoring: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Logging.** Structured events with time, source, subject, action and result. Time is synchronized (NTP) and in one time zone, otherwise correlation is impossible. Critical logs are protected from change (shipped out, immutable storage).

**Rules and thresholds.** Thresholds (≥5 failures) catch guessing; correlation ("success after guessing") raises confidence: in the model it gave `critical`, while a `root` sign-in alone gave only `high` (verified). Time windows and exceptions are needed in real rules; in the educational model the window is omitted.

**Sigma-like rules.** Conditions over fields (`kind`, `user`, regular expressions through `~`) and a common engine: rules are portable between systems when converted. In the model `R1` and `R2` have one match each (verified).

**Precision and recall.** Precision = TP/(TP+FP); recall is the share of real attacks caught. A rule with precision 0.33 gives two noise items per true finding (verified on a labelled sample); both measures must be balanced.

**Time.** MTTD (mean time to detect) and MTTR (to respond) are the key metrics.

> ⚠️ Verify: Falco, a SIEM and an EDR were not run (no Docker, no Linux kernel with eBPF access, and these products are absent). The Falco rule above was checked only as YAML (PyYAML parse: 1 rule with the fields `rule`, `desc`, `condition`, `output`, `priority`, `tags`); check the condition semantics and field names (`evt.type`, `container.id`, `proc.name`) against the Falco documentation. The model parses a synthetic log.

## Reference

| Component | Purpose | Note |
|---|---|---|
| an event log | who/what/when/from where | time synchronized |
| a SIEM | collection, correlation, alerts | rule tuning needed |
| Falco | process and container behavior | rules on system calls |
| EDR | host observation and isolation | agents on nodes |
| Sigma | a portable rule format | conversion per system |
| ATT&CK | a map of tactics and techniques | coverage assessment |
| precision/recall | rule quality | balance of noise and misses |
| MTTD/MTTR | detection and response speed | key metrics |

## Gotchas

### Gotcha 1. Logs on the host itself

An attacker with root will erase them; ship them out.

### Gotcha 2. Unsynchronized time

Events of different systems cannot be linked; NTP is needed.

### Gotcha 3. Noisy rules

`R2` with precision 0.33: operators will stop reading alerts (verified).

### Gotcha 4. A rule without a window

"≥5 failures" without a window fires on rare errors over months; real rules need a time window.

### Gotcha 5. Data without an owner

Logs are collected but alerts are not read: there is no detection.

### Gotcha 6. Secrets in logs

Passwords and tokens in error messages leak through the SIEM.

## Code review checklist

- [ ] Sign-in, privilege and change logs are collected centrally and protected.
- [ ] Time is synchronized, the event format is common.
- [ ] There are rules for typical attacks; coverage is mapped to ATT&CK.
- [ ] Alerts have an owner, a deadline and a runbook; there is on-call.
- [ ] Rule precision is measured, noisy ones are tuned.
- [ ] No secrets or excess personal data in logs.
- [ ] MTTD and MTTR are measured.

## Interview questions

**1. Why ship logs off the host?**

<details><summary>Answer</summary>

An attacker with root erases local ones.

</details>

**2. (Trick) (Trick) Are five failed sign-ins enough for a critical alert?**

<details><summary>Answer</summary>

No: the combination "success after guessing" is critical (verified).

</details>

**3. What is rule precision?**

<details><summary>Answer</summary>

The share of true positives among all alerts.

</details>

**4. Why a Sigma-like format?**

<details><summary>Answer</summary>

Rules are data, portable between systems.

</details>

**5. What does Falco catch?**

<details><summary>Answer</summary>

Suspicious process and container behavior via system calls.

</details>

**6. (Trick) (Trick) A rule fired 3 times, 2 false. What to do?**

<details><summary>Answer</summary>

Narrow the condition, not disable (precision 0.33).

</details>

**7. Why map to ATT&CK?**

<details><summary>Answer</summary>

Coverage gaps by tactic become visible.

</details>

**8. What is MTTD?**

<details><summary>Answer</summary>

Mean time to detect.

</details>

**9. (Trick) (Trick) Why is time synchronization important?**

<details><summary>Answer</summary>

Without it events of different systems cannot be correlated.

</details>

**10. What must an alert have?**

<details><summary>Answer</summary>

An owner, a response time, a runbook.

</details>

## Cheat sheet

```text
logs outward   NTP time   common schema
thresholds + correlation (success after guessing)
Sigma/Falco/EDR   ATT&CK coverage
precision/recall   MTTD/MTTR   owner+runbook
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [Falco: Rules](https://falco.org/docs/concepts/rules/)
- [Sigma: Generic signature format for SIEM](https://github.com/SigmaHQ/sigma-specification)
- [MITRE ATT&CK](https://attack.mitre.org/)
- [NIST SP 800-92: Guide to Computer Security Log Management](https://csrc.nist.gov/pubs/sp/800/92/final)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
