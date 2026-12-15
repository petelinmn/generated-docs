---
title: "Zero Trust and authorization at scale: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 14-zero-trust-and-authz-at-scale
part: 3
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
versions: "NIST SP 800-207, Python 3.14 (model), OPA and Cedar (concepts)"
status: draft
updated: 2026-12-15
---

# Zero Trust and authorization at scale: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Where to make decisions

| Option | Pros | Cons |
|---|---|---|
| a library in the process | no network call | updating policies per service |
| a sidecar next to the service | low latency, one policy | one more component |
| a central service | one source | latency and a point of failure |

The choice depends on the latency and availability requirements. Policies are distributed as versioned artifacts and delivered to the PDP automatically.

## Data for decisions

The engine needs data: attributes of the user and the resource, relationships. Where to get them: from the token (fast but stale until the end of its lifetime), from a directory (fresh but latency), from a local replica (fast but consistency). For critical decisions — fresh data or a short cache lifetime.

## Consistency

The "new enemy" problem: the right was revoked but the decision is cached, or a replica lags. Approaches: short cache lifetimes, invalidation on events, consistency tokens (zookies in Zanzibar) for reads not older than a given point. Verified on the model: `cached answer: True | fresh answer: False`.

## Gradual adoption

1. An inventory of resources and subjects; an identity for every service.
2. Logging decisions without blocking (an observation mode).
3. Default-deny policies for critical resources.
4. Segmentation and encryption between services ([service authentication](../10-service-authentication/advanced.en.md)).
5. Continuous verification of the context and re-authentication on risk.

## Availability

Decide in advance what happens when the PDP is unavailable: to protect data — close access (fail closed); for critical availability — a limited cache and degradation with notification. Test failures.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Authorization models](../05-authorization-models/advanced.en.md).

## Sources

- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Open Policy Agent: documentation](https://www.openpolicyagent.org/docs)
- [Cedar policy language: documentation](https://docs.cedarpolicy.com/)
- [Zanzibar: Google's Consistent, Global Authorization System (USENIX ATC 2019)](https://research.google/pubs/zanzibar-googles-consistent-global-authorization-system/)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
