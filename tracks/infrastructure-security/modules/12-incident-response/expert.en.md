---
title: "Incident response: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 12-incident-response
part: 3
tags: [incident-response, forensics, containment, eradication, postmortem, evidence, chain-of-custody, runbook, mttr]
versions: "NIST SP 800-61, Python 3.14"
status: draft
updated: 2026-12-15
---

# Incident response: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The hash chain.** Each record includes the previous one's hash; changing any record changes its hash and breaks the link to the next — the edit is visible (verified: `broken at entry 1`). This is the basis of immutable logs; to protect against a full chain rewrite the last record's hash is stored separately (an external anchor).

**Timeline and intervals.** Metrics: time to detect (first intrusion → alert, 43 minutes in the example), to contain (alert → isolation, 14 minutes), to recover. Event times must be on one scale (UTC) — otherwise intervals are meaningless.

**The phase state machine.** The phases form a cycle; skipping (`detection → recovery`) is forbidden: recovering before eradicating the cause leads to re-compromise (verified: `cannot go detection -> recovery`). In reality phases overlap and repeat (new findings return to containment).

**Copies and hashes.** A bit-for-bit copy gives the same SHA-256 as the original (verified with `dd`, `sha256sum`, `cmp`); work with the copy, keep the original unchanged.

> ⚠️ Verify: real forensic tools (memory dumping, disk image analysis, EDR isolation, cloud snapshots) were not run. The "disk" copy is a random 4096 bytes; hash values are random and not shown. The response phases follow NIST SP 800-61 in general terms; check against the current edition. Legal requirements (preserving evidence, notifying regulators, deadlines) depend on the jurisdiction — involve lawyers.

## Reference

| Element | Purpose | Note |
|---|---|---|
| a plan and roles | fast coordination | in advance, with drills |
| severity (SEV) | whom to raise | by data, spread, business |
| containment | stop damage | do not lose evidence |
| an image and hash | evidence | work with a copy |
| chain of custody | who/what/when | an immutable log |
| recovery | a clean state | after eradicating the cause |
| review | lessons | blameless |
| intervals | time to detect/contain | improvement metrics |

## Gotchas

### Gotcha 1. A reboot erases evidence

Memory contents and connections are lost; dump first.

### Gotcha 2. Recovering before eradication

The attacker returns through the same hole (verified: the transition is forbidden by the model).

### Gotcha 3. An edit without a trace

An ordinary log can be edited unnoticed; a hash chain cannot (verified).

### Gotcha 4. A compromised communication channel

If the attacker reads mail/chat, the plan is exposed; a backup channel is needed.

### Gotcha 5. Different time zones

The timeline gets distorted; use UTC.

### Gotcha 6. Looking for someone to blame

Hides causes and lowers readiness to report incidents.

## Code review checklist

- [ ] There is a response plan, roles, contacts and a backup communication channel.
- [ ] Drills run for the main scenarios.
- [ ] Severity and escalation criteria are defined.
- [ ] Evidence is taken before rebooting; a chain of custody is kept.
- [ ] Recovery is from a clean image after eradicating the cause.
- [ ] After an incident — a blameless review with actions and deadlines.
- [ ] Notification duties to regulators and customers are known.

## Interview questions

**1. Name the response phases.**

<details><summary>Answer</summary>

Preparation, detection, containment, eradication, recovery, review.

</details>

**2. (Trick) (Trick) What must you not do right after detecting a host compromise?**

<details><summary>Answer</summary>

Reboot and "clean": evidence disappears; image and memory dump first.

</details>

**3. Why a hash chain in the evidence log?**

<details><summary>Answer</summary>

Editing a record breaks the chain — tampering is visible.

</details>

**4. What is containment?**

<details><summary>Answer</summary>

Stopping spread (isolation, revoking access) without losing evidence.

</details>

**5. (Trick) (Trick) Can the service be restored before eradicating the cause?**

<details><summary>Answer</summary>

No: the attacker returns (the model forbids the transition).

</details>

**6. What is the order of volatility?**

<details><summary>Answer</summary>

Memory and connections, then disk, then logs.

</details>

**7. What is a blameless review?**

<details><summary>Answer</summary>

Analysis of causes and improvements, not a hunt for a culprit.

</details>

**8. Which intervals are measured?**

<details><summary>Answer</summary>

To detect, to contain, to recover.

</details>

**9. (Trick) (Trick) Why a backup communication channel?**

<details><summary>Answer</summary>

The main one may be compromised and the attacker learns the plan.

</details>

**10. Why drills?**

<details><summary>Answer</summary>

They reveal gaps in plans and tools before a real incident.

</details>

## Cheat sheet

```text
preparation → detection → containment → eradication → recovery → review
evidence before reboot: image+memory+hashes
hash chain   UTC   backup channel
blameless review   drills
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [NIST SP 800-61 Rev. 2: Computer Security Incident Handling Guide](https://csrc.nist.gov/pubs/sp/800/61/r2/final)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [SANS: Incident Handler's Handbook](https://www.sans.org/white-papers/33901/)
- [RFC 3227: Guidelines for Evidence Collection and Archiving](https://www.rfc-editor.org/rfc/rfc3227)
- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
