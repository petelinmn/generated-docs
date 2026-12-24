---
title: "Microservices security"
lang: en
track: microservices
kind: module
doc: overview
slug: 10-security
part: 2
levels: [1, 2, 3, 4]
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Microservices security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Microservices have many boundaries: between the client and the gateway, between services, between a service and its database. The user is authenticated once at the entry and the identity is passed on in a signed token. Each service checks permissions itself, and trust between services is built on their own identities (mTLS), not on a position inside the internal network. Secrets are stored and rotated separately from code.

## Key ideas

- Authentication (who is it) happens at the entry; authorisation (what is allowed) in each service.
- A token is signed: signature verification detects forgery or modified content.
- The user identity is passed along with the request (identity propagation).
- Zero trust: the internal network is not considered safe, every call is verified.
- mTLS gives services their own identities and encrypts traffic between them.
- Secrets are not kept in code and images: a vault issues and rotates them.
- Least privilege: a service may call only those it needs.

## Minimal example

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

## When to use and when not

- ✅ Several services must know who the user is: a signed token.
- ✅ A service holds sensitive data: permission checks inside it.
- ❌ Do not rely on the perimeter: "everyone inside the network is ours" is a mistake.
- ❌ Do not store secrets in the repository and image variables.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | token, signature check, authorisation, zero trust on models |
| [2. Advanced](advanced.en.md) | OAuth2/OIDC, JWT, service-to-service, mTLS, secrets |
| [3. Expert](expert.en.md) | threats, rotation, JWT gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: observability](../09-observability/overview.en.md)
- Next module: [11 · Testing](../11-testing/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Infrastructure security](../../../infrastructure-security/overview.en.md)
- [Track glossary](../../glossary.en.md)
