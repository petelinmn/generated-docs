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
updated: 2026-12-24
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In all previous modules security was off: anyone who reached port 9200 could read and delete everything. This is not acceptable in production. The module shows how a protected node is organized: who may connect, what is allowed and how to check it. By the end of the module the reader can:

- start a node with the security plugin enabled and address it over HTTPS with a password;
- create a user, a role and a mapping of the role to the user;
- explain the difference between the codes `401` and `403`;
- restrict a role by indexes and actions;
- understand that demo certificates and passwords must not be used in production.

## The model: a checkpoint with passes

**Authentication** answers "who is this" and **authorization** answers "what is allowed". An analogy: at the entrance a guard checks a pass (authentication) and turnstiles inside let in only permitted rooms (authorization). In OpenSearch this is handled by the security plugin. Rights are described by three separate objects: a **user** (with a password), a **role** (a set of allowed actions on indexes and the cluster) and a **role mapping** that connects a user to a role. A role without a mapping gives nothing to anyone; everything not explicitly allowed is forbidden.

```mermaid
flowchart LR
  U[user reader] -->|password over HTTPS| A{authentication}
  A -->|wrong: 401| X[rejected]
  A -->|ok| M[role mapping]
  M --> R["role staff_read: read on index staff"]
  R -->|allowed| OK["200"]
  R -->|not allowed| F["403"]
```

## Authentication

The Python client (`opensearch-py`) uses the module `common.py`; the admin password comes from the environment:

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

## A scenario: a reader with the right to read one index

The script starts a separate node with the security plugin (port 19202, HTTPS), checks login by password, creates the indexes `staff` and `staff2`, the user `reader`, the role `staff_read` and a mapping and then checks what the reader may do. The key `-k` of `curl` turns off checking of the self-signed demo certificate: this must not be done in production. The passwords are for a disposable lab only; the admin password must not resemble the name `admin` or the node will not start. The container is removed on exit. The results were obtained on OpenSearch 3.10.1:

`sec.sh`:

```bash
#!/usr/bin/env bash
# Users, roles and role mappings on a node with the security plugin enabled (HTTPS).
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
ADMIN_PW='Maple-Orbit-4k!Wp2z'      # throwaway lab password, never reuse
USER_PW='Violet-Kettle-7q!Zx9'
URL=https://localhost:19202
J='Content-Type: application/json'
trap 'docker rm -f learn-oss >/dev/null 2>&1' EXIT
docker rm -f learn-oss >/dev/null 2>&1
docker run -d --name learn-oss -p 127.0.0.1:19202:9200 -e discovery.type=single-node \
  -e "OPENSEARCH_INITIAL_ADMIN_PASSWORD=$ADMIN_PW" -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" \
  opensearchproject/opensearch:3.10.1 >/dev/null
# -k: the demo certificate is self-signed; never do this in production
req() { curl -sk -u "$1" -X "$2" "$URL$3" -H "$J" ${4:+-d "$4"}; echo; }
code() { curl -sk -o /dev/null -w '%{http_code}' -u "$1" -X "$2" "$URL$3" -H "$J" ${4:+-d "$4"}; echo; }
n=0; until [ $n -ge 60 ] || curl -sk -u "admin:$ADMIN_PW" "$URL/_cluster/health" 2>/dev/null | grep -q status; do sleep 3; n=$((n+1)); done

echo "--- plain HTTP is refused, a wrong password gives 401"
curl -s -o /dev/null -w 'http:// -> %{http_code}\n' http://localhost:19202/ ; true
echo -n "wrong password: "; code "admin:wrong" GET /_cluster/health
echo -n "admin:          "; code "admin:$ADMIN_PW" GET /_cluster/health

echo "--- data, a user, a role and a mapping"
for i in 0 1 2; do req "admin:$ADMIN_PW" PUT "/staff/_doc/$i?refresh=true&filter_path=result" "{\"name\":\"p$i\",\"team\":\"a\",\"salary\":$((100+i*50))}"; done
req "admin:$ADMIN_PW" PUT "/staff2/_doc/1?refresh=true&filter_path=result" '{"secret":"x"}'
S=/_plugins/_security/api
req "admin:$ADMIN_PW" PUT "$S/internalusers/reader" "{\"password\":\"$USER_PW\"}" 
req "admin:$ADMIN_PW" PUT "$S/roles/staff_read" '{"index_permissions":[{"index_patterns":["staff"],"allowed_actions":["read"]}]}'
echo "(a role without a mapping gives nothing yet)"
echo -n "reader reads staff: "; code "reader:$USER_PW" GET /staff/_search
req "admin:$ADMIN_PW" PUT "$S/rolesmapping/staff_read" '{"users":["reader"]}'

echo "--- what the reader can do"
echo -n "read staff:        "; code "reader:$USER_PW" GET /staff/_count
echo -n "write staff:       "; code "reader:$USER_PW" POST /staff/_doc '{"name":"x"}'
echo -n "read other index:  "; code "reader:$USER_PW" GET /staff2/_count
echo -n "cluster health:    "; code "reader:$USER_PW" GET /_cluster/health
echo -n "rows seen by reader: "; curl -sk -u "reader:$USER_PW" "$URL/staff/_count?filter_path=count"; echo
```

