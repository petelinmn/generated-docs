---
title: "Quiz: cross-site requests"
lang: en
track: application-security
kind: module
doc: quiz
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Quiz: cross-site requests

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 `https://app.example.com` and `https://api.example.com` have

- A) one origin and one site
- B) different origins, one site
- C) one origin, different sites
- D) different origins and sites

<details><summary>Answer</summary>

**B.** The hosts differ, the registrable domain is the same. → [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does CSRF let an attacker do?

- A) read the server response
- B) perform an action on behalf of the user
- C) get the cookie value
- D) run a script on the victim's page

<details><summary>Answer</summary>

**B.** The response and the cookie are out of reach; a script on the page is already XSS. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 A `SameSite=Lax` cookie is sent from a foreign site

- A) when a form is submitted with `POST`
- B) when a link is followed
- C) when an image is loaded
- D) on a `fetch` call

<details><summary>Answer</summary>

**B.** This is top-level navigation with a safe method. → [Basic theory](basics.en.md)

</details>

## 4. 🟡 Which requests cause a preflight? Choose all

- [ ] A) `POST` with `Content-Type: text/plain`
- [ ] B) `POST` with `Content-Type: application/json`
- [ ] C) `DELETE`
- [ ] D) `GET` with no special headers

<details><summary>Answer</summary>

**B, C.** A and D are simple requests. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does an unconfigured .NET 11 app return for a form submission with `Sec-Fetch-Site: same-site`?

<details><summary>Answer</summary>

**400.** Only `same-origin` and `none` count as your own. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Find the error

```csharp
p.SetIsOriginAllowed(_ => true).AllowCredentials()
```

<details><summary>Answer</summary>

Any origin can read responses with the user's credentials. List the origins with `WithOrigins`. → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A foreign origin that is not on the CORS list calls `GET /me`. Does the server execute the request?

<details><summary>Answer</summary>

Yes: the server answers with the body but without the permitting header, and the browser does not give the response to the script. → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `frame-ancestors 'none'` forbid?

<details><summary>Answer</summary>

Putting the page into frames, which protects against clickjacking. → [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does the `__Host-` prefix require? Choose all

- [ ] A) `Secure`
- [ ] B) `Path=/`
- [ ] C) `Domain` equal to the host name
- [ ] D) no `Domain`

<details><summary>Answer</summary>

**A, B, D.** → [Expert theory](expert.en.md)

</details>

## 10. 🔴 Does the same-origin policy protect WebSocket?

<details><summary>Answer</summary>

No, the server must check `Origin` itself. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What does the code print?

```python
print("https://bank.example.evil.net".startswith("https://bank.example"))
```

<details><summary>Answer</summary>

```text
True
```

That is why the whole origin is compared. → [Expert theory](expert.en.md)

</details>
