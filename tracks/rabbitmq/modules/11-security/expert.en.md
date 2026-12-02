---
title: "Security: expert"
lang: en
track: rabbitmq
kind: module
doc: expert
slug: 11-security
part: 3
tags: [rabbitmq, security, permissions, tls, access-control, user-tags, vhost]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. "Verified" means observed on a single RabbitMQ 4.4.1 node (Docker).

## Reference

### Access-control commands

| Command | Purpose | Verified |
|---|---|---|
| `rabbitmqctl add_vhost` / `delete_vhost` | create/delete a vhost | yes |
| `rabbitmqctl add_user` / `delete_user` | users | yes |
| `rabbitmqctl change_password` | change a password | yes |
| `rabbitmqctl set_permissions -p <vhost> <user> <configure> <write> <read>` | permissions | yes |
| `rabbitmqctl list_permissions -p <vhost>` / `list_users` | inspection | yes |
| `rabbitmqctl set_user_tags` | user tags | yes |
| `rabbitmqctl set_topic_permissions -p <vhost> <user> <exchange> <write> <read>`, `list_topic_permissions` | permissions on routing keys of a topic exchange | yes |
| `rabbitmqctl clear_permissions`, `authenticate_user` | remove permissions; check a password | yes |
| `rabbitmqctl close_all_user_connections`, `set_vhost_limits`, `enable_vhost_protection_from_deletion` | close a user's connections; vhost limits (`max-connections`, `max-queues`); protect a vhost from deletion | per the documentation |

### Which permissions operations need

Tested by running (user `alice` — everything under `^app\..*`, `bob` — read only `^app\.read$`):

```text
alice {'bind app.read to app.ex': 'ok', 'get from app.read': 'ok', 'purge app.read': 'ok', 'delete app.q': 'ok', 'passive declare app.read': 'ok'}
bob {'bind app.read to app.ex': 403, 'get from app.read': 'ok', 'purge app.read': 'ok', 'delete app.q': 403, 'passive declare app.read': 'ok'}
```

| Operation | Permission (documentation) | Tested |
|---|---|---|
| `queue_bind` | `write` on the queue, `read` on the exchange | `bob` without `write`: `403`, `alice` ok |
| `basic_get`, `queue_purge` | `read` on the queue | `bob`: ok |
| `queue_delete` | `configure` on the queue | `bob`: `403` |
| passive `queue_declare` | since 4.3.1 any of the three | `bob` (`read` only): ok |
| binding keys of a topic exchange | topic permissions | see below |

Permissions are cached: a change "may only take effect when the user reconnects" (documentation); in the test, operations stopped being allowed within a second after `clear_permissions`.

### Topic permissions

```python
sh("rabbitmqctl", "add_user", "erin", "pw4")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "erin", ".*", ".*", ".*")
sh("rabbitmqctl", "set_topic_permissions", "-p", "shop", "erin", "amq.topic", "^erin\\..*", "^erin\\..*")
print(sh("rabbitmqctl", "list_topic_permissions", "-p", "shop"))
erin = conn("erin", "pw4")
def topic_publish(key):
    ch = erin.channel()
    ch.basic_publish("amq.topic", key, b"x")
    time.sleep(0.5)
    return "channel open = " + str(ch.is_open)
print("publish erin.orders:", topic_publish("erin.orders"))
print("publish other.orders:", topic_publish("other.orders"))
print(sh("rabbitmqctl", "authenticate_user", "erin", "pw4").splitlines()[-1])
print(sh("rabbitmqctl", "authenticate_user", "erin", "bad").splitlines()[-1][:90])
```

```text
Listing topic permissions for vhost "shop" ...
user	exchange	write	read
erin	amq.topic	^erin\..*	^erin\..*
publish erin.orders: channel open = True
publish other.orders: channel open = False
Success
user 'erin' - invalid credentials
```

On a topic exchange the routing key is checked after the ordinary `write` check. If no topic permissions are defined, everything is allowed.

