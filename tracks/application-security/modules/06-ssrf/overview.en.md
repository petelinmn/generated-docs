---
title: "SSRF"
lang: en
track: application-security
kind: module
doc: overview
slug: 06-ssrf
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# SSRF

🌐 [Русский](overview.ru.md) · **English**

## In short

SSRF (server-side request forgery) is when foreign input decides where your server's request goes. The server sees what is unreachable from outside: internal services and cloud metadata. The reliable defence is not to accept an address at all, or to pick it from your own list.

## Key ideas

- Webhooks, downloading an image by link, previews and import by URL are dangerous.
- An allowlist of hosts beats a blocklist.
- Check the address after DNS resolution and connect to exactly the checked one.
- Turn redirects off or check each one.
- Network rules and IMDSv2 limit the damage.

## Minimal example

```python
import ipaddress

for a in ["93.184.216.34", "127.0.0.1", "169.254.169.254"]:
    print(a, ipaddress.ip_address(a).is_global)
```

```text
93.184.216.34 True
127.0.0.1 False
169.254.169.254 False
```

## When to apply it and when not

- ✅ Wherever the server calls an address the user can influence.
- ❌ Do not rely only on checking the URL string.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | how the server becomes a proxy, allowlists of addresses |
| [2. Advanced theory](advanced.en.md) | redirects, checking the IP at connect time, cloud metadata |
| [3. Expert theory](expert.en.md) | special address ranges, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 06-ssrf level 5` |
| 6. Tests | not created yet — `/learn application-security 06-ssrf level 6` |

## Related materials

- Prerequisites: [05 · Access control](../05-access-control/overview.en.md), [DNS](../../../networks/modules/04-dns/overview.en.md)
- Architecture: [security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)
- Agents with network access: [LLM security](../../../llm/modules/16-security/overview.en.md)
- Next step: [07 · Files and paths](../07-files-and-paths/overview.en.md)
- ASP.NET Core: [Outgoing HTTP calls](../../../aspnet-core/modules/13-http-clients/overview.en.md)
