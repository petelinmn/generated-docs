---
title: "Security: advanced"
lang: en
track: rabbitmq
kind: module
doc: advanced
slug: 11-security
part: 3
tags: [rabbitmq, security, tls, certificates, openssl, ssl-options, change-password]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The code was run on RabbitMQ 4.4.1 (Docker) with pika 1.5.0 and Python with OpenSSL 3.5. The certificates below are **disposable teaching ones** (valid 2 days); for a production system use your own certificate authority.

## Why TLS

Without TLS the password and messages cross the network in plain text. TLS encrypts the connection and lets the client verify it is talking to the real broker.

## Teaching certificates

A certificate authority (CA) and a server certificate for `localhost`. Verifying clients (Python included) need extensions: on the CA `basicConstraints` and `keyUsage`, on the server `subjectAltName`, `keyUsage`, `extendedKeyUsage`.

```bash
openssl req -x509 -newkey rsa:2048 -nodes -keyout ca.key -out ca.pem -days 2 \
  -subj "/CN=TestCA" -addext "basicConstraints=critical,CA:TRUE" \
  -addext "keyUsage=critical,keyCertSign,cRLSign" -addext "subjectKeyIdentifier=hash"
openssl req -newkey rsa:2048 -nodes -keyout server.key -out server.csr -subj "/CN=localhost"
printf "subjectAltName=DNS:localhost,IP:127.0.0.1\nkeyUsage=critical,digitalSignature,keyEncipherment\nextendedKeyUsage=serverAuth\nauthorityKeyIdentifier=keyid\nsubjectKeyIdentifier=hash\n" > ext.cnf
openssl x509 -req -in server.csr -CA ca.pem -CAkey ca.key -CAcreateserial -out server.pem -days 2 -extfile ext.cnf
```

> Python rejected the first CA, which lacked the `keyUsage` extension: `CA cert does not include key usage extension`. Strict certificate verification in modern Python requires these extensions; do not weaken it (`VERIFY_X509_STRICT`) — fix the certificate.

## Broker configuration

The file `/etc/rabbitmq/conf.d/20-tls.conf`:

```ini
listeners.ssl.default = 5671
ssl_options.cacertfile = /certs/ca.pem
ssl_options.certfile   = /certs/server.pem
ssl_options.keyfile    = /certs/server.key
ssl_options.verify     = verify_none
ssl_options.fail_if_no_peer_cert = false
```

The certificates were put into the container with `docker cp`. Checking the listeners:

```text
Interface: [::], port: 5672, protocol: amqp, purpose: AMQP 0-9-1 and AMQP 1.0
Interface: [::], port: 5671, protocol: amqp/ssl, purpose: AMQP 0-9-1 and AMQP 1.0 over TLS
```

`verify_none` means the broker does not demand a certificate from the client (the client verifies the broker, the broker does not verify the client).

## The client

```python
import ssl

def tls_conn(ctx, host="localhost", credentials=None):
    kw = {"credentials": credentials} if credentials else {}
    c = pika.Connection(pika.ConnectionParameters(
        "localhost", 5671, "/", ssl_options=pika.SSLOptions(ctx, host), **kw))
    return f"ok, open: {c.is_open}"

ctx = ssl.create_default_context(cafile="tls/ca.pem")
attempt("TLS with CA verification", lambda: tls_conn(ctx))
attempt("unknown CA", lambda: tls_conn(ssl.create_default_context()))            # only system CAs
attempt("wrong hostname", lambda: tls_conn(ctx, "wrong.example"))
attempt("plain AMQP to TLS port", lambda: pika.Connection(pika.ConnectionParameters(
    "localhost", 5671, "/", connection_attempts=1, socket_timeout=3)))
```

```text
TLS with CA verification -> ok, open: True
unknown CA -> AMQPConnectionWorkflowFailed
wrong hostname -> AMQPConnectionWorkflowFailed
plain AMQP to TLS port -> IncompatibleProtocolError StreamLostError: ('Transport indicated EOF',) (host='localhost', port=5671)
```

- With verification against our CA and the right host name the connection opened.
- A context without our CA (system authorities only) rejected the broker's certificate.
- A wrong host name (`wrong.example`) was rejected: the name is checked against `subjectAltName`.
- Plain AMQP to the TLS port does not work.

Never disable verification (`ssl._create_unverified_context`) in a production system: encryption without verification does not protect against server impersonation.

## Mutual authentication (mutual TLS)

To make the broker require a certificate from the client too, issue a client certificate from the same CA:

```bash
openssl req -newkey rsa:2048 -nodes -keyout client.key -out client.csr -subj "/CN=alice-cert"
printf "keyUsage=critical,digitalSignature\nextendedKeyUsage=clientAuth\nauthorityKeyIdentifier=keyid\nsubjectKeyIdentifier=hash\n" > cext.cnf
openssl x509 -req -in client.csr -CA ca.pem -CAkey ca.key -CAcreateserial -out client.pem -days 2 -extfile cext.cnf
```

Two lines change in the broker configuration:

```ini
ssl_options.verify     = verify_peer
ssl_options.fail_if_no_peer_cert = true
```

```python
ctx_client = ssl.create_default_context(cafile="tls/ca.pem")
ctx_client.load_cert_chain("tls/client.pem", "tls/client.key")
attempt("mutual TLS: client without certificate", lambda: tls_conn(ctx))
attempt("mutual TLS: client with certificate", lambda: tls_conn(ctx_client))
```

