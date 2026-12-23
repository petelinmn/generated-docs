---
title: "Security: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 11-security
part: 3
tags: [rabbitmq, security, vhost, permissions, authentication, access-control]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md), [09 · Monitoring](../09-monitoring/basics.en.md) · **Time:** ~2 h

## What this module is about

So far every example connected to the broker as `guest`/`guest` and could do anything. A real shop has several applications: the orders service publishes, the warehouse reads, accounting looks only at its own queues. If every application has full access, a bug or a breach of any of them allows reading other people's orders, deleting queues and stopping the others. Each application must have exactly the rights it needs.

The module answers:

1. **What access control consists of** in RabbitMQ: vhost, user, permissions.
2. **How to grant permissions** so that an application works only with its own resources.
3. **What refusals look like** and which operation needs which permission.
4. **What to do with the `guest` user** and how to grant access to the web interface.

After the module you will be able to create a user with minimal rights, explain from an error text what it lacked, and leave no default account in the broker. Connection encryption (TLS) is covered in the [advanced theory](advanced.en.md). The next step is [federation and shovel](../12-federation-and-shovel/basics.en.md).

## Three levels of access

An analogy: an office building. A **virtual host (vhost)** is a separate floor with its own rooms (exchanges and queues): one application can keep everything on one floor, and another lives on another floor and does not see foreign rooms. A **user** is an employee with a pass (login and password). **Permissions** are the list of rooms the employee is allowed into, separately for three actions: create and delete (`configure`), put in (`write`) and take out (`read`).

```mermaid
flowchart LR
    U[User alice] -->|connects to vhost shop| V{vhost shop}
    V -->|any permissions on the vhost?| P[Permissions of the pair<br/>alice + shop]
    P -->|configure| C[declare, delete]
    P -->|write| W[publish to an exchange]
    P -->|read| R[read from a queue]
```

| What | What for |
|---|---|
| **vhost** (virtual host) | an isolated namespace: its own exchanges, queues, bindings and permissions |
| **user** | an account with a password |
| **permissions** (`configure`/`write`/`read`) | three regular expressions per "user — vhost" pair |

A regular expression is matched against the **name** of a resource (an exchange or a queue). The empty expression `^$` allows nothing, `.*` allows everything.

| Permission | What it allows |
|---|---|
| `configure` | declaring and deleting resources |
| `write` | publishing to an exchange |
| `read` | reading from a queue: `basic_get`, `basic_consume`, `queue_purge` |

