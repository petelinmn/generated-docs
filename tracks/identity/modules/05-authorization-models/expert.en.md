---
title: "Authorization models: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 05-authorization-models
part: 1
tags: [authorization, acl, rbac, abac, rebac, policy, least-privilege, deny-by-default, idor]
versions: ".NET 11, Python 3.14, NIST SP 800-162, ANSI INCITS 359 (RBAC)"
status: draft
updated: 2026-12-15
---

# Authorization models: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The decision model.** Any model reduces to a function `decision(subject, action, resource, context) → allow | deny`. They differ in how the rules are written and in the data it is computed from: a list (ACL), a set of "user—role—permission" (RBAC), a predicate over attributes (ABAC) or reachability in a graph (ReBAC).

**RBAC.** The standard model (ANSI INCITS 359, NIST) distinguishes the core (users, roles, permissions, sessions), the role hierarchy and constraints (separation of duties: static — roles may not be combined, dynamic — may not be activated together). A hierarchy is reachability in an inheritance graph; verified: the `admin` role received the `doc:read` permission through `editor → viewer`, and in `perms_of` the cycle guard (`seen`) prevents looping.

**ReBAC.** A store of tuples `(object, relation, subject)`; a check is a traversal with the rules "relation A implies B" and "a set of users" (`team:eng#member`). The traversal depth is limited; otherwise a cycle in the data hangs the check (the model has a limit of 10).

**ABAC.** A rule is a predicate; it matters where attributes come from (a trusted source, not client headers) and what to do when they are missing (deny by default).

## Reference

| Term | Meaning |
|---|---|
| PEP | the policy enforcement point (in a service) |
| PDP | the policy decision point (the policy) |
| deny-overrides | a deny beats an allow |
| default deny | no rule — refusal |
| SoD | separation of duties |
| least privilege | the minimum of rights |

## Gotchas

### Gotcha 1. A role check without an object check

`rbac_can(user, "doc:read")` answers "yes" for any document. It is a vertical check; ownership of the object must be checked separately.

### Gotcha 2. No default for a missing rule

If "no rule" is interpreted as "allow", a new endpoint is open. Verified: with no match the decision is `Deny  (default)`.

### Gotcha 3. Rule order

A "first match" algorithm depends on order and breaks when a rule is added. An explicit deny that beats everything (deny-overrides) does not depend on order (verified: `deny-legal-hold`).

### Gotcha 4. A cycle in the hierarchy

Roles that inherit from each other in a circle will cause infinite recursion without a guard. In the model the guard is the `seen` set.

### Gotcha 5. Role explosion

A role for every combination of "department × level × action" turns RBAC into an ACL. Moving to ABAC removes the combinatorics.

### Gotcha 6. Stale rights

A role was granted and not revoked on a job change. Periodic review and an expiry of the grant are needed (see the identity lifecycle module).

## Code review checklist

- [ ] The check is performed on the server and for the specific object, not only by role.
- [ ] No rule — refusal; an explicit deny beats an allow.
- [ ] Attributes come from a trusted source, not from client data.
- [ ] There is no single "super role" for everything; rights are minimal.
- [ ] Hierarchies and graphs are protected from cycles and limited in depth.
- [ ] A store query is filtered by the subject.
- [ ] Decisions on refusals and privilege increases are logged.

## Interview questions

**1. How does RBAC differ from ABAC?**

<details><summary>Answer</summary>

RBAC derives rights from roles; ABAC computes the decision from attributes of the subject, the resource, the action and the context. ABAC is more flexible and accounts for context (time, department) but is harder to audit.

</details>

**2. (Trick) Is checking the "editor" role enough before changing a document?**

<details><summary>Answer</summary>

No: the ownership of the object must be checked too. Otherwise horizontal escalation (IDOR).

</details>

**3. What is a "role explosion"?**

<details><summary>Answer</summary>

Growth in the number of roles for every combination of conditions; solved with attributes or a role hierarchy.

</details>

**4. What is ReBAC and where is it used?**

<details><summary>Answer</summary>

Access from relationships in a graph (team → folder → document). Sharing, nested groups; Zanzibar-style systems.

</details>

**5. (Trick) What to do if no rule matched?**

<details><summary>Answer</summary>

Refuse (default deny). Verified: `Deny  (default)`.

</details>

**6. What is deny-overrides?**

<details><summary>Answer</summary>

Any matching deny rule beats the allow rules, regardless of order.

</details>

**7. What are PEP and PDP?**

<details><summary>Answer</summary>

PEP enforces the decision in the service, PDP makes it by the policy.

</details>

**8. (Trick) Why is a cycle in a role hierarchy dangerous?**

<details><summary>Answer</summary>

Infinite recursion when computing rights; a guard against repeats and a depth limit are needed.

</details>

**9. What is separation of duties?**

<details><summary>Answer</summary>

A constraint: some roles may not be combined (for example, creates a payment and approves the payment).

</details>

**10. Where is it best to filter access to data?**

<details><summary>Answer</summary>

In the store query (by owner/tenant): other people's objects are not returned at all, and forgetting the check is harder.

</details>

## Cheat sheet

```text
ACL: resource → who what   RBAC: user → role → permission
ABAC: rule(attributes)     ReBAC: a graph of relationships
default deny   deny-overrides   least privilege
check on the server, for the object, on every access
```

## Related materials

- [Advanced](advanced.en.md), [Application security · access control](../../../application-security/modules/05-access-control/expert.en.md).

## Sources

- [NIST SP 800-162: Guide to ABAC Definition and Considerations](https://csrc.nist.gov/pubs/sp/800/162/upd2/final)
- [NIST: Role Based Access Control](https://csrc.nist.gov/projects/role-based-access-control)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
