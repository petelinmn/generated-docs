---
title: "Безопасность: продвинутый уровень"
lang: ru
track: kafka
kind: module
doc: advanced
slug: 11-security
part: 3
tags: [kafka,security,tls,sasl,acl,authorization,quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Безопасность: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md) (тот же стенд). Код запускался на Apache Kafka 4.3.1 с `confluent-kafka` 2.16.2.

## Запрещающие правила и шаблоны

**Запрет сильнее разрешения.** Добавим `bob` запрет `Read` на `orders` при существующем разрешении:
```python
print(cli("kafka-acls.sh", "--add", "--deny-principal", "User:bob", "--operation", "Read", "--topic", "orders"))
print("bob, allowed and denied:", consume_one("bob", "bob-secret", "billing"))
print(cli("kafka-acls.sh", "--remove", "--force", "--deny-principal", "User:bob", "--operation", "Read", "--topic", "orders"))
```

```text
Adding ACLs for resource `ResourcePattern(resourceType=TOPIC, name=orders, patternType=LITERAL)`:
 	(principal=User:bob, host=*, operation=READ, permissionType=DENY)
bob, allowed and denied: TOPIC_AUTHORIZATION_FAILED
```

Запрет победил, хотя разрешение осталось. Запрет удобен, чтобы исключить одного пользователя из широкого разрешения.

**Шаблон `prefixed`** выдаёт права на все темы с общим префиксом:
```python
print(cli("kafka-acls.sh", "--add", "--allow-principal", "User:alice", "--producer",
          "--topic", "events-", "--resource-pattern-type", "prefixed"))
print(cli("kafka-topics.sh", "--create", "--topic", "events-clicks", "--partitions", "1"))
print("alice, prefixed ACL:", produce_one("alice", "alice-secret", "events-clicks"))
print("alice, other topic:  ", produce_one("alice", "alice-secret", "payments"))
```

```text
Adding ACLs for resource `ResourcePattern(resourceType=TOPIC, name=events-, patternType=PREFIXED)`:
 	(principal=User:alice, host=*, operation=CREATE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=WRITE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=DESCRIBE, permissionType=ALLOW)
Created topic events-clicks.
alice, prefixed ACL: ['ok']
alice, other topic:   ['TOPIC_AUTHORIZATION_FAILED']
```

Тема `events-clicks` подошла под префикс `events-`, тема `payments` — нет. Типы шаблонов: `literal` (по умолчанию, точное имя) и `prefixed`; при просмотре и удалении есть ещё `any` и `match` (документация). Права можно ограничить хостом (`--allow-host`, только IP-адреса).

## SCRAM

SCRAM-SHA-256 хранит не пароль, а производные от него значения в метаданных кластера, и учётные записи создаются командой без перезапуска брокера (механизм должен быть включён в `sasl.enabled.mechanisms`):
```python
print(cli("kafka-configs.sh", "--alter", "--add-config", "SCRAM-SHA-256=[iterations=8192,password=carol-secret]",
          "--entity-type", "users", "--entity-name", "carol"))
cli("kafka-acls.sh", "--add", "--allow-principal", "User:carol", "--producer", "--topic", "orders")
probe(conf("carol", "carol-secret", "SCRAM-SHA-256"), "carol, SCRAM-SHA-256")
print("carol produces:", produce_one("carol", "carol-secret", mechanism="SCRAM-SHA-256"))
probe(conf("carol", "carol-secret", "PLAIN"), "carol with PLAIN")
```

```text
Completed updating config for user carol.
carol, SCRAM-SHA-256         -> connected, topics visible: ['orders']
carol produces: ['ok']
carol with PLAIN             -> _TRANSPORT: sasl_ssl://localhost:9094/bootstrap: SASL authentication error: Authentication failed: Invalid username or password (after 302ms in state AUTH_REQ)
```

`carol` существует только в SCRAM: с механизмом PLAIN (где пользователи заданы в JAAS-конфигурации брокера) вход невозможен. Число итераций по умолчанию — 4096 (документация). Учётные записи SCRAM для связи самих брокеров должны существовать до запуска брокеров (их можно задать при форматировании хранилища через `kafka-storage.sh format --add-scram`).

## Проверка сертификата

Клиент проверяет два свойства сертификата брокера: что он выдан доверенным центром и что **имя хоста** совпадает с адресом (проверка имени включена по умолчанию, документация):
```python
probe({**conf("alice", "alice-secret"), "ssl.ca.location": "conf/server.pem"}, "wrong CA file")
probe({**conf("alice", "alice-secret"), "bootstrap.servers": "127.0.0.2:9094"}, "host name not in the cert")
probe({**conf("alice", "alice-secret"), "bootstrap.servers": "127.0.0.2:9094",
       "enable.ssl.certificate.verification": False}, "same, verification off")
```

```text
wrong CA file                -> _TRANSPORT: sasl_ssl://localhost:9094/bootstrap: SSL handshake failed: error:0A000086:SSL routines::certificate verify failed: broker certificate could not be ver
host name not in the cert    -> _TRANSPORT: sasl_ssl://127.0.0.2:9094/bootstrap: SSL handshake failed: error:0A000086:SSL routines::certificate verify failed: broker certificate could not be ver
same, verification off       -> connected, topics visible: ['events-clicks', 'orders']
```

