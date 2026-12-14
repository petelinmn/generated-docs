---
title: "Exercises: secrets and configuration"
lang: en
track: application-security
kind: module
doc: exercises
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: secrets and configuration

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Required settings

**Task:** from an environment dictionary check that `DB_URL` and `API_KEY` are set; list the missing ones without printing values.

**Expected result:**

```text
missing: API_KEY
ok
```

<details><summary>Hint</summary>

An empty string counts as missing too.

</details>

<details><summary>Solution</summary>

```python
REQUIRED = ["DB_URL", "API_KEY"]

def check(env):
    missing = [name for name in REQUIRED if not env.get(name)]
    return "missing: " + ", ".join(missing) if missing else "ok"

print(check({"DB_URL": "postgres://db", "API_KEY": ""}))
print(check({"DB_URL": "postgres://db", "API_KEY": "x"}))
```

A start-up check turns a silent mistake into an explicit one.

</details>

## 2. 🟡 A mask in configuration output

**Task:** print the settings, replacing values of keys that contain `password`, `secret`, `key` or `token`.

**Expected result:**

```text
{'host': 'db', 'db_password': '***', 'ApiKey': '***'}
```

<details><summary>Hint</summary>

Compare the name in lower case.

</details>

<details><summary>Solution</summary>

```python
HIDDEN = ("password", "secret", "key", "token")

def masked(config):
    return {k: "***" if any(word in k.lower() for word in HIDDEN) else v for k, v in config.items()}

print(masked({"host": "db", "db_password": "s3cr3t", "ApiKey": "abc"}))
```

A list by names is not all-powerful: it misses a password inside a connection string. Printing only allowed keys is safer.

</details>

## 3. 🟡 A simple secret scanner

**Task:** find in a text lines like `API_KEY = "…"` and `sk_live_…` keys; print the line numbers.

**Expected result:**

```text
[2, 3]
```

<details><summary>Hint</summary>

Two regular expressions; `enumerate(..., 1)`.

</details>

<details><summary>Solution</summary>

```python
import re

PATTERNS = [re.compile(r"(?i)(api_key|password|secret)\s*=\s*[\"'][^\"']{6,}[\"']"), re.compile(r"sk_live_[A-Za-z0-9]+")]

def scan(text):
    return [n for n, line in enumerate(text.splitlines(), 1) if any(p.search(line) for p in PATTERNS)]

sample = 'password = os.environ["DB_PASSWORD"]\nAPI_KEY = "abcdef123456"\nurl = "https://x?k=sk_live_demo123"'
print(scan(sample))
```

Ready-made scanners know hundreds of formats and check history; your own is only good for understanding the principle.

</details>

## 4. 🔴 Two valid keys

**Task:** check a received key against the list of valid ones in constant time.

**Expected result:**

```text
True True False
```

<details><summary>Hint</summary>

Store hashes and compare them with `hmac.compare_digest`.

</details>

<details><summary>Solution</summary>

```python
import hashlib, hmac

def digest(key):
    return hashlib.sha256(key.encode()).digest()

ACTIVE = [digest("old-key"), digest("new-key")]

def valid(key):
    d = digest(key)
    results = [hmac.compare_digest(d, known) for known in ACTIVE]
    return any(results)

print(valid("old-key"), valid("new-key"), valid("guess"))
```

SHA-256 is fine here because the key is long and random; human passwords need a slow function.

</details>
