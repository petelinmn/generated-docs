---
title: "Безопасность: основы"
lang: ru
track: kafka
kind: module
doc: basics
slug: 11-security
part: 2
tags: [kafka, security, tls, sasl, acl, authorization, quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0); OpenSSL 3.2"
status: draft
updated: 2026-12-28
---

# Безопасность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [01 · Основы Kafka](../01-kafka-basics/basics.ru.md), [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Все прошлые опыты шли на брокере, к которому мог подключиться кто угодно и делать что угодно: читать заказы покупателей, писать поддельные, удалять темы. В рабочей системе так нельзя. Нужно, чтобы трафик нельзя было подслушать, чтобы брокер знал, кто подключился, и чтобы каждому разрешалось только нужное: службе доставки — читать заказы, приложению магазина — писать их.

Модуль отвечает на вопросы:

1. **Какие три задачи решает защита Kafka** и какой механизм отвечает за каждую?
2. **Как настроить защищённый брокер** (шифрование и вход по паролю) и как клиент к нему подключается?
3. **Как выдавать права** (ACL) на запись и чтение и почему потребителю нужно право на тему и на группу?

Опираться придётся на [темы и партиции](../01-kafka-basics/basics.ru.md) и [группы потребителей](../03-consumers-and-groups/basics.ru.md): права выдаются именно на них. После модуля вы поднимете брокер с `SASL_SSL`, подключите к нему клиентов и выдадите права по принципу минимальных привилегий.

## Три вопроса безопасности

Аналогия — вход в офисное здание. Сначала стены и двери, чтобы разговоры не слышали снаружи (шифрование). Затем охрана проверяет пропуск (аутентификация: кто пришёл). Затем турникеты пускают только на нужные этажи (авторизация: что можно).

| Вопрос | Механизм | В этом модуле |
|---|---|---|
| Можно ли подслушать трафик? | **шифрование**: TLS | слушатель `SASL_SSL`, сертификат брокера |
| Кто подключился? | **аутентификация**: SASL (PLAIN, SCRAM, OAUTHBEARER, GSSAPI) | PLAIN; SCRAM — в [продвинутой теории](advanced.ru.md) |
| Что ему можно? | **авторизация**: авторизатор и ACL | `StandardAuthorizer`, `kafka-acls.sh` |

**TLS** — протокол шифрования канала между клиентом и брокером; брокер доказывает свою подлинность сертификатом. **SASL** — рамка для входа по имени и паролю (или другому способу); `PLAIN` передаёт пароль как есть, поэтому используется только поверх TLS. **ACL** (access control list, список контроля доступа) — правило «кому, что и над чем разрешено или запрещено».

Слушатель в Kafka — адрес и протокол безопасности вместе (`listener.security.protocol.map`):

| Протокол | Шифрование | Вход |
|---|---|---|
| `PLAINTEXT` | нет | нет |
| `SSL` | да | нет (по желанию — по сертификату клиента) |
| `SASL_PLAINTEXT` | нет | да |
| `SASL_SSL` | да | да |

Брокер может держать несколько слушателей: для клиентов, для связи брокеров (`inter.broker.listener.name`) и для контроллеров (`controller.listener.names`).

```mermaid
flowchart LR
    C[Клиент] -->|1. TLS: проверка сертификата брокера| B[Брокер, слушатель SASL_SSL]
    C -->|2. SASL: имя и пароль| B
    B --> A{Авторизатор:<br/>есть ли ACL?}
    A -->|разрешено| T[Тема, группа]
    A -->|нет правила| X[Отказ: AUTHORIZATION_FAILED]
```

## Подготовка

Все пароли и сертификаты в модуле **учебные** (сертификаты действуют 2 дня); в рабочей системе используют свой центр сертификации и менеджер секретов. Нужны Docker, OpenSSL и `confluent-kafka`. Работайте в новой папке `sec`, внутри неё папка `conf`. Для Git Bash на Windows перед командой `openssl` задайте `MSYS_NO_PATHCONV=1`, иначе `-subj "/CN=…"` превратится в путь.

