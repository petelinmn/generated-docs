---
title: "Nginx как reverse proxy: базовая теория"
lang: ru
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

# Nginx как reverse proxy: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено в контейнере Ubuntu 26.04; имя `app.test` передаётся в заголовке `Host`.

## Приложение

Два экземпляра этого сервера запущены на портах 9001 и 9002; он возвращает то, что получил:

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

## Первый прокси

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

Приложение получило `host` равный адресу upstream, а о клиенте ничего не знает.

## Заголовки клиента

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

## Слеш в proxy_pass

Если у `proxy_pass` есть путь (хотя бы `/`), совпавшая часть `location` заменяется им; если нет — путь передаётся как есть:

```console
$ printf '%s\n' 'server {' '  listen 8085;' '  location /a/ { proxy_pass http://127.0.0.1:9001; }' '  location /b/ { proxy_pass http://127.0.0.1:9001/; }' '}' > /etc/nginx/conf.d/slash.conf
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 1
$ curl -s http://127.0.0.1:8085/a/x | grep -o '"path": "[^"]*"'
"path": "/a/x"
$ curl -s http://127.0.0.1:8085/b/x | grep -o '"path": "[^"]*"'
"path": "/x"
$ rm /etc/nginx/conf.d/slash.conf; nginx -s reload 2>/dev/null
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Сеть](../../modules/10-networking/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [systemd-сервис для приложения](../../recipes/systemd-service-for-app/overview.ru.md)
- [Kubernetes: Ingress и Gateway API](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.ru.md)

## Источники

- [ngx_http_proxy_module](https://nginx.org/en/docs/http/ngx_http_proxy_module.html)
- [ngx_http_upstream_module](https://nginx.org/en/docs/http/ngx_http_upstream_module.html)
- [How nginx processes a request](https://nginx.org/en/docs/http/request_processing.html)
- [Configuring HTTPS servers](https://nginx.org/en/docs/http/configuring_https_servers.html)
- [ngx_http_limit_req_module](https://nginx.org/en/docs/http/ngx_http_limit_req_module.html)
- [Certbot instructions](https://certbot.eff.org/instructions)
