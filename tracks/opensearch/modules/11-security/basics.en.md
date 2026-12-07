---
title: "Security: basics"
lang: en
track: opensearch
kind: module
doc: basics
slug: 11-security
part: 3
tags: [opensearch, security, rbac, tls, document-level-security]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The node was started like this:

```bash
docker run -d -p 127.0.0.1:9200:9200 -e discovery.type=single-node \
  -e "OPENSEARCH_INITIAL_ADMIN_PASSWORD=<strong password>" opensearchproject/opensearch:3.10.1
```

`common.py` creates the clients; the admin password comes from the environment:

## Authentication

```python
# common.py
import os
from opensearchpy import OpenSearch
from opensearchpy.exceptions import AuthenticationException, AuthorizationException

HOST = [{"host": "localhost", "port": 9200}]
USER_PASSWORD = "Violet-Kettle-7q!Zx9"


def connect(user, password):
    # self-signed demo certificates: never disable verification in production
    return OpenSearch(HOST, http_auth=(user, password), use_ssl=True, verify_certs=False, ssl_show_warn=False)


admin = connect("admin", os.environ["OPENSEARCH_ADMIN_PASSWORD"])


def security(method, path, body=None):
    return admin.transport.perform_request(method, f"/_plugins/_security/api/{path}", body=body)
```

```python
from common import AuthenticationException, admin, connect

print(admin.cluster.health()["status"] in ("green", "yellow"))
try:
    connect("admin", "wrong").cluster.health()
except AuthenticationException as e:
    print(e.status_code, "authentication failed")
```

```text
True
401 authentication failed
```

## A user, a role, a mapping

```python
from common import USER_PASSWORD, admin, security

for i, (team, salary) in enumerate([("a", 100), ("a", 120), ("b", 200)]):
    admin.index(index="staff", id=str(i), body={"name": f"p{i}", "team": team, "salary": salary}, refresh=True)

print(security("PUT", "internalusers/reader", {"password": USER_PASSWORD})["status"])
print(security("PUT", "roles/staff_read", {"index_permissions": [
    {"index_patterns": ["staff*"], "allowed_actions": ["read"]}]})["status"])
print(security("PUT", "rolesmapping/staff_read", {"users": ["reader"]})["status"])
```

```text
CREATED
CREATED
CREATED
```

Three separate objects: a user, a set of permissions and the link between them. A role with no mapping grants nothing to anyone.

## What the reader can do

```python
from common import USER_PASSWORD, AuthorizationException, connect

reader = connect("reader", USER_PASSWORD)
print(reader.search(index="staff")["hits"]["total"]["value"])
for label, call in (("write", lambda: reader.index(index="staff", body={"name": "x"})),
                    ("other index", lambda: reader.search(index="secrets")),
                    ("cluster health", lambda: reader.cluster.health())):
    try:
        call()
        print(label, "allowed")
    except AuthorizationException as e:
        print(label, e.status_code, "forbidden")
```

```text
3
write 403 forbidden
other index 403 forbidden
cluster health 403 forbidden
```

Whatever is not granted is forbidden — cluster health included.

## Related materials

- [Advanced theory](advanced.en.md)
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
