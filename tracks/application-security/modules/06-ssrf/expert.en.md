---
title: "SSRF: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# SSRF: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Between the string and the connection there are several stages, and each may read the address its own way.

```mermaid
flowchart LR
    U[URL string] --> P[URL parser] --> D[DNS] --> IP[IP address] --> C[Connect] --> R[Redirect?] --> P
```

## Reference

### Ranges that must not be a target

| Range | What it is |
|---|---|
| `127.0.0.0/8`, `::1` | loopback |
| `10/8`, `172.16/12`, `192.168/16`, `fc00::/7` | private networks |
| `169.254.0.0/16`, `fe80::/10` | link-local, including metadata |
| `100.64.0.0/10` | CGNAT |
| `0.0.0.0/8`, `::` | "this host" |
| `224.0.0.0/4`, `ff00::/8` | multicast |
| `::ffff:0:0/96`, `64:ff9b::/96`, `2002::/16` | IPv6 with an embedded IPv4 |

### Where a URL may turn up

Webhooks, download by link, link previews, RSS and file import, PDF generation from HTML, SVG and XML with external references, integration settings.

## Gotchas

### One target, different spellings

```csharp
foreach (var u in new[] { "http://2130706433/", "http://127.1/", "https://api.example.com@evil.example/", "http://[::ffff:127.0.0.1]/" })
    Console.WriteLine($"{u} host={new Uri(u).Host} loopback={new Uri(u).IsLoopback}");
```

```text
http://2130706433/ host=127.0.0.1 loopback=True
http://127.1/ host=127.0.0.1 loopback=True
https://api.example.com@evil.example/ host=evil.example loopback=False
http://[::ffff:127.0.0.1]/ host=[::ffff:127.0.0.1] loopback=True
```

A string check for `127.0.0.1` lets the first two through. `IPAddress.TryParse` accepts such forms too:

```csharp
foreach (var s in new[] { "127.1", "2130706433", "0x7f000001", "017700000001" })
    Console.WriteLine($"{s} -> {IPAddress.Parse(s)}");
```

```text
127.1 -> 127.0.0.1
2130706433 -> 127.0.0.1
0x7f000001 -> 127.0.0.1
017700000001 -> 127.0.0.1
```

### is_global does not mean "safe"

```python
import ipaddress

for a in ["224.0.0.1", "64:ff9b::7f00:1"]:
    ip = ipaddress.ip_address(a)
    print(a, ip.is_global, ip.is_multicast)
```

```text
224.0.0.1 True True
64:ff9b::7f00:1 True False
```

Multicast and NAT64 with `127.0.0.1` inside pass the `is_global` check. They have to be rejected separately.

### A proxy changes the picture

If the client goes through a proxy, the proxy resolves DNS and the address check in the app sees nothing. Either turn the proxy off or filter on it.

## Trade-offs and alternatives

- An allowlist is reliable but does not fit when the client sets the address (webhooks).
- IP filtering in the app is flexible but easy to leave incomplete; an outbound proxy with rules is easier to verify.
- Isolating the fetcher in a separate network protects against parsing mistakes too.
- Network policies do not protect against requests to itself over loopback.

## Interview questions

**1. What is SSRF?**

<details><summary>Answer</summary>

The attacker makes the server send a request to an address of their choosing.

</details>

**2. How does blind SSRF differ from the ordinary kind?**

<details><summary>Answer</summary>

The attacker does not see the response and judges by side effects.

</details>

**3. Why is a blocklist of addresses weak?**

<details><summary>Answer</summary>

Many spellings of one address, special ranges, redirects and DNS.

</details>

**4. What is DNS rebinding?**

<details><summary>Answer</summary>

The name resolves to a public address during the check and to an internal one on connect.

</details>

**5. How do you defend against it?**

<details><summary>Answer</summary>

Check and use the same resolution result: connect to the checked IP.

</details>

**6. Why are redirects dangerous?**

<details><summary>Answer</summary>

The first address is checked while the client moves to the second.

</details>

**7. Why IMDSv2?**

<details><summary>Answer</summary>

It requires a token via `PUT` with a header, which simple SSRF usually cannot do.

</details>

**8. Which OWASP Top 10:2025 category does SSRF belong to?**

<details><summary>Answer</summary>

A01 Broken Access Control.

</details>

**9. Which app features should be checked first?**

<details><summary>Answer</summary>

Everything that accepts a URL: webhooks, import, preview, document generation.

</details>

**10. Is HTTPS enough?**

<details><summary>Answer</summary>

No: HTTPS protects the channel, not the choice of recipient.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| known recipients | choose by name from a list |
| foreign addresses | only `https`, check the IP on connect |
| redirects | turn off |
| network | outbound proxy, deny internal ranges |
| cloud | IMDSv2, minimal role permissions |

## Related materials

- [DNS](../../../networks/modules/04-dns/overview.en.md)
- [Cloud identity and access](../../../cloud/modules/02-identity-and-access/overview.en.md)

## Sources

- [OWASP Top 10:2025, A01](https://owasp.org/Top10/2025/A01_2025-Broken_Access_Control/)
- [IANA: IPv4 Special-Purpose Address Registry](https://www.iana.org/assignments/iana-ipv4-special-registry/iana-ipv4-special-registry.xhtml)
- [IANA: IPv6 Special-Purpose Address Registry](https://www.iana.org/assignments/iana-ipv6-special-registry/iana-ipv6-special-registry.xhtml)
