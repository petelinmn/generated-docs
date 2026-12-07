---
title: "Nginx as a reverse proxy: expert"
lang: en
track: linux
kind: recipe
doc: expert
slug: nginx-reverse-proxy
part: 2
tags: [nginx, reverse-proxy, tls, load-balancing]
versions: "Ubuntu 26.04, nginx"
status: draft
updated: 2026-12-07
---

# Nginx as a reverse proxy: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

| Directive | Purpose |
|---|---|
| `listen … ssl`, `http2 on`, `server_name` | accepting and choosing a server |
| `location =`, `^~`, `~`, `~*`, prefix | path matching order |
| `proxy_pass`, `proxy_set_header`, `proxy_http_version` | proxying |
| `proxy_connect_timeout`, `_send_`, `_read_` | timeouts (60s by default) |
| `proxy_buffering`, `proxy_request_buffering` | buffering (matters for SSE and streams) |
| `upstream`: `least_conn`, `ip_hash`, `weight`, `max_fails`, `fail_timeout`, `backup`, `keepalive` | balancing |
| `limit_req`, `limit_conn`, `limit_req_status` | limits |
| `client_max_body_size` (1m by default) | body size |
| `proxy_cache_path`, `proxy_cache` | caching |
| `gzip`, `add_header … always` | compression and headers |

WebSocket needs `Upgrade` to be passed:

```nginx
proxy_http_version 1.1;
proxy_set_header Upgrade $http_upgrade;
proxy_set_header Connection "upgrade";
```

> ⚠️ Check: WebSocket, caching and gzip were not checked here; defaults follow the nginx documentation.

## How a server is chosen

Nginx first picks blocks by address and port, then by `server_name`; if no name matches, the `default_server` is used (without the mark, the first). An explicit default server that closes the connection keeps the app from being served under foreign names:

```console
$ printf '%s\n' 'server { listen 80 default_server; return 444; }' > /etc/nginx/conf.d/default.conf
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 1
$ curl -s -H 'Host: other.test' http://127.0.0.1/; echo "exit=$?"
exit=52
$ curl -s -o /dev/null -w '%{http_code}\n' -H 'Host: app.test' http://127.0.0.1/
200
```

`reload` starts new worker processes with the new configuration while old ones finish their connections, hence no downtime.

## Gotchas

- **`add_header` in a `location` cancels all inherited** `add_header` (same for `proxy_set_header`).
- **An app trusting `X-Forwarded-For` from anyone** can be fooled; trust only your proxy.
- **Names in `proxy_pass` are resolved once** at start; dynamic addresses need a `resolver` and a variable.
- **`if` inside `location`** behaves unexpectedly.
- **Passive checks:** without the commercial version Nginx learns of a dead node from a failed request.
- **Retrying on the next node** is not done for non-idempotent requests by default.

## Alternatives

- **Caddy** has HTTPS by default and a short config.
- **HAProxy** is stronger at balancing and observability.
- **Envoy** has dynamic configuration, service mesh.
- **YARP** is a proxy inside a .NET application.

## Interview questions

<details><summary>1. What does `proxy_pass` do?</summary>

Passes the request to another server.

→ [basics](basics.en.md#the-first-proxy)

</details>

<details><summary>2. Why `proxy_set_header Host $host`?</summary>

So the app sees the original name.

→ [basics](basics.en.md#client-headers)

</details>

<details><summary>3. What does a trailing slash in `proxy_pass` change?</summary>

The `location` prefix is replaced.

→ [basics](basics.en.md#the-slash-in-proxy_pass)

</details>

<details><summary>4. What does 502 mean?</summary>

The proxy got no valid response from the upstream.

→ [advanced](advanced.en.md#balancing-and-failure)

</details>

<details><summary>5. How does 504 differ from 502?</summary>

The upstream did not answer in time.

→ [advanced](advanced.en.md#limits-and-timeouts)

</details>

<details><summary>6. What code does exceeding `limit_req` give?</summary>

503 by default (`limit_req_status` changes it).

→ [advanced](advanced.en.md#limits-and-timeouts)

</details>

<details><summary>7. How is a `server` chosen?</summary>

By address and port, then `server_name`, else the default.

→ [expert](expert.en.md#how-a-server-is-chosen)

</details>

<details><summary>8. Why is `reload` downtime-free?</summary>

Old workers finish their connections.

→ [expert](expert.en.md#how-a-server-is-chosen)

</details>

<details><summary>9. Why is `add_header` in `location` risky?</summary>

It drops inherited headers.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Can `X-Forwarded-For` be trusted?</summary>

Only the value added by your proxy.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [10 · Networking](../../modules/10-networking/overview.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [A systemd service for an application](../../recipes/systemd-service-for-app/overview.en.md)
- [Kubernetes: Ingress and Gateway API](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.en.md)

## Sources

- [ngx_http_proxy_module](https://nginx.org/en/docs/http/ngx_http_proxy_module.html)
- [ngx_http_upstream_module](https://nginx.org/en/docs/http/ngx_http_upstream_module.html)
- [How nginx processes a request](https://nginx.org/en/docs/http/request_processing.html)
- [Configuring HTTPS servers](https://nginx.org/en/docs/http/configuring_https_servers.html)
- [ngx_http_limit_req_module](https://nginx.org/en/docs/http/ngx_http_limit_req_module.html)
- [Certbot instructions](https://certbot.eff.org/instructions)