### Results of refusals (verified)

| Situation | Code | What closes |
|---|---|---|
| wrong password / unknown user | `403 ACCESS_REFUSED` | connection |
| no permissions on the vhost | `530 NOT_ALLOWED` | connection |
| no `configure` on a resource | `403 ACCESS_REFUSED` | channel |
| no `write` on an exchange | channel closed | channel |
| plain AMQP to the TLS port | `IncompatibleProtocolError` | connection |

### Tags and management access

| User tag | Access to `/api/overview` (verified) |
|---|---|
| `monitoring` | 200 |
| no tags | 401 |
| `administrator` (`guest`) | 200 |

### Defaults read from the broker

| Parameter | Value |
|---|---|
| `loopback_users` | `[]` in the image (`loopback_users.guest = false` in `10-defaults.conf`); the broker's own default restricts `guest` to `localhost` (verified: with `true` a login from the host is refused) |
| `max_message_size` | 16777216 (16 MiB), the maximum is 512 MiB (documentation); a 1 MB message was accepted, with 17 MiB the channel was closed and the connection stayed (verified) |

```python
c = conn("guest", "guest")
ch = c.channel()
ch.queue_declare("big", durable=True)
ch.basic_publish("", "big", b"x" * 1_000_000)
time.sleep(0.5)
print("1 MB:", ch.is_open, "| queued =", ch.queue_declare("big", passive=True).method.message_count)
ch.basic_publish("", "big", b"x" * (17 * 1024 * 1024))
time.sleep(1.5)
print("17 MiB: channel open =", ch.is_open, "| connection open =", c.is_open)
```

```text
1 MB: True | queued = 1
17 MiB: channel open = False | connection open = True
```

## Internals

- **Permissions are checked against a resource name** with a regular expression; the empty expression `^$` allows nothing.
- **The default exchange is named `amq.default`:** publishing to a queue through it requires `write` on that name (verified).
- **A refused publish is not returned to the caller:** the channel closes asynchronously (verified).
- **An identical answer to a wrong password and an unknown user** does not reveal which accounts exist.
- **A TLS listener is a separate port** (5671), the AMQP port remains unless disabled (verified by the listener list).

- **Authentication sources** (`auth_backends`): `internal` by default; LDAP, OAuth 2 and HTTP exist and can be chained (the first positive answer is final), and authentication can be split from authorisation. They were not configured here. The default login mechanisms are `PLAIN`, `AMQPLAIN` and `ANONYMOUS`; the production checklist disables anonymous login.
- **Limits and the default queue type:** a vhost can be limited by connections and queues and given a default queue type (per the documentation).

## Gotchas

### 1. Overly broad permissions

Permissions `.* .* .*` hand the user the whole vhost. Grant the minimum.

### 2. Publishing to a queue needs a permission on `amq.default`

Without it the channel closes silently (verified).

### 3. A refused publish throws no exception

Asynchronous publishing: you only see the channel close.

### 4. `guest` in the image is open from outside

`loopback_users` is empty in the teaching image: such a user in production is a hole.

### 5. Python rejects a CA without `keyUsage`

Strict certificate verification in Python: `CA cert does not include key usage extension` (verified).

### 6. TLS without verification is no protection

If you disable certificate verification you get encryption without knowing who you are talking to.

### 7. Empty permissions allow nothing

