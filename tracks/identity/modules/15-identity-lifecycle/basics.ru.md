---
title: "Жизненный цикл идентичности: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 15-identity-lifecycle
part: 3
tags: [identity-lifecycle, joiner-mover-leaver, provisioning, access-review, privileged-access, just-in-time, audit-log, least-privilege, scim]
versions: "NIST SP 800-53 (AC, AU families), Python 3.14"
status: draft
updated: 2026-12-15
---

# Жизненный цикл идентичности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SSO и федерация](../09-sso-and-federation/basics.ru.md), [модели авторизации](../05-authorization-models/basics.ru.md) · **Время:** ~1,5 ч

## Три события: joiner, mover, leaver

Модель на Python (проверено запуском, Python 3.14): права выдаются по роли; `ada` переведена без отзыва прежних прав, `bob` — корректно, `cid` уволен.

```python
ROLE_ACCESS = {"dev": {"git", "ci"}, "finance": {"erp", "payments"}}
users = {}
def join(u, role): users[u] = {"role": role, "access": set(ROLE_ACCESS[role]), "active": True}
def move(u, new_role, *, revoke_old=True):
    if revoke_old: users[u]["access"] = set()
    users[u]["role"] = new_role; users[u]["access"] |= ROLE_ACCESS[new_role]
def leave(u): users[u]["active"] = False; users[u]["access"] = set()

join("ada", "dev"); join("bob", "dev")
move("ada", "finance", revoke_old=False)          # a "mover" whose old access was never removed
move("bob", "finance")                            # a mover handled properly
leave_user = "cid"; join(leave_user, "dev"); leave(leave_user)
for u in ("ada", "bob", "cid"):
    print(f"{u}: role={users[u]['role']} active={users[u]['active']} access={sorted(users[u]['access'])}")
```

```text
ada: role=finance active=True access=['ci', 'erp', 'git', 'payments']
bob: role=finance active=True access=['erp', 'payments']
cid: role=dev active=False access=[]
```

- `ada` сохранила `ci` и `git` вместе с правами финансов: накопление прав;
- `bob` имеет только права новой роли;
- `cid` отключён, прав нет.

Передача изменений в приложения — автоматически, через SCIM ([SSO и федерация](../09-sso-and-federation/basics.ru.md)).

## Пересмотр доступа

Автоматическая проверка сравнивает фактические права с положенными по роли.

```python
def review(users):
    findings = []
    for u, d in users.items():
        extra = d["access"] - ROLE_ACCESS[d["role"]] if d["active"] else d["access"]
        if extra: findings.append((u, sorted(extra)))
    return findings
print("review findings:", review(users))
```

```text
review findings: [('ada', ['ci', 'git'])]
```

Результат — список расхождений, который передают руководителю или владельцу ресурса на подтверждение или отзыв.

## Привилегированный доступ на время (JIT)

Вместо постоянных админских прав — выдача на срок с причиной.

```python
grants = []
def elevate(user, role, minutes, reason, now):
    if not reason: raise ValueError("reason required")
    grants.append({"user": user, "role": role, "until": now + timedelta(minutes=minutes), "reason": reason})
def has(user, role, now): return any(g["user"] == user and g["role"] == role and now < g["until"] for g in grants)
elevate("ada", "prod-admin", 30, "INC-1042 db failover", T0)
print("admin at +10 min:", has("ada", "prod-admin", T0 + timedelta(minutes=10)), "| at +31 min:", has("ada", "prod-admin", T0 + timedelta(minutes=31)))
try: elevate("ada", "prod-admin", 30, "", T0)
except ValueError as e: print("no reason ->", e)
```

```text
admin at +10 min: True | at +31 min: False
no reason -> reason required
```

В момент +10 минут доступ есть, в момент +31 — уже нет; запрос без причины отвергается.

## Журнал аудита

Журнал фиксирует, кто, что и когда сделал. Простая защита от правки — цепочка хэшей: запись включает хэш предыдущей.

```python
log = []
def audit(event):
    prev = log[-1]["hash"] if log else "0" * 64
    body = json.dumps(event, sort_keys=True)
    log.append({"event": event, "prev": prev, "hash": hashlib.sha256((prev + body).encode()).hexdigest()})
def verify_log():
    prev = "0" * 64
    for i, r in enumerate(log):
        if r["prev"] != prev or r["hash"] != hashlib.sha256((prev + json.dumps(r["event"], sort_keys=True)).encode()).hexdigest():
            return f"broken at entry {i}"
        prev = r["hash"]
    return "intact"
```

```text
log: intact
log after edit: broken at entry 1
```

После правки записи цепочка ломается.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [SSO и федерация](../09-sso-and-federation/basics.ru.md).

## Источники

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
- [NIST SP 800-63B-4: Digital Identity Guidelines, Authentication and Authenticator Management](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
