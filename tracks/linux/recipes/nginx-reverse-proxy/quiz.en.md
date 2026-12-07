---
title: "Quiz: Nginx as a reverse proxy"
lang: en
track: linux
kind: recipe
doc: quiz
slug: nginx-reverse-proxy
part: 2
tags: [nginx, reverse-proxy, tls, load-balancing]
versions: "Ubuntu 26.04, nginx"
status: draft
updated: 2026-12-07
---

# Quiz: Nginx as a reverse proxy

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to check before `reload`?

- A) `curl`
- B) `nginx -t`
- C) `nginx -v`
- D) `systemctl status`

<details><summary>Answer</summary>

**B.** It checks syntax and files.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where should an app behind a proxy listen?

- A) On port 443
- B) It does not matter
- C) On 127.0.0.1 or a socket
- D) On 0.0.0.0

<details><summary>Answer</summary>

**C.** Otherwise the proxy can be bypassed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `return 301 https://$host$request_uri` do?

- A) Proxies
- B) Rejects
- C) Encrypts the body
- D) Redirects to HTTPS

<details><summary>Answer</summary>

**D.** The path is preserved.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 The `upstream` block is for:

- A) A group of app servers
- B) TLS settings
- C) Logs
- D) Static files

<details><summary>Answer</summary>

**A.** And the balancing method.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `location /api/ { proxy_pass http://b/; }`, request `/api/users`. What does the backend get?

- A) `/`
- B) `/users`
- C) `/api/users`
- D) `//api/users`

<details><summary>Answer</summary>

**B.** The prefix is replaced by `/`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A client got 413. What to change?

- A) `worker_processes`
- B) `keepalive`
- C) `client_max_body_size`
- D) `proxy_read_timeout`

<details><summary>Answer</summary>

**C.** The default is 1m.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why `proxy_set_header Connection ""` with `keepalive`?

- A) To disable TLS
- B) For WebSocket
- C) To hide the server
- D) So upstream connections are reused

<details><summary>Answer</summary>

**D.** Otherwise `close` is sent.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 All upstreams are down. What code?

- A) 502
- B) 404
- C) 500
- D) 200

<details><summary>Answer</summary>

**A.** Bad Gateway.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A request with an unknown `Host` goes to:

- A) The last block
- B) The `default_server` or the first block on the port
- C) Nowhere
- D) All blocks

<details><summary>Answer</summary>

**B.** Declare an explicit default.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A name in `proxy_pass` changed its IP. What happens?

- A) It crashes
- B) Always switches after 60 s
- C) Nginx keeps using the old one until reload
- D) It switches at once

<details><summary>Answer</summary>

**C.** A `resolver` and a variable are needed.
→ [Expert theory](expert.en.md)

</details>
