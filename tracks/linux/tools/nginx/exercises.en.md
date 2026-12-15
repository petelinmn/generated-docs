---
title: "Exercises: nginx"
lang: en
track: linux
kind: library
doc: exercises
slug: nginx
part: 2
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# Exercises: nginx

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

> The solutions as runnable scripts: [`code/solutions/`](code/solutions/). Each prints `OK` for every check that holds.

## 1. 🟢 Your own static site

**Task:** serve the `/srv/site` directory on port 8080; unknown paths return 404.

**Expected result:** `/` returns `<h1>home</h1>`, `/nope` returns code 404.

<details><summary>Hint</summary>

`root` and `try_files`. Do not forget `nginx -t`.

</details>

<details><summary>Solution</summary>

```nginx
server {
    listen 8080;
    root /srv/site;

    location / {
        try_files $uri $uri/ =404;
    }
}
```

```console
$ curl -s http://127.0.0.1:8080/
<h1>home</h1>
$ curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8080/nope
404
$ tail -n 1 /var/log/nginx/access.log
127.0.0.1 - - [14/Dec/2026:19:09:14 +0000] "GET /nope HTTP/1.1" 404 162 "-" "curl/8.18.0"
$ ps -C nginx -o user,cmd | head -3
USER     CMD
root     nginx: master process nginx
www-data nginx: worker process
```

</details>

## 2. 🟡 Two instances and a standby

**Task:** split requests 2:1 between ports 9001 and 9002, keep 9003 as a backup.

**Expected result:** of six requests four go to 9001 and two to 9002.

<details><summary>Hint</summary>

`weight`, `backup` and a shared `zone`.

</details>

<details><summary>Solution</summary>

```nginx
upstream app {
    zone app_up 64k;              # state shared by all workers
    server 127.0.0.1:9001 weight=2;
    server 127.0.0.1:9002;
    server 127.0.0.1:9003 backup;
}
server {
    listen 8083;
    location / { proxy_pass http://app; }
}
```

```console
$ for i in 1 2 3 4 5 6; do curl -s http://127.0.0.1:8083/ | jq .port; done | xargs
9001 9002 9001 9001 9002 9001
```

</details>

## 3. 🟡 Limit the rate

**Task:** at most 1 request per second per address, but let a burst of three extra requests through at once.

**Expected result:** four of six quick requests succeed.

<details><summary>Hint</summary>

`limit_req_zone` in `http`, `limit_req … burst=3 nodelay` in `location`.

</details>

<details><summary>Solution</summary>

```nginx
limit_req_zone $binary_remote_addr zone=one:10m rate=1r/s;

server {
    listen 8085;
    location /strict/ { limit_req zone=one;                 proxy_pass http://127.0.0.1:9001; }
    location /burst/  { limit_req zone=one burst=3 nodelay; proxy_pass http://127.0.0.1:9001; }
}
```

```console
$ for i in 1 2 3 4 5; do curl -s -o /dev/null -w "%{http_code} " http://127.0.0.1:8085/strict/; done; echo
200 503 503 503 503
$ for i in 1 2 3 4 5 6; do curl -s -o /dev/null -w "%{http_code} " http://127.0.0.1:8085/burst/; done; echo
200 200 200 200 503 503
```

</details>

## 4. 🔴 A cache that leaks nothing

**Task:** cache application responses, but never use the cache for requests with `Authorization`.

**Expected result:** requests with the header always reach the application.

<details><summary>Hint</summary>

Two directives with the `$http_authorization` variable.

</details>

<details><summary>Solution</summary>

```nginx
location / {
    proxy_pass http://127.0.0.1:9001;
    proxy_cache app;
    proxy_cache_bypass $http_authorization;   # do not read from the cache
    proxy_no_cache     $http_authorization;   # do not store the response
    add_header X-Cache $upstream_cache_status;
}
```

```console
$ curl -s -D - -o /dev/null -H "Authorization: Bearer ann" http://127.0.0.1:8084/s | grep X-Cache
X-Cache: BYPASS
$ curl -s -D - -o /dev/null -H "Authorization: Bearer bob" http://127.0.0.1:8084/s | grep X-Cache
X-Cache: BYPASS
```

</details>
