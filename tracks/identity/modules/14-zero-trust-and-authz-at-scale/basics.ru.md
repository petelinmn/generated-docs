---
title: "Zero Trust и авторизация в масштабе: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 14-zero-trust-and-authz-at-scale
part: 3
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
versions: "NIST SP 800-207, Python 3.14 (model), OPA and Cedar (concepts)"
status: draft
updated: 2026-12-15
---

# Zero Trust и авторизация в масштабе: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модели авторизации](../05-authorization-models/basics.ru.md), [аутентификация API и сервисов](../10-service-authentication/basics.ru.md) · **Время:** ~1,5 ч

## Идея Zero Trust

В классической модели «внутри сети — свои». Zero Trust отказывается от этого: каждый запрос к ресурсу аутентифицируется и авторизуется отдельно, а доступ определяется субъектом, состоянием устройства и контекстом, с минимально необходимыми правами (NIST SP 800-207). Практически это значит: идентичность у каждого сервиса и пользователя, проверка на каждом запросе, сегментация, журналирование.

## PDP и PEP

- **PEP** (точка применения) — код в сервисе или шлюзе, который спрашивает «можно?» и выполняет ответ.
- **PDP** (точка принятия решения) — компонент, вычисляющий ответ по политике (движок политик).

## Политики как код

Модель на Python (проверено запуском, Python 3.14): правила `permit`/`forbid`, отказ по умолчанию, запрет побеждает.

```python
@dataclass
class Policy:
    effect: str                      # "permit" | "forbid"
    when: callable
    id: str = ""

POLICIES = [
    Policy("permit", lambda p, a, r, c: a == "read" and p["dept"] == r["dept"], "same-dept-read"),
    Policy("permit", lambda p, a, r, c: a == "write" and r["owner"] == p["id"], "owner-write"),
    Policy("forbid", lambda p, a, r, c: r.get("classified") and not c["managed_device"], "classified-needs-managed-device"),
    Policy("forbid", lambda p, a, r, c: c["risk"] >= 80, "high-risk-session"),
]

def decide(p, a, r, c):
    hits = [x for x in POLICIES if x.when(p, a, r, c)]
    forbids = [x.id for x in hits if x.effect == "forbid"]
    if forbids: return f"DENY ({forbids[0]})"
    permits = [x.id for x in hits if x.effect == "permit"]
    return f"ALLOW ({permits[0]})" if permits else "DENY (no matching permit)"
```

Четыре запроса: чтение в своём отделе; запись в чужой документ; чтение секретного документа с неуправляемого устройства; чтение при высоком риске сессии.

```text
ALLOW (same-dept-read)
DENY (no matching permit)
DENY (classified-needs-managed-device)
DENY (high-risk-session)
```

- `permit` даёт доступ, только если нет ни одного `forbid`;
- нет `permit` → отказ по умолчанию;
- контекст (устройство, риск) входит в решение.

Реальные движки — OPA (язык Rego) и Cedar — работают по тому же принципу.

> ⚠️ Проверить: OPA и Cedar в этой среде не запускались; их поведение здесь описано по документации и воспроизведено только на модели.

## Отношения в масштабе

Для общего доступа (папки, команды) решение выводят из графа отношений. Проверено на модели (Python 3.14): правило «редактор подразумевает читателя» и кеш решений.

```python
tuples = {("doc:1", "editor", "team:eng#member"), ("team:eng", "member", "ada")}
calls = 0
def check(obj, rel, user, depth=0):
    global calls; calls += 1
    if depth > 8: return False
    if (obj, rel, user) in tuples: return True
    if rel == "viewer" and check(obj, "editor", user, depth + 1): return True        # rewrite: editor => viewer
    for (o, r, s) in list(tuples):
        if o == obj and r == rel and "#" in s:
            o2, r2 = s.split("#")
            if check(o2, r2, user, depth + 1): return True
    return False

cache = {}
def cached_check(obj, rel, user):
    k = (obj, rel, user)
    if k not in cache: cache[k] = check(*k)
    return cache[k]
```

```text
ada viewer of doc:1: True | graph steps: 3
two cached checks, graph steps: 3
after removal, cached answer: True | fresh answer: False
```

Кеш ускорил проверку, но после удаления из команды вернул устаревшее `True`: свежая проверка даёт `False`. Это главная трудность таких систем — согласованность.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [Модели авторизации](../05-authorization-models/basics.ru.md).

## Источники

- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Open Policy Agent: documentation](https://www.openpolicyagent.org/docs)
- [Cedar policy language: documentation](https://docs.cedarpolicy.com/)
- [Zanzibar: Google's Consistent, Global Authorization System (USENIX ATC 2019)](https://research.google/pubs/zanzibar-googles-consistent-global-authorization-system/)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