**Сертификаты.** Центр сертификации (CA) и сертификат брокера для `localhost`. Современный Python и OpenSSL проверяют расширения: у CA — `basicConstraints` и `keyUsage`, у сервера — `subjectAltName`, `keyUsage`, `extendedKeyUsage`. Затем всё упаковывается в хранилище PKCS12 для брокера:

```bash
cd sec/conf
openssl req -x509 -newkey rsa:2048 -nodes -keyout ca.key -out ca.pem -days 2 \
  -subj "/CN=TestCA" -addext "basicConstraints=critical,CA:TRUE" \
  -addext "keyUsage=critical,keyCertSign,cRLSign" -addext "subjectKeyIdentifier=hash"
openssl req -newkey rsa:2048 -nodes -keyout server.key -out server.csr -subj "/CN=localhost"
printf "subjectAltName=DNS:localhost,IP:127.0.0.1\nkeyUsage=critical,digitalSignature,keyEncipherment\nextendedKeyUsage=serverAuth\nauthorityKeyIdentifier=keyid\nsubjectKeyIdentifier=hash\n" > ext.cnf
openssl x509 -req -in server.csr -CA ca.pem -CAkey ca.key -CAcreateserial -out server.pem -days 2 -extfile ext.cnf
openssl pkcs12 -export -in server.pem -inkey server.key -certfile ca.pem -out server.p12 -name server -passout pass:changeit
```

Получились `ca.pem` (сертификат центра, его будут доверять клиенты) и `server.p12` (ключ и сертификат брокера).

**Настройки брокера** — файл `conf/server.properties` (один узел с ролями брокера и контроллера):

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

Главное в файле:

- Слушатель `SECURE` на порту 9094 — `SASL_SSL`; слушатель контроллера `CONTROLLER` (порт 9093) оставлен открытым: в учебном стенде он внутренний.
- `user_admin=…`, `user_alice=…`, `user_bob=…` внутри `PlainLoginModule` — таблица пользователей и паролей механизма `PLAIN`.
- `authorizer.class.name` включает проверку прав; `allow.everyone.if.no.acl.found=false` означает «нет правила — запрещено».
- `super.users` — принципалы, которым разрешено всё без правил (администратор и внутренние соединения).
- Хранилище `server.p12` — собственный сертификат брокера; `ca.pem` — кому доверяет брокер.

**Файл администратора для утилит** `conf/admin.properties`:

```properties
security.protocol=SASL_SSL
sasl.mechanism=PLAIN
sasl.jaas.config=org.apache.kafka.common.security.plain.PlainLoginModule required username="admin" password="admin-secret";
ssl.truststore.type=PEM
ssl.truststore.location=/etc/kafka/secrets/ca.pem
```

**Запуск** — `compose.yaml` в папке `sec`:

```yaml
services:
  kafkas:
    image: apache/kafka:4.3.1
    container_name: kafkas
    ports: ["9094:9094"]
    environment:
      CLUSTER_ID: 5L6g3nShT-eMCtK--X86sw
    volumes:
      - ./conf/server.properties:/mnt/shared/config/server.properties:ro
      - ./conf/server.p12:/etc/kafka/secrets/server.p12:ro
      - ./conf/ca.pem:/etc/kafka/secrets/ca.pem:ro
      - ./conf/admin.properties:/etc/kafka/secrets/admin.properties:ro
```

```bash
docker compose up -d
MSYS_NO_PATHCONV=1 docker exec kafkas /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9094 \
  --command-config /etc/kafka/secrets/admin.properties --create --topic orders --partitions 1
```

```text
Created topic orders.
```

Брокер работает, тема `orders` создана администратором. Помощники для Python — `secure_utils.py` в папке `sec`:

