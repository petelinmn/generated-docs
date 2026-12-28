---
title: "Security: advanced"
lang: en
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

# Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md) (the same rig). The code was run on Apache Kafka 4.3.1 with `confluent-kafka` 2.16.2.

## Deny rules and patterns

**A deny beats an allow.** Let us add a `Read` deny on `orders` for `bob` while the allow exists:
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

The deny won although the allow remained. A deny is handy for excluding one user from a broad allow.

**The `prefixed` pattern** grants rights on every topic with a common prefix:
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

The topic `events-clicks` matched the prefix `events-`, the topic `payments` did not. The pattern types are `literal` (the default, an exact name) and `prefixed`; for listing and removal there are also `any` and `match` (documentation). Rights can be limited by host (`--allow-host`, IP addresses only).

## SCRAM

SCRAM-SHA-256 stores not the password but values derived from it in the cluster metadata, and accounts are created with a command and no broker restart (the mechanism has to be enabled in `sasl.enabled.mechanisms`):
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

`carol` exists only in SCRAM: with the PLAIN mechanism (where users are defined in the broker's JAAS configuration) login is impossible. The default iteration count is 4096 (documentation). SCRAM accounts for the brokers' own traffic must exist before the brokers start (they can be set while formatting the storage with `kafka-storage.sh format --add-scram`).

## Certificate verification

A client checks two properties of the broker certificate: that it was issued by a trusted authority and that the **host name** matches the address (host name verification is on by default, documentation):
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

The wrong certificate authority and an address that is not in the certificate (`127.0.0.2` is outside `subjectAltName`) give `certificate verify failed`. Switching verification off (`enable.ssl.certificate.verification=False`) "fixes" the connection but removes protection against a rogue broker: encryption without verification does not protect against a man in the middle. Use it for a one-off diagnosis only.

## Quotas

A quota limits a client's load on the broker side. The write limit for the user `alice` is 1 MB/s (`producer_byte_rate`):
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

Without a quota 10 MB went in 0.1 s; with a quota of 1 MB/s the first 3 MB passed without delay and 10 MB took 6–9 seconds (≈1–1.7 MB/s): the broker delays replies and the client honestly waits. Quotas are set per user, per client id or per pair (`--entity-type users` and `--entity-type clients`); by default there is no limit (documentation). Other kinds of quotas are `consumer_byte_rate` and `request_percentage`.

## Gotchas of the lab rig

Two failures while building the secured broker explain how listeners work:

1. **An unprotected controller and an authorizer.** With `authorizer.class.name` the controller, connecting to itself through the `CONTROLLER` listener with the `PLAINTEXT` protocol, got `ClusterAuthorizationException` and `CLUSTER_AUTHORIZATION_FAILED`: its principal is `User:ANONYMOUS` and has no rights. The rig worked around it with the super user `User:ANONYMOUS` — **for a teaching experiment only**; in production the controller listener is protected and its principal is given rights.
2. **Internal TLS and a truststore.** The broker connects to itself through the `SECURE` listener as a client, so it needs `ssl.truststore.*` with the certificate authority; without it startup failed with `PKIX path building failed`.

## Best practices

- Encryption (`SASL_SSL` or `SSL`) on every listener, including controllers and inter-broker traffic.
- SCRAM or OAUTHBEARER instead of PLAIN; PLAIN only over TLS, and better avoided.
- The authorizer on, `allow.everyone.if.no.acl.found=false`, as few super users as possible.
- Grant rights with the `--producer` and `--consumer` shortcuts and `prefixed` patterns for families of topics.
- Certificate and host name verification on for every client.
- Quotas for clients that could flood the cluster.
- Passwords and keys live in a secret manager, not in a repository or an image.

## Common mistakes

- ❌ Disabling certificate verification in the client → ✅ plug in your own certificate authority.
- ❌ Leaving `allow.everyone.if.no.acl.found=true` → ✅ forbid everything that is not allowed.
- ❌ Granting `All` on everything → ✅ minimal operations and resources.
- ❌ Granting rights on a topic but not on the consumer's group → ✅ `--consumer --group`.
- ❌ Keeping a SCRAM or PLAIN password in code → ✅ secrets outside the repository.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [10 · Performance](../10-performance/expert.en.md) — TLS and zero-copy
- Next module: [Track roadmap](../../overview.en.md)

## Sources

- [Apache Kafka: Authorization and ACLs](https://kafka.apache.org/43/security/authorization-and-acls/)
- [Apache Kafka: Authentication using SASL](https://kafka.apache.org/43/security/authentication-using-sasl/)
- [Apache Kafka: Encryption and authentication using SSL](https://kafka.apache.org/43/security/encryption-and-authentication-using-ssl/)
- [Apache Kafka: Basic Kafka operations (quotas)](https://kafka.apache.org/43/operations/basic-kafka-operations/)
