---
title: "Security"
lang: en
track: opensearch
kind: module
doc: overview
slug: 11-security
part: 3
levels: [1, 2, 3, 4]
tags: [opensearch, security, rbac, tls, document-level-security]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Security

🌐 [Русский](overview.ru.md) · **English**

> Who may enter the cluster and what they may do: users, roles, permissions on indexes, documents and fields, TLS.

## In short

The Security plugin handles authentication (who you are), authorisation (what you may do) and encryption. Permissions are gathered into roles, and roles are mapped to users or to backend roles from LDAP, SAML or OIDC. Permissions can be narrowed to individual documents and fields. The examples ran on an OpenSearch 3.10.1 node with the demo security configuration: its certificates and settings are for learning only.

## Key ideas

- A role describes permissions, a mapping says who gets them.
- Least privilege.
- DLS and FLS restrict documents and fields.
- DLS of several roles combine with OR: a new role may widen what is visible.
- An application must not connect as admin.
- Demo certificates are not for production.

## Minimal example

```console
PUT /_plugins/_security/api/roles/staff_read
{"index_permissions": [{"index_patterns": ["staff*"], "allowed_actions": ["read"]}]}
```

## When to use and when not

| Task | Means |
|---|---|
| A service reads only its index | a role with `read` on a pattern |
| Tenants in one index | DLS on the tenant field |
| Hide salaries from some roles | FLS or masking |
| Single sign-on for staff | SAML or OIDC with backend roles |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | authentication, a user, a role and a mapping |
| [2. Advanced theory](advanced.en.md) | document and field permissions, TLS, auditing and common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch 11-security level 5` |
| 6. Tests | not created yet — `/learn opensearch 11-security level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- module 14 of the roadmap (OpenSearch on Kubernetes)
- [PostgreSQL: security](../../../postgresql/modules/13-security/overview.en.md)
