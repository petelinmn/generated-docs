---
title: "Authorization models: basics"
lang: en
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

# Authorization models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [authentication and authorization](../01-authn-vs-authz/basics.en.md) · **Time:** ~1.5 h

Authorization is applied after authentication: the system knows who it is and decides what they may do. All the models below are different ways to write the rules. The code was verified by running (Python 3.14).

## ACL — access control lists

Each resource has a "subject → actions" list.

```python
# --- ACL: a list per resource ---
acl = {"doc1": {"ada": {"read", "write"}, "bob": {"read"}}}
def acl_can(user, action, res): return action in acl.get(res, {}).get(user, set())
```

Simple and precise, but to find out what a user can access you must walk all the resources; as the number of resources grows it is hard to administer.

## RBAC — roles

Permissions are assigned to roles, roles to users. Roles form a hierarchy: a senior one includes the permissions of a junior one.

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

A user is added to a role rather than receiving rights one by one. The downside is a "role explosion": every exception spawns one more role.

## ABAC — attributes

A rule is a function over attributes of the subject, the resource, the action and the context (NIST SP 800-162).

```python
# --- ABAC: a rule over attributes of subject, resource, action and context ---
@dataclass
class Req: user: dict; res: dict; action: str; ctx: dict
def abac_can(r: Req):
    if r.action == "read": return r.user["dept"] == r.res["dept"] and r.res["level"] <= r.user["clearance"]
    if r.action == "write": return r.res["owner"] == r.user["id"] and 9 <= r.ctx["hour"] < 18
    return False
```

The rule "read documents of your own department with clearance not lower than the document level" can be expressed in RBAC only as a set of roles for every combination; in ABAC it is one condition. But "what can this user do" is harder to derive from the rules.

## ReBAC — relationships

Access follows from a graph of "object — relation — subject" links. Systems in the spirit of Google Zanzibar work this way.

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

## Run

```text
ACL  ada write doc1: True | bob write: False
RBAC admin inherits doc:read: True | viewer user:manage: False
ABAC read same dept: True | other dept: False
ABAC write 10h: True | 22h: False
ReBAC ada views doc:1 (via team->folder->doc): True
ReBAC bob views doc:1 (owner): True | eve: False
```

## General principles

- **Default deny.** No allowing rule — refusal.
- **Least privilege.** The minimum necessary rights for the minimum time.
- **Check on the server, at the resource.** A hidden button does not protect an endpoint; check both the role and the ownership of the object.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [Application security · access control](../../../application-security/modules/05-access-control/basics.en.md).

## Sources

- [NIST SP 800-162: Guide to ABAC Definition and Considerations](https://csrc.nist.gov/pubs/sp/800/162/upd2/final)
- [NIST: Role Based Access Control](https://csrc.nist.gov/projects/role-based-access-control)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
