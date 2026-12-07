---
title: "Security: advanced"
lang: en
track: opensearch
kind: module
doc: advanced
slug: 11-security
part: 3
tags: [opensearch, security, rbac, tls, document-level-security]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Finer permissions.

## Documents and fields

```python
import json
from common import USER_PASSWORD, connect, security

security("PUT", "roles/staff_read", {"index_permissions": [{
    "index_patterns": ["staff*"], "allowed_actions": ["read"],
    "dls": json.dumps({"term": {"team.keyword": "a"}}),
    "fls": ["~salary"]}]})
reader = connect("reader", USER_PASSWORD)
for hit in reader.search(index="staff", body={"sort": [{"name.keyword": "asc"}]})["hits"]["hits"]:
    print(hit["_source"])
r = reader.search(index="staff", body={"size": 0, "aggs": {"s": {"sum": {"field": "salary"}}}})
print("sum of salary:", r["aggregations"]["s"]["value"], "docs:", r["hits"]["total"]["value"])
```

```text
{'name': 'p0', 'team': 'a'}
{'name': 'p1', 'team': 'a'}
sum of salary: 0.0 docs: 2
```

DLS is a query limiting the visible documents, FLS with `~` excludes fields. Aggregations also see only what is allowed: the sum of a hidden field is zero.

## Combining roles

```python
import json
from common import USER_PASSWORD, connect, security


def show(label):
    hits = connect("reader", USER_PASSWORD).search(index="staff")["hits"]
    print(label, hits["total"]["value"], "docs, fields", sorted(hits["hits"][0]["_source"]))


def role(extra):
    security("PUT", "roles/staff_extra", {"index_permissions": [
        {"index_patterns": ["staff*"], "allowed_actions": ["read"], **extra}]})


role({})
security("PUT", "rolesmapping/staff_extra", {"users": ["reader"]})
show("plus a role without DLS:")
role({"dls": json.dumps({"term": {"team.keyword": "b"}})})
show("plus a role with DLS team=b:")
security("DELETE", "rolesmapping/staff_extra")
security("DELETE", "roles/staff_extra")
```

```text
plus a role without DLS: 2 docs, fields ['name', 'team']
plus a role with DLS team=b: 3 docs, fields ['name', 'team']
```

Action permissions add up, but restrictions are subtler. By default a role without DLS and FLS does **not** lift another role's restrictions, while the DLS queries of several roles are combined with OR, widening the visible documents. The `plugins.security.dfm_empty_overrides_all: true` setting changes the first point: an unrestricted role then opens everything. Set it in `opensearch.yml`. Check the resulting access as the user itself.

## Masking

```python
from common import USER_PASSWORD, connect, security

security("PUT", "roles/staff_read", {"index_permissions": [{
    "index_patterns": ["staff*"], "allowed_actions": ["read"], "masked_fields": ["name"]}]})
hit = connect("reader", USER_PASSWORD).search(index="staff", body={"size": 1})["hits"]["hits"][0]["_source"]
print(len(hit["name"]), hit["name"][:8] + "...", hit["salary"])
```

```text
64 4b2157c4... 100
```

The field is replaced by a hash: you can group by it but not read it. Hashes of predictable values can be guessed, so this is not encryption.

## Related materials

- [Expert theory](expert.en.md)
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
