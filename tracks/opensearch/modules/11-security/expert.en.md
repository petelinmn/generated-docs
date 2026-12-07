---
title: "Security: expert"
lang: en
track: opensearch
kind: module
doc: expert
slug: 11-security
part: 3
tags: [opensearch, security, rbac, tls, document-level-security]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Diagnostics

```python
from common import USER_PASSWORD, connect

info = connect("reader", USER_PASSWORD).transport.perform_request("GET", "/_plugins/_security/authinfo")
print(info["user_name"], sorted(info["roles"]))
```

```text
reader ['staff_read']
```

`authinfo` shows who you are and which roles you got — the first thing to check on a 403.

```python
from common import security

roles = security("GET", "roles")
print([r for r in ("all_access", "readall", "kibana_user", "security_rest_api_access") if r in roles])
groups = security("GET", "actiongroups")
print(sorted(groups["read"]["allowed_actions"]))
```

```text
['all_access', 'readall', 'kibana_user', 'security_rest_api_access']
['indices:admin/mappings/fields/get*', 'indices:admin/resolve/index', 'indices:data/read*']
```

Action groups (`read`, `write`, `search`, `crud`) are handier than individual operation names.

## Accounts

```python
from common import USER_PASSWORD, security
from opensearchpy.exceptions import RequestError

try:
    security("PUT", "internalusers/weak", {"password": "123"})
except RequestError as e:
    print(e.status_code, "weak password rejected")
```

```text
400 weak password rejected
```

- Passwords are checked for strength and for similarity to the user name.
- The internal user database suits service accounts; connect people through LDAP, SAML or OIDC.
- Remove demo users and demo certificates in production.
- Give each application its own account.

## TLS and configuration

| Layer | Protects |
|---|---|
| transport TLS | traffic between nodes, mandatory with security on |
| HTTP TLS | client traffic |
| `plugins.security.authcz.admin_dn` | the admin certificate for `securityadmin.sh` |

The security configuration lives in the `.opendistro_security` index. Change it through the REST API, Dashboards or `securityadmin.sh`; re-running the script with old files overwrites API changes. The audit log records login attempts and actions. The network is part of the defence too: port 9200 must not face the internet.

> ⚠️ Check: setting up TLS, external providers, `securityadmin.sh` and auditing was not performed here.

## Cleaning up

```python
from common import admin, security

security("DELETE", "rolesmapping/staff_read")
security("DELETE", "roles/staff_read")
security("DELETE", "internalusers/reader")
admin.indices.delete(index="staff")
print("removed")
```

```text
removed
```

## Interview questions

<details><summary>1. Authentication versus authorisation?</summary>

Who you are and what you may do.

→ [basics](basics.en.md#authentication)

</details>

<details><summary>2. What does an unmapped role grant?</summary>

Nothing.

→ [basics](basics.en.md#a-user-a-role-a-mapping)

</details>

<details><summary>3. What about an ungranted action?</summary>

A 403.

→ [basics](basics.en.md#what-the-reader-can-do)

</details>

<details><summary>4. What are DLS and FLS?</summary>

Restrictions on documents and on fields.

→ [advanced](advanced.en.md#documents-and-fields)

</details>

<details><summary>5. How do the DLS queries of two roles combine?</summary>

With OR.

→ [advanced](advanced.en.md#combining-roles)

</details>

<details><summary>6. Is masking encryption?</summary>

No.

→ [advanced](advanced.en.md#masking)

</details>

<details><summary>7. What to check on a 403?</summary>

`authinfo` and the user's roles.

→ [expert](expert.en.md#diagnostics)

</details>

<details><summary>8. Which account should an application use?</summary>

Its own with minimal rights.

→ [expert](expert.en.md#accounts)

</details>

<details><summary>9. Where is the security configuration stored?</summary>

In a system index.

→ [expert](expert.en.md#tls-and-configuration)

</details>

<details><summary>10. Why is re-running securityadmin with old files risky?</summary>

It overwrites API changes.

→ [expert](expert.en.md#tls-and-configuration)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Cluster and shards](../../modules/07-cluster-and-shards/overview.en.md)
- module 14 of the roadmap (OpenSearch on Kubernetes)
- [PostgreSQL: security](../../../postgresql/modules/13-security/overview.en.md)

## Sources

- [Security](https://docs.opensearch.org/latest/security/)
- [Users and roles](https://docs.opensearch.org/latest/security/access-control/users-roles/)
- [Document-level security](https://docs.opensearch.org/latest/security/access-control/document-level-security/)
- [Security settings](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/security-settings/)
- [Field-level security](https://docs.opensearch.org/latest/security/access-control/field-level-security/)
- [Field masking](https://docs.opensearch.org/latest/security/access-control/field-masking/)
- [Configure TLS certificates](https://docs.opensearch.org/latest/security/configuration/tls/)
