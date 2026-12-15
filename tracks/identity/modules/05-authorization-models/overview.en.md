---
title: "Authorization models"
lang: en
track: identity
kind: module
doc: overview
slug: 05-authorization-models
part: 1
levels: [1, 2, 3, 4]
tags: [authorization, acl, rbac, abac, rebac, policy, least-privilege, deny-by-default, idor]
versions: ".NET 11, Python 3.14, NIST SP 800-162, ANSI INCITS 359 (RBAC)"
status: draft
updated: 2026-12-15
---

# Authorization models

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Authorization answers the question "what may this subject do with this resource". There are four main models: access control lists (ACL — rights on each resource), roles (RBAC — rights through roles), attributes (ABAC — a rule over attributes of the subject, the resource and the context) and relationships (ReBAC — access follows from links in a graph). The principles common to all: check on the server at the resource, deny by default, grant the minimum of rights.

## Key ideas

- ACL: a "who may what" list on each resource; simple and clear, but does not scale to many resources.
- RBAC: user → roles → permissions; convenient for organizational rights, in time causes a "role explosion".
- ABAC: the decision is a function of attributes of the subject, the resource, the action and the environment (time, network); flexible, but the rules are harder to audit.
- ReBAC: access is derived from relationships ("team member → folder viewer → document viewer"); natural for sharing and hierarchies.
- Default deny: no matching rule — refusal; an explicit deny beats any allow.
- The principle of least privilege: only the needed rights and only for the needed time.
- The check is on the server, on every access and for the specific object (otherwise access to other people's objects by identifier, IDOR).

## Minimal example

```python
acl = {"doc1": {"ada": {"read", "write"}, "bob": {"read"}}}
print("write" in acl["doc1"]["bob"])
```

```text
False
```

## When to use and when not to

- ✅ Few resources and users, pinpoint rights: ACL.
- ✅ Rights follow from the job: RBAC.
- ✅ The decision depends on the properties of the data and the context: ABAC.
- ✅ Sharing, folders, teams, nested groups: ReBAC.
- ❌ Checking rights only in the UI (a hidden button).
- ❌ One global "admin" role for everything.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | ACL, RBAC, the role hierarchy |
| [2. Advanced](advanced.en.md) | ABAC and ReBAC, combining rules |
| [3. Expert](expert.en.md) | default deny, IDOR, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Tokens and JWT](../04-tokens-and-jwt/overview.en.md)
- - Basics: [Authentication and authorization](../01-authn-vs-authz/overview.en.md)
- - Access control: [Application security · access control](../../../application-security/modules/05-access-control/overview.en.md)
- - In ASP.NET Core: [Authorization](../../../aspnet-core/modules/10-authorization/overview.en.md)
- - [Track glossary](../../glossary.en.md)