Неверный центр сертификации и адрес, которого нет в сертификате (`127.0.0.2` вне `subjectAltName`), дают `certificate verify failed`. Отключение проверки (`enable.ssl.certificate.verification=False`) «чинит» подключение, но убирает защиту от подмены брокера: шифрование без проверки не защищает от человека посередине. Используйте только для разовой диагностики.

## Квоты

Квота ограничивает нагрузку клиента на стороне брокера. Лимит записи для пользователя `alice` — 1 МБ/с (`producer_byte_rate`):
```python
def timed_produce(megabytes):
    p = Producer({**conf("alice", "alice-secret"), "linger.ms": 20})
    start = time.perf_counter()
    for i in range(megabytes * 1000):
        while True:
            try:
                p.produce("orders", b"x" * 1000)
                break
            except BufferError:
                p.poll(0.05)
    p.flush(300)
    return time.perf_counter() - start

print(f"no quota:        10 MB in {timed_produce(10):.1f} s")
print(cli("kafka-configs.sh", "--alter", "--add-config", "producer_byte_rate=1000000",
          "--entity-type", "users", "--entity-name", "alice").splitlines()[-1])
time.sleep(2)
for mb in (3, 10, 10):
    print(f"quota 1 MB/s:    {mb} MB in {timed_produce(mb):.1f} s")
print(cli("kafka-configs.sh", "--describe", "--entity-type", "users", "--entity-name", "alice"))
print(cli("kafka-configs.sh", "--alter", "--delete-config", "producer_byte_rate",
          "--entity-type", "users", "--entity-name", "alice").splitlines()[-1])
```

```text
no quota:        10 MB in 0.1 s
Completed updating config for user alice.
quota 1 MB/s:    3 MB in 0.0 s
quota 1 MB/s:    10 MB in 6.0 s
quota 1 MB/s:    10 MB in 9.2 s
Quota configs for user-principal 'alice' are producer_byte_rate=1000000.0
Completed updating config for user alice.
```

Без квоты 10 МБ ушли за 0,1 с; с квотой 1 МБ/с первые 3 МБ прошли без задержки, а 10 МБ заняли 6–9 секунд (≈1–1,7 МБ/с): брокер задерживает ответы, а клиент честно ждёт. Квоты задаются на пользователя, на идентификатор клиента или на пару (`--entity-type users` и `--entity-type clients`); по умолчанию лимита нет (документация). Другие виды квот — `consumer_byte_rate` и `request_percentage`.

## Подвохи лабораторного стенда

Два отказа при сборке защищённого брокера объясняют, как устроены слушатели:

1. **Контроллер без защиты и авторизатор.** С `authorizer.class.name` контроллер, подключающийся к себе через слушатель `CONTROLLER` с протоколом `PLAINTEXT`, получил `ClusterAuthorizationException` и `CLUSTER_AUTHORIZATION_FAILED`: его принципал — `User:ANONYMOUS`, прав у него нет. В стенде это обошли суперпользователем `User:ANONYMOUS` — **только для учебного опыта**; в рабочей системе слушатель контроллера защищают и дают права его принципалу.
2. **Внутреннее TLS и truststore.** Брокер подключается к самому себе по слушателю `SECURE` как клиент, поэтому ему нужен `ssl.truststore.*` с центром сертификации; без него запуск завершился ошибкой `PKIX path building failed`.

## Лучшие практики

- Шифрование (`SASL_SSL` или `SSL`) на всех слушателях, включая контроллеры и связь брокеров.
- SCRAM или OAUTHBEARER вместо PLAIN; PLAIN — только поверх TLS и лучше не использовать.
- Авторизатор включён, `allow.everyone.if.no.acl.found=false`, минимум суперпользователей.
- Права выдавать сокращениями `--producer` и `--consumer` и шаблонами `prefixed` для семейств тем.
- Проверка сертификата и имени хоста включена у всех клиентов.
- Квоты для клиентов, которые могут заглушить кластер.
- Пароли и ключи — в менеджере секретов, а не в репозитории и не в образах.

## Частые ошибки

- ❌ Отключать проверку сертификата в клиенте → ✅ подключить свой центр сертификации.
- ❌ Оставить `allow.everyone.if.no.acl.found=true` → ✅ запретить всё, что не разрешено.
- ❌ Давать `All` на всё → ✅ минимальные операции и ресурсы.
- ❌ Выдать права на тему, но не на группу потребителя → ✅ `--consumer --group`.
- ❌ Хранить пароль SCRAM или PLAIN в коде → ✅ секреты вне репозитория.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [10 · Производительность](../10-performance/expert.ru.md) — TLS и zero-copy
- Следующий модуль: [Дорожная карта трека](../../overview.ru.md)

## Источники

- [Apache Kafka: Authorization and ACLs](https://kafka.apache.org/43/security/authorization-and-acls/)
- [Apache Kafka: Authentication using SASL](https://kafka.apache.org/43/security/authentication-using-sasl/)
- [Apache Kafka: Encryption and authentication using SSL](https://kafka.apache.org/43/security/encryption-and-authentication-using-ssl/)
- [Apache Kafka: Basic Kafka operations (quotas)](https://kafka.apache.org/43/operations/basic-kafka-operations/)
