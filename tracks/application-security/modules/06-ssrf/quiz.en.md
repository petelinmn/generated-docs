---
title: "Quiz: SSRF"
lang: en
track: application-security
kind: module
doc: quiz
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: SSRF

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Who sends the request in SSRF?

- A) the victim's browser
- B) your server
- C) the attacker's computer directly
- D) a DNS server

<details><summary>Answer</summary>

**B.** The victim's browser is CSRF. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```python
from urllib.parse import urlsplit
print(urlsplit("https://api.example.com@evil.example/").hostname)
```

<details><summary>Answer</summary>

```text
evil.example
```

The part before `@` is a user name. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 The most reliable defence when there are three recipients

- A) a blocklist of addresses
- B) choosing by name from a list
- C) a URL prefix check
- D) HTTPS

<details><summary>Answer</summary>

**B.** The user does not set an address at all. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 Find the error

```python
ip = socket.gethostbyname(host)
if ipaddress.ip_address(ip).is_global:
    requests.get(f"https://{host}/")
```

<details><summary>Answer</summary>

The name is resolved twice and the answer may change in between; `gethostbyname` returns one IPv4 address, and redirects are not turned off. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does `HttpClient` do by default on a `302` response?

<details><summary>Answer</summary>

It follows `Location` itself and returns the response of the final address. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which addresses must not be treated as public? Choose all

- [ ] A) `10.0.0.5`
- [ ] B) `100.64.0.1`
- [ ] C) `169.254.169.254`
- [ ] D) `93.184.216.34`

<details><summary>Answer</summary>

**A, B, C.** → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does IMDSv2 give?

<details><summary>Answer</summary>

Reading metadata requires a token obtained by a `PUT` request with a header. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why limit response size and time?

<details><summary>Answer</summary>

So that a foreign server cannot take up memory and connections with an endless or slow response. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does `new Uri("http://2130706433/").Host` print?

<details><summary>Answer</summary>

```text
127.0.0.1
```

→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Is `ip.is_global` in Python enough?

<details><summary>Answer</summary>

No: multicast and NAT64 with an embedded internal address are also `is_global`. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why does an IP check in the app not work through a proxy?

<details><summary>Answer</summary>

The proxy resolves the name and connects, not the app. → [Expert theory](expert.en.md)

</details>
