---
title: "Authorization models: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 05-authorization-models
part: 1
tags: [authorization, acl, rbac, abac, rebac, policy, least-privilege, deny-by-default, idor]
versions: ".NET 11, Python 3.14, NIST SP 800-162, ANSI INCITS 359 (RBAC)"
status: draft
updated: 2026-12-15
---

# Authorization models: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Combining rules: a deny beats an allow

When there are many rules an algorithm for combining them is needed. The safest is **deny-overrides**: any matching deny rule beats all the allow rules; if nothing matched — refusal. Verified by running (.NET 11):

```csharp
var rules = new List<Rule>
{
    new("allow-read-own-dept", Effect.Allow, r => r.Action == "read" && r.UserDept == r.ResDept),
    new("allow-editors-write", Effect.Allow, r => r.Action == "write" && r.Roles.Contains("editor")),
    new("deny-legal-hold",     Effect.Deny,  r => r.ResTags.Contains("legal-hold") && r.Action != "read"),
};

static string Decide(List<Rule> rules, Req r)
{
    var hit = rules.Where(x => x.When(r)).ToList();
    if (hit.Any(x => x.Effect == Effect.Deny)) return $"Deny  ({hit.First(x => x.Effect == Effect.Deny).Name})";
    if (hit.Any(x => x.Effect == Effect.Allow)) return $"Allow ({hit.First(x => x.Effect == Effect.Allow).Name})";
    return "Deny  (default)";
}
```

```text
Allow (allow-read-own-dept)
Deny  (default)
Allow (allow-editors-write)
Deny  (deny-legal-hold)
```

Four requests: reading in your own department is allowed; another department — refused by default; an editor writes — allowed; the same editor on a document under a legal hold — the deny wins.

## Choosing a model

| Model | Strengths | Weaknesses |
|---|---|---|
| ACL | precision, simplicity | does not scale, hard to answer "what is available to the user" |
| RBAC | clear to the business, audit by roles | "role explosion", no context |
| ABAC | flexibility, context | rule complexity, harder audit |
| ReBAC | sharing, hierarchies, nesting | needs a graph store and a traversal policy |

In practice they are combined: roles for coarse rights, attributes for conditions, relationships for sharing.

## Vertical and horizontal access

- **Vertical** — rights by role (an ordinary user does not perform admin actions).
- **Horizontal** — access to other people's objects of the same level; the mistake is checking only the role without "this object belongs to the subject". A classic defect is IDOR: another's record is read by the identifier in the request ([access control](../../../application-security/modules/05-access-control/advanced.en.md)).

## Where to make the decision

- **Next to the data** — at the level of the store query (a filter by owner): another's object is not returned at all.
- **In a policy** — a separate component makes the decision (PDP) and the service enforces it (PEP). This gives a single audit of the rules; more in the module on Zero Trust and authorization at scale.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [ASP.NET Core · authorization](../../../aspnet-core/modules/10-authorization/basics.en.md).

## Sources

- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
- [NIST SP 800-162](https://csrc.nist.gov/pubs/sp/800/162/upd2/final)
