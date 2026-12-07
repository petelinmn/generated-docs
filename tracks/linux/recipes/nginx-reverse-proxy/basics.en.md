---
title: "Nginx as a reverse proxy: basics"
lang: en
track: linux
kind: recipe
doc: basics
slug: nginx-reverse-proxy
part: 2
tags: [nginx, reverse-proxy, tls, load-balancing]
versions: "Ubuntu 26.04, nginx"
status: draft
updated: 2026-12-07
---

# Nginx as a reverse proxy: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified in an Ubuntu 26.04 container; the name `app.test` is supplied with the `Host` header.

## The application

Two instances of this server run on ports 9001 and 9002; it returns what it received:

`/lab/app.py`:

```python
import http.server, json, sys, time

class Handler(http.server.BaseHTTPRequestHandler):
    def do_GET(self):
        if self.path == "/slow":
            time.sleep(3)
        body = json.dumps({"port": self.server.server_port, "path": self.path,
                           "host": self.headers.get("Host"),
                           "xff": self.headers.get("X-Forwarded-For"),
                           "proto": self.headers.get("X-Forwarded-Proto")}) + "\n"
        self.send_response(200)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body.encode())

    def log_message(self, *args):
        pass

http.server.ThreadingHTTPServer(("127.0.0.1", int(sys.argv[1])), Handler).serve_forever()
```

## The first proxy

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

The app received a `host` equal to the upstream address and knows nothing about the client.

## Client headers

`/etc/nginx/sites-available/app`:

```nginx
server {
    listen 80;
    server_name app.test;

    location / {
        proxy_pass http://127.0.0.1:9001;
        proxy_set_header Host              $host;
        proxy_set_header X-Real-IP         $remote_addr;
        proxy_set_header X-Forwarded-For   $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

```console
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 1
$ curl -s -H 'Host: app.test' http://127.0.0.1/hello
{"port": 9001, "path": "/hello", "host": "app.test", "xff": "127.0.0.1", "proto": "http"}
```

## The slash in proxy_pass

If `proxy_pass` has a path (even just `/`), the matched part of `location` is replaced with it; if not, the path is passed unchanged:

```console
$ printf '%s\n' 'server {' '  listen 8085;' '  location /a/ { proxy_pass http://127.0.0.1:9001; }' '  location /b/ { proxy_pass http://127.0.0.1:9001/; }' '}' > /etc/nginx/conf.d/slash.conf
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 1
$ curl -s http://127.0.0.1:8085/a/x | grep -o '"path": "[^"]*"'
"path": "/a/x"
$ curl -s http://127.0.0.1:8085/b/x | grep -o '"path": "[^"]*"'
"path": "/x"
$ rm /etc/nginx/conf.d/slash.conf; nginx -s reload 2>/dev/null
```

## Related materials

- [Advanced theory](advanced.en.md)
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
