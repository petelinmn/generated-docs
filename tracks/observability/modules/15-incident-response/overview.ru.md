---
title: "Расследование инцидентов"
lang: ru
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

# Расследование инцидентов

🌐 **Русский** · [English](overview.en.md)

## Коротко

При инциденте сначала **восстанавливают сервис**, потом ищут причину. Расследование идёт от симптома к гипотезе и проверке, а итог фиксируют в **постмортеме** без поиска виноватых.

## Ключевые идеи

- Сначала восстановить
- Спросить «что изменилось»
- Гипотезу проверяют на опровержение
- Ведите хронологию
- Разбор без виноватых

## Минимальный пример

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

## Когда это нужно

- **Процесс:** для любого сервиса с пользователями.
- **Упрощённо:** в маленькой команде роли совмещают.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | инцидент и разбор по логам |
| [2. Продвинутая](advanced.ru.md) | порядок, роли, что изменилось |
| [3. Экспертная](expert.ru.md) | метод, ловушки, постмортем |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [Логи](../05-logging/overview.ru.md)
- [Трассировка](../07-distributed-tracing/overview.ru.md)
- [CI/CD: откат и выкатка](../../../cicd/overview.ru.md)
- [Безопасность инфраструктуры: реагирование](../../../infrastructure-security/overview.ru.md)
- [Архитектура и system design](../../../system-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
