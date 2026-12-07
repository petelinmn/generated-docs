---
title: "Exercises: Security"
lang: en
track: opensearch
kind: module
doc: exercises
slug: 11-security
part: 3
tags: [opensearch, security, rbac, tls, document-level-security]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Exercises: Security

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Who am I

**Task:** print the admin's user name from `authinfo`.

**Expected result:** `admin`.

<details><summary>Hint</summary>

`transport.perform_request`.

</details>

<details><summary>Solution</summary>

```python
from common import admin

print(admin.transport.perform_request("GET", "/_plugins/_security/authinfo")["user_name"])
```

```text
admin
```

</details>

## 2. Write only

**Task:** create a role that may only add documents to `ingest-*`.

**Expected result:** status `CREATED` or `OK`.

<details><summary>Hint</summary>

the `index` and `create_index` actions.

</details>

<details><summary>Solution</summary>

```python
from common import security

r = security("PUT", "roles/ingest_only", {"index_permissions": [
    {"index_patterns": ["ingest-*"], "allowed_actions": ["index", "create_index"]}]})
print(r["status"])
security("DELETE", "roles/ingest_only")
```

```text
CREATED
```

</details>

## 3. Find broad roles

**Task:** find which of `all_access` and `readall` grant on the `*` pattern.

**Expected result:** both.

<details><summary>Hint</summary>

look at `index_patterns`.

</details>

<details><summary>Solution</summary>

```python
from common import security

roles = security("GET", "roles")
print([name for name in ("all_access", "readall")
       if any("*" in p["index_patterns"] for p in roles[name]["index_permissions"])])
```

```text
['all_access', 'readall']
```

</details>
