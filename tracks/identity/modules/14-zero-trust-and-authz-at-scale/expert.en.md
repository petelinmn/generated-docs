---
title: "Zero Trust and authorization at scale: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 14-zero-trust-and-authz-at-scale
part: 3
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
versions: "NIST SP 800-207, Python 3.14 (model), OPA and Cedar (concepts)"
status: draft
updated: 2026-12-15
---

# Zero Trust and authorization at scale: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Zero Trust.** The principle per NIST SP 800-207: trust is not derived from network location; each request to a resource is authenticated and authorized separately, taking the state of the subject and the device into account, and access is given at the minimum necessary and re-evaluated. The architecture separates the **policy decision point** (PDP) from the **policy enforcement point** (PEP).

**Policy engines.** Policies are moved out of code into a declarative language: the engine makes the decision from the input (subject, action, resource, context). OPA — the Rego language and a decision service; Cedar — a language with `permit`/`forbid` effects where an explicit deny wins and the default is a refusal. The gain: one policy, audit, rule tests separate from the code. The price: call latency (a local sidecar or a library), data consistency, debugging complexity. The Python model reproduces the semantics: four requests gave `ALLOW`, `no matching permit` and two denials, with a deny winning.

**Zanzibar-style systems.** A store of tuples "object#relation@subject" with rewrite rules (an editor implies a viewer), computed by graph traversal; built for billions of objects and millisecond checks. The key problem is consistency: a cache or a replica may return a decision that held before the right was revoked (the "new enemy problem"). Zanzibar solves it with consistency tokens (zookies); verified on the model: after removal from the team the cache answers `True` while a fresh check says `False`.

**Continuous verification.** The decision accounts for the context at the moment of the request: session risk, a managed device, geolocation; when risk grows — re-authentication (step-up) or a refusal. In the model `risk >= 80` forbids everything.

> ⚠️ Verify: OPA and Cedar were not run in this environment (no Docker and no installed engines). The description of their semantics ("a forbid beats a permit", "deny by default") follows the documentation and was verified only on our own Python model. The Zanzibar description follows the paper, not a run of the system.

## Reference

| Term | Meaning |
|---|---|
| PDP / PEP | makes the decision / enforces it |
| `permit` / `forbid` | allow / deny; a deny wins |
| default deny | no `permit` — refusal |
| a tuple | `object#relation@subject` |
| rewrite | `editor` ⇒ `viewer` |
| zookie | a consistency token (Zanzibar) |
| step-up | re-authentication on risk |

## Gotchas

### Gotcha 1. Decision cache and revocation

A cache returns a stale `True` after revocation (verified: `cached answer: True | fresh answer: False`). Limit the cache lifetime and invalidate on change.

### Gotcha 2. PDP availability

If the engine is unavailable, decide in advance: close access (fail closed) or allow degradation; by default — close.

### Gotcha 3. A policy depends on untrusted data

Attributes from client headers cannot be taken as truth; take them from trusted sources.

### Gotcha 4. Rules nobody tests

Policies are code: tests of permits and denials are needed (like the four requests in the model).

### Gotcha 5. Zero Trust as a product

It is an architectural principle, not a single device; a purchased product does not replace checks on every request.

### Gotcha 6. Unbounded graph traversal

Cycles and deep chains need a depth limit (8 in the model) and a cache.

## Code review checklist

- [ ] The PDP decides, the PEP enforces on every request; PDP unavailability closes access.
- [ ] Default deny; a deny beats a permit.
- [ ] Attributes are from trusted sources; the context (risk, device) is accounted for.
- [ ] Policies are kept in a repository, reviewed, tested.
- [ ] The decision cache is limited in lifetime and invalidated when rights change.
- [ ] A decision log: who, what, by which rule.
- [ ] Graph traversal is depth-limited.

## Interview questions

**1. What is Zero Trust?**

<details><summary>Answer</summary>

A principle: do not trust by network location, verify every request and give the minimum necessary access.

</details>

**2. How does PDP differ from PEP?**

<details><summary>Answer</summary>

The PDP makes the decision by the policy, the PEP enforces it in the service.

</details>

**3. Why move policies out of code?**

<details><summary>Answer</summary>

One policy, audit, independent tests and changes without rebuilding services.

</details>

**4. (Trick) (Trick) What wins in a `permit`/`forbid` conflict?**

<details><summary>Answer</summary>

`forbid`; with no `permit` — a default refusal.

</details>

**5. What is a Zanzibar-style system?**

<details><summary>Answer</summary>

A store of relation tuples with rewrite rules and a fast graph-based check.

</details>

**6. (Trick) (Trick) Why is a decision cache dangerous?**

<details><summary>Answer</summary>

After a right is revoked the cache may answer a stale `True` (verified on the model).

</details>

**7. What is continuous verification?**

<details><summary>Answer</summary>

Accounting for the context on every request: risk, device; on risk — step-up or a refusal.

</details>

**8. What to do if the PDP is unavailable?**

<details><summary>Answer</summary>

A predefined behaviour; by default — close access (fail closed).

</details>

**9. (Trick) (Trick) Can Zero Trust be bought?**

<details><summary>Answer</summary>

No: it is an architectural principle, products only help.

</details>

**10. How to test policies?**

<details><summary>Answer</summary>

A set of requests with expected decisions (permits and denials), as in the model.

</details>

## Cheat sheet

```text
Zero Trust: every request is verified, minimum rights
PDP decides, PEP enforces   default deny, forbid wins
Zanzibar: tuples + rewrite + consistency (a cache ≠ truth)
context: risk, device → step-up
```

## Related materials

- [Advanced](advanced.en.md), [Authorization models](../05-authorization-models/expert.en.md)

## Sources

- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Open Policy Agent: documentation](https://www.openpolicyagent.org/docs)
- [Cedar policy language: documentation](https://docs.cedarpolicy.com/)
- [Zanzibar: Google's Consistent, Global Authorization System (USENIX ATC 2019)](https://research.google/pubs/zanzibar-googles-consistent-global-authorization-system/)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