Which permissions operations need (a documentation table; some rows are confirmed by the experiments below and in the [expert theory](expert.en.md#which-permissions-operations-need)):

| Operation | Required permission |
|---|---|
| `exchange_declare`, `exchange_delete` | `configure` on the exchange |
| `queue_declare`, `queue_delete` | `configure` on the queue |
| `queue_bind`, `queue_unbind` | `write` on the queue and `read` on the exchange |
| `basic_publish` | `write` on the exchange |
| `basic_get`, `basic_consume`, `queue_purge` | `read` on the queue |

The default exchange (the empty name) is called `amq.default` in permission checks.

## Preparation

A broker with the management plugin (the `rabbitmq:4-management` image, container `learn-rabbit`) and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. **All accounts in the examples are for learning, the passwords are placeholders;** there is a cleanup step at the end. A shared file `sec_utils.py`:

```python
import subprocess

import pika

CONTAINER = "learn-rabbit"


def sh(*command):
    """Run a command inside the broker container and return its output."""
    result = subprocess.run(["docker", "exec", CONTAINER, *command], capture_output=True, text=True)
    return (result.stdout + result.stderr).strip()


def connect(user, password, vhost="shop"):
    return pika.Connection(pika.ConnectionParameters(
        "localhost", 5672, vhost, pika.PlainCredentials(user, password)))


def attempt(label, action):
    """Run `action` and print what the broker answered."""
    try:
        print(label, "->", action())
    except Exception as error:
        print(label, "->", type(error).__name__, str(error)[:150])
```

- `sh` runs a command inside the container (administration is done with `rabbitmqctl`).
- `connect` opens a connection as the given user to the given vhost.
- `attempt` performs an action and prints the broker's answer or the error class.

## Setup

`setup_access.py` creates the vhost `shop` and two users and grants permissions: `alice` works only with resources whose names start with `app.`, and `bob` can only read the queue `app.read`.

```python
from sec_utils import sh

sh("rabbitmqctl", "add_vhost", "shop")
# a new vhost is empty for everyone, including guest: grant guest access for the admin steps
sh("rabbitmqctl", "set_permissions", "-p", "shop", "guest", ".*", ".*", ".*")
sh("rabbitmqctl", "add_user", "alice", "pw1")  # lab passwords only
sh("rabbitmqctl", "add_user", "bob", "pw2")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "alice", "^app\\..*", "^app\\..*", "^app\\..*")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "bob", "^$", "^$", "^app\\.read$")
sh("rabbitmqctl", "set_user_tags", "alice", "monitoring")
print(sh("rabbitmqctl", "list_permissions", "-p", "shop"))
```

```text
Listing permissions for vhost "shop" ...
user	configure	write	read
alice	^app\..*	^app\..*	^app\..*
bob	^$	^$	^app\.read$
guest	.*	.*	.*
```

Walk-through:

- A new vhost is empty for everyone, `guest` included: it needs permissions granted separately (here — to run the administrative steps of the following examples).
- `alice` can declare, publish and read only `app.*`.
- `bob` can neither declare nor publish (`^$` — the empty expression matches nothing) and can read only the queue `app.read`.
- `alice` also gets the tag `monitoring`: it is needed for access to the web interface (see below).

## What happens on a refusal

`refusals.py` tries three failed logins.

```python
from sec_utils import attempt, connect

attempt("wrong password", lambda: connect("alice", "nope"))
attempt("unknown user", lambda: connect("carol", "x"))
attempt("alice on vhost '/'", lambda: connect("alice", "pw1", "/"))
```

```text
wrong password -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For details see the broker logfile.' (host='
unknown user -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For details see the broker logfile.' (host='
alice on vhost '/' -> ProbableAccessDeniedError ConnectionClosedByBroker: (530) "NOT_ALLOWED - access to vhost '/' refused for user 'alice'" (host='localhost', port=5672)
```

Walk-through:

- A wrong password and an unknown user give the **same** error `403 ACCESS_REFUSED`: the broker does not hint whether the user exists. Details are only in the broker log.
- No permissions on the vhost gives `530 NOT_ALLOWED`; the connection is closed.

## Permissions on operations

`operations.py` performs operations as `alice` and `bob`.

```python
import time

from sec_utils import attempt, connect

alice = connect("alice", "pw1")
bob = connect("bob", "pw2")

attempt("alice declares app.q", lambda: alice.channel().queue_declare("app.q", durable=True).method.queue)
attempt("alice declares other.q", lambda: alice.channel().queue_declare("other.q"))
attempt("bob declares app.read", lambda: bob.channel().queue_declare("app.read"))


def publish_and_check(connection, exchange, key):
    channel = connection.channel()
    channel.basic_publish(exchange, key, b"x")  # publishing is asynchronous: no error here
    time.sleep(0.5)
    return "channel open = " + str(channel.is_open)


attempt("bob publishes to app.ex", lambda: publish_and_check(bob, "app.ex", "k"))
alice.close() if alice.is_open else None
bob.close() if bob.is_open else None
```

```text
alice declares app.q -> app.q
alice declares other.q -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'other.q' in vhost 'shop' refused for user 'alice'")
bob declares app.read -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'app.read' in vhost 'shop' refused for user 'bob'")
bob publishes to app.ex -> channel open = False
```

Walk-through:

- `alice` declared `app.q` (the name matches the `configure` expression), but `other.q` is outside it: `403 ACCESS_REFUSED`.
- `bob` cannot even declare the queue `app.read`, although he can read from it: declaring needs `configure`, reading needs `read`.
- A permission violation closes the **channel** with `403 ACCESS_REFUSED`; the connection stays. Publishing is asynchronous, so the `basic_publish` call has no error: the refusal is visible only by the channel closing (`channel open = False`) — [module 05](../05-reliability/basics.en.md#publisher-confirms).

### Publishing to a queue through the default exchange

Publishing with `basic_publish("", "app.read", …)` goes to the default exchange (`amq.default`) and needs the `write` permission on it. The expression `^app\..*` of `alice` does not cover it. `default_exchange.py` shows how a refusal turns into success after the permission is granted:

```python
import time

from sec_utils import connect, sh


def publish_and_check(connection, exchange, key):
    channel = connection.channel()
    channel.basic_publish(exchange, key, b"x")
    time.sleep(0.5)
    return "channel open = " + str(channel.is_open)


admin = connect("guest", "guest").channel()
admin.exchange_declare("app.ex", "direct", durable=True)
admin.queue_declare("app.read", durable=True)
admin.queue_bind("app.read", "app.ex", "app.read")


def depth():
    return admin.queue_declare("app.read", passive=True).method.message_count


alice = connect("alice", "pw1")
print("publish to default exchange:", publish_and_check(alice, "", "app.read"))
print("publish to app.ex:", publish_and_check(alice, "app.ex", "app.read"), "| depth =", depth())

# let alice write to the default exchange, which is called amq.default in permission checks
sh("rabbitmqctl", "set_permissions", "-p", "shop", "alice", "^app\\..*", "^(app\\..*|amq\\.default)$", "^app\\..*")
time.sleep(1)
alice = connect("alice", "pw1")  # changing permissions closes the user's connections: reconnect
print("after granting write on amq.default:", publish_and_check(alice, "", "app.read"),
      "| depth =", depth())
```

```text
publish to default exchange: channel open = False
publish to app.ex: channel open = True | depth = 1
after granting write on amq.default: channel open = True | depth = 2
```

Walk-through:

- Publishing straight to a queue (through `amq.default`) closed the channel: there is no permission.
- Publishing through `app.ex` (the name matches the expression) worked, and the message arrived (`depth = 1`).
- After the permission on `amq.default` was granted, publishing straight to the queue worked too (`depth = 2`). Changing permissions closes the user's open connections (`320 CONNECTION_FORCED - permissions of user 'alice' in vhost 'shop' were changed`), so after granting a permission you need to connect again.

## Tags and management

**Tags** (`monitoring`, `administrator`, `management` and others) determine access to the management plugin, not to queues. `management_tags.py` calls the API as three users:

```python
import base64
import urllib.error
import urllib.request


def management_status(user, password):
    token = base64.b64encode(f"{user}:{password}".encode()).decode()
    request = urllib.request.Request("http://localhost:15672/api/overview",
                                     headers={"Authorization": "Basic " + token})
    try:
        return urllib.request.urlopen(request).status
    except urllib.error.HTTPError as error:
        return f"HTTP {error.code}"


for user, password in (("alice", "pw1"), ("bob", "pw2"), ("guest", "guest")):
    print("management API as", user, "->", management_status(user, password))
```

```text
management API as alice -> 200
management API as bob -> HTTP 401
management API as guest -> 200
```

A user with the `monitoring` tag reads the API; a user without tags (`bob`) is refused in the API (`401`), and `guest` has the `administrator` tag. Queue permissions and tags are independent things: `bob` is not let into the interface, but his permissions on `app.read` stay.

## The guest user

In the `rabbitmq:4-management` image the file `/etc/rabbitmq/conf.d/10-defaults.conf` contains `loopback_users.guest = false`, so `guest`/`guest` is accepted from the host through the published port too (all examples worked this way). **This is a lab setting:** by default the broker allows `guest` only from `localhost`, and in a production system `guest` is deleted or given a new password, and a separate user is created for each application.

Remove this module's lab accounts:

```python
from sec_utils import sh

for user in ("alice", "bob"):
    sh("rabbitmqctl", "delete_user", user)
sh("rabbitmqctl", "delete_vhost", "shop")
print(sh("rabbitmqctl", "list_users"))
```

```text
Listing users ...
user	tags
guest	[administrator]
```

## When to use

| Situation | Solution |
|---|---|
| Several applications on one broker | a separate vhost per application or environment |
| An application only publishes | `write` on the needed exchange, `configure` and `read` empty |
| An application only reads | `read` on its own queues |
| An operator needs the web interface | the tag `monitoring` (view) or `administrator` |
| Secrets in application configuration | a secrets manager, not a file in the repository |

| Criterion | RabbitMQ: vhost + permissions | [Kafka](../../../kafka/modules/11-security/basics.en.md): ACLs | A database: roles |
|---|---|---|---|
| Unit of isolation | vhost | cluster, topics, groups | schema, database |
| What is checked | a resource name against a regular expression | a resource and an operation (Read, Write, Describe…) | a right on an object |
| Refusal when publishing | the channel closes | an authorization exception | an error |
| Default account | `guest` (localhost only) | none | depends on the DBMS |

## Try it yourself

<details>
<summary>1. Give <code>bob</code> the <code>read</code> permission <code>.*</code> instead of <code>^app\.read$</code>. What changes?</summary>

`bob` will be able to read any queue of the vhost `shop` (including `app.q`) but still cannot declare or publish anything. The `configure`, `write` and `read` permissions are independent.

</details>

<details>
<summary>2. Connect as <code>alice</code> to the vhost <code>shop</code>, then remove her permissions (<code>clear_permissions</code>). Does the open connection keep working?</summary>

No: the broker immediately closes the open connection with `320 CONNECTION_FORCED - permissions of user 'alice' in vhost 'shop' were cleared`, and a new connection is refused with `530 NOT_ALLOWED`. Revoking permissions takes effect at once (verified in a run).

</details>

<details>
<summary>3. Why does a refusal to publish not raise an exception in <code>basic_publish</code>?</summary>

Publishing is asynchronous: the client sends the message and does not wait for an answer, while the broker closes the channel afterwards. The refusal can be noticed by the channel closing (`is_open == False`) or by publisher confirms ([module 05](../05-reliability/basics.en.md)).

</details>

## Beginner mistakes

- ❌ Leaving `guest`/`guest` → ✅ create your own users and delete `guest`.
- ❌ Granting `.*` everywhere → ✅ minimal regular expressions per application.
- ❌ One shared space for all applications → ✅ vhosts for isolation.
- ❌ Forgetting the permission on `amq.default` when publishing to a queue → ✅ `write` on it, or publish through your own exchange.
- ❌ Expecting an exception on a publishing refusal → ✅ watch for the channel closing.
- ❌ Keeping passwords in the repository → ✅ a secrets manager or environment variables.

## Summary

- Access is made of a vhost, a user and the `configure`/`write`/`read` permissions, given as regular expressions on resource names.
- A wrong password and an unknown user give one error; no permissions on the vhost gives `530`, a violation of an operation permission closes the channel with `403`.
- Changing or revoking permissions immediately closes the user's open connections (`320`); after granting a permission, connect again.
- Tags determine access to the web interface and the management API, not to queues.
- `guest` is a lab account: in production it is deleted and a separate user per application is created.

**Next:** all these settings protect access inside one broker. What to do when there are several brokers (different data centres, branches) and messages must move between them — [module 12 · Federation and shovel](../12-federation-and-shovel/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — TLS
- Before: [09 · Monitoring and operations](../09-monitoring/basics.en.md), [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md)
- Next module: [12 · Federation and shovel](../12-federation-and-shovel/basics.en.md)
- Analogue: [Kafka: security](../../../kafka/modules/11-security/basics.en.md), [Linux](../../../linux/overview.en.md)

## Sources

- [Authentication, Authorisation, Access Control](https://www.rabbitmq.com/docs/access-control)
- [Virtual Hosts](https://www.rabbitmq.com/docs/vhosts)
- [Production Checklist](https://www.rabbitmq.com/docs/production-checklist)
