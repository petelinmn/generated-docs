---
title: "Упражнения: Безопасность"
lang: ru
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

# Упражнения: Безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Кто я

**Задача:** выведите имя пользователя администратора из `authinfo`.

**Ожидаемый результат:** `admin`.

<details><summary>Подсказка</summary>

`transport.perform_request`.

</details>

<details><summary>Решение</summary>

```python
from common import admin

print(admin.transport.perform_request("GET", "/_plugins/_security/authinfo")["user_name"])
```

```text
admin
```

</details>

## 2. Только запись

**Задача:** создайте роль, позволяющую только добавлять документы в `ingest-*`.

**Ожидаемый результат:** статус `CREATED` или `OK`.

<details><summary>Подсказка</summary>

действия `index` и `create_index`.

</details>

<details><summary>Решение</summary>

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

## 3. Поиск широких ролей

**Задача:** найдите роли с правами на шаблон `*` среди `all_access` и `readall`.

**Ожидаемый результат:** обе.

<details><summary>Подсказка</summary>

смотрите `index_patterns`.

</details>

<details><summary>Решение</summary>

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