```text
--- plain HTTP is refused, a wrong password gives 401
http:// -> 000
wrong password: 401
admin:          200
--- data, a user, a role and a mapping
{"result":"created"}
{"result":"created"}
{"result":"created"}
{"result":"created"}
{"status":"CREATED","message":"'reader' created."}
{"status":"CREATED","message":"'staff_read' created."}
(a role without a mapping gives nothing yet)
reader reads staff: 403
{"status":"CREATED","message":"'staff_read' created."}
--- what the reader can do
read staff:        200
write staff:       403
read other index:  403
cluster health:    403
rows seen by reader: {"count":3}
```

### Walkthrough

- Plain HTTP does not answer (`000`: the connection is dropped) because the node accepts only HTTPS. A wrong password gives `401` (authentication failed) and the right one `200`.
- After creating the user and the role `reader` still cannot read: `403`. The role started to work only after the mapping (`rolesmapping`): three separate objects.
- The reader gets `200` for reading `staff` (`count: 3`) but `403` for writing, for reading another index `staff2` and for cluster health: the role gave only `read` on the index `staff` and everything else is forbidden.
- The code `401` means "could not establish who you are" and `403` means "you are known but this action is not allowed".

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a local disposable experiment | security off on `127.0.0.1` | exposing such a node to a network |
| any shared or production environment | the security plugin, HTTPS, separate users | one shared `admin` for everyone |
| an application must read indexes | a user with the role `read` on the needed index patterns | `admin` in the connection string |
| restricting fields or rows | field-level and document-level security ([advanced theory](advanced.en.md)) | separate indexes for each selection |
| certificates | issued by a trusted authority | `verify_certs=False` and `-k` in production |

Comparison with analogues: in [PostgreSQL](../../../postgresql/modules/13-security/basics.en.md) roles and privileges on tables and rows (RLS) are built into the database while in OpenSearch they are set by a plugin and tied to indexes; the general principles of least privilege are described in [application security](../../../application-security/overview.en.md) and [infrastructure security](../../../infrastructure-security/overview.en.md).

## Try it yourself

1. Delete the mapping `rolesmapping/staff_read` and repeat the read of `staff` as `reader`. What is returned?
2. Add `staff2` to the role `index_patterns` and repeat the read. What changes?
3. Why must the password of the `admin` user not resemble the name `admin`?

<details>
<summary>Answers</summary>

1. `403`: the user exists but has no roles as in the scenario before the mapping.
2. Reading `staff2` becomes allowed (`200`): the role gives `read` on both patterns. The mapping need not be touched.
3. At start-up the node checks the password and rejects one too similar to the name (`Password is similar to user name`): this is what happened on the first attempt in the lab; the node does not start.

</details>

## Summary

- The security plugin turns on HTTPS, passwords and rights; the demo certificates are self-signed and unsuitable for production.
- Rights are set by three objects: a user, a role and a mapping; a role without a mapping is useless.
- `401` — authentication failed, `403` — the action is not allowed; everything not allowed is forbidden.
- An application gets a separate user with minimal rights and not `admin`.
- Fine tuning (fields, documents) is in the advanced theory.

**Next:** a protected cluster must be watched and copied. State metrics and backups (snapshots) — in [module 12](../12-monitoring-and-snapshots/basics.en.md).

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
