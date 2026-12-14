---
title: "Exercises: cross-site requests"
lang: en
track: application-security
kind: module
doc: exercises
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Exercises: cross-site requests

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Request filter

**Task:** from the method and headers, decide whether to let a request through. Let safe methods through. For the rest: if `Sec-Fetch-Site` is present, only `same-origin` and `none` are allowed; otherwise, if `Origin` is present, it must equal `https://app.example`; otherwise let it through.

**Expected result:**

```text
True
False
False
True
```

<details><summary>Hint</summary>

Three checks in order, each ending with `return`.

</details>

<details><summary>Solution</summary>

```python
def allowed(method, headers):
    if method in ("GET", "HEAD", "OPTIONS", "TRACE"):
        return True
    site = headers.get("Sec-Fetch-Site")
    if site is not None:
        return site in ("same-origin", "none")
    origin = headers.get("Origin")
    return origin is None or origin == "https://app.example"

print(allowed("GET", {"Sec-Fetch-Site": "cross-site"}))
print(allowed("POST", {"Sec-Fetch-Site": "same-site"}))
print(allowed("POST", {"Origin": "https://evil.example"}))
print(allowed("POST", {}))
```

A request without either header did not come from a modern browser, so CSRF does not apply to it.

</details>

## 2. 🟡 Session cookie

**Task:** build a `Set-Cookie` header for a session cookie with the `__Host-` prefix that a script cannot read and that is not sent with foreign `POST` requests.

**Expected result:**

```text
__Host-session=abc; Path=/; Secure; HttpOnly; SameSite=Lax
```

<details><summary>Hint</summary>

`__Host-` cannot have a `Domain`.

</details>

<details><summary>Solution</summary>

```python
def session_cookie(value):
    return f"__Host-session={value}; Path=/; Secure; HttpOnly; SameSite=Lax"

print(session_cookie("abc"))
```

`Lax` keeps link navigation working; add a token for especially important actions.

</details>

## 3. 🟡 Choosing the origin for CORS

**Task:** a function receives `Origin` and returns response headers. Two exact origins are allowed, credentials are on.

**Expected result:**

```text
{'Access-Control-Allow-Origin': 'https://app.example', 'Access-Control-Allow-Credentials': 'true', 'Vary': 'Origin'}
{'Vary': 'Origin'}
```

<details><summary>Hint</summary>

A set and an `in` check; `Vary` is needed in both cases.

</details>

<details><summary>Solution</summary>

```python
ALLOWED = {"https://app.example", "https://admin.example"}

def cors_headers(origin):
    headers = {}
    if origin in ALLOWED:
        headers["Access-Control-Allow-Origin"] = origin
        headers["Access-Control-Allow-Credentials"] = "true"
    headers["Vary"] = "Origin"
    return headers

print(cors_headers("https://app.example"))
print(cors_headers("https://app.example.evil.net"))
```

`Vary: Origin` stops a cache from giving the answer for one origin to another.

</details>

## 4. 🔴 A token with a lifetime

**Task:** add the issue time to a signed CSRF token and reject tokens older than 3600 seconds. Pass the time as a parameter.

**Expected result:**

```text
True
False
False
```

<details><summary>Hint</summary>

The time must be part of the signed string, otherwise it can be replaced.

</details>

<details><summary>Solution</summary>

```python
import hashlib, hmac

KEY = b"demo-key-load-it-from-a-secret-store"

def sign(session_id, issued):
    return hmac.new(KEY, f"{session_id}!{issued}".encode(), hashlib.sha256).hexdigest()

def issue(session_id, now):
    return f"{now}.{sign(session_id, now)}"

def check(session_id, token, now):
    issued, _, mac = token.partition(".")
    if not issued.isdecimal() or not hmac.compare_digest(mac.encode(), sign(session_id, issued).encode()):
        return False
    return 0 <= now - int(issued) <= 3600

t = issue("alice", 1000)
print(check("alice", t, 1500))
print(check("alice", t, 5000))
print(check("alice", "4000." + t.partition(".")[2], 5000))
```

The signature is checked before the age, and the comparison takes constant time.

</details>
