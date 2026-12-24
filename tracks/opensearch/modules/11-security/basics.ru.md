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
updated: 2026-12-24
---

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Во всех прошлых модулях безопасность была отключена: любой, кто достучался до порта 9200, мог читать и удалять всё. В работе так нельзя. Модуль показывает, как устроен защищённый узел: кто может подключиться, что ему разрешено и как это проверить. К концу модуля читатель умеет:

- запустить узел с включённым плагином безопасности и обращаться к нему по HTTPS с паролем;
- создать пользователя, роль и сопоставление роли с пользователем;
- объяснять разницу между кодами `401` и `403`;
- ограничить роль индексами и действиями;
- понимать, что демонстрационные сертификаты и пароли нельзя использовать в работе.

## Модель: проходная с пропусками

**Аутентификация (authentication)** отвечает на вопрос «кто это», **авторизация (authorization)** — «что ему можно». Аналогия: на входе охранник проверяет пропуск (аутентификация), а турникеты внутри пускают только в разрешённые помещения (авторизация). В OpenSearch за это отвечает плагин безопасности. Права описываются тремя отдельными объектами: **пользователь** (с паролем), **роль** (набор разрешённых действий над индексами и кластером) и **сопоставление ролей (role mapping)**, которое связывает пользователя с ролью. Роль без сопоставления никому ничего не даёт; всё, что явно не разрешено, запрещено.

```mermaid
flowchart LR
  U[user reader] -->|password over HTTPS| A{authentication}
  A -->|wrong: 401| X[rejected]
  A -->|ok| M[role mapping]
  M --> R["role staff_read: read on index staff"]
  R -->|allowed| OK["200"]
  R -->|not allowed| F["403"]
```

## Аутентификация

Python-клиент (`opensearch-py`) использует модуль `common.py`; пароль администратора берётся из окружения:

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

## Сценарий: читатель с правом чтения одного индекса

Скрипт запускает отдельный узел с плагином безопасности (порт 19202, HTTPS), проверяет вход по паролю, создаёт индексы `staff` и `staff2`, пользователя `reader`, роль `staff_read` и сопоставление, затем проверяет, что читателю разрешено. Ключ `-k` у `curl` отключает проверку самоподписанного демонстрационного сертификата: в работе так делать нельзя. Пароли только для одноразового стенда; пароль администратора не должен быть похож на имя `admin`, иначе узел не запустится. Контейнер удаляется при выходе. Результаты получены на OpenSearch 3.10.1:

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

### Разбор

- Обычный HTTP не отвечает (`000`: соединение разорвано), потому что узел принимает только HTTPS. Неверный пароль даёт `401` (аутентификация не пройдена), верный — `200`.
- После создания пользователя и роли `reader` ещё не может читать: `403`. Роль заработала только после сопоставления (`rolesmapping`): три отдельных объекта.
- Читатель получает `200` на чтение `staff` (`count: 3`), но `403` на запись, на чтение другого индекса `staff2` и на здоровье кластера: роль дала только `read` на индекс `staff`, всё остальное запрещено.
- Код `401` значит «не удалось установить, кто вы», `403` — «вы известны, но это действие не разрешено».

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| локальный одноразовый опыт | отключённая безопасность на `127.0.0.1` | открывать такой узел в сеть |
| любая общая или рабочая среда | плагин безопасности, HTTPS, отдельные пользователи | один общий `admin` для всех |
| приложению нужно читать индексы | пользователь с ролью `read` на нужные шаблоны индексов | `admin` в строке подключения |
| ограничить поля или строки | field-level и document-level security ([продвинутая теория](advanced.ru.md)) | отдельные индексы под каждую выборку |
| сертификаты | выпущенные доверенным центром | `verify_certs=False` и `-k` в работе |

Сравнение с аналогами: в [PostgreSQL](../../../postgresql/modules/13-security/basics.ru.md) роли и права на таблицы и строки (RLS) встроены в базу, а в OpenSearch они задаются плагином и привязываются к индексам; общие принципы наименьших привилегий описаны в [безопасности приложений](../../../application-security/overview.ru.md) и [инфраструктурной безопасности](../../../infrastructure-security/overview.ru.md).

## Попробуйте сами

1. Удалите сопоставление `rolesmapping/staff_read` и повторите чтение `staff` от имени `reader`. Что вернётся?
2. Добавьте в `index_patterns` роли `staff2` и повторите чтение. Что изменится?
3. Почему пароль `admin`-пользователя нельзя делать похожим на имя `admin`?

<details>
<summary>Ответы</summary>

1. `403`: пользователь существует, но у него нет ролей, как в сценарии до сопоставления.
2. Чтение `staff2` станет разрешённым (`200`): роль даёт `read` на оба шаблона. Сопоставление трогать не нужно.
3. При запуске узел проверяет пароль и отвергает слишком похожий на имя (`Password is similar to user name`): так и случилось при первой попытке в стенде; узел не стартует.

</details>

## Итоги

- Плагин безопасности включает HTTPS, пароли и права; демонстрационные сертификаты самоподписанные и для работы не годятся.
- Права задают три объекта: пользователь, роль и сопоставление; роль без сопоставления бесполезна.
- `401` — не удалось аутентифицировать, `403` — действие не разрешено; всё, что не разрешено, запрещено.
- Приложению выдают отдельного пользователя с минимальными правами, а не `admin`.
- Тонкая настройка (поля, документы) — в продвинутой теории.

**Дальше:** защищённый кластер нужно наблюдать и копировать. Метрики состояния и резервные копии (снимки) — в [модуле 12](../12-monitoring-and-snapshots/basics.ru.md).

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
