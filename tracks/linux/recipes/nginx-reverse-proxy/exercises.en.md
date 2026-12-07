---
title: "Exercises: Nginx as a reverse proxy"
lang: en
track: linux
kind: recipe
doc: exercises
slug: nginx-reverse-proxy
part: 2
tags: [nginx, reverse-proxy, tls, load-balancing]
versions: "Ubuntu 26.04, nginx"
status: draft
updated: 2026-12-07
---

# Exercises: Nginx as a reverse proxy

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A health location

**Task:** add `location = /healthz` answering `ok` without touching the app.

**Expected result:** `ok` while the backends are down.

<details><summary>Hint</summary>

`return 200`.

</details>

<details><summary>Solution</summary>

```console
$ sed -i 's|    client_max_body_size 2m;|    client_max_body_size 2m;\n    location = /healthz { return 200 "ok\\n"; }|' /etc/nginx/sites-available/app
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 1
$ curl -s https://app.test/healthz
ok
```

</details>

## 2. A custom limit code

**Task:** make the limit answer with 429.

**Expected result:** the directive is present and the config passes.

<details><summary>Hint</summary>

`limit_req_status`.

</details>

<details><summary>Solution</summary>

```console
$ sed -i 's|zone=perip burst=10 nodelay;|zone=perip burst=10 nodelay;\n        limit_req_status 429;|' /etc/nginx/sites-available/app
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 3
$ for i in $(seq 1 30); do curl -s -o /dev/null -w '%{http_code}\n' https://app.test/; done | grep -c 429 | awk '{print ($1 > 0) ? "429 seen" : "no 429"}'
429 seen
```

</details>

## 3. Certificate expiry

**Task:** report whether the certificate expires within 40 days.

**Expected result:** "will expire".

<details><summary>Hint</summary>

`openssl x509 -checkend`.

</details>

<details><summary>Solution</summary>

```console
$ openssl x509 -in /etc/nginx/app.crt -noout -checkend $((40*86400))
Certificate will expire
```

</details>