```python
import os
import subprocess

from confluent_kafka import KafkaException
from confluent_kafka.admin import AdminClient

SECURE = "localhost:9094"  # the SASL_SSL listener of the container "kafkas"
CA = "conf/ca.pem"         # the certificate authority that signed the broker certificate


def cli(tool, *args):
    """Run a Kafka CLI tool inside the container as the super user `admin`."""
    command = ["docker", "exec", "kafkas", f"/opt/kafka/bin/{tool}", "--bootstrap-server", "localhost:9094",
               "--command-config", "/etc/kafka/secrets/admin.properties", *args]
    # MSYS_NO_PATHCONV keeps Git Bash on Windows from rewriting the /opt/... path
    result = subprocess.run(command, capture_output=True, text=True, env={**os.environ, "MSYS_NO_PATHCONV": "1"})
    return (result.stdout + result.stderr).strip()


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
        print(f"{label:<26} -> connected, topics visible: {topics}")
    except KafkaException as e:
        code = e.args[0].name()
        admin.poll(1.0)  # error_cb is served from poll
        print(f"{label:<26} -> {code}: {(errors or ['(no detail)'])[0][:150]}")
```

- `cli` запускает утилиту Kafka внутри контейнера от имени администратора.
- `conf` собирает настройки клиента для защищённого слушателя: протокол, центр сертификации `ca.pem`, механизм, имя и пароль.
- `probe` открывает подключение и печатает результат: подключилось или какая ошибка.

Скрипты ниже запускаются из папки `sec`. Клиент librdkafka при отказах печатает в stderr служебные строки `%3|…|FAIL|…`; в выводах ниже они опущены.

## Подключение и его отказы

Четыре попытки подключиться к защищённому порту.

`connect.py`:

```python
from secure_utils import CA, SECURE, conf, probe

probe(conf("admin", "admin-secret"), "admin, right password")
probe(conf("alice", "wrong"), "alice, wrong password")
probe({"bootstrap.servers": SECURE}, "no security settings")
probe({"bootstrap.servers": SECURE, "security.protocol": "SSL", "ssl.ca.location": CA}, "TLS without SASL")
```

```text
admin, right password      -> connected, topics visible: ['orders']
alice, wrong password      -> _TRANSPORT: sasl_ssl://localhost:9094/bootstrap: SASL authentication error: Authentication failed: Invalid username or password (after 308ms in state AUTH_REQ)
no security settings       -> _TRANSPORT: 1/1 brokers are down
TLS without SASL           -> _TRANSPORT: 1/1 brokers are down
```

- Верные учётные данные дают соединение, `admin` видит тему `orders`.
- **Неверный пароль** клиент видит как `Authentication failed: Invalid username or password`; снаружи это общий код `_TRANSPORT`, поэтому причину ищут в тексте ошибки (`error_cb`).
- **Подключение без настроек безопасности** и **TLS без SASL** брокер просто закрывает: клиент видит лишь «все брокеры недоступны». Это самый частый симптом неверного протокола, и он ничего не говорит о причине: сверяйте `security.protocol` со слушателем.

## ACL: первые правила

Когда авторизатор включён, а правил нет, **запрещено всё** (кроме суперпользователей `super.users`). Пользователь `alice` — приложение магазина, которое пишет заказы. Она подключается, но тем не видит и писать не может, пока не выдано право.

`acl_write.py`:

```python
from confluent_kafka import Producer
from confluent_kafka.admin import AdminClient

from secure_utils import cli, conf


def produce_one(user, password, topic="orders", mechanism="PLAIN"):
    results = []
    producer = Producer(conf(user, password, mechanism))
    producer.produce(topic, b"order-1", on_delivery=lambda err, msg: results.append(err.name() if err else "ok"))
    producer.flush(8)
    return results or ["timeout"]


print("alice sees:", sorted(AdminClient(conf("alice", "alice-secret")).list_topics(timeout=6).topics))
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

- Тема `orders` для `alice` **невидима**: без права `Describe` метаданные её не показывают (`alice sees: []`).
- Запись без ACL — `TOPIC_AUTHORIZATION_FAILED` в отчёте о доставке.
- Ключ `--producer` — сокращение: он выдал три права `Create`, `Write` и `Describe` на тему.
- Принципал записывается как `User:<имя>`; регистр типа важен.
- Правило состоит из принципала, ресурса (тема `orders`), операции и разрешения (`ALLOW`), а `host=*` — с любого адреса.

## Чтение: тема и группа

Служба доставки, пользователь `bob`, читает заказы группой `billing`. Потребителю нужно право `Read` на тему **и** на группу ([модуль 03](../03-consumers-and-groups/basics.ru.md): позиции группы хранятся в Kafka, и обращаться к группе тоже нужно право).

`acl_read.py`:

```python
from confluent_kafka import Consumer

