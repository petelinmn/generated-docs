---
title: "Security: basics"
lang: en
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

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Kafka basics](../01-kafka-basics/basics.en.md) · **Time:** ~1.5 h

## How the code was verified

A secured Apache Kafka 4.3.1 broker in Docker (container `kafkas`, port 9094) and `confluent-kafka` 2.16.2; the outputs are copied from the runs. **All passwords and certificates are for teaching** (certificates valid for 2 days); in production use your own certificate authority and a secret manager. First the certificates: a certificate authority (CA) and a broker certificate for `localhost` (the `openssl` commands are the same as in the [RabbitMQ security module](../../../rabbitmq/modules/11-security/advanced.en.md#teaching-certificates)), then a PKCS12 store for the broker:
```bash
openssl pkcs12 -export -in server.pem -inkey server.key -certfile ca.pem -out server.p12 -name server -passout pass:changeit
```

The broker configuration `server.properties` (one node with the broker and controller roles):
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

The administrator settings file for the tools (`admin.properties`) and the container start (files are copied with `docker cp`):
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

The common Python setup: `cli` runs a Kafka tool as the administrator, `conf` builds client settings for the secured listener, `probe` opens a connection and prints the result:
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

> On Windows in Git Bash set `MSYS_NO_PATHCONV=1` before `docker exec … /opt/kafka/…` commands.

## Three security questions

| Question | Mechanism | In this module |
|---|---|---|
| Can the traffic be eavesdropped? | **encryption**: TLS | an `SASL_SSL` listener, the broker certificate |
| Who connected? | **authentication**: SASL (PLAIN, SCRAM, OAUTHBEARER, GSSAPI) | PLAIN and SCRAM-SHA-256 |
| What may they do? | **authorization**: an authorizer and ACLs | `StandardAuthorizer`, `kafka-acls.sh` |

A listener in Kafka is an address and a security protocol together (`listener.security.protocol.map`): `PLAINTEXT` (nothing), `SSL` (encryption), `SASL_PLAINTEXT` (login without encryption) and `SASL_SSL` (login and encryption). A broker can hold several listeners: for clients, for inter-broker traffic (`inter.broker.listener.name`) and for controllers (`controller.listener.names`).

## Connecting and how it fails

Several connection attempts to the secured port:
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

- Right credentials give a connection.
- A **wrong password** is seen by the client as `Authentication failed: Invalid username or password`; from outside it is the generic code `_TRANSPORT`, so the cause is looked up in the error text (`error_cb`).
- A **connection without security settings** and **TLS without SASL** are simply closed by the broker: the client sees only "all brokers are down". This is the most common symptom of a wrong protocol, and it says nothing about the cause: compare `security.protocol` with the listener.

## ACLs: the first rules

With an authorizer on and no rules **everything is forbidden** (except for super users, `super.users`). The user `alice` connects but sees no topics and cannot write:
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

- The topic `orders` is **invisible** to `alice`: without the `Describe` right the metadata does not show it.
- Writing without an ACL gives `TOPIC_AUTHORIZATION_FAILED` in the delivery report.
- The `--producer` flag is a shortcut: it granted three rights, `Create`, `Write` and `Describe`, on the topic.
- A principal is written as `User:<name>`; the case of the type matters.

## Reading: topic and group

A consumer needs the `Read` right on the topic **and** on the group:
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

Without rights the group is refused first (`GROUP_AUTHORIZATION_FAILED`); after the topic right the error is the same because the group is still closed; only both rights allow reading. Listing the rules:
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

## Common beginner mistakes

- ❌ Granting a consumer a right on the topic only → ✅ on the group too (`GROUP_AUTHORIZATION_FAILED`).
- ❌ Expecting an unauthorized client to see topics → ✅ without `Describe` topics are invisible.
- ❌ Looking for the cause of a refusal in `_TRANSPORT` → ✅ read the error text and the broker log.
- ❌ Switching on an authorizer and forgetting a super user for the controller and the broker ([advanced theory](advanced.en.md#gotchas-of-the-lab-rig)) → ✅ `super.users` and protected listeners.
- ❌ Using PLAIN without TLS → ✅ `SASL_SSL`.

## Related materials

- Next: [advanced theory](advanced.en.md) — patterns, denies, SCRAM, certificate verification, quotas
- Before: [01 · Kafka basics](../01-kafka-basics/basics.en.md)
- Next module: [Track roadmap](../../overview.en.md)
- RabbitMQ analogue: [Security](../../../rabbitmq/modules/11-security/basics.en.md)

## Sources

- [Apache Kafka: Listener configuration](https://kafka.apache.org/43/security/listener-configuration/)
- [Apache Kafka: Authorization and ACLs](https://kafka.apache.org/43/security/authorization-and-acls/)
- [Apache Kafka: Authentication using SASL](https://kafka.apache.org/43/security/authentication-using-sasl/)
