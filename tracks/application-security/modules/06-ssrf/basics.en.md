---
title: "SSRF: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# SSRF: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** HTTP, DNS, IP addresses · **Time:** ~1.5 h

## Why it matters

An app offers to "load an avatar from a link". The server downloads whatever it is given. Instead of a picture one can give `http://localhost:8080/admin` or the cloud metadata address `http://169.254.169.254/`, and the request goes from inside the network.

```mermaid
flowchart LR
    A[Attacker] -->|URL| S[Your server] -->|request| I[Internal service]
```

## Blind SSRF

The answer does not have to be shown to the attacker: timing, an error or a hit on the attacker's server shows that the request arrived. Actions triggered by `GET` happen without any answer.

## Defence by list

If the recipients are few and known, the user chooses a name from a list, not an address:

```python
TARGETS = {"billing": "https://billing.example.com/hook", "crm": "https://crm.example.com/hook"}

def target_url(name):
    return TARGETS.get(name)

print(target_url("crm"))
print(target_url("http://169.254.169.254/"))
```

```text
https://crm.example.com/hook
None
```

## Parsing the URL

A string may look like "ours" and lead to a foreign host:

```python
from urllib.parse import urlsplit

for u in ["https://api.example.com@evil.example/", "https://evil.example#@api.example.com", "https://api.example.com.evil.example/"]:
    print(u, urlsplit(u).hostname)
```

```text
https://api.example.com@evil.example/ evil.example
https://evil.example#@api.example.com evil.example
https://api.example.com.evil.example/ api.example.com.evil.example
```

Compare the whole parsed host, and allow only the `https` scheme (or `http` if needed). The same parser must do the check and send the request.

## Beginner mistakes

- ❌ `url.startswith("https://api.example.com")` → ✅ compare the host.
- ❌ Blocking only `localhost` and `127.0.0.1` → ✅ allow what is known.
- ❌ Showing the whole response or error to the user → ✅ return only what is needed.

## Related materials

- [HTTP](../../../networks/modules/05-http/overview.en.md)
- [IP addressing](../../../networks/modules/02-ip-and-routing/overview.en.md)

## Sources

- [OWASP: SSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
- [MITRE: CWE-918](https://cwe.mitre.org/data/definitions/918.html)
