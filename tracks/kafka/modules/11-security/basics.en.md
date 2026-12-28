---
title: "Security: basics"
lang: en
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

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [01 · Kafka basics](../01-kafka-basics/basics.en.md), [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md) · **Time:** ~2 h

## What this module is about

All previous experiments ran on a broker that anyone could connect to and do anything: read customers' orders, write fake ones, delete topics. That is unacceptable in production. Traffic must not be eavesdropped on, the broker must know who connected, and each client must be allowed only what it needs: the shipping service reads orders, the shop application writes them.

The module answers:

1. **Which three tasks does Kafka protection solve**, and which mechanism handles each?
2. **How do you configure a secured broker** (encryption and password login), and how does a client connect to it?
3. **How do you grant rights** (ACLs) for writing and reading, and why does a consumer need rights on the topic and on the group?

It builds on [topics and partitions](../01-kafka-basics/basics.en.md) and [consumer groups](../03-consumers-and-groups/basics.en.md): rights are granted on exactly those. After this module you can start a broker with `SASL_SSL`, connect clients to it and grant rights by the principle of least privilege.

## Three security questions

An analogy: entering an office building. First walls and doors, so conversations cannot be overheard from outside (encryption). Then a guard checks the pass (authentication: who has come). Then turnstiles let people onto the right floors only (authorization: what is allowed).

| Question | Mechanism | In this module |
|---|---|---|
| Can the traffic be eavesdropped on? | **encryption**: TLS | the `SASL_SSL` listener, the broker certificate |
| Who connected? | **authentication**: SASL (PLAIN, SCRAM, OAUTHBEARER, GSSAPI) | PLAIN; SCRAM is in the [advanced theory](advanced.en.md) |
| What may they do? | **authorization**: the authorizer and ACLs | `StandardAuthorizer`, `kafka-acls.sh` |

**TLS** is the protocol that encrypts the channel between client and broker; the broker proves its identity with a certificate. **SASL** is a framework for logging in with a name and password (or another method); `PLAIN` sends the password as is, so it is used only over TLS. An **ACL** (access control list) is a rule "who is allowed or denied what on which resource".

A listener in Kafka is an address and a security protocol together (`listener.security.protocol.map`):

| Protocol | Encryption | Login |
|---|---|---|
| `PLAINTEXT` | no | no |
| `SSL` | yes | no (optionally by client certificate) |
| `SASL_PLAINTEXT` | no | yes |
| `SASL_SSL` | yes | yes |

A broker can hold several listeners: for clients, for broker-to-broker traffic (`inter.broker.listener.name`) and for controllers (`controller.listener.names`).

```mermaid
flowchart LR
    C[Client] -->|1. TLS: broker certificate check| B[Broker, SASL_SSL listener]
    C -->|2. SASL: name and password| B
    B --> A{Authorizer:<br/>is there an ACL?}
    A -->|allowed| T[Topic, group]
    A -->|no rule| X[Denied: AUTHORIZATION_FAILED]
```

## Preparation

All passwords and certificates in this module are **for learning** (certificates are valid for 2 days); in production use your own certificate authority and a secrets manager. Docker, OpenSSL and `confluent-kafka` are needed. Work in a new folder `sec` with a folder `conf` inside. In Git Bash on Windows set `MSYS_NO_PATHCONV=1` before the `openssl` command, otherwise `-subj "/CN=…"` is turned into a path.

**Certificates.** A certificate authority (CA) and a broker certificate for `localhost`. Modern Python and OpenSSL check extensions: for the CA `basicConstraints` and `keyUsage`, for the server `subjectAltName`, `keyUsage`, `extendedKeyUsage`. Then everything is packed into a PKCS12 store for the broker:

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