from secure_utils import cli, conf


def consume_one(user, password, group):
    consumer = Consumer({**conf(user, password), "group.id": group, "auto.offset.reset": "earliest"})
    consumer.subscribe(["orders"])
    result = "nothing"
    for _ in range(10):
        msg = consumer.poll(1.0)
        if msg is None:
            continue
        result = msg.error().name() if msg.error() else "read " + msg.value().decode()
        break
    consumer.close()
    return result


print("bob, no ACLs:", consume_one("bob", "bob-secret", "billing"))
print(cli("kafka-acls.sh", "--add", "--allow-principal", "User:bob", "--operation", "Read", "--topic", "orders"))
print("bob, Read on the topic only:", consume_one("bob", "bob-secret", "billing"))
print(cli("kafka-acls.sh", "--add", "--allow-principal", "User:bob", "--operation", "Read", "--group", "billing"))
print("bob, Read on topic and group:", consume_one("bob", "bob-secret", "billing"))
print(cli("kafka-acls.sh", "--list"))
```

```text
bob, no ACLs: GROUP_AUTHORIZATION_FAILED
Adding ACLs for resource `ResourcePattern(resourceType=TOPIC, name=orders, patternType=LITERAL)`: 
 	(principal=User:bob, host=*, operation=READ, permissionType=ALLOW)
bob, Read on the topic only: GROUP_AUTHORIZATION_FAILED
Adding ACLs for resource `ResourcePattern(resourceType=GROUP, name=billing, patternType=LITERAL)`: 
 	(principal=User:bob, host=*, operation=READ, permissionType=ALLOW)
bob, Read on topic and group: read order-1
Current ACLs for resource `ResourcePattern(resourceType=TOPIC, name=orders, patternType=LITERAL)`:
	(principal=User:bob, host=*, operation=READ, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=CREATE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=DESCRIBE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=WRITE, permissionType=ALLOW)

Current ACLs for resource `ResourcePattern(resourceType=GROUP, name=billing, patternType=LITERAL)`:
	(principal=User:bob, host=*, operation=READ, permissionType=ALLOW)
