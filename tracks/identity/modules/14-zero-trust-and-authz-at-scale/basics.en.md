---
title: "Zero Trust and authorization at scale: basics"
lang: en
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

# Zero Trust and authorization at scale: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [authorization models](../05-authorization-models/basics.en.md), [API and service authentication](../10-service-authentication/basics.en.md) · **Time:** ~1.5 h

## The idea of Zero Trust

In the classic model "inside the network means ours". Zero Trust drops this: each request to a resource is authenticated and authorized separately, and access is determined by the subject, the device state and the context, with the minimum necessary rights (NIST SP 800-207). In practice this means: an identity for every service and user, a check on every request, segmentation, logging.

## PDP and PEP

- **PEP** (the enforcement point) — code in a service or a gateway that asks "may I?" and carries out the answer.
- **PDP** (the decision point) — the component that computes the answer by the policy (a policy engine).

## Policies as code

A model in Python (verified by running, Python 3.14): `permit`/`forbid` rules, a default refusal, a deny wins.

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

Four requests: reading in your own department; writing to someone else's document; reading a classified document from an unmanaged device; reading under a high session risk.

```text
ALLOW (same-dept-read)
DENY (no matching permit)
DENY (classified-needs-managed-device)
DENY (high-risk-session)
```

- a `permit` grants access only if there is no `forbid`;
- no `permit` → a default refusal;
- the context (device, risk) is part of the decision.

Real engines — OPA (the Rego language) and Cedar — work on the same principle.

> ⚠️ Verify: OPA and Cedar were not run in this environment; their behaviour is described here from the documentation and reproduced only on the model.

## Relationships at scale

For shared access (folders, teams) the decision is derived from a graph of relationships. Verified on a model (Python 3.14): the rule "an editor implies a viewer" and a decision cache.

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

The cache sped up the check but after removal from the team returned a stale `True`: a fresh check gives `False`. This is the main difficulty of such systems — consistency.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [Authorization models](../05-authorization-models/basics.en.md).

## Sources

- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Open Policy Agent: documentation](https://www.openpolicyagent.org/docs)
- [Cedar policy language: documentation](https://docs.cedarpolicy.com/)
- [Zanzibar: Google's Consistent, Global Authorization System (USENIX ATC 2019)](https://research.google/pubs/zanzibar-googles-consistent-global-authorization-system/)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
