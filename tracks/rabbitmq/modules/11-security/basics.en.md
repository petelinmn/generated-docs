---
title: "Security: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 11-security
part: 3
tags: [rabbitmq, security, vhost, users, permissions, access-refused, user-tags]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md), [09 · Monitoring](../09-monitoring/basics.en.md) · **Time:** ~1.5 h

## How the code was verified

One RabbitMQ 4.4.1 node in Docker (`rabbitmq:4-management`, container `rabbit`) and pika 1.5.0; the outputs are copied from the runs. **All accounts are for teaching and are removed after the experiment.** The passwords in the examples are placeholders. The common setup with helpers: `sh` runs a command in the container, `conn` opens a connection with the given credentials, `attempt` prints the broker's answer.

```python
import base64, json, subprocess, time, urllib.error, urllib.request
import pika

CONTAINER = "rabbit"

def sh(*cmd):                                    # run a command inside the container
    r = subprocess.run(["docker", "exec", CONTAINER, *cmd], capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def conn(user, pw, vhost="shop", port=5672, **kw):
    return pika.Connection(pika.ConnectionParameters(
        "localhost", port, vhost, pika.PlainCredentials(user, pw), **kw))

def attempt(label, fn):
    """Run fn and print what the broker answered."""
    try:
        print(label, "->", fn())
    except Exception as e:
        print(label, "->", type(e).__name__, str(e)[:110])
```

## Three levels of access

| What | Purpose |
|---|---|
| **vhost** (virtual host) | an isolated namespace: its own exchanges, queues, bindings and permissions |
| **user** | an account with a password |
| **permissions** (`configure`/`write`/`read`) | three regular expressions per "user — vhost" pair |

A regular expression is matched against the **name** of a resource (an exchange or a queue):

| Permission | What it allows |
|---|---|
| `configure` | declare and delete resources |
| `write` | publish to an exchange (verified) |
| `read` | read from a queue: `basic_get`, `basic_consume`, `queue_purge` (tested with `bob`) |

