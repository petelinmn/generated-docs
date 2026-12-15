---
title: "Соответствие требованиям: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 14-compliance
part: 3
tags: [compliance, soc2, iso-27001, cis-benchmark, audit-evidence, controls, continuous-compliance, risk-register, policy]
versions: "SOC 2, ISO/IEC 27001:2022, CIS Benchmarks (общее описание / general description), Python 3.14"
status: draft
updated: 2026-12-15
---

# Соответствие требованиям: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы безопасности инфраструктуры](../01-fundamentals/basics.ru.md), [усиление хоста](../02-host-hardening/basics.ru.md) · **Время:** ~2 ч

Модель написана на Python 3.14 с фиксированной датой, чтобы результат был детерминированным; вывод скопирован из запуска.

## Что требуют стандарты

- **SOC 2** — отчёт аудитора о том, что меры организации соответствуют критериям доверия (безопасность — обязательная категория; есть и другие: доступность, целостность обработки, конфиденциальность, приватность).
- **ISO/IEC 27001** — система управления информационной безопасностью (ISMS): процессы, оценка рисков, набор мер (приложение A), сертификация.
- **CIS Benchmarks и Controls** — детальные списки настроек и практик, на которые опираются проверки ([усиление хоста](../02-host-hardening/basics.ru.md)).
Каждый стандарт описывает «что», но не «как»: способ выбираете вы.

## Контроль и доказательство

Контроль — мера с владельцем и способом проверки; доказательство — свежий артефакт, что она работает.

```python
TODAY = date(2026, 12, 15)   # fixed for determinism

CONTROLS = {
    "AC-1": {"title": "MFA for administrators", "owner": "it", "check": "auto"},
    "AC-2": {"title": "Quarterly access review", "owner": "security", "check": "manual"},
    "CM-1": {"title": "Encrypted storage", "owner": "platform", "check": "auto"},
    "VM-1": {"title": "Critical patches in 7 days", "owner": "platform", "check": "auto"},
    "IR-1": {"title": "Incident drill yearly", "owner": "security", "check": "manual"},
}
FRAMEWORKS = {
    "soc2-like": ["AC-1", "AC-2", "CM-1", "VM-1", "IR-1"],
    "iso-like": ["AC-1", "CM-1", "IR-1"],
}
EVIDENCE = {
    "AC-1": {"date": date(2026, 12, 10), "result": "pass"},
    "AC-2": {"date": date(2026, 6, 20), "result": "pass"},
    "CM-1": {"date": date(2026, 12, 14), "result": "fail"},
    "IR-1": {"date": date(2026, 9, 2), "result": "pass"},
}
MAX_AGE = {"auto": 7, "manual": 120}   # days an evidence item stays fresh
```

Свежесть: автоматическая проверка живёт неделю, ручная — 120 дней.

```python
def status(cid):
    ev = EVIDENCE.get(cid)
    if ev is None:
        return "no evidence"
    age = (TODAY - ev["date"]).days
    if age > MAX_AGE[CONTROLS[cid]["check"]]:
        return f"stale ({age} days)"
    return ev["result"]

for cid in CONTROLS:
    print(f"{cid} {CONTROLS[cid]['title']:30} {status(cid)}")
```

```text
AC-1 MFA for administrators         pass
AC-2 Quarterly access review        stale (178 days)
CM-1 Encrypted storage              fail
VM-1 Critical patches in 7 days     no evidence
IR-1 Incident drill yearly          pass
```

- `AC-1` и `IR-1`: свежие положительные результаты;
- `AC-2`: ручная проверка устарела (178 дней > 120);
- `CM-1`: свежий результат, но проверка провалена;
- `VM-1`: доказательств нет вовсе.

## Готовность к аудиту

```python
def readiness(fw):
    items = [status(c) for c in FRAMEWORKS[fw]]
    return sum(s == "pass" for s in items), len(items)

for fw in FRAMEWORKS:
    ok, n = readiness(fw)
    print(f"{fw}: {ok}/{n} controls with fresh passing evidence")
```

```text
soc2-like: 2/5 controls with fresh passing evidence
iso-like: 2/3 controls with fresh passing evidence
```

## Один контроль — несколько стандартов

```python
# one control, several frameworks: reuse evidence
reuse = {c: [fw for fw, cs in FRAMEWORKS.items() if c in cs] for c in CONTROLS}
print("shared controls:", [c for c, fws in reuse.items() if len(fws) > 1])
```

```text
shared controls: ['AC-1', 'CM-1', 'IR-1']
```

Единый набор мер с сопоставлением избавляет от дублирования работы.

## Исключения

```python
# exceptions must expire
EXC = [{"control": "CM-1", "until": date(2026, 12, 31), "reason": "legacy volume, migration planned"},
       {"control": "AC-2", "until": date(2026, 11, 1), "reason": "reviewer on leave"}]
for e in EXC:
    print(e["control"], "exception", "active" if e["until"] >= TODAY else "EXPIRED", "until", e["until"])
```

```text
CM-1 exception active until 2026-12-31
AC-2 exception EXPIRED until 2026-11-01
```

Исключение без срока — скрытое нарушение: просроченное считают провалом контроля.

> ⚠️ Проверить: требования SOC 2, ISO/IEC 27001 и CIS описаны в общем виде, без номеров конкретных критериев и пунктов (они зависят от версии и объёма аудита), и не заменяют консультацию аудитора. Нумерация и число мер ISO/IEC 27001:2022 (приложение A) и критерии доверия SOC 2 сверьте с актуальными текстами стандартов. Модель контролей — учебная: идентификаторы `AC-1` и др. придуманы для примера.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [AICPA: SOC 2 (Trust Services Criteria)](https://www.aicpa-cima.com/topic/audit-assurance/audit-and-assurance-greater-than-soc-2)
- [ISO/IEC 27001:2022](https://www.iso.org/standard/27001)
- [CIS Controls](https://www.cisecurity.org/controls)
- [NIST Cybersecurity Framework](https://www.nist.gov/cyberframework)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
