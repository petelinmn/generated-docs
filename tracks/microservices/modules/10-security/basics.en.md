---
title: "Microservices security: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Microservices security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In a monolith protection sits at the application entry. In microservices a request passes a chain of services ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md), [03 · Service communication](../03-communication/overview.en.md)), and the question "who is this and what may they do?" arises in each. The module explains how to establish identity once, pass it on and not trust the internal network. By the end the reader can:

- explain the difference between authentication and authorisation;
- verify a signed token and see how forgery is caught;
- check permissions in a service, not only at the gateway;
- describe zero trust and the role of mTLS.

The module relies on the gateway and the entry to the system ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)), calls between services ([03 · Service communication](../03-communication/overview.en.md)) and request logs ([09 · Observability](../09-observability/overview.en.md)).

## Authentication and authorisation

An analogy: an office with badges. At the reception the identity is checked and a badge is issued (authentication). Then every door decides whether to admit the holder of this particular badge (authorisation).

- **Authentication** is who is calling.
- **Authorisation** is what that subject is allowed to do.

In microservices identity is verified **once at the entry** (the gateway), while permissions are checked **in each service** that owns the data.

```mermaid
flowchart LR
    C[Client + token] --> GW[Gateway: token check]
    GW -->|identity| O[Orders: permission check]
    O -->|identity| P[Payment: permission check]
```

## A signed token

After sign-in the client receives a **token**: a string with claims about them (`sub` is who, `role` is the role) and a signature. The signature is created by the issuing server with a key; any change to the content breaks it. A common format is **JWT** (JSON Web Token).

```python
# Token validation at the edge and identity propagation to internal services.
import hmac, hashlib, json, base64

SECRET = b"demo-secret"          # demo only: real systems use asymmetric keys from an identity provider

def b64(b): return base64.urlsafe_b64encode(b).decode().rstrip("=")
def unb64(s): return base64.urlsafe_b64decode(s + "=" * (-len(s) % 4))

def issue(claims):
    body = b64(json.dumps(claims).encode())
    sig = b64(hmac.new(SECRET, body.encode(), hashlib.sha256).digest())
    return f"{body}.{sig}"

def verify(token):
    body, sig = token.split(".")
    good = b64(hmac.new(SECRET, body.encode(), hashlib.sha256).digest())
    if not hmac.compare_digest(sig, good):
        raise PermissionError("bad signature")
    return json.loads(unb64(body))

def orders_service(user):                         # trusts the identity passed by the gateway
    return f"orders for {user['sub']} (role={user['role']})"

def gateway(token):
    try:
        user = verify(token)                      # authenticate once, at the edge
    except PermissionError as e:
        return f"401 {e}"
    return "200 " + orders_service(user)

t = issue({"sub": "ada", "role": "customer"})
print(gateway(t))
tampered = issue({"sub": "ada", "role": "customer"}).split(".")[0] + "." + "AAAA"
print(gateway(tampered))
forged_body = b64(json.dumps({"sub": "ada", "role": "admin"}).encode())
print(gateway(forged_body + "." + t.split(".")[1]))
```

Output:

```text
200 orders for ada (role=customer)
401 bad signature
401 bad signature
```

### Walkthrough

- A correct token passes: `200 orders for ada (role=customer)`. The gateway checked the signature once and passed a ready identity to `orders_service`.
- The first forgery replaced the signature (`401 bad signature`).
- The second changed the content: role `customer` to `admin`, with the signature left from the old body. The check found a mismatch (`401 bad signature`). This is the point of a signature: content cannot be changed unnoticed.
- In the example the signature is a shared secret (HMAC) only for clarity. In real systems tokens are signed by an identity provider (with an asymmetric key), and services verify the signature with the public key and cannot issue tokens themselves.
- Signatures are compared by a constant-time function (`compare_digest`) so that the check time does not leak information about the signature.

## Authorisation in each service

