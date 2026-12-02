---
title: "Безопасность: основы"
lang: ru
track: kafka
kind: module
doc: basics
slug: 11-security
part: 3
tags: [kafka,security,tls,sasl,acl,authorization,quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Безопасность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы Kafka](../01-kafka-basics/basics.ru.md) · **Время:** ~1,5 ч

## Как проверялся код

Защищённый брокер Apache Kafka 4.3.1 в Docker (контейнер `kafkas`, порт 9094) и `confluent-kafka` 2.16.2; выводы скопированы из запусков. **Все пароли и сертификаты учебные** (сертификаты на 2 дня); в рабочей системе используйте свой центр сертификации и менеджер секретов. Сначала сертификаты: центр сертификации (CA) и сертификат брокера для `localhost` (команды `openssl` те же, что в [модуле о безопасности RabbitMQ](../../../rabbitmq/modules/11-security/advanced.ru.md#учебные-сертификаты)), затем хранилище PKCS12 для брокера:
```bash
openssl pkcs12 -export -in server.pem -inkey server.key -certfile ca.pem -out server.p12 -name server -passout pass:changeit
```

Конфигурация брокера `server.properties` (один узел с ролями брокера и контроллера):
```properties
process.roles=broker,controller
node.id=1
controller.quorum.voters=1@localhost:9093
listeners=SECURE://:9094,CONTROLLER://:9093
advertised.listeners=SECURE://localhost:9094
listener.security.protocol.map=SECURE:SASL_SSL,CONTROLLER:PLAINTEXT
inter.broker.listener.name=SECURE
controller.listener.names=CONTROLLER
sasl.enabled.mechanisms=PLAIN,SCRAM-SHA-256
sasl.mechanism.inter.broker.protocol=PLAIN
listener.name.secure.plain.sasl.jaas.config=org.apache.kafka.common.security.plain.PlainLoginModule required username="admin" password="admin-secret" user_admin="admin-secret" user_alice="alice-secret" user_bob="bob-secret";
listener.name.secure.scram-sha-256.sasl.jaas.config=org.apache.kafka.common.security.scram.ScramLoginModule required;
ssl.keystore.type=PKCS12
ssl.keystore.location=/etc/kafka/secrets/server.p12
ssl.keystore.password=changeit
ssl.key.password=changeit
ssl.client.auth=none
ssl.truststore.type=PEM
ssl.truststore.location=/etc/kafka/secrets/ca.pem
authorizer.class.name=org.apache.kafka.metadata.authorizer.StandardAuthorizer
super.users=User:admin;User:ANONYMOUS
allow.everyone.if.no.acl.found=false
log.dirs=/tmp/kraft-secure-logs
offsets.topic.replication.factor=1
transaction.state.log.replication.factor=1
transaction.state.log.min.isr=1
group.initial.rebalance.delay.ms=0
```

Файл настроек администратора для утилит (`admin.properties`) и запуск контейнера (файлы копируются командой `docker cp`):
```properties
security.protocol=SASL_SSL
sasl.mechanism=PLAIN
sasl.jaas.config=org.apache.kafka.common.security.plain.PlainLoginModule required username="admin" password="admin-secret";
ssl.truststore.type=PEM
ssl.truststore.location=/etc/kafka/secrets/ca.pem
```

```bash
docker create --name kafkas -p 9094:9094 -e CLUSTER_ID=5L6g3nShT-eMCtK--X86sw apache/kafka:4.3.1
docker cp server.properties kafkas:/mnt/shared/config/server.properties
docker cp server.p12 kafkas:/etc/kafka/secrets/server.p12
docker cp ca.pem kafkas:/etc/kafka/secrets/ca.pem
docker cp admin.properties kafkas:/etc/kafka/secrets/admin.properties
docker start kafkas
docker exec kafkas /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9094 \
  --command-config /etc/kafka/secrets/admin.properties --create --topic orders --partitions 1
```

Общая заготовка для Python: `cli` запускает утилиту Kafka от имени администратора, `conf` собирает настройки клиента для защищённого слушателя, `probe` открывает подключение и печатает результат:
```python
import subprocess, time
from confluent_kafka import Consumer, KafkaException, Producer
from confluent_kafka.admin import AdminClient

SECURE = "localhost:9094"                        # the SASL_SSL listener of the container "kafkas"
CA = "sec/tls/ca.pem"                            # the certificate authority that signed the broker certificate

def cli(tool, *args):
    """Run a Kafka CLI tool inside the container as the super user `admin`."""
    cmd = ["docker", "exec", "kafkas", f"/opt/kafka/bin/{tool}", "--bootstrap-server", "localhost:9094",
           "--command-config", "/etc/kafka/secrets/admin.properties", *args]
    r = subprocess.run(cmd, capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def conf(user, password, mechanism="PLAIN", **extra):
    """Client settings for the SASL_SSL listener."""
    return {"bootstrap.servers": SECURE, "security.protocol": "SASL_SSL", "ssl.ca.location": CA,
            "sasl.mechanism": mechanism, "sasl.username": user, "sasl.password": password, **extra}

def probe(settings, label):
    """Open an admin connection and print what happened."""
    errors = []
    admin = AdminClient({**settings, "error_cb": lambda e: errors.append(e.str()), "socket.timeout.ms": 3000})
    try:
        topics = sorted(admin.list_topics(timeout=6).topics)
        print(f"{label:<28} -> connected, topics visible: {topics}")
    except KafkaException as e:
        code = e.args[0].name()
        admin.poll(1.0)                          # error_cb is served from poll
        print(f"{label:<28} -> {code}: {(errors or ['(no detail)'])[0][:150]}")
```

> На Windows в Git Bash перед командами `docker exec … /opt/kafka/…` задайте `MSYS_NO_PATHCONV=1`.

## Три вопроса безопасности

| Вопрос | Механизм | В этом модуле |
|---|---|---|
| Можно ли подслушать трафик? | **шифрование**: TLS | слушатель `SASL_SSL`, сертификат брокера |
| Кто подключился? | **аутентификация**: SASL (PLAIN, SCRAM, OAUTHBEARER, GSSAPI) | PLAIN и SCRAM-SHA-256 |
| Что ему можно? | **авторизация**: авторизатор и ACL | `StandardAuthorizer`, `kafka-acls.sh` |

Слушатель в Kafka — адрес и протокол безопасности вместе (`listener.security.protocol.map`): `PLAINTEXT` (ничего), `SSL` (шифрование), `SASL_PLAINTEXT` (вход без шифрования) и `SASL_SSL` (вход и шифрование). Брокер может держать несколько слушателей: для клиентов, для связи брокеров (`inter.broker.listener.name`) и для контроллеров (`controller.listener.names`).

## Подключение и его отказы

Пять попыток подключения к защищённому порту:
```python
probe(conf("admin", "admin-secret"), "admin, right password")
probe(conf("alice", "wrong"), "alice, wrong password")
probe({"bootstrap.servers": SECURE}, "no security settings")
probe({"bootstrap.servers": SECURE, "security.protocol": "SSL", "ssl.ca.location": CA}, "TLS without SASL")
```

```text
admin, right password        -> connected, topics visible: ['orders']
alice, wrong password        -> _TRANSPORT: sasl_ssl://localhost:9094/bootstrap: SASL authentication error: Authentication failed: Invalid username or password (after 302ms in state AUTH_REQ)
no security settings         -> _TRANSPORT: 1/1 brokers are down
TLS without SASL             -> _TRANSPORT: 1/1 brokers are down
```

- Верные учётные данные дают соединение.
- **Неверный пароль** клиент видит как `Authentication failed: Invalid username or password`; снаружи это общий код `_TRANSPORT`, поэтому причину ищут в тексте ошибки (`error_cb`).
- **Подключение без настроек безопасности** и **TLS без SASL** брокер просто закрывает: клиент видит лишь «все брокеры недоступны». Это самый частый симптом неверного протокола, и он ничего не говорит о причине: сверяйте `security.protocol` со слушателем.

## ACL: первые правила

Когда авторизатор включён, а правил нет, **запрещено всё** (кроме суперпользователей, `super.users`). Пользователь `alice` подключается, но тем не видит и писать не может:
```python
def produce_one(user, password, topic="orders", mechanism="PLAIN"):
    errors = []
    p = Producer(conf(user, password, mechanism))
    p.produce(topic, b"order-1", on_delivery=lambda err, msg: errors.append(str(err.name()) if err else "ok"))
    p.flush(8)
    return errors or ["timeout"]

print("alice sees:", [t for t in sorted(AdminClient(conf("alice", "alice-secret")).list_topics(timeout=6).topics)])
print("alice produces, no ACL:", produce_one("alice", "alice-secret"))
print(cli("kafka-acls.sh", "--add", "--allow-principal", "User:alice", "--producer", "--topic", "orders"))
print("alice produces, with ACL:", produce_one("alice", "alice-secret"))
```

```text
alice sees: []
alice produces, no ACL: ['TOPIC_AUTHORIZATION_FAILED']
Adding ACLs for resource `ResourcePattern(resourceType=TOPIC, name=orders, patternType=LITERAL)`:
 	(principal=User:alice, host=*, operation=CREATE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=WRITE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=DESCRIBE, permissionType=ALLOW)
alice produces, with ACL: ['ok']
```

- Тема `orders` для `alice` **невидима**: без права `Describe` метаданные её не показывают.
- Запись без ACL — `TOPIC_AUTHORIZATION_FAILED` в отчёте о доставке.
- Ключ `--producer` — сокращение: он выдал три права `Create`, `Write` и `Describe` на тему.
- Принципал записывается как `User:<имя>`; регистр типа важен.

## Чтение: тема и группа

Потребителю нужно право `Read` на тему **и** на группу:
```python
def consume_one(user, password, group):
    c = Consumer({**conf(user, password), "group.id": group, "auto.offset.reset": "earliest"})
    c.subscribe(["orders"])
    result = "nothing"
    for _ in range(10):
        m = c.poll(1.0)
        if m is None:
            continue
        result = m.error().name() if m.error() else "read " + m.value().decode()
        break
    c.close()
    return result

print("bob, no ACLs:", consume_one("bob", "bob-secret", "billing"))
print(cli("kafka-acls.sh", "--add", "--allow-principal", "User:bob", "--operation", "Read", "--topic", "orders"))
print("bob, Read on the topic only:", consume_one("bob", "bob-secret", "billing"))
print(cli("kafka-acls.sh", "--add", "--allow-principal", "User:bob", "--operation", "Read", "--group", "billing"))
print("bob, Read on topic and group:", consume_one("bob", "bob-secret", "billing"))
```

```text
bob, no ACLs: GROUP_AUTHORIZATION_FAILED
Adding ACLs for resource `ResourcePattern(resourceType=TOPIC, name=orders, patternType=LITERAL)`:
 	(principal=User:bob, host=*, operation=READ, permissionType=ALLOW)
bob, Read on the topic only: GROUP_AUTHORIZATION_FAILED
Adding ACLs for resource `ResourcePattern(resourceType=GROUP, name=billing, patternType=LITERAL)`:
 	(principal=User:bob, host=*, operation=READ, permissionType=ALLOW)
bob, Read on topic and group: read order-1
```

Без прав сначала отказывает группа (`GROUP_AUTHORIZATION_FAILED`); после права на тему ошибка та же, потому что группа всё ещё закрыта; только оба права дают чтение. Просмотр правил:
```python
print(cli("kafka-acls.sh", "--list"))
```

```text
Current ACLs for resource `ResourcePattern(resourceType=TOPIC, name=orders, patternType=LITERAL)`:
	(principal=User:bob, host=*, operation=READ, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=CREATE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=DESCRIBE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=WRITE, permissionType=ALLOW)

Current ACLs for resource `ResourcePattern(resourceType=GROUP, name=billing, patternType=LITERAL)`:
	(principal=User:bob, host=*, operation=READ, permissionType=ALLOW)
```

## Типичные ошибки новичков

- ❌ Выдать потребителю право только на тему → ✅ право на группу тоже (`GROUP_AUTHORIZATION_FAILED`).
- ❌ Ждать, что неавторизованный клиент увидит темы → ✅ без `Describe` темы не видны.
- ❌ Искать причину отказа в `_TRANSPORT` → ✅ читать текст ошибки и журнал брокера.
- ❌ Включить авторизатор и забыть суперпользователя для контроллера и брокера ([продвинутая теория](advanced.ru.md#подвохи-лабораторного-стенда)) → ✅ `super.users` и защищённые слушатели.
- ❌ Использовать PLAIN без TLS → ✅ `SASL_SSL`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — шаблоны, запреты, SCRAM, проверка сертификата, квоты
- Раньше: [01 · Основы Kafka](../01-kafka-basics/basics.ru.md)
- Следующий модуль: [Дорожная карта трека](../../overview.ru.md)
- Аналог в RabbitMQ: [Безопасность](../../../rabbitmq/modules/11-security/basics.ru.md)

## Источники

- [Apache Kafka: Listener configuration](https://kafka.apache.org/43/security/listener-configuration/)
- [Apache Kafka: Authorization and ACLs](https://kafka.apache.org/43/security/authorization-and-acls/)
- [Apache Kafka: Authentication using SASL](https://kafka.apache.org/43/security/authentication-using-sasl/)
