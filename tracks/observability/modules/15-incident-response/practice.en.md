---
title: "Practicum: Incident response"
lang: en
track: observability
kind: module
doc: practice
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
versions: "Python 3.15"
status: draft
updated: 2026-12-30
---

# Practicum: Incident response

🌐 [Русский](practice.ru.md) · **English**

Investigating an incident from logs: when the errors started and which version is to blame. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Needed: Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
```

## Part 1. The incident logs

`logs.py`:

```bash
cat > logs.py <<'EOF'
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
EOF
```

```bash
python logs.py && head -n 2 app.log && wc -l < app.log
```

```text
{"time": "14:00:00", "version": "1.8.2", "status": 200}
{"time": "14:00:03", "version": "1.8.2", "status": 200}
600
```

## Part 2. Finding the cause

`investigate.py`:

```bash
cat > investigate.py <<'EOF'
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
EOF
```

```bash
python investigate.py
```

```text
first minute with 3+ errors: 14:17
1.8.2:   4 of 400 failed (1.0%)
1.9.0:  70 of 200 failed (35.0%)
[(('1.9.0', 'NullReferenceException'), 70), (('1.8.2', 'timeout'), 4)]
```

**Check:** The errors started with the rollout of version 1.9.0.

## Cleaning up

```bash
deactivate
cd .. && rm -r obs-practice
```

## Related materials

- [Incident response](overview.en.md)
