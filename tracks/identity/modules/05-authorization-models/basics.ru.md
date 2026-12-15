---
title: "Модели авторизации: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 05-authorization-models
part: 1
tags: [authorization, acl, rbac, abac, rebac, policy, least-privilege, deny-by-default, idor]
versions: ".NET 11, Python 3.14, NIST SP 800-162, ANSI INCITS 359 (RBAC)"
status: draft
updated: 2026-12-15
---

# Модели авторизации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [аутентификация и авторизация](../01-authn-vs-authz/basics.ru.md) · **Время:** ~1,5 ч

Авторизация применяется после аутентификации: система знает, кто это, и решает, что ему можно. Все модели ниже — разные способы записать правила. Код проверен запуском (Python 3.14).

## ACL — списки доступа

У каждого ресурса — список «субъект → действия».

```python
# --- ACL: a list per resource ---
acl = {"doc1": {"ada": {"read", "write"}, "bob": {"read"}}}
def acl_can(user, action, res): return action in acl.get(res, {}).get(user, set())
```

Просто и точно, но чтобы узнать, к чему имеет доступ пользователь, нужно обойти все ресурсы; при росте числа ресурсов администрировать тяжело.

## RBAC — роли

Права назначают ролям, роли — пользователям. Роли образуют иерархию: старшая включает права младшей.

```python
# --- RBAC: user -> roles -> permissions (with a role hierarchy) ---
role_perms = {"viewer": {"doc:read"}, "editor": {"doc:write"}, "admin": {"user:manage"}}
inherits = {"editor": {"viewer"}, "admin": {"editor"}}
user_roles = {"ada": {"admin"}, "bob": {"viewer"}}

def perms_of(role, seen=None):
    seen = seen or set()
    if role in seen: return set()
    seen.add(role)
    out = set(role_perms.get(role, ()))
    for parent in inherits.get(role, ()): out |= perms_of(parent, seen)
    return out
def rbac_can(user, perm): return any(perm in perms_of(r) for r in user_roles.get(user, ()))
```

Пользователь добавляется в роль, а не получает права по одному. Минус — «взрыв ролей»: каждое исключение порождает ещё одну роль.

## ABAC — атрибуты

Правило — функция над атрибутами субъекта, ресурса, действия и контекста (NIST SP 800-162).

```python
# --- ABAC: a rule over attributes of subject, resource, action and context ---
@dataclass
class Req: user: dict; res: dict; action: str; ctx: dict
def abac_can(r: Req):
    if r.action == "read": return r.user["dept"] == r.res["dept"] and r.res["level"] <= r.user["clearance"]
    if r.action == "write": return r.res["owner"] == r.user["id"] and 9 <= r.ctx["hour"] < 18
    return False
```

Правило читать документ своего отдела с допуском не ниже уровня документа в RBAC выражается только набором ролей на каждую комбинацию; в ABAC это одно условие. Зато «что может этот пользователь» из правил вывести труднее.

## ReBAC — отношения

Доступ следует из графа связей вида «объект — отношение — субъект». Так устроены системы в духе Google Zanzibar.

```python
# --- ReBAC: access follows relations in a graph (Zanzibar-style tuples) ---
tuples = {("doc:1", "parent", "folder:a"), ("folder:a", "viewer", "team:eng#member"),
          ("team:eng", "member", "ada"), ("doc:1", "owner", "bob")}
def check(obj, rel, subj, depth=0):
    if depth > 10: return False
    if (obj, rel, subj) in tuples: return True
    for (o, r, s) in tuples:
        if o != obj: continue
        if rel == "viewer" and r == "owner" and check(obj, "owner", subj, depth + 1): return True       # owner implies viewer
        if rel == "viewer" and r == "parent" and check(s, "viewer", subj, depth + 1): return True        # inherit from the parent folder
        if r == rel and "#" in s:                                                                         # userset: team:eng#member
            if check(s.split("#")[0], s.split("#")[1], subj, depth + 1): return True
    return False
```

## Запуск

```text
ACL  ada write doc1: True | bob write: False
RBAC admin inherits doc:read: True | viewer user:manage: False
ABAC read same dept: True | other dept: False
ABAC write 10h: True | 22h: False
ReBAC ada views doc:1 (via team->folder->doc): True
ReBAC bob views doc:1 (owner): True | eve: False
```

## Общие принципы

- **Запрет по умолчанию.** Нет разрешающего правила — отказ.
- **Наименьшие привилегии.** Минимально необходимые права на минимальный срок.
- **Проверка на сервере, у ресурса.** Скрытая кнопка не защищает конечную точку; проверяйте и роль, и принадлежность объекта.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [Безопасность приложений · контроль доступа](../../../application-security/modules/05-access-control/basics.ru.md).

## Источники

- [NIST SP 800-162: Guide to ABAC Definition and Considerations](https://csrc.nist.gov/pubs/sp/800/162/upd2/final)
- [NIST: Role Based Access Control](https://csrc.nist.gov/projects/role-based-access-control)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
