---
title: "Incident response: basics"
lang: en
track: observability
kind: module
doc: basics
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Incident response: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Alerting](../06-alerting/overview.en.md), [SLI, SLO and error budgets](../10-slo/overview.en.md) · **Time:** ~2 h

The module is about the order of actions and analysis by data. The data is made up: a script creates a log with a bad rollout planted in it; the output is copied from a run on Python 3.15.

## A practice incident

The alert: the error share grew. The data is created by `logs.py`:

```python
import json
import random

random.seed(3)
with open("app.log", "w") as out:
    for minute in range(30):
        version = "1.9.0" if minute >= 17 and random.random() < 0.5 else "1.8.2"   # rollout from 14:17
        for i in range(20):
            failed = version == "1.9.0" and i % 3 == 0 or random.random() < 0.005
            record = {"time": f"14:{minute:02}:{i * 3:02}", "version": version, "status": 500 if failed else 200}
            if failed:
                record["error"] = "NullReferenceException" if version == "1.9.0" else "timeout"
            out.write(json.dumps(record) + "\n")
```

```bash
python logs.py && head -n 2 app.log && wc -l < app.log
```

```text
{"time": "14:00:00", "version": "1.8.2", "status": 200}
{"time": "14:00:03", "version": "1.8.2", "status": 200}
600
```

## From symptom to cause

`investigate.py` answers three questions: when it began, what distinguishes failed requests, which error.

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

The errors began at 14:17 and almost all belong to version 1.9.0 with `NullReferenceException`. The action is to roll the version back; the code can be fixed later.

## What to remember

- Restore first
- Ask "what changed"
- Try to disprove a hypothesis
- Keep a timeline
- A blameless analysis

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Google SRE Book: Managing Incidents](https://sre.google/sre-book/managing-incidents/)
- [Google SRE Book: Effective Troubleshooting](https://sre.google/sre-book/effective-troubleshooting/)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [Google SRE Book: Being On-Call](https://sre.google/sre-book/being-on-call/)
