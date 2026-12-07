---
title: "Безопасность: продвинутая теория"
lang: ru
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

# Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Документы и поля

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

DLS — это запрос, ограничивающий видимые документы, FLS с `~` — исключение полей. Агрегации тоже видят только разрешённое: сумма скрытого поля равна нулю.

## Объединение ролей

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

Разрешения на действия складываются, но ограничения ведут себя тоньше. По умолчанию роль без DLS и FLS **не снимает** ограничения другой роли, а DLS-запросы нескольких ролей объединяются по ИЛИ, расширяя видимые документы. Настройка `plugins.security.dfm_empty_overrides_all: true` меняет первое: роль без ограничений тогда открывает всё. Задают её в `opensearch.yml`. Проверяйте итоговый доступ под самим пользователем.

## Маскирование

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

Поле заменено хэшем: по нему можно группировать, но значение не видно. Хэш предсказуемых значений можно подобрать, поэтому это не шифрование.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
