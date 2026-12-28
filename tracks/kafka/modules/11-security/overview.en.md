---
title: "Kafka security"
lang: en
track: kafka
kind: module
doc: overview
slug: 11-security
part: 3
levels: [1, 2, 3, 4]
tags: [kafka,security,tls,sasl,acl,authorization,quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Kafka security

🌐 [Русский](overview.ru.md) · **English**

> How to protect a cluster: encryption (TLS), verifying who connected (SASL), access rights (ACLs) and quotas on load.

## In short

By default a Kafka broker accepts any connection and any operation. Protection has three layers: **encryption** of traffic (TLS), **authentication** (SASL: PLAIN, SCRAM and others) and **authorization** (an authorizer and ACLs: who may do what with topics, groups and the cluster). **Quotas** separately limit the load a client can create. It is all set by the broker's listener settings and the `kafka-acls.sh` and `kafka-configs.sh` commands.

## Key ideas

- A **listener** combines an address and a security protocol: `PLAINTEXT`, `SSL`, `SASL_PLAINTEXT`, `SASL_SSL`; the broker and the controller have listeners of their own.
- **SASL/PLAIN sends the password in clear text**, so it is used only over TLS; SCRAM keeps password hashes in the cluster metadata.
- **With an authorizer on and no ACLs everything is forbidden** except for super users: a client gets `TOPIC_AUTHORIZATION_FAILED`.
- **A consumer needs rights on both the topic and the group**: reading a topic without a right on the group gives `GROUP_AUTHORIZATION_FAILED`.
- **A deny rule beats an allow rule**; a `prefixed` pattern grants rights on every topic with a prefix.
- **The client verifies the broker's certificate and host name** by default; verification must not be disabled in production, nor to "fix" a problem.
- **Quotas** (`producer_byte_rate` and others) slow a client down on the broker side: 10 MB at a 1 MB/s limit took 6–9 seconds.
- **A gotcha of the rig:** with an authorizer the controller on an unprotected listener needs the super user `User:ANONYMOUS`, and the broker needs a truststore when it uses TLS internally.

## Minimal example

```python
settings = {"bootstrap.servers": "localhost:9094", "security.protocol": "SASL_SSL", "ssl.ca.location": "ca.pem",
            "sasl.mechanism": "PLAIN", "sasl.username": "alice", "sasl.password": "alice-secret"}
```

Everything was run against a real Apache Kafka 4.3.1 in Docker (see the [basic theory](basics.en.md)).

## When to use and when not

| Need | Solution |
|---|---|
| Encrypt traffic | an `SSL` or `SASL_SSL` listener |
| Know who connected | SASL: SCRAM or PLAIN over TLS |
| Limit what clients can do | an authorizer and ACLs |
| Stop a client from flooding the cluster | quotas |
| A disposable local experiment | `PLAINTEXT` is acceptable, in production it is not |

- ❌ Do not leave `PLAINTEXT` and anonymous access in production.
- ❌ Do not use SASL/PLAIN without TLS.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | listeners, TLS, SASL, first ACLs |
| [2. Advanced theory](advanced.en.md) | patterns and denies, SCRAM, certificate verification, quotas |
| [3. Expert theory](expert.en.md) | reference of settings and ACL operations, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka 11-security level 5` |
| 6. Tests | not created yet — `/learn kafka 11-security level 6` |

## Related materials

- Prerequisites: [01 · Kafka basics](../01-kafka-basics/overview.en.md), [03 · Consumers and groups](../03-consumers-and-groups/overview.en.md)
- Before: [10 · Performance](../10-performance/overview.en.md)
- Next: [Track roadmap](../../overview.en.md)
- RabbitMQ analogue: [11 · Security](../../../rabbitmq/modules/11-security/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md) — cluster secrets and certificates
- [Module 14: Kafka on Kubernetes](../../modules/14-kubernetes/overview.en.md)
