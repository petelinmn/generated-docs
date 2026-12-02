---
title: "Security: expert"
lang: en
track: kafka
kind: module
doc: expert
slug: 11-security
part: 3
tags: [kafka,security,tls,sasl,acl,authorization,quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. "Verified" means observed on a single Apache Kafka 4.3.1 broker; the rest comes from the Kafka 4.3 documentation.

## Reference

### Listeners

| Setting | Meaning |
|---|---|
| `listeners` | `NAME://host:port`, for example `SECURE://:9094` |
| `advertised.listeners` | the address the broker tells clients (verified: `SECURE://localhost:9094`) |
| `listener.security.protocol.map` | each listener's security protocol: `PLAINTEXT`, `SSL`, `SASL_PLAINTEXT`, `SASL_SSL` |
| `inter.broker.listener.name` | the listener for inter-broker traffic; without it `security.inter.broker.protocol` is used (default `PLAINTEXT`) |
| `controller.listener.names` | the controller listeners; they must differ from the inter-broker listener |

In KRaft controller security is set by the same `listener.security.protocol.map` (the documentation's examples use `SASL_SSL` on `CONTROLLER`). The rig leaves the controller on `PLAINTEXT` and inside the container.

### TLS

| Setting | Meaning |
|---|---|
| `ssl.keystore.type`, `.location`, `.password`, `ssl.key.password` | the store of the broker's key and certificate (PKCS12 is the default format since Java 9; verified) |
| `ssl.truststore.type`, `.location` | the store of trusted authorities (`PEM` verified); needed by clients and by the broker for internal TLS |
| `ssl.client.auth` | `none` (verified), `required` or `requested` (the documentation discourages `requested`) |
| `ssl.endpoint.identification.algorithm` | host name verification; on by default, an empty string switches it off |
| `ssl.principal.mapping.rules` | rules turning a certificate subject into a principal: `RULE:^CN=(.*?),OU=…$/$1/` |
| PEM settings | `ssl.keystore.key`, `ssl.keystore.certificate.chain`, `ssl.truststore.certificates` |

By default a certificate-based principal name is the full distinguished name (`CN=…,OU=…,O=…`).

### SASL

| Mechanism | Where passwords live | Verified |
|---|---|---|
| `PLAIN` | in the broker's JAAS configuration (`user_<name>="password"`); only over TLS | yes |
| `SCRAM-SHA-256`, `SCRAM-SHA-512` | in the cluster metadata (`kafka-configs.sh --alter --add-config 'SCRAM-SHA-256=[iterations=8192,password=…]'`) | `SCRAM-SHA-256`: yes |
| `OAUTHBEARER` | tokens of an external provider; unsecured tokens are for development only | not tested |
| `GSSAPI` (Kerberos) | Kerberos; the principal is mapped by `sasl.kerberos.principal.to.local.rules` | not tested |

Broker configuration: `sasl.enabled.mechanisms`, `sasl.mechanism.inter.broker.protocol`, `listener.name.<name>.<mechanism>.sasl.jaas.config` (lookup order: this setting, then `<name>.KafkaServer`, then `KafkaServer` in a JAAS file). Client configuration (librdkafka): `security.protocol`, `sasl.mechanism`, `sasl.username`, `sasl.password`, `ssl.ca.location`, `ssl.certificate.location`, `ssl.key.location`, `enable.ssl.certificate.verification`.

### The authorizer and ACLs

| Element | Value |
|---|---|
| KRaft authorizer | `authorizer.class.name=org.apache.kafka.metadata.authorizer.StandardAuthorizer` on every node |
| without ACLs | only super users have access (`super.users=User:a;User:b`) |
| `allow.everyone.if.no.acl.found` | `true` opens resources with no ACLs; resources with ACLs obey them |
| resources | `--topic`, `--group`, `--cluster`, `--transactional-id`, `--delegation-token`, `--user-principal` |
| pattern | `--resource-pattern-type`: `literal` (default), `prefixed`; for listing and removal also `any`, `match` |
| operations | `Read`, `Write`, `Create`, `Delete`, `Alter`, `Describe`, `ClusterAction`, `DescribeConfigs`, `AlterConfigs`, `IdempotentWrite`, `CreateTokens`, `DescribeTokens`, `All` |
| principal, host | `--allow-principal`, `--deny-principal`, `--allow-host`, `--deny-host` (IP only, default `*`) |
| shortcuts | `--producer` (`Write`, `Describe`, `Create` on a topic — verified), `--consumer` (`Read`, `Describe` on a topic and `Read` on a group; needs `--group`), `--idempotent` |
| connection | `--bootstrap-server` or `--bootstrap-controller`, `--command-config` |
| refusal codes | `TOPIC_AUTHORIZATION_FAILED`, `GROUP_AUTHORIZATION_FAILED`, `CLUSTER_AUTHORIZATION_FAILED`, `TRANSACTIONAL_ID_AUTHORIZATION_FAILED` |

Rights for operations (an excerpt of the documentation's table): `Produce` needs `Write` on a topic; `Fetch` needs `Read` on a topic; a replication follower needs `ClusterAction` on the cluster; `OffsetCommit` needs `Read` on a group and a topic. Administrative requests are forwarded to the controller through the first listener of `controller.listener.names` and authorized there.

### Quotas

| Key | Meaning |
|---|---|
| `producer_byte_rate` | bytes/s for writing (verified: 1000000) |
| `consumer_byte_rate` | bytes/s for reading |
| `request_percentage` | share of request thread time |
| entities | `users`, `clients` or their pair; `--entity-default` sets a default |
| default | no limit |

## Internals

- **The principal is decided by the listener:** with `SASL` it is the name from authentication, with `SSL` the certificate subject (with mapping rules), with `PLAINTEXT` `User:ANONYMOUS` (verified: the controller).
- **The authorizer checks every request** and keeps the rules in the cluster metadata; so `kafka-acls.sh` takes effect with no restart (verified).
- **A deny rule is checked before** allow rules (verified: the deny wins).
- **A quota works by delaying replies:** the broker tells the client how long to wait, and the client waits.
- **Metadata is visible through `Describe`:** without the right a topic is absent from the list (verified).
- **TLS turns off zero-copy** (documentation), so encryption costs broker CPU ([module 10](../10-performance/expert.en.md)).

## Gotchas

### 1. An unprotected controller and an authorizer

`CLUSTER_AUTHORIZATION_FAILED` at startup: `User:ANONYMOUS` has no rights (verified). In production protect the controller listener.

### 2. The broker needs a truststore

For an internal TLS listener the broker is its own client: without `ssl.truststore.*` startup fails with `PKIX path building failed` (verified).

### 3. The cause of a refusal is not in the error code

A wrong password, a wrong certificate authority and a closed connection are all `_TRANSPORT`; the details are in `error_cb` and the log (verified).

### 4. Rights on a topic without rights on the group

A consumer gets `GROUP_AUTHORIZATION_FAILED` (verified).

### 5. A deny beats an allow

One `DENY` overrides any `ALLOW` (verified); look for denies when access vanishes.

### 6. Disabled certificate verification "works"

`enable.ssl.certificate.verification=False` connected the client to an address outside the certificate (verified), which is exactly the danger verification prevents.

### 7. A quota does not cut the first megabytes

The first 3 MB at a 1 MB/s quota went without delay, after which the speed settled to the limit (verified); a test that pushes 1 MB and times it will not show the quota.

## Trade-offs and alternatives

| Choice | Pros | Cons |
|---|---|---|
| SASL/PLAIN | simple | the password in the broker configuration, only with TLS |
| SASL/SCRAM | passwords are not stored in clear text, accounts without a restart | an account source of its own |
| OAUTHBEARER | an external provider and token lifetimes | needs token infrastructure; not tested here |
| mTLS (client certificates) | strong authentication, a principal from the certificate | issuing and rotating certificates; not tested here |
| `prefixed` ACLs | few rules for families of topics | wide coverage with an unlucky prefix |
| TLS on the broker | encryption, server verification | CPU load, no zero-copy |

## Interview questions

<details><summary>1. What does Kafka security consist of?</summary>

Encryption (TLS), authentication (SASL: PLAIN, SCRAM, OAUTHBEARER, GSSAPI) and authorization (an authorizer and ACLs); quotas separately limit the load.

→ [Basics](basics.en.md#three-security-questions)

</details>

<details><summary>2. What is a listener and how does `SASL_SSL` differ from `SSL`?</summary>

A listener is an address with a security protocol. `SSL` encrypts, `SASL_SSL` encrypts and requires a SASL login.

→ [Basics](basics.en.md#three-security-questions)

</details>

<details><summary>3. Trick: SASL/PLAIN is safe because it requires a password. True?</summary>

No: the password travels in clear text, so PLAIN is acceptable only over TLS.

→ [Reference](#sasl)

</details>

<details><summary>4. What happens to a client with no ACLs when the authorizer is on?</summary>

It connects (if authentication passed) but sees no topics and gets `TOPIC_AUTHORIZATION_FAILED` on writing.

→ [Basics](basics.en.md#acls-the-first-rules)

</details>

<details><summary>5. Which rights does a consumer need?</summary>

`Read` on the topic and `Read` on the group (plus `Describe` on the topic); the shortcut is `--consumer --group`.

→ [Basics](basics.en.md#reading-topic-and-group)

</details>

<details><summary>6. Trick: one user has both an allow and a deny of `Read`. Which wins?</summary>

The deny.

→ [Advanced theory](advanced.en.md#deny-rules-and-patterns)

</details>

<details><summary>7. How do you grant rights on every topic with a prefix?</summary>

`--resource-pattern-type prefixed` with the prefix in `--topic`.

→ [Advanced theory](advanced.en.md#deny-rules-and-patterns)

</details>

<details><summary>8. Why is SCRAM better than PLAIN?</summary>

Passwords do not sit in the broker configuration in clear text, accounts are created with a command and no restart; SCRAM still has to be used with TLS.

→ [Advanced theory](advanced.en.md#scram)

</details>

<details><summary>9. Trick: a client got `_TRANSPORT`. How do you find out what is wrong?</summary>

Read the text from `error_cb` and the broker log: a wrong password, a certificate problem and a closed connection look the same by code.

→ [Gotcha 3](#3-the-cause-of-a-refusal-is-not-in-the-error-code)

</details>

<details><summary>10. What does host name verification do and when can it be switched off?</summary>

It compares the address with the certificate's `subjectAltName` and protects against server impersonation. It may be switched off only for a one-off diagnosis.

→ [Advanced theory](advanced.en.md#certificate-verification)

</details>

<details><summary>11. How do quotas work?</summary>

The broker slows down replies to a client that exceeds a limit (`producer_byte_rate`, `consumer_byte_rate`, `request_percentage`) for a user or a client.

→ [Advanced theory](advanced.en.md#quotas)

</details>

<details><summary>12. Trick: a broker with an authorizer does not start with `CLUSTER_AUTHORIZATION_FAILED` from the controller. The cause?</summary>

A controller on a listener with no authentication has the principal `User:ANONYMOUS` without rights; protect the listener or (in a lab only) make that principal a super user.

→ [Advanced theory](advanced.en.md#gotchas-of-the-lab-rig)

</details>

## Cheat sheet

```text
listener : SECURE://:9094 + listener.security.protocol.map=SECURE:SASL_SSL ; keep controllers protected too
authn    : SASL SCRAM-SHA-256 (kafka-configs --add-config 'SCRAM-SHA-256=[password=..]') ; PLAIN only over TLS
authz    : StandardAuthorizer + super.users ; kafka-acls --add --allow-principal User:x --producer|--consumer --topic T --group G
errors   : TOPIC_/GROUP_/CLUSTER_AUTHORIZATION_FAILED (denied) ; _TRANSPORT (auth/TLS/protocol - read the text)
client   : security.protocol sasl.mechanism sasl.username sasl.password ssl.ca.location (verification stays on)
quotas   : kafka-configs --alter --add-config producer_byte_rate=N --entity-type users --entity-name U
```

- A deny beats an allow; a consumer needs the group too.
- Certificate verification stays on.

## Related materials

- Previous level: [advanced theory](advanced.en.md)
- Before: [10 · Performance](../10-performance/expert.en.md)
- Next module: [Track roadmap](../../overview.en.md)

## Sources

- [Apache Kafka: Listener configuration](https://kafka.apache.org/43/security/listener-configuration/)
- [Apache Kafka: Encryption and authentication using SSL](https://kafka.apache.org/43/security/encryption-and-authentication-using-ssl/)
- [Apache Kafka: Authentication using SASL](https://kafka.apache.org/43/security/authentication-using-sasl/)
- [Apache Kafka: Authorization and ACLs](https://kafka.apache.org/43/security/authorization-and-acls/)
