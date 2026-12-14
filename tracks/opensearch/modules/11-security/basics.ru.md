---
title: "Безопасность: базовая теория"
lang: ru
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

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Узел запускался так:

```bash
docker run -d -p 127.0.0.1:9200:9200 -e discovery.type=single-node \
  -e "OPENSEARCH_INITIAL_ADMIN_PASSWORD=<strong password>" opensearchproject/opensearch:3.10.1
```

`common.py` создаёт клиентов; пароль администратора берётся из окружения:

## Аутентификация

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

## Пользователь, роль, сопоставление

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

Три отдельных объекта: пользователь, набор прав и связь между ними. Роль без сопоставления никому ничего не даёт.

## Что может читатель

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

Всё, что не разрешено, запрещено — включая здоровье кластера.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- модуль 14 дорожной карты (OpenSearch в Kubernetes)
- [PostgreSQL: безопасность](../../../postgresql/modules/13-security/overview.ru.md)

## Источники

- [Security](https://docs.opensearch.org/latest/security/)
- [Users and roles](https://docs.opensearch.org/latest/security/access-control/users-roles/)
- [Document-level security](https://docs.opensearch.org/latest/security/access-control/document-level-security/)
- [Security settings](https://docs.opensearch.org/latest/install-and-configure/configuring-opensearch/security-settings/)
- [Field-level security](https://docs.opensearch.org/latest/security/access-control/field-level-security/)
- [Field masking](https://docs.opensearch.org/latest/security/access-control/field-masking/)
- [Configure TLS certificates](https://docs.opensearch.org/latest/security/configuration/tls/)