The gateway knows general rules but not whose order is requested. Only the orders service can decide whether `bob` may read `ada`'s order.

```python
# Authorization per service: the service checks the permission itself, not only the gateway.
def can(user, action, resource):
    if user["role"] == "admin":
        return True
    if action == "read" and resource["owner"] == user["sub"]:
        return True
    return False

order = {"id": 1, "owner": "ada"}
for user in ({"sub": "ada", "role": "customer"}, {"sub": "bob", "role": "customer"}, {"sub": "eve", "role": "admin"}):
    print(f"{user['sub']:4} read order 1 -> {can(user, 'read', order)}")
print("bob  delete order 1 ->", can({"sub": "bob", "role": "customer"}, "delete", order))
```

Output:

```text
ada  read order 1 -> True
bob  read order 1 -> False
eve  read order 1 -> True
bob  delete order 1 -> False
```

### Walkthrough

- The owner reads their own order (`ada ... True`), another customer cannot (`bob ... False`), an administrator can.
- Deletion is forbidden for a customer, even the owner: the rule lists explicitly what is allowed, and everything else is denied (**deny by default**).
- If you rely only on the gateway, a call to a service bypassing the gateway (from a compromised neighbour) passes without a check.

## Zero trust

The old idea: everyone inside the network is ours. If an attacker gets into one service, they roam freely among the others. **Zero trust** considers the internal network unsafe: every call is authenticated and authorised. Services identify each other by certificates; traffic is encrypted. A protocol with certificates on both sides is called **mTLS** (mutual TLS).

```python
# Zero trust inside the network: a service accepts calls only from allowed callers (mTLS identity model).
ALLOW = {"payment": {"orders"}, "stock": {"orders"}, "orders": {"gateway"}}

def call(caller, callee):
    if caller not in ALLOW.get(callee, set()):
        return f"{caller} -> {callee}: DENIED"
    return f"{caller} -> {callee}: ok"

print(call("gateway", "orders"))
print(call("orders", "payment"))
print(call("gateway", "payment"))       # skipping orders
print(call("stock", "payment"))         # a compromised service moving sideways
```

Output:

```text
gateway -> orders: ok
orders -> payment: ok
gateway -> payment: DENIED
stock -> payment: DENIED
```

### Walkthrough

- Only the defined paths are allowed: `gateway -> orders` and `orders -> payment`.
- The gateway cannot call payment directly (`DENIED`): the path must go through orders.
- A compromised `stock` cannot "move sideways" to payment (`DENIED`). The attack surface is limited by rules: the principle of **least privilege**.
- In real systems such rules are set by the platform or a service mesh ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)): the service identity is taken from a certificate, not from a header that is easy to forge.

## Secrets

Database passwords, keys, tokens are **secrets**. They are not kept in the repository, the image or variables visible to everyone. A secret store issues them to a service at start-up, restricts access and allows **rotation** (replacement without stopping). A leaked secret with rotation lives briefly.

## A scenario: a request's path through the defences

Let us follow the request "show my orders" from the client to the data and note where each check happens.

1. **The client signs in** at an identity provider and receives a short-lived access token with claims: who they are (`sub`), roles and an expiry.
2. **The request arrives at the gateway** with the token. The gateway checks the signature, expiry, issuer and audience. An expired or forged token gets a 401 and goes no further.
3. **The gateway passes the request to the orders service** over a protected channel (mTLS) and passes the user identity. The orders service checks not only the token but also that the caller is exactly the gateway, not an arbitrary service in the network.
4. **The orders service checks permissions**: a customer may read only their own orders. Even with a valid token a request for someone else's order is refused.
5. **The orders service goes to the database**, whose password it receives from the secret vault at start-up, not from code.
6. **The log**: the request and user identifiers are written to logs, but not the token and not personal data.

### Where the trust boundaries run