The empty expression `^$` matches no name (verified with `bob`'s `configure` and `write`). Yet a user with a permissions record on a vhost can connect to it even if all three expressions are empty: `bob` connected to `shop` (verified).

## Trade-offs and alternatives

| Choice | Pros | Cons |
|---|---|---|
| One vhost per application | isolation and simple permissions | more vhosts |
| A shared vhost | simpler | harder permissions, risk of name clashes |
| Passwords in the broker | simple | rotation needed |
| An external source (LDAP/OAuth) | one account system | separate setup; not verified here |
| TLS on the broker | encryption, server verification | certificate management |
| TLS on a proxy/load balancer | convenient | an unencrypted stretch inside |

## Interview questions

<details><summary>1. What do access permissions in RabbitMQ consist of?</summary>

Three regular expressions (`configure`, `write`, `read`) per "user — vhost" pair, matched against the resource name.

→ [Basics](basics.en.md#three-levels-of-access)

</details>

<details><summary>2. Trick: does the broker answer a wrong password and an unknown user differently?</summary>

No: identically (`403 ACCESS_REFUSED`), so as not to reveal a user's existence.

→ [Basics](basics.en.md#what-happens-on-a-refusal)

</details>

<details><summary>3. What happens on a `configure` violation?</summary>

The channel closes with `403 ACCESS_REFUSED`; the connection stays.

→ [Basics](basics.en.md#permissions-on-operations)

</details>

<details><summary>4. Trick: a user with `write` on `^app\..*` publishes to a queue via `""`. Will it work?</summary>

No: `write` on `amq.default` is needed; the channel closes.

→ [Gotcha 2](#2-publishing-to-a-queue-needs-a-permission-on-amqdefault)

</details>

<details><summary>5. How do you learn about a refused publish?</summary>

By the channel closing (asynchronously); there is no exception in the call.

→ [Gotcha 3](#3-a-refused-publish-throws-no-exception)

</details>

<details><summary>6. Why a vhost?</summary>

An isolated namespace with its own resources and permissions.

→ [Basics](basics.en.md#three-levels-of-access)

</details>

<details><summary>7. What do user tags do?</summary>

They determine access to the management plugin: `monitoring` reads the API, no tags means refusal (401).

→ [Basics](basics.en.md#tags-and-management)

</details>

<details><summary>8. Trick: is the `guest` user safe?</summary>

No: delete it or change the password; in the teaching image it is reachable from outside.

→ [Basics](basics.en.md#the-guest-user)

</details>

<details><summary>9. How do you enable TLS on the broker?</summary>

A listener `listeners.ssl.default = 5671` and `ssl_options.*` (CA, certificate, key); the client verifies the certificate and host name.

→ [Advanced theory](advanced.en.md#broker-configuration)

</details>

<details><summary>10. Trick: a client connected over TLS without verifying the certificate. Is the connection protected?</summary>

Encrypted, but server impersonation is possible: verification is mandatory.

→ [Gotcha 6](#6-tls-without-verification-is-no-protection)

</details>

<details><summary>11. Why did Python reject the teaching CA?</summary>

It lacked the `keyUsage` extension; strict verification requires it.

→ [Gotcha 5](#5-python-rejects-a-ca-without-keyusage)

</details>

<details><summary>12. What to do after changing a user's password?</summary>

The old password stops being accepted for new connections, but open connections stay (verified): close them with `close_all_user_connections`; deleting the user closes them itself.

→ [Advanced theory](advanced.en.md#changing-a-password-and-revoking-access)

</details>

## Cheat sheet

```text
vhost + user + permissions (configure/write/read regexes on resource names)
403 ACCESS_REFUSED : bad login or no configure/write (channel) ; 530 NOT_ALLOWED : no vhost access (connection)
publish to a queue via "" needs write on amq.default
TLS: listeners.ssl.default=5671 + ssl_options.{cacertfile,certfile,keyfile}; client verifies CA and host name
```

- Minimal permissions, your own vhost, your own accounts.
- TLS with verification; secrets stay out of the repository.

## Related materials

- Previous level: [advanced theory](advanced.en.md)
- Before: [10 · Flow control and performance](../10-performance/expert.en.md)
- Next module: [12 · Federation and Shovel](../12-federation-and-shovel/overview.en.md)

## Sources

- [Authentication, Authorisation, Access Control](https://www.rabbitmq.com/docs/access-control)
- [TLS Support](https://www.rabbitmq.com/docs/ssl)
- [Virtual Hosts](https://www.rabbitmq.com/docs/vhosts)
