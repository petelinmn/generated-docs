---
title: "nginx: advanced"
lang: en
track: linux
kind: library
doc: advanced
slug: nginx
part: 2
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# nginx: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/02-location-matching.sh`](code/examples/02-location-matching.sh), [`examples/03-root-vs-alias.sh`](code/examples/03-root-vs-alias.sh), [`examples/04-load-balancing.sh`](code/examples/04-load-balancing.sh), [`examples/05-proxy-cache.sh`](code/examples/05-proxy-cache.sh), [`examples/06-rate-limit.sh`](code/examples/06-rate-limit.sh), [`examples/08-tls-http2.sh`](code/examples/08-tls-http2.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## How a location is chosen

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

```console
$ curl -s http://127.0.0.1:8081/
exact /
$ curl -s http://127.0.0.1:8081/other
prefix /
$ curl -s http://127.0.0.1:8081/docs/a
prefix /docs/
$ curl -s http://127.0.0.1:8081/docs/logo.png
regex img
$ curl -s http://127.0.0.1:8081/static/logo.png
^~ /static/
$ curl -s http://127.0.0.1:8081/x.PNG
regex img
$ curl -s http://127.0.0.1:8081/i.PHP
prefix /
```

The algorithm:

1. An exact `=` match ends the search.
2. The **longest** matching prefix is found.
3. If it is marked `^~`, regular expressions are not checked.
4. Otherwise regular expressions are checked **in the order written**, the first match wins (`~` is case-sensitive, `~*` is not).
5. If none matched, the prefix from step 2 is used.

That is why `/docs/logo.png` went to the regular expression and not to `/docs/`.

## root and alias

```nginx
server {
    listen 8082;
    location /a/      { alias /srv/site/assets/; }   # /a/app.css      -> /srv/site/assets/app.css
    location /assets/ { root /srv/site; }            # /assets/app.css -> /srv/site/assets/app.css
    location /bad/    { root /srv/site/assets; }     # /bad/app.css    -> /srv/site/assets/bad/app.css
}
```

`root` **appends** the whole URI to the directory, `alias` **replaces** the matched part. The request `/bad/app.css` looked for `/srv/site/assets/bad/app.css` and got 404 — `error.log` shows it.

## return, rewrite, try_files

- `return 301 https://$host$request_uri;` — the simplest and fastest redirect.
- `rewrite regex replacement flag;` — rewrites the URI. `last` searches for a `location` again, `break` stays in the current one, `redirect` and `permanent` answer 302 and 301.
- `try_files $uri /index.html;` — a single-page application: an unknown path returns `index.html`.

The `$uri` variable is the current normalized path (it changes after `rewrite`), `$request_uri` is the original one with the query string.

## Load balancing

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

| Method | Directive | When |
|---|---|---|
| Weighted round robin | default | similar fast requests |
| Fewest connections | `least_conn` | requests of different length |
| By client address | `ip_hash` | sticky sessions |
| By key | `hash $request_uri consistent` | caches, sharding |
| Two random choices | `random two least_conn` | several balancers |

A `backup` server gets requests only when the others are unavailable. A failing server is excluded after `max_fails` (1 by default) for `fail_timeout` (10 s). These checks are **passive**: a server is probed with real client requests.

## Keepalive to the application

In 1.28 nginx by default opens a new upstream connection for every request. To reuse them:

```nginx
upstream one {
    server 127.0.0.1:9001;
    keepalive 16;
}
server {
    location / {
        proxy_pass http://one;
        proxy_http_version 1.1;
        proxy_set_header Connection "";
    }
}
```

Since 1.29.7 (and in the stable 1.30 branch) upstream keepalive and HTTP/1.1 are on by default; the explicit setup above works in both.

## Response cache

```nginx
proxy_cache_path /var/cache/nginx/app keys_zone=app:10m max_size=100m inactive=10m;

server {
    listen 8084;
    location / {
        proxy_pass http://127.0.0.1:9001;     # the app sends Cache-Control: max-age=60
        proxy_cache app;
        add_header X-Cache $upstream_cache_status;
    }
}
```

```console
$ for i in 1 2 3; do curl -s -D - -o /dev/null http://127.0.0.1:8084/c | grep X-Cache; done
X-Cache: MISS
X-Cache: HIT
X-Cache: HIT
```

With the Ubuntu package you have to create `/var/cache/nginx` yourself (`mkdir -p /var/cache/nginx`), otherwise `nginx -t` fails with `mkdir() … failed`. What is cached and for how long is decided by the `X-Accel-Expires`, `Cache-Control`, `Expires` headers and the `proxy_cache_valid` directive. A response with `Set-Cookie` or `Cache-Control: private` is not cached.

## Rate limiting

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

`rate=1r/s` is not a “batch per second” but an interval between requests. `burst` allows a spike, `nodelay` lets it through without delay. `limit_req_status 429;` changes the rejection code.

## TLS and HTTP/2

```nginx
server {
    listen 8443 ssl;
    http2 on;
    server_name app.test;
    ssl_certificate     /lab/app.crt;
    ssl_certificate_key /lab/app.key;
    ssl_protocols TLSv1.2 TLSv1.3;
    location / { return 200 "tls $server_protocol $ssl_protocol\n"; }
}
```

```console
$ curl -s --cacert /lab/app.crt --resolve app.test:8443:127.0.0.1 https://app.test:8443/
tls HTTP/2.0 TLSv1.3
```

Real certificates come from a certificate authority, for example via certbot (Let's Encrypt).

## Best practices

- One site, one file; move shared parts to `include`.
- `nginx -t` before every `reload`, in automation too.
- Pass `Host`, `X-Forwarded-For`, `X-Forwarded-Proto` to the application — see the [recipe](../../recipes/nginx-reverse-proxy/basics.en.md).
- Define a `default_server` that exposes nothing extra.

## Related materials

- [Expert](expert.en.md)
- [Recipe: Nginx as a reverse proxy](../../recipes/nginx-reverse-proxy/advanced.en.md)
- [Networks: load balancing, proxies and CDN](../../../networks/modules/11-load-balancing-and-cdn/overview.en.md)
- [Networks: HTTP](../../../networks/modules/05-http/overview.en.md)

## Sources

- [location](https://nginx.org/en/docs/http/ngx_http_core_module.html#location)
- [ngx_http_upstream_module](https://nginx.org/en/docs/http/ngx_http_upstream_module.html)
- [proxy_cache](https://nginx.org/en/docs/http/ngx_http_proxy_module.html#proxy_cache)
- [ngx_http_limit_req_module](https://nginx.org/en/docs/http/ngx_http_limit_req_module.html)
- [Configuring HTTPS servers](https://nginx.org/en/docs/http/configuring_https_servers.html)
