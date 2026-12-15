---
title: "Quiz: sessions and cookies"
lang: en
track: identity
kind: module
doc: quiz
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
status: draft
updated: 2026-12-15
---

# Quiz: sessions and cookies

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the client keep with a server-side session?

- A) all the user's data
- B) a random identifier in a cookie
- C) the password
- D) a signed profile

<details><summary>Answer</summary>

**B.** The state stays on the server.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which attribute hides the cookie from `document.cookie`?

- A) `Secure`
- B) `SameSite`
- C) `Path`
- D) `HttpOnly`

<details><summary>Answer</summary>

**D.** This makes theft through XSS harder.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the `__Host-` prefix require?

- A) `Secure`, `Path=/`, no `Domain`
- B) only `HttpOnly`
- C) only `SameSite=None`
- D) a second-level domain

<details><summary>Answer</summary>

**A.** The cookie is bound to a single host.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `Cookies.Append("theme", "dark")` with no options produce in ASP.NET Core?

- A) a cookie with `Secure; HttpOnly`
- B) a cookie with `SameSite=Strict`
- C) a cookie with no `Secure`, `HttpOnly` or `SameSite`
- D) an error

<details><summary>Answer</summary>

**C.** `theme=dark; path=/`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 How many bits does `token_urlsafe(32)` have?

- A) 128
- B) 256
- C) 32
- D) 64

<details><summary>Answer</summary>

**B.** 32 bytes = 256 bits; 43 characters.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What must be done after sign-in to rule out fixation?

- A) delete the cookie
- B) change the password
- C) increase Max-Age
- D) issue a new session identifier

<details><summary>Answer</summary>

**D.** The old identifier is destroyed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `get` show for an identifier the server did not issue?

- A) `None`
- B) a new session
- C) a 500 error
- D) an administrator session

<details><summary>Answer</summary>

**A.** Unknown identifiers are not accepted.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is an absolute timeout needed?

- A) to speed up sign-in
- B) to encrypt the cookie
- C) so that activity does not extend the session endlessly
- D) to change the password

<details><summary>Answer</summary>

**C.** In the model the session expired after 28900 s although it was used.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Where does OWASP advise against keeping identifiers and tokens?

- A) in a cookie with `HttpOnly`
- B) in `localStorage` and `sessionStorage`
- C) in a server-side store
- D) in server memory

<details><summary>Answer</summary>

**B.** Any script of the page will read them.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What must sign-out do at minimum?

- A) clear the browser history
- B) reload the page
- C) change `SameSite`
- D) delete the session on the server

<details><summary>Answer</summary>

**D.** Clearing the cookie is only a supplement.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why is `Domain=example.com` dangerous?

- A) the cookie goes to all subdomains, including untrusted ones
- B) the cookie stops working
- C) the browser drops it
- D) it loses `Secure`

<details><summary>Answer</summary>

**A.** Without `Domain` the cookie belongs to a single host.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does the RFC 6265bis draft say about `Path`?

- A) it is a security boundary
- B) it is a mandatory attribute
- C) security cannot rely on it
- D) it encrypts the cookie

<details><summary>Answer</summary>

**C.** Scripts of the same origin may read the cookie.
→ [Expert](expert.en.md)

</details>
