---
title: "Cloud security: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 07-cloud-security
part: 2
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
versions: "Python 3.14 (модель / model); облачные провайдеры в общем виде / cloud providers in general"
status: draft
updated: 2026-12-15
---

# Cloud security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [infrastructure security fundamentals](../01-fundamentals/basics.en.md), [cloud](../../../cloud/overview.en.md) · **Time:** ~2 h

There is no real cloud in the test environment: the mechanisms are shown by a Python model (3.14), the output was copied from the run.

## Shared responsibility

| Layer | Responsibility |
|---|---|
| physical centers, network, hypervisor | the provider |
| managed services (their platform) | the provider |
| accounts, permissions, service configuration | **you** |
| data and its encryption, applications | **you** |

Most cloud incidents are configuration and permission mistakes, not a breach of the provider's infrastructure.

## IAM: how access is evaluated

A typical rule: **an explicit deny beats an allow; if there is neither — deny by default**. A model with patterns (`*`):

```python
from fnmatch import fnmatchcase

POLICIES = [
    {"effect": "allow", "actions": ["storage:Get*", "storage:List*"], "resources": ["bucket/reports/*"]},
    {"effect": "allow", "actions": ["storage:Put*"], "resources": ["bucket/uploads/*"]},
    {"effect": "deny", "actions": ["storage:*"], "resources": ["bucket/reports/secret/*"]},
]

def evaluate(action, resource, policies=POLICIES):
    allowed = False
    for p in policies:
        if any(fnmatchcase(action, a) for a in p["actions"]) and any(fnmatchcase(resource, r) for r in p["resources"]):
            if p["effect"] == "deny":
                return "deny (explicit)"
            allowed = True
    return "allow" if allowed else "deny (implicit)"
```

```text
storage:GetObject      bucket/reports/q1.pdf              -> allow
storage:GetObject      bucket/reports/secret/keys.txt     -> deny (explicit)
storage:PutObject      bucket/reports/q1.pdf              -> deny (implicit)
storage:PutObject      bucket/uploads/a.png               -> allow
storage:DeleteObject   bucket/uploads/a.png               -> deny (implicit)
```

- reading `reports/` is allowed; reading `reports/secret/` is an explicit deny although the `reports/*` pattern would allow it;
- writing to `reports/` is allowed by no one — an implicit deny;
- deletion is not described — an implicit deny.

Checking policies for excess:

```python
def audit(policy):
    out = []
    if policy["effect"] == "allow":
        if any(a in ("*", "*:*") for a in policy["actions"]):
            out.append("all actions")
        if "*" in policy["resources"]:
            out.append("all resources")
        if any(a.endswith(":*") for a in policy["actions"]):
            out.append("service-wide action " + ",".join(a for a in policy["actions"] if a.endswith(":*")))
    return out
```

```text
['*'] ['*'] -> ['all actions', 'all resources']
['storage:*'] ['bucket/app/*'] -> ['service-wide action storage:*']
['storage:Get*', 'storage:List*'] ['bucket/reports/*'] -> ok
```

A `*` on `*` policy is an "administrator"; `storage:*` on an application resource is wider than needed (give only `Get`/`Put`).

## Storage and data

Typical mistakes: public access, no encryption, no versions and no access log. A check:

```python
def check_bucket(b):
    f = []
    if b.get("public_access"): f.append("public access")
    if not b.get("encryption"): f.append("no encryption at rest")
    if not b.get("versioning"): f.append("no versioning")
    if not b.get("access_logging"): f.append("no access logging")
    return f
```

```text
open: ['public access', 'no encryption at rest', 'no versioning', 'no access logging']
closed: ok
```

## Networks and keys

Services live in private subnets; public addresses only on load balancers. Security groups are closed by default ([network security](../03-network-security/basics.en.md)). People use SSO and MFA ([identity](../../../identity/overview.en.md)); services use managed identities instead of long-lived keys ([secrets](../04-secrets-management/basics.en.md)).

> ⚠️ Verify: real cloud services (IAM, security groups, KMS, audit logs, CSPM tools) were not run: the test environment has no cloud account. The policy syntax of specific providers differs from the model; check the evaluation order "an explicit deny beats an allow, otherwise deny by default" against your provider's documentation (for Azure — [cloud](../../../cloud/overview.en.md)).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [NIST SP 800-144: Guidelines on Security and Privacy in Public Cloud Computing](https://csrc.nist.gov/pubs/sp/800/144/final)
- [AWS: Policy evaluation logic](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html)
- [Azure: Security best practices](https://learn.microsoft.com/en-us/azure/security/fundamentals/best-practices-and-patterns)
- [CIS Benchmarks (cloud)](https://www.cisecurity.org/cis-benchmarks)
- [Python: fnmatch](https://docs.python.org/3/library/fnmatch.html)
