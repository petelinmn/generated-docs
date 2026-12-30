---
title: "Incident response"
lang: en
track: observability
kind: module
doc: overview
slug: 15-incident-response
part: 3
levels: [1, 2, 3, 4]
tags: [observability, incidents, postmortem, on-call, runbook]
versions: "Python 3.15"
status: draft
updated: 2026-12-30
---

# Incident response

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

During an incident the service is **restored first**, then the cause is sought. The investigation goes from a symptom to a hypothesis and a check, and the outcome is recorded in a blameless **postmortem**.

## Key ideas

- Restore first
- Ask "what changed"
- Try to disprove a hypothesis
- Keep a timeline
- A blameless analysis

## Minimal example

```python
import json
from collections import Counter

records = [json.loads(line) for line in open("app.log")]

errors_by_minute = Counter(r["time"][:5] for r in records if r["status"] == 500)
first = min(m for m, n in errors_by_minute.items() if n >= 3)
print("first minute with 3+ errors:", first)

total = Counter(r["version"] for r in records)
failed = Counter(r["version"] for r in records if r["status"] == 500)
for version in sorted(total):
    print(f"{version}: {failed[version]:3} of {total[version]} failed ({failed[version] / total[version]:.1%})")

print(Counter((r["version"], r["error"]) for r in records if "error" in r).most_common(2))
```

```text
first minute with 3+ errors: 14:17
1.8.2:   4 of 400 failed (1.0%)
1.9.0:  70 of 200 failed (35.0%)
[(('1.9.0', 'NullReferenceException'), 70), (('1.8.2', 'timeout'), 4)]
```

## When you need this

- **The process:** for any service with users.
- **Simplified:** in a small team roles are combined.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | an incident and analysis by logs |
| [2. Advanced](advanced.en.md) | order, roles, what changed |
| [3. Expert](expert.en.md) | method, traps, postmortem |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [Logs](../05-logging/overview.en.md)
- [Tracing](../07-distributed-tracing/overview.en.md)
- [CI/CD: rollback and rollout](../../../cicd/overview.en.md)
- [Infrastructure security: response](../../../infrastructure-security/overview.en.md)
- [Architecture and system design](../../../system-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
