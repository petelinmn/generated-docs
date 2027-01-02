---
title: "Практикум: Безопасность"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 11-security
part: 3
tags: [opensearch, security, rbac, tls, document-level-security]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Безопасность

🌐 **Русский** · [English](practice.en.md)

Узел с включённой защитой: вход по паролю, роль на один индекс, скрытые поля и чужие строки. Каждое право проверяется запросом от имени пользователя.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker и около 1,5 ГБ свободной памяти. Пароль администратора обязателен и должен быть сложным, иначе узел не запустится. Здесь пароли учебные.

```bash
ADMIN_PW='Maple-Orbit-4k!Wp2z'; USER_PW='Violet-Kettle-7q!Zx9'
docker run -d --name os-practice -e discovery.type=single-node -e "OPENSEARCH_INITIAL_ADMIN_PASSWORD=$ADMIN_PW" -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1 >/dev/null
req() { docker exec -i os-practice curl -sk -u "$1" -X "$2" "https://localhost:9200$3" -H 'Content-Type: application/json' ${4:+-d "$4"}; echo; }
code() { docker exec -i os-practice curl -sk -o /dev/null -w '%{http_code}\n' -u "$1" -X "$2" "https://localhost:9200$3" -H 'Content-Type: application/json' ${4:+-d "$4"}; }
admin() { req "admin:$ADMIN_PW" "$@"; }
until [ "$(code "admin:$ADMIN_PW" GET /_cluster/health)" = 200 ]; do sleep 2; done; echo ready
```

```text
ready
```

Параметр `-k` отключает проверку учебного сертификата; в рабочей системе вместо него указывают свой CA.

## Часть 1. Кто вошёл

```bash
code "admin:wrong" GET /_cluster/health
code "admin:$ADMIN_PW" GET /_cluster/health
admin GET '/_plugins/_security/authinfo?filter_path=user_name,roles'
```

```text
401
200
{"user_name":"admin","roles":["all_access"]}
```

**Проверка:** неверный пароль — 401, верный — 200.

## Часть 2. Роль для чтения

```bash
admin PUT '/staff/_doc/1?filter_path=result' '{"name":"Ann","team":"a","salary":100}'
admin PUT '/staff/_doc/2?refresh=true&filter_path=result' '{"name":"Bob","team":"b","salary":200}'
admin PUT '/secrets/_doc/1?refresh=true&filter_path=result' '{"key":"x"}'
admin PUT /_plugins/_security/api/internalusers/reader "{\"password\":\"$USER_PW\"}"
admin PUT /_plugins/_security/api/roles/staff_read '{"index_permissions":[{"index_patterns":["staff"],"allowed_actions":["read"]}]}'
admin PUT /_plugins/_security/api/rolesmapping/staff_read '{"users":["reader"]}'
```

```text
{"result":"created"}
{"result":"created"}
{"result":"created"}
{"status":"CREATED","message":"'reader' created."}
{"status":"CREATED","message":"'staff_read' created."}
{"status":"CREATED","message":"'staff_read' created."}
```

```bash
R="reader:$USER_PW"
echo "read staff:   $(code "$R" GET /staff/_search)"
echo "write staff:  $(code "$R" PUT /staff/_doc/3 '{"name":"x"}')"
echo "read secrets: $(code "$R" GET /secrets/_search)"
echo "health:       $(code "$R" GET /_cluster/health)"
```

```text
read staff:   200
write staff:  403
read secrets: 403
health:       403
```

**Проверка:** читать можно только `staff`, остальное — 403.

## Часть 3. Скрытые поля и строки

```bash
admin PUT /_plugins/_security/api/roles/staff_read '{"index_permissions":[{"index_patterns":["staff"],"allowed_actions":["read"],"fls":["~salary"],"dls":"{\"term\":{\"team.keyword\":\"a\"}}"}]}'
sleep 1; req "$R" GET '/staff/_search?filter_path=hits.total.value,hits.hits._source'
req "$R" GET '/staff/_search?size=0&filter_path=aggregations' '{"aggs":{"s":{"avg":{"field":"salary"}}}}'
admin GET '/staff/_search?filter_path=hits.total.value,hits.hits._source'
```

```text
{"status":"OK","message":"'staff_read' updated."}
{"hits":{"total":{"value":1},"hits":[{"_source":{"name":"Ann","team":"a"}}]}}
{"aggregations":{"s":{"value":null}}}
{"hits":{"total":{"value":2},"hits":[{"_source":{"name":"Ann","team":"a","salary":100}},{"_source":{"name":"Bob","team":"b","salary":200}}]}}
```

**Проверка:** пользователь видит одну строку своей команды и без зарплаты; среднее по скрытому полю пусто.

## Часть 4. Почему отказано

```bash
req "$R" GET /secrets/_search | grep -oE 'no permissions for \[[^]]*\]' | head -1
req "$R" GET '/_plugins/_security/authinfo?filter_path=user_name,roles'
```

```text
no permissions for [indices:data/read/search]
{"user_name":"reader","roles":["staff_read"]}
```

Ошибка называет недостающее действие: его и добавляют в `allowed_actions`, а не выдают полный доступ.

## Часть 5. Отзыв доступа

```bash
admin DELETE /_plugins/_security/api/rolesmapping/staff_read
sleep 1; code "$R" GET /staff/_search
```

```text
{"status":"OK","message":"'staff_read' deleted."}
403
```

## Убрать за собой

```bash
docker rm -f -v os-practice
```

```text
os-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
