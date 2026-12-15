---
title: "nginx"
lang: en
track: linux
kind: library
doc: overview
slug: nginx
part: 2
levels: [1, 2, 3, 4, 5]
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# nginx

🌐 [Русский](overview.ru.md) · **English**

> Tool: nginx is a web server, reverse proxy, load balancer and cache.

## In a nutshell

**nginx** accepts HTTP(S) connections and decides what to do with them: serve a file, pass the request to an application, spread the load across instances, answer from a cache. One master process manages several workers; each worker handles thousands of connections in an event loop instead of using a thread per client. The behaviour is defined entirely by a text configuration of nested blocks: `http` → `server` → `location`.

## Key ideas

- First a `server` is chosen (by address, port and name), then a `location` (by path).
- The order of `location` blocks in the file matters only for regular expressions.
- `nginx -t` checks the configuration; `reload` applies it without dropping connections.
- `proxy_pass` turns nginx into a reverse proxy, an `upstream` block into a load balancer.
- Directives are inherited downwards, but lists such as `add_header` are replaced as a whole.
- Defaults depend on the version: check `nginx -v`.

## Minimal example

```nginx
server {
    listen 8080;
    root /srv/site;

    location / {
        try_files $uri $uri/ =404;
    }
}
```

## When to use and when not

| Task | Tool |
|---|---|
| Static files, TLS and a proxy in front of an application | nginx |
| Load balancing with rich health checks and statistics | HAProxy |
| Automatic certificates with no setup | Caddy |
| Routing inside Kubernetes | Gateway API and its controller |

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | processes, configuration structure, static files, logs, reload |
| [2. Advanced](advanced.en.md) | `location` selection, `root` and `alias`, upstream, cache, limits, TLS |
| [3. Expert](expert.en.md) | processing phases, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | an isolated nginx on high ports: static files, location matching, root vs alias, load balancing with and without `zone`, the cache and the `Authorization` leak, rate limits, header inheritance, TLS and HTTP/2; [exercise solutions](code/solutions/) |
| 6. Tests | not generated yet — `/learn linux nginx level 6` |

## Related materials

- Step-by-step scenario: [Nginx as a reverse proxy](../../recipes/nginx-reverse-proxy/overview.en.md)
- Theory: [load balancing, proxies and CDN](../../../networks/modules/11-load-balancing-and-cdn/overview.en.md)
- Debugging requests: [curl](../curl/overview.en.md)
- Installing on several servers: [Ansible](../ansible/overview.en.md)
