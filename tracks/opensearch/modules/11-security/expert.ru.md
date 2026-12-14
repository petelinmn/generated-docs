---
title: "Безопасность: экспертная теория"
lang: ru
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

# Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Диагностика

```python
from common import USER_PASSWORD, connect

info = connect("reader", USER_PASSWORD).transport.perform_request("GET", "/_plugins/_security/authinfo")
print(info["user_name"], sorted(info["roles"]))
```

```text
reader ['staff_read']
```

`authinfo` показывает, под кем вы вошли и какие роли получили, — первое, что смотреть при «403».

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

Права удобнее задавать группами действий (`read`, `write`, `search`, `crud`), а не отдельными именами операций.

## Учётные записи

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

- Пароли проверяются на сложность и на сходство с именем пользователя.
- Внутренняя база пользователей годится для сервисных учётных записей; людей подключают через LDAP, SAML или OIDC.
- Демо-пользователей и демо-сертификаты в production удаляют.
- Для сервисов — отдельная учётная запись на приложение.

## TLS и конфигурация

| Уровень | Что защищает |
|---|---|
| transport TLS | трафик между узлами, обязателен при включённой безопасности |
| HTTP TLS | трафик клиентов |
| `plugins.security.authcz.admin_dn` | сертификат администратора для `securityadmin.sh` |

Конфигурация безопасности хранится в индексе `.opendistro_security`. Меняйте её через REST API, Dashboards или `securityadmin.sh`; повторный запуск скрипта со старыми файлами перезапишет изменения из API. Аудит-лог фиксирует попытки входа и действия. Сеть тоже часть защиты: порт 9200 не должен быть открыт в интернет.

> ⚠️ Проверить: настройка TLS, внешних провайдеров, `securityadmin.sh` и аудита здесь не выполнялась.

## Уборка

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

## Вопросы с собеседований

<details><summary>1. Чем аутентификация отличается от авторизации?</summary>

Кто вы и что вам можно.

→ [основы](basics.ru.md#аутентификация)

</details>

<details><summary>2. Что даёт роль без сопоставления?</summary>

Ничего.

→ [основы](basics.ru.md#пользователь-роль-сопоставление)

</details>

<details><summary>3. Что с неразрешённым действием?</summary>

403\.

→ [основы](basics.ru.md#что-может-читатель)

</details>

<details><summary>4. Что такое DLS и FLS?</summary>

Ограничения на документы и на поля.

→ [продвинутая](advanced.ru.md#документы-и-поля)

</details>

<details><summary>5. Как объединяются DLS двух ролей?</summary>

По ИЛИ.

→ [продвинутая](advanced.ru.md#объединение-ролей)

</details>

<details><summary>6. Является ли masking шифрованием?</summary>

Нет.

→ [продвинутая](advanced.ru.md#маскирование)

</details>

<details><summary>7. Что смотреть при 403?</summary>

`authinfo` и роли пользователя.

→ [эксперт](expert.ru.md#диагностика)

</details>

<details><summary>8. Под кем должно работать приложение?</summary>

Под своей учётной записью с минимумом прав.

→ [эксперт](expert.ru.md#учётные-записи)

</details>

<details><summary>9. Где хранится конфигурация безопасности?</summary>

В системном индексе.

→ [эксперт](expert.ru.md#tls-и-конфигурация)

</details>

<details><summary>10. Чем опасен повторный запуск securityadmin со старыми файлами?</summary>

Перезапишет изменения из API.

→ [эксперт](expert.ru.md#tls-и-конфигурация)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
