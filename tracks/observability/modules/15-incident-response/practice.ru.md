---
title: "Практикум: Расследование инцидентов"
lang: ru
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

# Практикум: Расследование инцидентов

🌐 **Русский** · [English](practice.en.md)

Разбор инцидента по логам: когда начались ошибки и какая версия виновата. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны: Python 3.13+.

```bash
mkdir obs-practice && cd obs-practice   # папка для файлов практикума
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
```

## Часть 1. Логи инцидента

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

## Часть 2. Поиск причины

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

**Проверка:** Ошибки начались с выкладки версии 1.9.0.

## Убрать за собой

```bash
deactivate
cd .. && rm -r obs-practice
```

## Связанные материалы

- [Расследование инцидентов](overview.ru.md)