Every transition between network components is a boundary that needs its own check. The "entry" check at the gateway protects against external attacks; the check inside the service protects against a compromised neighbour; mTLS protects the channel; the secret vault protects credentials. No check replaces the others.

### Typical attacks and what counters them

| Threat | What helps |
|---|---|
| a forged token | signature verification, a fixed algorithm |
| a stolen token | a short lifetime, passing only over TLS |
| access to others' data (a substituted identifier in the request) | an owner check in the service |
| a compromised service roams the network | zero trust, explicit "who may call whom" permissions |
| a database password leaking from the repository | a secret vault, rotation |
| interception of traffic between services | mTLS |

### How service security differs from monolith security

In a monolith the permission check is usually one: at the application entry. Internal calls are function calls in one process and cannot be forged from outside. In microservices every internal call goes over the network, so it must be considered potentially untrusted. The number of boundaries grows, and so does the number of checks, hence the need for centralisation (a gateway, a mesh) and for shared token verification libraries ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)).

### What a beginner should do first

1. Do not keep secrets in code and images.
2. Verify tokens at the gateway and permissions in services.
3. Enable TLS between services (ideally mTLS).
4. Limit which services may call each other.
5. Do not write tokens and personal data to logs.

The rest — rotation, token exchange, detailed policies — is added as the system grows.

## When to use

| Situation | Approach |
|---|---|
| the user must be known in many services | a signed token, verified at the entry |
| a service owns sensitive data | authorisation inside the service |
| you fear lateral movement of an attacker | zero trust, mTLS, explicit permissions |
| a secret landed in the repository | revoke and replace, keep in a vault |
| not suitable: relying on the "internal network" | one breach opens everything |

Comparison of approaches:

| Criterion | Server-side session | Token (JWT) | A call to the issuing server on every request |
|---|---|---|---|
| where the check happens | a shared session store | locally by signature | the issuing server |
| load on a shared component | high | none | high |
| instant revocation | yes | no (until expiry) | yes |
| fits microservices | rarely | yes | sometimes (opaque tokens) |

Identity management and the OAuth 2.0/OIDC protocols are in the [identity track](../../../identity/overview.en.md).

## Try it yourself

1. What happens if the owner check is removed from `can`, leaving only the role?
2. Add a `shipping` call to `payment` to the permissions. How does the output change?
3. Why can a signature not be replaced by simply encrypting the token content?

<details><summary>Answers</summary>

1. A customer without the administrator role cannot read anything at all, not even their own orders, because the ownership rule is gone.
2. The `shipping -> payment` call becomes allowed (`ok`), the other paths stay denied: the rules are explicit.
3. Encryption hides the content but guarantees neither its integrity nor its origin; a signature proves that the token was issued by the key holder and not modified.

</details>

## Common beginner mistakes

- ❌ Trusting any request from "inside".
- ❌ Checking permissions only at the gateway.
- ❌ Keeping secrets in code and in the repository.
- ❌ Long-lived tokens without revocation.
- ❌ Writing tokens and personal data to logs.

## Summary

- Authentication happens once at the entry, authorisation in every service.
- A signed token cannot be modified unnoticed; the signature is verified at the entry.
- The internal network gives no trust: every call is verified (zero trust, mTLS).
- Permissions are minimal and explicit: deny by default.
- Secrets are stored and rotated separately.

**Next:** how to verify such a system with tests is in module [11 · Testing](../11-testing/overview.en.md).

## Related materials

- [Previous module: observability](../09-observability/overview.en.md)
- Next module: [11 · Testing](../11-testing/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Infrastructure security](../../../infrastructure-security/overview.en.md)

## Sources

- [OWASP. Microservices Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Microservices_Security_Cheat_Sheet.html)
- [RFC 7519. JSON Web Token](https://www.rfc-editor.org/rfc/rfc7519)
- [NIST SP 800-207. Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Microsoft. Security considerations for microservices](https://learn.microsoft.com/azure/architecture/microservices/design/api-design#security)
