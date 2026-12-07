---
title: "Nginx as a reverse proxy: advanced"
lang: en
track: linux
kind: recipe
doc: advanced
slug: nginx-reverse-proxy
part: 2
tags: [nginx, reverse-proxy, tls, load-balancing]
versions: "Ubuntu 26.04, nginx"
status: draft
updated: 2026-12-07
---

# Nginx as a reverse proxy: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). A production configuration over the same two instances.

## A certificate

```console
$ openssl req -x509 -newkey rsa:2048 -nodes -days 30 -keyout /etc/nginx/app.key -out /etc/nginx/app.crt -subj '/CN=app.test' -addext 'subjectAltName=DNS:app.test' 2>/dev/null
$ chmod 600 /etc/nginx/app.key
$ openssl x509 -in /etc/nginx/app.crt -noout -subject -ext subjectAltName | sed 's/^ *//'
subject=CN=app.test
X509v3 Subject Alternative Name: 
DNS:app.test
$ echo '127.0.0.1 app.test' >> /etc/hosts
$ echo 'cacert = /etc/nginx/app.crt' > ~/.curlrc
```

The last two commands are only for the experiment: the name `app.test` points to the local machine and `curl` trusts the self-signed certificate.

In production `certbot --nginx -d example.com` obtains a Let's Encrypt certificate and sets up renewal. It requires a public domain.

> ⚠️ Check: certbot was not run here.

## The full configuration

`/etc/nginx/sites-available/app`:

```nginx
upstream app_backend {
    zone app_backend 64k;
    server 127.0.0.1:9001;
    server 127.0.0.1:9002;
    keepalive 16;
}

limit_req_zone $binary_remote_addr zone=perip:10m rate=5r/s;

server {
    listen 80;
    server_name app.test;
    return 301 https://$host$request_uri;
}

server {
    listen 443 ssl;
    http2 on;
    server_name app.test;

    ssl_certificate     /etc/nginx/app.crt;
    ssl_certificate_key /etc/nginx/app.key;
    ssl_protocols TLSv1.2 TLSv1.3;

    client_max_body_size 2m;

    location / {
        limit_req zone=perip burst=10 nodelay;
        proxy_pass http://app_backend;
        proxy_http_version 1.1;
        proxy_set_header Connection        "";
        proxy_set_header Host              $host;
        proxy_set_header X-Forwarded-For   $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_connect_timeout 2s;
        proxy_read_timeout 2s;
    }
}
```

```console
$ curl -s -o /dev/null -w '%{http_code} %{redirect_url}\n' -H 'Host: app.test' http://127.0.0.1/x
301 https://app.test/x
$ curl -s -w 'HTTP/%{http_version}\n' https://app.test/x
{"port": 9001, "path": "/x", "host": "app.test", "xff": "127.0.0.1", "proto": "https"}
HTTP/2
```

HTTP is redirected to HTTPS and the app gets `proto: https`.

## Balancing and failure

Round-robin by default:

```console
$ for i in 1 2 3 4; do curl -s https://app.test/ | grep -o '"port": [0-9]*'; done
"port": 9002
"port": 9001
"port": 9002
"port": 9001
```

The alternation is visible thanks to `zone`: without it each worker process keeps its own counter, and sparse requests may all go to the first server.

One instance stopped and requests go to the other; both stopped gives 502:

```console
$ sleep 12
$ pkill -f 'app.py 9002'
$ for i in 1 2 3 4; do curl -s https://app.test/ | grep -o '"port": [0-9]*'; done
"port": 9001
"port": 9001
"port": 9001
"port": 9001
$ pkill -f 'app.py 9001'
$ sleep 1
$ curl -s -o /dev/null -w '%{http_code}\n' https://app.test/
502
```

## Limits and timeouts

`rate=5r/s` with `burst=10 nodelay`: a spike passes, the rest is rejected with 503:

```console
$ sleep 3
$ for i in $(seq 1 30); do curl -s -o /dev/null -w '%{http_code}\n' https://app.test/; done | sort | uniq -c
     12 200
     18 503
```

A response slower than `proxy_read_timeout` becomes 504:

```console
$ sleep 3
$ curl -s -o /dev/null -w '%{http_code} after %{time_total}s\n' https://app.test/slow | sed -E 's/([0-9])\.[0-9]+s/\1.xs/'
504 after 4.xs
$ tail -2 /var/log/nginx/error.log | grep -o 'upstream timed out[^,]*' | head -2
upstream timed out (110: Connection timed out) while reading response header from upstream
upstream timed out (110: Connection timed out) while reading response header from upstream
```

It took 4 seconds with a 2 second timeout: the GET was retried on the second server, which was too slow as well.

A body that is too large gives 413:

```console
$ head -c 3M /dev/zero > /lab/big
$ curl -s -o /dev/null -w '%{http_code}\n' --data-binary @/lab/big https://app.test/
413
```

## Related materials

- [Expert theory](expert.en.md)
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