```text
mutual TLS: client without certificate -> IncompatibleProtocolError StreamLostError: ("Stream connection lost: SSLError(1, '[SSL: TLSV13_ALERT_CERTIFICATE_REQUIRED] tls
mutual TLS: client with certificate -> ok, open: True
```

The client without a certificate got `TLSV13_ALERT_CERTIFICATE_REQUIRED`, the one with a certificate connected (verified).

## Logging in with a certificate

The `rabbitmq_auth_mechanism_ssl` plugin lets the certificate be the only credential: the `EXTERNAL` mechanism ignores the password, and the user name is taken from the certificate (`ssl_cert_login_from`: `distinguished_name` by default, `common_name`, `subject_alternative_name`). Add to the configuration:

```ini
ssl_cert_login_from = common_name
auth_mechanisms.1 = EXTERNAL
auth_mechanisms.2 = PLAIN
```

```python
sh("rabbitmq-plugins", "enable", "rabbitmq_auth_mechanism_ssl")
sh("rabbitmqctl", "add_user", "alice-cert", "unused")
sh("rabbitmqctl", "clear_password", "alice-cert")                  # the certificate is the only credential
sh("rabbitmqctl", "set_permissions", "-p", "/", "alice-cert", ".*", ".*", ".*")
# (restart the application after changing the configuration file)

external = pika.credentials.ExternalCredentials()
attempt("certificate login (EXTERNAL)", lambda: tls_conn(ctx_client, credentials=external))
```

```text
certificate login (EXTERNAL) -> ok, open: True
```

The broker saw the connection of user `alice-cert` (in the API: `user: alice-cert`, verified).

## TLS versions

Versions are limited with `ssl_options.versions`:

```ini
ssl_options.versions.1 = tlsv1.3
```

```python
def limited(max_version):
    c = ssl.create_default_context(cafile="tls/ca.pem")
    c.load_cert_chain("tls/client.pem", "tls/client.key")
    c.maximum_version = max_version
    return tls_conn(c, credentials=external)

attempt("server TLS 1.3 only, client up to TLS 1.2", lambda: limited(ssl.TLSVersion.TLSv1_2))
attempt("server TLS 1.3 only, client up to TLS 1.3", lambda: limited(ssl.TLSVersion.TLSv1_3))
```

```text
server TLS 1.3 only, client up to TLS 1.2 -> AMQPConnectionWorkflowFailed
server TLS 1.3 only, client up to TLS 1.3 -> ok, open: True
```

Cipher suites were not examined here; per the documentation TLS 1.3 and TLS 1.2 are enabled by default on Erlang 26 and 27.

The management port (15671) and inter-node traffic are encrypted by separate settings (see the [documentation](https://www.rabbitmq.com/docs/ssl)); they were not configured here.

## Changing a password and revoking access

A password change and revoking access act differently:

```python
def alive(c):
    try:
        c.channel().queue_declare("app.q", passive=True)
        return True
    except Exception:
        return False

sh("rabbitmqctl", "add_user", "dave", "pw3")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "dave", "^app\\..*", "^app\\..*", "^app\\..*")
sessions = {name: conn("dave", "pw3") for name in ("password", "permissions", "deleted")}
sh("rabbitmqctl", "change_password", "dave", "newpw")
print("after change_password: still open =", sessions["password"].is_open)
print("                       new login:", "ok" if conn("dave", "newpw").is_open else "?")
sh("rabbitmqctl", "clear_permissions", "-p", "shop", "dave")
time.sleep(1)
print("after clear_permissions: still open =", sessions["permissions"].is_open, "| operation allowed =", alive(sessions["permissions"]))
sh("rabbitmqctl", "delete_user", "dave")
time.sleep(2)
print("after delete_user: open =", [c.is_open for c in sessions.values()])
```

```text
after change_password: still open = True
                       new login: ok
after clear_permissions: still open = True | operation allowed = False
after delete_user: open = [False, False, False]
```

- **A password change** (`change_password`): a new login needs the new password, but an already open connection stays. After a change the documentation suggests closing connections with `close_all_user_connections`.
- **Clearing permissions** (`clear_permissions`): the connection stays, but operations stop being allowed (in the test within a second; the documentation warns that because of a cache it may take a while).
- **Deleting a user** (`delete_user`): all of its connections are closed (verified). This is the recommended way to revoke access.

## Best practices

- TLS on client and inter-node connections and on management.
- Verify the certificate and the host name in the client.
- A separate user and vhost per application; minimal regular expressions.
- Delete `guest`; secrets (passwords, keys) stay out of code and the repository.
- Certificates with a limited lifetime and automatic renewal.
- Restrict the broker's ports by network: management and the inter-node port do not belong on the internet.

## Common mistakes

- ❌ Disabling certificate verification in the client → ✅ plug in your own CA.
- ❌ A CA without `keyUsage` → ✅ the required extensions.
- ❌ Keeping a key in the repository → ✅ a secret store.
- ❌ Exposing port 5672 to the internet → ✅ TLS 5671 and network restrictions.
- ❌ Believing TLS replaces permissions → ✅ you need both.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [09 · Monitoring](../09-monitoring/advanced.en.md) — the management and Prometheus ports
- Next module: [12 · Federation and Shovel](../12-federation-and-shovel/overview.en.md)

## Sources

- [TLS Support](https://www.rabbitmq.com/docs/ssl)
- [Authentication, Authorisation, Access Control](https://www.rabbitmq.com/docs/access-control)
- [Troubleshooting TLS](https://www.rabbitmq.com/docs/troubleshooting-ssl)
