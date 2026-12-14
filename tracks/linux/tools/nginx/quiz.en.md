---
title: "Quiz: nginx"
lang: en
track: linux
kind: library
doc: quiz
slug: nginx
part: 2
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# Quiz: nginx

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which process serves client requests?

- A) master
- B) worker
- C) a separate process per request
- D) systemd

<details><summary>Answer</summary>

**B.** The master only manages; nginx creates no process per request.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens on `reload` with an error in the configuration?

- A) nginx stops
- B) Everything except the broken file is applied
- C) The previous configuration keeps working
- D) 500 responses are returned

<details><summary>Answer</summary>

**C.** A configuration is applied only as a whole and only if it passes the check.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `try_files $uri $uri/ =404;` do?

<details><summary>Answer</summary>

Looks for a file at the request path, then a directory; if neither exists it answers 404.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where do you look for the cause of a 502?

- A) `access.log`
- B) `error.log`
- C) `mime.types`
- D) `nginx.pid`

<details><summary>Answer</summary>

**B.** `access.log` has only the code, the reason is in `error.log`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does nginx answer for `/docs/logo.png`?

```nginx
server {
    listen 8081;
    location = /             { return 200 "exact /\n"; }
    location /               { return 200 "prefix /\n"; }
    location /docs/          { return 200 "prefix /docs/\n"; }
    location ^~ /static/     { return 200 "^~ /static/\n"; }
    location ~ \.php$        { return 200 "regex php\n"; }
    location ~* \.(png|jpg)$ { return 200 "regex img\n"; }
}
```

<details><summary>Answer</summary>

`regex img`. The longest prefix `/docs/` is not marked `^~`, so regular expressions are checked and the image matches.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which file is looked up for `/img/a.png` with `location /img/ { root /srv/img; }`?

- A) `/srv/img/a.png`
- B) `/srv/img/img/a.png`
- C) `/img/a.png`
- D) `/srv/a.png`

<details><summary>Answer</summary>

**B.** `root` appends the whole URI. Option A needs `alias /srv/img/;`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select the correct statements about load balancing

- [ ] A) A `backup` server gets requests only when the others are unavailable
- [ ] B) `ip_hash` distributes by client address
- [ ] C) The open-source version polls servers on a schedule by itself
- [ ] D) `least_conn` takes the number of active connections into account

<details><summary>Answer</summary>

**A, B, D.** C is wrong: the checks are passive, based on real requests.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 `rate=1r/s`, `burst=3 nodelay`. How many of 6 instant requests pass?

<details><summary>Answer</summary>

Four: one on schedule and three from the burst; the rest get 503.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Find the bug

```nginx
location /admin/ {
    deny all;
    return 200 "admin\n";
}
```

<details><summary>Answer</summary>

`return` runs in the rewrite phase, before `deny`: anyone sees the page. Remove `return` or produce the content another way.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why did `X-Frame-Options` disappear on `/b`?

```nginx
server {
    listen 8086;
    add_header X-Frame-Options DENY;
    location /a { return 200 "a\n"; }
    location /b { add_header X-Extra 1; return 200 "b\n"; }
}
```

<details><summary>Answer</summary>

`/b` declares its own `add_header`, so the inherited list is replaced as a whole.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Why is `proxy_cache` in front of an authenticated API dangerous?

<details><summary>Key points of a good answer</summary>

- the default key does not include `Authorization`;
- one user's response can be sent to another;
- you need `proxy_cache_bypass` and `proxy_no_cache`, or `Cache-Control: private`.

</details>