```

Без прав первой отказывает группа (`GROUP_AUTHORIZATION_FAILED`: потребитель сначала обращается к группе). После права на тему ошибка прежняя: группа всё ещё закрыта. Только оба права дают чтение (`read order-1`). Последний вывод (`--list`) показывает итог: у `bob` `Read` на тему и на группу, у `alice` — права производителя. Права строго минимальны: `bob` не может писать, `alice` не может читать.

## Когда использовать

| Ситуация | Что включать |
|---|---|
| Учебный стенд на одном компьютере | можно `PLAINTEXT` |
| Кластер доступен по сети внутри компании | `SASL_SSL`, ACL с минимальными правами |
| Доступ из интернета, чужие клиенты | `SASL_SSL`, сертификаты от настоящего центра, ограничение по сетям |
| Только шифрование, клиентов проверять не надо | `SSL` (плюс сетевая изоляция) — редкий случай |
| Требуется единый вход в организации | OAUTHBEARER или GSSAPI (Kerberos) вместо паролей, см. [продвинутую теорию](advanced.ru.md) |

| Критерий | ACL Kafka | [RabbitMQ](../../../rabbitmq/modules/11-security/basics.ru.md) | Сетевая изоляция без аутентификации |
|---|---|---|---|
| Единица прав | тема, группа, транзакция, кластер | виртуальный хост, очередь, обмен (регулярные выражения) | сеть целиком |
| Запрет по умолчанию | да, при включённом авторизаторе | да, права на виртуальный хост | нет |
| Различает клиентов | да, по принципалу | да, по пользователю | нет |

## Попробуйте сами

<details>
<summary>1. Снимите у <code>bob</code> право <code>Read</code> на группу <code>billing</code> (команда <code>kafka-acls.sh --remove … --force</code>) и запустите чтение снова. Что будет?</summary>

Снова `GROUP_AUTHORIZATION_FAILED`: право на тему осталось, но группа закрыта. Правила действуют сразу, перезапуск брокера не нужен.

</details>

<details>
<summary>2. Подключитесь по <code>SASL_SSL</code> без <code>ssl.ca.location</code>. Что покажет <code>probe</code>?</summary>

Ошибку проверки сертификата: `SSL handshake failed: … certificate verify failed: broker certificate could not be verified`. Клиент не знает, какому центру сертификации доверять; сертификат брокера выпущен учебным CA, которого нет в системных.

</details>

<details>
<summary>3. Почему <code>alice</code> получила <code>TOPIC_AUTHORIZATION_FAILED</code> при записи, а не отказ при подключении?</summary>

Аутентификация (пароль верный) и авторизация (права на тему) — разные проверки. Подключение прошло, отказ возник при обращении к теме: права проверяются на каждую операцию.

</details>

## Типичные ошибки новичков

- ❌ Выдать потребителю право только на тему → ✅ право на группу тоже (`GROUP_AUTHORIZATION_FAILED`).
- ❌ Ждать, что неавторизованный клиент увидит темы → ✅ без `Describe` темы не видны.
- ❌ Искать причину отказа в `_TRANSPORT` → ✅ читать текст ошибки и журнал брокера.
- ❌ Включить авторизатор и забыть суперпользователя для контроллера и брокера ([продвинутая теория](advanced.ru.md#подвохи-лабораторного-стенда)) → ✅ `super.users` и защищённые слушатели.
- ❌ Использовать PLAIN без TLS → ✅ `SASL_SSL`: пароль идёт по сети открытым текстом.
- ❌ Выдавать права на `User:*` или всем сразу «чтобы заработало» → ✅ минимальные права отдельным принципалам.

## Итоги

- Защита Kafka решает три задачи: шифрование (TLS), аутентификация (SASL), авторизация (ACL).
- Слушатель определяет протокол: `SASL_SSL` даёт и шифрование, и вход по паролю.
- Неверный протокол выглядит как «брокеры недоступны», неверный пароль — как `Authentication failed` внутри общего `_TRANSPORT`.
- При включённом авторизаторе без правил запрещено всё, кроме суперпользователей; тема без права `Describe` невидима.
- Производителю нужны права на тему (`--producer`), потребителю — `Read` на тему **и** на группу.
- Правила действуют сразу и выдаются минимальными.

**Дальше:** шифрование, вход и права настроены. Нетривиальные случаи — запрещающие правила, шаблоны имён, SCRAM, проверка сертификата клиента и квоты — разобраны в [продвинутой теории](advanced.ru.md). Следующий вопрос трека: как не просто хранить записи, а считать по ним в реальном времени — [модуль 12 · Потоковая обработка](../12-stream-processing/overview.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — шаблоны, запреты, SCRAM, проверка сертификата, квоты
- Раньше: [01 · Основы Kafka](../01-kafka-basics/basics.ru.md), [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md)
- Следующий модуль: [12 · Потоковая обработка](../12-stream-processing/overview.ru.md)
- Аналог в RabbitMQ: [Безопасность](../../../rabbitmq/modules/11-security/basics.ru.md)

## Источники

- [Apache Kafka: Listener configuration](https://kafka.apache.org/43/security/listener-configuration/)
- [Apache Kafka: Authorization and ACLs](https://kafka.apache.org/43/security/authorization-and-acls/)
- [Apache Kafka: Authentication using SASL](https://kafka.apache.org/43/security/authentication-using-sasl/)