Which permissions operations need (the documentation's table; what was tested is marked in the [expert theory](expert.en.md#which-permissions-operations-need)):

| Operation | Permission needed |
|---|---|
| `exchange_declare`, `exchange_delete` | `configure` on the exchange |
| `queue_declare`, `queue_delete` | `configure` on the queue |
| `queue_bind`, `queue_unbind` | `write` on the queue and `read` on the exchange |
| `basic_publish` | `write` on the exchange |
| `basic_get`, `basic_consume`, `queue_purge` | `read` on the queue |

The default exchange (the empty name) is called `amq.default` in permission checks.

## Setup

```python
sh("rabbitmqctl", "add_vhost", "shop")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "guest", ".*", ".*", ".*")   # a new vhost is empty for everyone
sh("rabbitmqctl", "add_user", "alice", "pw1")
sh("rabbitmqctl", "add_user", "bob", "pw2")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "alice", "^app\\..*", "^app\\..*", "^app\\..*")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "bob", "^$", "^$", "^app\\.read$")
sh("rabbitmqctl", "set_user_tags", "alice", "monitoring")
print(sh("rabbitmqctl", "list_permissions", "-p", "shop"))
```

A new vhost is empty for everyone, `guest` included: it needs permissions of its own (here, so that the administrative steps below work).
```text
Listing permissions for vhost "shop" ...
user	configure	write	read
alice	^app\..*	^app\..*	^app\..*
bob	^$	^$	^app\.read$
guest	.*	.*	.*
```

`alice` works only with `app.*` resources, `bob` can only read the queue `app.read`; the empty expression `^$` allows nothing.

## What happens on a refusal

```python
attempt("wrong password", lambda: conn("alice", "nope"))
attempt("unknown user", lambda: conn("carol", "x"))
attempt("alice on vhost '/' (no permissions)", lambda: conn("alice", "pw1", "/"))
```

```text
wrong password -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For
unknown user -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For
alice on vhost '/' (no permissions) -> ProbableAccessDeniedError ConnectionClosedByBroker: (530) "NOT_ALLOWED - access to vhost '/' refused for user 'alice'" (host='localhost'
```

- A wrong password and an unknown user give the **same** `403 ACCESS_REFUSED` error: the broker does not reveal whether a user exists.
- No permissions on a vhost is `530 NOT_ALLOWED` and the connection closes.

## Permissions on operations

```python
alice = conn("alice", "pw1")
bob = conn("bob", "pw2")

attempt("alice declares app.q", lambda: alice.channel().queue_declare("app.q", durable=True).method.queue)
attempt("alice declares other.q (outside regex)", lambda: alice.channel().queue_declare("other.q"))
attempt("bob declares app.read (no configure)", lambda: bob.channel().queue_declare("app.read"))

def publish_and_see(connection, exchange, key):
    ch = connection.channel()
    ch.basic_publish(exchange, key, b"x")
    time.sleep(0.5)
    return "channel open = " + str(ch.is_open)

attempt("bob publishes (no write)", lambda: publish_and_see(bob, "app.ex", "k"))
```

```text
alice declares app.q -> app.q
alice declares other.q (outside regex) -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'other.q' in vhost 'shop' refused for user 'alice'")
bob declares app.read (no configure) -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'app.read' in vhost 'shop' refused for user 'bob'")
bob publishes (no write) -> channel open = False
```

A permission violation closes the **channel** with `403 ACCESS_REFUSED`; the connection stays.

### Publishing to a queue through the default exchange

`basic_publish("", "app.read", …)` goes to the default exchange (`amq.default`) and needs the `write` permission on it. `alice`'s expression `^app\..*` does not cover it, so the channel closed with no error on the calling side:

```python
admin = pika.Connection(pika.ConnectionParameters("localhost", 5672, "shop", pika.PlainCredentials("guest", "guest")))
a = admin.channel()
a.exchange_declare("app.ex", "direct", durable=True)
a.queue_declare("app.read", durable=True)
a.queue_bind("app.read", "app.ex", "app.read")

def depth():
    return a.queue_declare("app.read", passive=True).method.message_count

print("publish to default exchange:", publish_and_see(alice, "", "app.read"))
print("publish to app.ex:", publish_and_see(alice, "app.ex", "app.read"), "depth =", depth())
sh("rabbitmqctl", "set_permissions", "-p", "shop", "alice", "^app\\..*", "^(app\\..*|amq\\.default)$", "^app\\..*")
time.sleep(1)
alice = conn("alice", "pw1")                              # permissions are cached per connection
print("after granting write on amq.default:", publish_and_see(alice, "", "app.read"), "depth =", depth())
```

```text
publish to default exchange: channel open = False
publish to app.ex: channel open = True depth = 1
after granting write on amq.default: channel open = True depth = 2
```

Publishing through `app.ex` (which matches the expression) worked; after the `amq.default` permission was granted, publishing straight to the queue worked too. **Publishing is asynchronous, so a refusal shows only as the channel closing** ([module 05](../05-reliability/advanced.en.md#errors-that-produce-no-confirm)).

## Tags and management

Tags (`monitoring`, `administrator`, …) determine access to the management plugin:

```python
def mgmt(user, pw):
    req = urllib.request.Request("http://localhost:15672/api/overview", headers={
        "Authorization": "Basic " + base64.b64encode(f"{user}:{pw}".encode()).decode()})
    try:
        return urllib.request.urlopen(req).status
    except urllib.error.HTTPError as e:
        return f"HTTP Error {e.code}"

for user, pw in (("alice", "pw1"), ("bob", "pw2"), ("guest", "guest")):
    print("mgmt", user, mgmt(user, pw))
```

```text
mgmt alice 200
mgmt bob HTTP Error 401
mgmt guest 200
```

A user tagged `monitoring` reads the API, a user with no tags is not admitted to the API (401), and `guest` has the tag `administrator`.

## The `guest` user

In the `rabbitmq:4-management` image the parameter `loopback_users` is empty (`{loopback_users,[]}`), so `guest`/`guest` is accepted from the host through the published port. **This is a teaching setup:** in a normal installation `guest` is allowed only from `localhost`, and in a production system it is removed or given another password.

The image puts `loopback_users.guest = false` into `/etc/rabbitmq/conf.d/10-defaults.conf`. With `loopback_users.guest = true` (the broker's own default) and an application restart, a `guest` login from the host through the published port is refused: `403 ACCESS_REFUSED`, and the log says `PLAIN login refused: user 'guest' can only connect via localhost` (verified). The documentation advises deleting `guest` in production and creating a separate user per application.

## Common beginner mistakes

- ❌ Leaving `guest`/`guest` → ✅ create your own users and delete `guest`.
- ❌ Granting `.*` everywhere → ✅ minimal regular expressions per application.
- ❌ One shared vhost for every application → ✅ vhosts for isolation.
- ❌ Forgetting the permission on `amq.default` when publishing straight to a queue → ✅ the `write` permission on it, or publish through your own exchange.
- ❌ Expecting an exception on a refused publish → ✅ watch for the channel closing.

## Related materials

- Next: [advanced theory](advanced.en.md) — TLS
- Before: [09 · Monitoring and operations](../09-monitoring/basics.en.md), [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md)
- Next module: [12 · Federation and Shovel](../12-federation-and-shovel/overview.en.md)
- Analogue in another track: [Linux](../../../linux/overview.en.md)

## Sources

- [Authentication, Authorisation, Access Control](https://www.rabbitmq.com/docs/access-control)
- [Virtual Hosts](https://www.rabbitmq.com/docs/vhosts)
- [Production Checklist](https://www.rabbitmq.com/docs/production-checklist)
