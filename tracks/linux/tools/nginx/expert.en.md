---
title: "nginx: expert"
lang: en
track: linux
kind: library
doc: expert
slug: nginx
part: 2
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# nginx: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/04-load-balancing.sh`](code/examples/04-load-balancing.sh), [`examples/05-proxy-cache.sh`](code/examples/05-proxy-cache.sh), [`examples/07-inheritance-gotchas.sh`](code/examples/07-inheritance-gotchas.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## Under the hood

A worker is single-threaded and waits for events from all its connections at once (`epoll` on Linux). While there is no data, a connection costs almost nothing. Hence the rule: anything that blocks a worker (a slow disk, a heavy module) stalls all of its connections. The upper bound of connections is `worker_processes × worker_connections` (768 per worker in the Ubuntu package); when proxying, one client request takes two connections.

Choosing a `server`: first by the address and port of `listen`, then by `Host`: exact name → longest one with a leading `*` → longest one with a trailing `*` → first matching regular expression. If nothing matched, the `default_server`, and without one the first `server` for that port.

A request passes through phases in order, and directives run by phase, not by line order:

| Phase | What runs there |
|---|---|
| post-read | `set_real_ip_from` |
| server-rewrite | `rewrite`, `return`, `set` in `server` |
| find-config | choosing the `location` |
| rewrite | `rewrite`, `return`, `set`, `if` in `location` |
| preaccess | `limit_req`, `limit_conn` |
| access | `allow`, `deny`, `auth_basic`, `auth_request` |
| precontent | `try_files`, `mirror` |
| content | `proxy_pass`, `fastcgi_pass`, serving files |
| log | `access_log` |

## Reference

### Control

| Command or signal | Effect |
|---|---|
| `-s reload` (HUP) | new configuration, old workers finish their requests |
| `-s quit` (QUIT) | graceful shutdown |
| `-s stop` (TERM) | immediate shutdown |
| `-s reopen` (USR1) | reopen logs after rotation |
| USR2 | replace the executable on the fly |
| `-t`, `-T` | check; check and print the configuration |
| `-V` | version and build options (which modules exist) |

### location and paths

| Syntax | Meaning |
|---|---|
| `= /p` | the exact path only |
| `/p` | prefix |
| `^~ /p` | prefix that cancels regular expressions |
| `~ re`, `~* re` | case-sensitive and case-insensitive regular expression |
| `@name` | internal, for `try_files` and `error_page` |

### Proxying

| Directive | Default | Meaning |
|---|---|---|
| `proxy_connect_timeout` | 60s | establishing the connection |
| `proxy_send_timeout`, `proxy_read_timeout` | 60s | pause between two operations, not the whole response time |
| `proxy_buffering` | on | read the application response into buffers |
| `proxy_next_upstream` | `error timeout` | when to try another server; POST is retried only with `non_idempotent` |
| `client_max_body_size` | 1m | otherwise 413 |
| `proxy_cache_key` | `$scheme$proxy_host$request_uri` | cache key |
| `proxy_cache_use_stale` | off | serve stale content on errors |
| `proxy_cache_lock` | off | one request to the application per key |

WebSocket needs `proxy_http_version 1.1`, `proxy_set_header Upgrade $http_upgrade` and `proxy_set_header Connection "upgrade"`.

Names in `upstream` are resolved when the configuration is loaded. To follow DNS changes you need `resolver`, `zone` and the `resolve` parameter of `server` (in the open-source version since 1.27.3).

### Other

| Topic | Directives |
|---|---|
| Compression | `gzip on;` compresses only `text/html`, list other types in `gzip_types` |
| Variables from a table | `map $http_user_agent $kind { default browser; ~*curl cli; }` |
| Errors | `error_page 502 503 /50x.html;` |
| Access | `allow`, `deny`, `auth_basic`, `auth_request` |
| Statistics | `stub_status;` |
| TCP and UDP | the `stream { }` block (a dynamic module in Ubuntu) |
| HTTP/3 | `listen 443 quic reuseport;` and the `Alt-Svc` header |

```console
$ curl -s http://127.0.0.1:8089/
Active connections: 1
server accepts handled requests
 80 80 79
Reading: 0 Writing: 1 Waiting: 0
```

## Gotchas

### Without zone every worker balances on its own

The same `upstream` as in [Advanced](advanced.en.md), but without the `zone` line, on a machine with 12 workers sent all six requests to the first server:

```text
9001 9001 9001 9001 9001 9001
```

Each worker has its own rotation and each starts with the first server. `zone` makes the state shared.

### return runs before the access check

```console
$ # location /closed/ { deny all; return 200 "open anyway\n"; }
$ curl -s http://127.0.0.1:8090/closed/x
open anyway
$ # location /files/ { deny all; }
$ curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8090/files/x
403
```

`return` belongs to the rewrite phase, `deny` and `limit_req` to later ones that the request never reaches.

### add_header is replaced, not extended

```nginx
server {
    listen 8086;
    add_header X-Frame-Options DENY;
    location /a { return 200 "a\n"; }
    location /b { add_header X-Extra 1; return 200 "b\n"; }
}
```

```console
$ curl -sI http://127.0.0.1:8086/a | grep ^X-
X-Frame-Options: DENY
$ curl -sI http://127.0.0.1:8086/b | grep ^X-
X-Extra: 1
```

Add a single `add_header` at a lower level and all inherited ones disappear. The same goes for `proxy_set_header`. Since 1.29.3 there is `add_header_inherit merge;`. Besides, without the `always` parameter a header is not added to error responses: in `location /err { add_header X-A 1; add_header X-B 2 always; return 404; }` the client receives only `X-B`.

