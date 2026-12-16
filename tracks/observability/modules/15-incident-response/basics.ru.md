---
title: "Расследование инцидентов: базовая теория"
lang: ru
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

# Расследование инцидентов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Алертинг](../06-alerting/overview.ru.md), [SLI, SLO и бюджет ошибок](../10-slo/overview.ru.md) · **Время:** ~2 ч

Модуль о порядке действий и разборе по данным. Данные учебные: скрипт создаёт журнал с заранее заложенной неудачной выкаткой; вывод скопирован из запуска на Python 3.15.

## Учебный инцидент

Алерт: выросла доля ошибок. Данные создаёт `logs.py`:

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

## От симптома к причине

`investigate.py` отвечает на три вопроса: когда началось, что отличает неудачные запросы, какая ошибка.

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

Ошибки начались в 14:17 и почти все принадлежат версии 1.9.0 с `NullReferenceException`. Действие — откатить версию; чинить код можно потом.

## Что запомнить

- Сначала восстановить
- Спросить «что изменилось»
- Гипотезу проверяют на опровержение
- Ведите хронологию
- Разбор без виноватых

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Google SRE Book: Managing Incidents](https://sre.google/sre-book/managing-incidents/)
- [Google SRE Book: Effective Troubleshooting](https://sre.google/sre-book/effective-troubleshooting/)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [Google SRE Book: Being On-Call](https://sre.google/sre-book/being-on-call/)
