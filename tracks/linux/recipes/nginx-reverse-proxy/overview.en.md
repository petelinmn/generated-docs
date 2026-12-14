---
title: "Nginx as a reverse proxy"
lang: en
track: linux
kind: recipe
doc: overview
slug: nginx-reverse-proxy
part: 2
levels: [1, 2, 3, 4]
tags: [nginx, reverse-proxy, tls, load-balancing]
versions: "Ubuntu 26.04, nginx"
status: draft
updated: 2026-12-07
---

# Nginx as a reverse proxy

🌐 [Русский](overview.ru.md) · **English**

> Recipe: put Nginx in front of an application — one entry for clients, TLS, several instances and protection.

## In short

The application listens on a local port while **Nginx** faces the outside: it accepts HTTPS, passes the request in (`proxy_pass`), adds headers about the real client, balances between instances, limits request rate and size. Production certificates come from a certificate authority (Let's Encrypt via certbot); a self-signed one is used here.

## Key ideas

- `server` is chosen by port and `Host`, `location` by path.
- Without `proxy_set_header Host` the app sees the upstream address.
- A trailing slash in `proxy_pass` changes the path.
- Always check the config: `nginx -t`, then `reload`.
- The app should listen on `127.0.0.1` (or a socket) only.

## Minimal example

`/etc/nginx/sites-available/app`:

```nginx
server {
    listen 80;
    server_name app.test;

    location / {
        proxy_pass http://127.0.0.1:9001;
    }
}
```

```console
$ rm /etc/nginx/sites-enabled/default
$ ln -s /etc/nginx/sites-available/app /etc/nginx/sites-enabled/app
$ nginx -t
nginx: the configuration file /etc/nginx/nginx.conf syntax is ok
nginx: configuration file /etc/nginx/nginx.conf test is successful
$ nginx
$ sleep 1
$ curl -s -H 'Host: app.test' http://127.0.0.1/hello
{"port": 9001, "path": "/hello", "host": "127.0.0.1:9001", "xff": null, "proto": null}
```

## When to use and when not

| Task | Solution |
|---|---|
| TLS and virtual hosts on one VM | Nginx |
| Automatic certificates with no setup | Caddy |
| Dynamic services in containers | Traefik, Ingress |
| A managed cloud entry point | the provider's load balancer |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | proxying to a local app, headers |
| [2. Advanced theory](advanced.en.md) | TLS, several instances, timeouts, limits |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux nginx-reverse-proxy level 5` |
| 6. Tests | not created yet — `/learn linux nginx-reverse-proxy level 6` |

## Related materials

- [10 · Networking](../../modules/10-networking/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [A systemd service for an application](../../recipes/systemd-service-for-app/overview.en.md)
- [Kubernetes: Ingress and Gateway API](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.en.md)
- [Tool: nginx](../../tools/nginx/overview.en.md)
- [Tool: curl](../../tools/curl/overview.en.md)