This produces `ca.pem` (the CA certificate that clients will trust) and `server.p12` (the broker's key and certificate).

**Broker settings** — the file `conf/server.properties` (one node with broker and controller roles):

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

The main points of the file:

- The listener `SECURE` on port 9094 is `SASL_SSL`; the controller listener `CONTROLLER` (port 9093) is left open: in the learning setup it is internal.
- `user_admin=…`, `user_alice=…`, `user_bob=…` inside `PlainLoginModule` is the table of users and passwords for the `PLAIN` mechanism.
- `authorizer.class.name` enables rights checking; `allow.everyone.if.no.acl.found=false` means "no rule — denied".
- `super.users` are principals allowed everything without rules (the administrator and internal connections).
- The store `server.p12` is the broker's own certificate; `ca.pem` is whom the broker trusts.

**The administrator file for the tools**, `conf/admin.properties`:

```properties
security.protocol=SASL_SSL
sasl.mechanism=PLAIN
sasl.jaas.config=org.apache.kafka.common.security.plain.PlainLoginModule required username="admin" password="admin-secret";
ssl.truststore.type=PEM
ssl.truststore.location=/etc/kafka/secrets/ca.pem
```

**Start** — `compose.yaml` in the `sec` folder:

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

The broker is running, and the topic `orders` was created by the administrator. Helpers for Python — `secure_utils.py` in the `sec` folder:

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

- `cli` runs a Kafka tool inside the container as the administrator.
- `conf` builds client settings for the secured listener: protocol, certificate authority `ca.pem`, mechanism, name and password.
- `probe` opens a connection and prints the result: connected, or which error.

The scripts below run from the `sec` folder. On failures the librdkafka client prints service lines `%3|…|FAIL|…` to stderr; they are omitted in the outputs below.

## Connecting and how it fails

Four attempts to connect to the secured port.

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

- The correct credentials give a connection, and `admin` sees the topic `orders`.
- A **wrong password** is seen by the client as `Authentication failed: Invalid username or password`; from outside it is the generic code `_TRANSPORT`, so the cause is looked up in the error text (`error_cb`).
- A **connection without security settings** and **TLS without SASL** are simply closed by the broker: the client sees only "all brokers are down". This is the most common symptom of a wrong protocol and it says nothing about the cause: check `security.protocol` against the listener.

## ACLs: the first rules

When the authorizer is on and there are no rules, **everything is denied** (except super users, `super.users`). The user `alice` is the shop application that writes orders. She connects, but sees no topics and cannot write until a right is granted.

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

- The topic `orders` is **invisible** to `alice`: without the `Describe` right the metadata does not show it (`alice sees: []`).
- A write without an ACL is `TOPIC_AUTHORIZATION_FAILED` in the delivery report.
- The `--producer` key is a shortcut: it granted three rights, `Create`, `Write` and `Describe`, on the topic.
- A principal is written as `User:<name>`; the case of the type matters.
- A rule consists of a principal, a resource (the topic `orders`), an operation and a permission (`ALLOW`), and `host=*` means from any address.

## Reading: topic and group

The shipping service, the user `bob`, reads orders with the group `billing`. A consumer needs the `Read` right on the topic **and** on the group ([module 03](../03-consumers-and-groups/basics.en.md): group positions are stored in Kafka, and using a group also needs a right).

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

Without rights the group is rejected first (`GROUP_AUTHORIZATION_FAILED`: a consumer addresses the group first). After the topic right the error is the same: the group is still closed. Only both rights allow reading (`read order-1`). The last output (`--list`) shows the result: `bob` has `Read` on the topic and on the group, `alice` has the producer rights. The rights are strictly minimal: `bob` cannot write, `alice` cannot read.

## When to use

| Situation | What to enable |
|---|---|
| A learning setup on one computer | `PLAINTEXT` is acceptable |
| The cluster is reachable over the company network | `SASL_SSL`, ACLs with minimal rights |
| Access from the internet, foreign clients | `SASL_SSL`, certificates from a real authority, network restrictions |
| Encryption only, clients need not be checked | `SSL` (plus network isolation) — a rare case |
| Single sign-on across the organization is required | OAUTHBEARER or GSSAPI (Kerberos) instead of passwords, see the [advanced theory](advanced.en.md) |

| Criterion | Kafka ACLs | [RabbitMQ](../../../rabbitmq/modules/11-security/basics.en.md) | Network isolation without authentication |
|---|---|---|---|
| Unit of rights | topic, group, transaction, cluster | virtual host, queue, exchange (regular expressions) | the whole network |
| Deny by default | yes, with the authorizer on | yes, rights on a virtual host | no |
| Distinguishes clients | yes, by principal | yes, by user | no |

## Try it yourself

<details>
<summary>1. Remove <code>bob</code>'s <code>Read</code> right on the group <code>billing</code> (the command <code>kafka-acls.sh --remove … --force</code>) and run the read again. What happens?</summary>

`GROUP_AUTHORIZATION_FAILED` again: the topic right remained, but the group is closed. Rules take effect at once, no broker restart is needed.

</details>

<details>
<summary>2. Connect over <code>SASL_SSL</code> without <code>ssl.ca.location</code>. What does <code>probe</code> show?</summary>

A certificate verification error: `SSL handshake failed: … certificate verify failed: broker certificate could not be verified`. The client does not know which certificate authority to trust; the broker's certificate was issued by the learning CA, which is not among the system ones.

</details>

<details>
<summary>3. Why did <code>alice</code> get <code>TOPIC_AUTHORIZATION_FAILED</code> on write instead of a failure on connect?</summary>

Authentication (the password is right) and authorization (rights on the topic) are different checks. The connection succeeded, and the refusal came when the topic was addressed: rights are checked on every operation.

</details>

## Common beginner mistakes

- ❌ Granting a consumer a right on the topic only → ✅ a right on the group too (`GROUP_AUTHORIZATION_FAILED`).
- ❌ Expecting an unauthorized client to see topics → ✅ without `Describe` topics are invisible.
- ❌ Looking for the cause of a failure in `_TRANSPORT` → ✅ read the error text and the broker log.
- ❌ Enabling the authorizer and forgetting a super user for the controller and the broker ([advanced theory](advanced.en.md#gotchas-of-the-lab-rig)) → ✅ `super.users` and secured listeners.
- ❌ Using PLAIN without TLS → ✅ `SASL_SSL`: the password goes over the network in clear text.
- ❌ Granting rights to `User:*` or to everyone "to make it work" → ✅ minimal rights to separate principals.

## Summary

- Kafka protection solves three tasks: encryption (TLS), authentication (SASL), authorization (ACLs).
- The listener defines the protocol: `SASL_SSL` gives both encryption and password login.
- A wrong protocol looks like "brokers are down", a wrong password like `Authentication failed` inside the generic `_TRANSPORT`.
- With the authorizer on and no rules everything is denied except super users; a topic without `Describe` is invisible.
- A producer needs rights on the topic (`--producer`), a consumer needs `Read` on the topic **and** on the group.
- Rules take effect immediately and are granted minimally.

**Next:** encryption, login and rights are configured. Nontrivial cases — deny rules, name patterns, SCRAM, client certificate checks and quotas — are covered in the [advanced theory](advanced.en.md). The next question for the track: how to not just store records but compute over them in real time — [module 12 · Stream processing](../12-stream-processing/overview.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — patterns, deny rules, SCRAM, certificate checks, quotas
- Earlier: [01 · Kafka basics](../01-kafka-basics/basics.en.md), [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md)
- Next module: [12 · Stream processing](../12-stream-processing/overview.en.md)
- Analog in RabbitMQ: [Security](../../../rabbitmq/modules/11-security/basics.en.md)

## Sources

- [Apache Kafka: Listener configuration](https://kafka.apache.org/43/security/listener-configuration/)
- [Apache Kafka: Authorization and ACLs](https://kafka.apache.org/43/security/authorization-and-acls/)
- [Apache Kafka: Authentication using SASL](https://kafka.apache.org/43/security/authentication-using-sasl/)
