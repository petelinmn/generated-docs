---
title: "Incident response: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 12-incident-response
part: 3
tags: [incident-response, forensics, containment, eradication, postmortem, evidence, chain-of-custody, runbook, mttr]
versions: "NIST SP 800-61, Python 3.14"
status: draft
updated: 2026-12-15
---

# Incident response: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [detection and monitoring](../11-detection-and-monitoring/basics.en.md) · **Time:** ~2 h

The models were verified by running (Python 3.14); the output was copied from the run.

## Phases

| Phase | What is done |
|---|---|
| preparation | a plan, roles, communication channels, access, drills |
| detection and assessment | confirm the incident, determine severity and scope |
| containment | stop spreading: isolate the host, revoke access |
| eradication | remove the cause: credentials, vulnerability, malicious changes |
| recovery | return the service from a clean state, watch |
| review | what happened, why, what to improve |

Transitions are ordered; the model forbids skipping a phase:

```python
FLOW = {"preparation": ["detection"], "detection": ["containment"], "containment": ["eradication"],
        "eradication": ["recovery"], "recovery": ["lessons"], "lessons": ["preparation"]}
def advance(state, nxt):
    if nxt not in FLOW[state]:
        raise ValueError(f"cannot go {state} -> {nxt}")
    return nxt
s = "detection"
for n in ("containment", "eradication", "recovery"):
    s = advance(s, n)
print("state:", s)
try:
    advance("detection", "recovery")
except ValueError as e:
    print("error:", e)
```

```text
state: recovery
error: cannot go detection -> recovery
```

## Severity

A simple matrix: data affected, spread, business criticality.

```python
def severity(data_exposed, spread, business_critical):
    score = (2 if data_exposed else 0) + (2 if spread else 0) + (1 if business_critical else 0)
    return "SEV1" if score >= 4 else "SEV2" if score >= 2 else "SEV3"
print(severity(True, True, True), severity(True, False, False), severity(False, False, True))
```

```text
SEV1 SEV2 SEV3
```

## Evidence

The first rule: do not destroy evidence. Take a disk image and a memory dump before rebooting, record hashes, who did what and when. A disk copy must match the original:

```bash
head -c 4096 /dev/urandom > disk.img
dd if=disk.img of=copy.img bs=512 status=none
sha256sum disk.img copy.img
cmp disk.img copy.img && echo identical
```

```text
<hash> *disk.img
<same hash> *copy.img
identical
```

An evidence log with chained hashes lets you notice after-the-fact edits:

```python
class EvidenceLog:
    def __init__(self):
        self.entries = []

    def add(self, who, what):
        prev = self.entries[-1]["hash"] if self.entries else "0" * 64
        body = {"who": who, "what": what, "prev": prev}
        h = hashlib.sha256(json.dumps(body, sort_keys=True).encode()).hexdigest()
        self.entries.append({**body, "hash": h})

    def verify(self):
        prev = "0" * 64
        for i, e in enumerate(self.entries):
            body = {"who": e["who"], "what": e["what"], "prev": e["prev"]}
            ok = e["prev"] == prev and e["hash"] == hashlib.sha256(json.dumps(body, sort_keys=True).encode()).hexdigest()
            if not ok:
                return f"broken at entry {i}"
            prev = e["hash"]
        return "intact"

log = EvidenceLog()
log.add("analyst1", "imaged disk of host1, sha256 recorded")
log.add("analyst1", "captured memory dump")
log.add("analyst2", "exported auth logs")
print("chain:", log.verify(), "| entries:", len(log.entries))
log.entries[1]["what"] = "nothing captured"
print("after edit:", log.verify())
```

```text
chain: intact | entries: 3
after edit: broken at entry 1
```

After a record is changed the chain breaks at the changed record.

## Timeline

A timeline of events and key intervals:

```python
T = lambda s: datetime.fromisoformat(s)
events = [
    ("2026-12-15T09:58", "initial access: password guessed"),
    ("2026-12-15T10:03", "attacker reads /etc/shadow"),
    ("2026-12-15T10:41", "alert fires"),
    ("2026-12-15T10:55", "host isolated"),
    ("2026-12-15T13:10", "credentials rotated, eradication done"),
    ("2026-12-15T15:30", "service restored from clean image"),
]
for t, e in sorted(events):
    print(t[11:], e)
ts = {e: T(t) for t, e in events}
first = ts["initial access: password guessed"]
detect = ts["alert fires"]
contain = ts["host isolated"]
print("time to detect:", detect - first, "| time to contain:", contain - detect)
```

```text
09:58 initial access: password guessed
10:03 attacker reads /etc/shadow
10:41 alert fires
10:55 host isolated
13:10 credentials rotated, eradication done
15:30 service restored from clean image
time to detect: 0:43:00 | time to contain: 0:14:00
```

From password guessing to the alert took 43 minutes, from the alert to isolation 14. These intervals (time to detect and to contain) are the main improvement metrics.

> ⚠️ Verify: real forensic tools (memory dumping, disk image analysis, EDR isolation, cloud snapshots) were not run. The "disk" copy is a random 4096 bytes; hash values are random and not shown. The response phases follow NIST SP 800-61 in general terms; check against the current edition. Legal requirements (preserving evidence, notifying regulators, deadlines) depend on the jurisdiction — involve lawyers.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [NIST SP 800-61 Rev. 2: Computer Security Incident Handling Guide](https://csrc.nist.gov/pubs/sp/800/61/r2/final)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [SANS: Incident Handler's Handbook](https://www.sans.org/white-papers/33901/)
- [RFC 3227: Guidelines for Evidence Collection and Archiving](https://www.rfc-editor.org/rfc/rfc3227)
- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
