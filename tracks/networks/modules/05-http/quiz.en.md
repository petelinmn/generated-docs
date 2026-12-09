---
title: "Quiz: HTTP"
lang: en
track: networks
kind: module
doc: quiz
slug: 05-http
part: 4
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Quiz: HTTP

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which method is both safe and idempotent?

- A) `POST`
- B) `PUT`
- C) `GET`
- D) `DELETE`

<details><summary>Answer</summary>

**C.** `GET` does not change state and gives the same result when repeated. `PUT` and `DELETE` are idempotent but not safe; `POST` is neither.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does status code 404 mean?

- A) a server error
- B) the resource was not found
- C) authentication is required
- D) a redirect

<details><summary>Answer</summary>

**B.** It is a client error (class 4xx): the server works, but there is no resource at this address. Authentication is requested by `401`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why is the `Host` header mandatory in HTTP/1.1?

- A) to encrypt the request
- B) so that a server at one address picks the right site
- C) to specify the method
- D) to enable keep-alive

<details><summary>Answer</summary>

**B.** Many sites can live at one IP address; the name in `Host` selects the right one.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```python
body = "héllo".encode("utf-8")
print(len("héllo"), len(body))
```

<details><summary>Answer</summary>

```text
5 6
```

There are five characters, but in UTF-8 the letter `é` takes two bytes, so the body is six bytes. `Content-Length` is counted in bytes.
→ [Expert](expert.en.md)

</details>

## 5. 🟡 What does `If-None-Match` do together with `ETag`?

- A) encrypts the body
- B) lets the server answer `304` with no body if the version has not changed
- C) forbids caching
- D) sets the cookie lifetime

<details><summary>Answer</summary>

**B.** The client sends the stored `ETag`; on a match the server returns `304 Not Modified` and the client uses its own copy.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the code print?

```python
def is_fresh(cache_control, age):
    directives = {p.strip().split("=")[0]: p.strip().partition("=")[2] for p in cache_control.split(",")}
    if "no-store" in directives or "no-cache" in directives:
        return False
    return age < int(directives.get("max-age", 0))


print(is_fresh("max-age=10", 9), is_fresh("max-age=10", 10), is_fresh("no-cache, max-age=10", 1))
```

<details><summary>Answer</summary>

```text
True False False
```

At age 9 seconds the response is still fresh (less than `max-age`), at 10 it is not; `no-cache` always requires validation.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Choose the correct statements

- [ ] A) `no-cache` forbids storing the response
- [ ] B) `no-store` forbids saving the response
- [ ] C) In HTTP/1.1 the connection stays open by default after a response
- [ ] D) `206` is returned in reply to a request with `Range`

<details><summary>Answer</summary>

**B, C, D.** A is wrong: `no-cache` allows storing but requires validation with the server before use.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which redirect code preserves the request method and body?

- A) `301`
- B) `302`
- C) `307`
- D) `304`

<details><summary>Answer</summary>

**C.** `307` (temporary) and `308` (permanent) require repeating the request with the same method. Clients usually turn `301` and `302` into `GET`; `304` is not a redirect but "not modified".
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does the code print?

```python
wire = b"3\r\nabc\r\na\r\n0123456789\r\n0\r\n\r\n"
body, pos = b"", 0
while True:
    eol = wire.index(b"\r\n", pos)
    size = int(wire[pos:eol], 16)
    pos = eol + 2
    if size == 0:
        break
    body += wire[pos:pos + size]
    pos += size + 2
print(len(body), body)
```

<details><summary>Answer</summary>

```text
13 b'abc0123456789'
```

The first chunk is 3 bytes (`abc`), the second is `a` in hexadecimal, that is 10 bytes; a zero size ends the body. 13 bytes in total.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Find the error in the reasoning

"CORS protects my API: a request from another site will not get through, so outsiders cannot call it."

<details><summary>Answer</summary>

CORS is a browser rule, not a server one. It stops a page from another origin from reading the response, but the request still reaches the server (and for simple requests is executed), and `curl` or a script is not affected by CORS. An API must be protected by authentication and authorization.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Why is repeating a `POST` after a timeout dangerous and how do you make it safe?

<details><summary>Answer</summary>

`POST` is not idempotent: if the first request arrived and only the response was lost, a repeat will create a duplicate (a second order, a second payment). The solution is an idempotency key: the client sends a unique key, the server stores the result by it and answers a repeat with the same result without performing the action again. Another way is to design the operation as a `PUT` to a known address.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Open question

After releasing a new `app.js`, some users still see the old version a week later. Which causes will you check and how do you prevent it?

<details><summary>Key points of the answer</summary>

- A long `max-age` on a file with an unchanged name: browsers and CDNs do not contact the server.
- Caches of intermediate nodes (CDN, proxy) with their own rules and `Vary`.
- The fix: a hash or version in the file name (`app.3f9a1c.js`) with a long `max-age` and `immutable`, and the HTML that links to it with a short `max-age` or `no-cache`.
- For an urgent replacement — purge the CDN cache.

</details>
