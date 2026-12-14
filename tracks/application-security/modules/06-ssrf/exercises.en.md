---
title: "Exercises: SSRF"
lang: en
track: application-security
kind: module
doc: exercises
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: SSRF

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Allowed host

**Task:** allow only `https` and the exact hosts `api.example.com` and `files.example.com`.

**Expected result:**

```text
True False False False
```

<details><summary>Hint</summary>

`urlsplit(url).hostname` and a set.

</details>

<details><summary>Solution</summary>

```python
from urllib.parse import urlsplit

ALLOWED = {"api.example.com", "files.example.com"}

def allowed(url):
    p = urlsplit(url)
    return p.scheme == "https" and p.hostname in ALLOWED and p.port in (None, 443)

print(allowed("https://api.example.com/v1"), allowed("http://api.example.com/"),
      allowed("https://api.example.com@evil.example/"), allowed("https://api.example.com:8443/"))
```

The port is part of the target too: another service may sit on a neighbouring port.

</details>

## 2. 🟡 Public addresses only

**Task:** write `is_public(address)` that rejects private, multicast and IPv6 with an embedded IPv4.

**Expected result:**

```text
True False False False False False
```

<details><summary>Hint</summary>

An IPv6 object has `ipv4_mapped` and `sixtofour`; check the NAT64 range with `ip_network`.

</details>

<details><summary>Solution</summary>

```python
import ipaddress

NAT64 = ipaddress.ip_network("64:ff9b::/96")

def is_public(address):
    ip = ipaddress.ip_address(address)
    if ip.version == 6 and (ip.ipv4_mapped or ip.sixtofour or ip in NAT64):
        return False
    return ip.is_global and not ip.is_multicast

print(*(is_public(a) for a in ["93.184.216.34", "10.0.0.5", "224.0.0.1", "64:ff9b::7f00:1", "::ffff:8.8.8.8", "100.64.0.1"]))
```

Such IPv6 addresses are rejected even with a public IPv4 inside: it is simpler and safer.

</details>

## 3. 🟡 All addresses of a name

**Task:** a function receives the list of addresses a name resolved to. Allow the connection only if the list is not empty and all addresses are public.

**Expected result:**

```text
True False False
```

<details><summary>Hint</summary>

`all` of an empty list is `True`.

</details>

<details><summary>Solution</summary>

```python
import ipaddress

def may_connect(addresses):
    return bool(addresses) and all(ipaddress.ip_address(a).is_global for a in addresses)

print(may_connect(["93.184.216.34"]), may_connect(["93.184.216.34", "127.0.0.1"]), may_connect([]))
```

One internal address in the answer is a reason to reject it all: the client may pick exactly that one.

</details>

## 4. 🔴 Redirects by hand

**Task:** follow redirects yourself (at most 3), checking every address. A dictionary of answers replaces the network.

**Expected result:**

```text
ok
blocked: http://169.254.169.254/
too many redirects
```

<details><summary>Hint</summary>

The check must be inside the loop, before the "request".

</details>

<details><summary>Solution</summary>

```python
from urllib.parse import urlsplit

WEB = {"https://a.example/": "https://b.example/", "https://b.example/": "ok",
       "https://c.example/": "http://169.254.169.254/", "https://d.example/": "https://d.example/"}
ALLOWED = {"a.example", "b.example", "c.example", "d.example"}

def fetch(url, limit=3):
    for _ in range(limit + 1):
        p = urlsplit(url)
        if p.scheme != "https" or p.hostname not in ALLOWED:
            return f"blocked: {url}"
        answer = WEB[url]
        if not answer.startswith("http"):
            return answer
        url = answer
    return "too many redirects"

for start in ["https://a.example/", "https://c.example/", "https://d.example/"]:
    print(fetch(start))
```

In a real client turn automatic redirects off and repeat the same checks as for the first address.

</details>
