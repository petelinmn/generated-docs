---
title: "Authentication and authorization"
lang: en
track: identity
kind: module
doc: overview
slug: 01-authn-vs-authz
part: 1
levels: [1, 2, 3, 4]
tags: [authentication, authorization, identity, factors, session, token, http-401-403]
versions: ".NET 11, Python 3.14, NIST SP 800-63B-4"
status: draft
updated: 2026-12-15
---

# Authentication and authorization

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Authentication (authn) answers "who is this", authorization (authz) answers "what is it allowed to do". They are two separate steps with separate errors: an unknown caller gets `401`, a known caller who is not allowed gets `403`. The state of a login is kept either on the server (a session) or inside the token itself.

## Key ideas

- Identity is who the subject is; authentication proves it, authorization decides what is allowed.
- A factor is a way to prove: knowledge (a password), possession (a key, a phone), inherence (a fingerprint). Multi-factor authentication means **different** factors: two passwords do not count.
- `401` — "could not establish who you are", the response must carry `WWW-Authenticate`; `403` — "you are known but not allowed".
- Authorization is checked on the server on **every** access to a resource; a hidden button in the UI does not replace it.
- A session keeps state on the server, a token carries it inside: each has its own trade-offs for revocation and scaling.
- The confidence in authentication is called an assurance level (AAL); the more valuable the resource, the higher the level needed.

## Minimal example

```python
USERS = {"token-ada": ("ada", "user")}

def handle(token, path):
    user = USERS.get(token)
    if user is None:
        return 401                      # authentication failed
    if path == "/admin" and user[1] != "admin":
        return 403                      # authorization failed
    return 200

print(handle(None, "/me"), handle("token-ada", "/admin"), handle("token-ada", "/me"))
```

```text
401 403 200
```

## When to use and when not to

- ✅ Always separate the steps: establish identity first, then check rights.
- ✅ Choose a session or a token deliberately, by revocation and scale requirements.
- ❌ Treat "the user is signed in" as enough to access any object.
- ❌ Check rights only in the UI.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | terms, factors, 401 versus 403, session and token |
| [2. Advanced](advanced.en.md) | principal and claims, assurance levels, where to check rights |
| [3. Expert](expert.en.md) | `NoResult` versus failure, re-authentication, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Next module: [Passwords and multi-factor authentication](../02-passwords-and-mfa/overview.en.md)
- - Access control and vulnerabilities: [Application security · access control](../../../application-security/modules/05-access-control/overview.en.md)
- - Password hashing and signatures: [Cryptography](../../../cryptography/overview.en.md)
- - In ASP.NET Core: [Authentication](../../../aspnet-core/modules/09-authentication/overview.en.md), [Authorization](../../../aspnet-core/modules/10-authorization/overview.en.md)
- - [Track glossary](../../glossary.en.md)