### The cache does not tell users apart

```console
$ curl -s -D - -o /dev/null -H "Authorization: Bearer ann" http://127.0.0.1:8084/me | grep X-Cache
X-Cache: MISS
$ curl -s -D - -o /dev/null -H "Authorization: Bearer bob" http://127.0.0.1:8084/me | grep X-Cache
X-Cache: HIT
```

Bob received the response stored for Ann: `Authorization` is not part of the cache key and does not disable caching by itself. For personal data add `proxy_cache_bypass $http_authorization;` and `proxy_no_cache $http_authorization;`, or make the application answer `Cache-Control: private`.

### A regex location and a path in proxy_pass

`location ~ ^/x { proxy_pass http://127.0.0.1:9001/y; }` fails the check:

```text
[emerg] "proxy_pass" cannot have URI part in location given by regular expression, or inside named location, or inside "if" statement, or inside "limit_except" block
```

### Codes 499, 502 and 504

| Code | What happened |
|---|---|
| 499 | the client closed the connection before the response (log only) |
| 502 | the application refused the connection or returned something that is not HTTP |
| 504 | the application did not answer within `proxy_read_timeout` |

### if inside location

`if` belongs to the rewrite module. Inside `location` only `return` and `rewrite … last` behave predictably; move the rest to `map` or separate `location` blocks.

## Trade-offs and alternatives

| Tool | Strength | Price |
|---|---|---|
| nginx | static files, proxy and cache in one process | active health checks and an API are in the commercial version |
| HAProxy | L4 and L7 balancing, detailed statistics | not a web server for files |
| Caddy | automatic HTTPS | less widespread |
| Envoy | dynamic configuration over an API | harder to configure by hand |

## Interview questions

**1. Why does nginx hold many connections with few processes?**

<details><summary>Answer</summary>

An event loop and non-blocking I/O: a connection occupies no thread while it has no data.

</details>

**2. What happens on reload?**

<details><summary>Answer</summary>

The master checks the configuration, starts new workers and asks the old ones to exit after their current requests. Meanwhile you see `worker process is shutting down`. On an error the old configuration stays.

</details>

**3. Does the order of location blocks matter?**

<details><summary>Answer</summary>

Only among regular expressions. Prefix ones are chosen by length.

</details>

**4. How does root differ from alias?**

<details><summary>Answer</summary>

`root` appends the whole URI, `alias` replaces the matched part of the path.

</details>

**5. What does 502 mean compared with 504?**

<details><summary>Answer</summary>

502 — no valid response could be obtained (often a refused connection), 504 — the waiting timeout expired.

</details>

**6. Why do weights “not work” on a test bench?**

<details><summary>Answer</summary>

There is no `zone`: each worker keeps its own balancing state. With few requests this is very visible.

</details>

**7. How does the application learn the real client address?**

<details><summary>Answer</summary>

nginx passes `X-Forwarded-For` and `X-Real-IP`. They can be trusted only from your own proxies: a client can send such a header itself.

</details>

**8. Will nginx retry a failed POST on another server?**

<details><summary>Answer</summary>

Not by default once the request has been sent: POST is not idempotent. `proxy_next_upstream … non_idempotent` allows it.

</details>

**9. Why does limit_req need burst?**

<details><summary>Answer</summary>

Without it everything that arrives faster than the interval is rejected, even an ordinary page load with several resources.

</details>

**10. Trick: server has security headers, but one path lacks them. Why?**

<details><summary>Answer</summary>

That `location` has its own `add_header`, which replaced the whole inherited list. Or the response is an error and `always` is missing.

</details>

**11. What is default_server?**

<details><summary>Answer</summary>

The server for requests whose `Host` matched no `server_name` on the port. Without an explicit mark the first one takes the role.

</details>

**12. How does $uri differ from $request_uri?**

<details><summary>Answer</summary>

`$request_uri` is the original path with the query string, `$uri` is the normalized and possibly rewritten one without it.

</details>

## Cheat sheet

```bash
nginx -t && nginx -s reload          # check, then apply
nginx -T | less                      # effective configuration
tail -f /var/log/nginx/error.log     # reasons of 4xx/5xx
curl -sI -H 'Host: app.test' http://127.0.0.1/   # test a virtual host
```

## Related materials

- [Quiz](quiz.en.md)
- [curl: expert](../curl/expert.en.md)
- [Recipe: Nginx as a reverse proxy](../../recipes/nginx-reverse-proxy/expert.en.md)
- [Blazor: deployment behind a reverse proxy](../../../blazor/modules/19-deployment/overview.en.md)
- [ASP.NET Core: Kestrel and protocols](../../../aspnet-core/modules/16-kestrel-and-protocols/overview.en.md)

## Sources

- [How nginx processes a request](https://nginx.org/en/docs/http/request_processing.html)
- [Development guide: HTTP phases](https://nginx.org/en/docs/dev/development_guide.html#http_phases)
- [ngx_http_proxy_module](https://nginx.org/en/docs/http/ngx_http_proxy_module.html)
- [add_header](https://nginx.org/en/docs/http/ngx_http_headers_module.html#add_header)
- [ngx_http_rewrite_module](https://nginx.org/en/docs/http/ngx_http_rewrite_module.html)
- [Keep-alive to upstreams by default in 1.29.7](https://blog.nginx.org/blog/keep-alive-to-upstreams-is-now-default-in-nginx-1-29-7)
