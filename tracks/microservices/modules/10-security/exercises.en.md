---
title: "Exercises: Microservices security"
lang: en
track: microservices
kind: module
doc: exercises
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Microservices security

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Deny by default

**Task:** Implement `allowed(role, action)` from a table: `admin` may do everything, `customer` only `read`. Anything not in the table is denied.

**Expected result:**

admin delete: True, customer read: True, customer delete: False, guest read: False

<details><summary>Hint</summary>

Keep a dict of role -> set of actions; for an unknown role return an empty set.

</details>

<details><summary>Solution</summary>

```python
RULES = {"admin": {"read", "write", "delete"}, "customer": {"read"}}

def allowed(role, action):
    return action in RULES.get(role, set())

print("admin delete:", allowed("admin", "delete"), end=", ")
print("customer read:", allowed("customer", "read"), end=", ")
print("customer delete:", allowed("customer", "delete"), end=", ")
print("guest read:", allowed("guest", "read"))
```

```text
admin delete: True, customer read: True, customer delete: False, guest read: False
```

An unknown role gets an empty set of rights: deny by default.

</details>

## 2. 🟡 Checking expiry and audience

**Task:** Extend token validation: after the signature check `exp` (in seconds) and `aud`. For an expired and a foreign token print the reason.

**Expected result:**

ok | expired | wrong audience

<details><summary>Hint</summary>

Compare `exp` with the current time `now` (pass it as a parameter) and `aud` with the expected audience.

</details>

<details><summary>Solution</summary>

```python
def check(claims, now, audience):
    if claims["exp"] <= now:
        return "expired"
    if claims["aud"] != audience:
        return "wrong audience"
    return "ok"

now = 1000
print(check({"exp": 2000, "aud": "orders"}, now, "orders"), end=" | ")
print(check({"exp": 500, "aud": "orders"}, now, "orders"), end=" | ")
print(check({"exp": 2000, "aud": "payment"}, now, "orders"))
```

```text
ok | expired | wrong audience
```

The current time is passed as a parameter: the check is deterministic and easy to test.

</details>

## 3. 🔴 What to put in a token

**Task:** A team wants to put the full user profile and all permissions into a JWT for two years. Name the problems and propose a solution.

<details><summary>Hint</summary>

Think about revocation, token size and leakage.

</details>

<details><summary>Solution</summary>

Problems: the token cannot be revoked before expiry, so after a leak access stays open for two years; the profile in the token gets stale and bloats every request; a full set of permissions gives each service in the chain too much. Solution: a short-lived access token (minutes) with a refresh token, only an identifier and a narrow scope in the token, the rest obtained by services via the identifier, and permissions checked on their own side.

</details>
