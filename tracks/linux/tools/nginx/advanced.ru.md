---
title: "nginx: продвинутая теория"
lang: ru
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

# nginx: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/02-location-matching.sh`](code/examples/02-location-matching.sh), [`examples/03-root-vs-alias.sh`](code/examples/03-root-vs-alias.sh), [`examples/04-load-balancing.sh`](code/examples/04-load-balancing.sh), [`examples/05-proxy-cache.sh`](code/examples/05-proxy-cache.sh), [`examples/06-rate-limit.sh`](code/examples/06-rate-limit.sh), [`examples/08-tls-http2.sh`](code/examples/08-tls-http2.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Как выбирается location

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

Алгоритм:

1. Точное совпадение `=` — поиск окончен.
2. Находится **самый длинный** совпавший префикс.
3. Если он помечен `^~` — регулярные выражения не проверяются.
4. Иначе регулярные выражения проверяются **в порядке записи**, побеждает первое совпавшее (`~` учитывает регистр, `~*` — нет).
5. Если ни одно не совпало — берётся префикс из шага 2.

Поэтому `/docs/logo.png` ушёл в регулярное выражение, а не в `/docs/`.

## root и alias

```nginx
server {
    listen 8082;
    location /a/      { alias /srv/site/assets/; }   # /a/app.css      -> /srv/site/assets/app.css
    location /assets/ { root /srv/site; }            # /assets/app.css -> /srv/site/assets/app.css
    location /bad/    { root /srv/site/assets; }     # /bad/app.css    -> /srv/site/assets/bad/app.css
}
```

`root` **дописывает** весь URI к каталогу, `alias` **заменяет** совпавшую часть. Запрос `/bad/app.css` искал файл `/srv/site/assets/bad/app.css` и получил 404 — это видно в `error.log`.

## return, rewrite, try_files

- `return 301 https://$host$request_uri;` — самый простой и быстрый редирект.
- `rewrite regex replacement flag;` — переписывает URI. `last` заново ищет `location`, `break` остаётся в текущем, `redirect` и `permanent` отвечают 302 и 301.
- `try_files $uri /index.html;` — одностраничное приложение: неизвестный путь отдаёт `index.html`.

Переменная `$uri` — текущий нормализованный путь (меняется после `rewrite`), `$request_uri` — исходный, с query string.

## Балансировка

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

| Метод | Директива | Когда |
|---|---|---|
| По кругу с весами | по умолчанию | одинаковые быстрые запросы |
| Меньше всего соединений | `least_conn` | запросы разной длительности |
| По адресу клиента | `ip_hash` | «липкие» сессии |
| По ключу | `hash $request_uri consistent` | кэши, шардирование |
| Два случайных | `random two least_conn` | несколько балансировщиков |

`backup` получает запросы, только когда остальные недоступны. Неудачный сервер исключается по `max_fails` (по умолчанию 1) на время `fail_timeout` (10 с). Это **пассивные** проверки: сервер проверяется настоящими запросами клиентов.

## Keepalive к приложению

В 1.28 nginx по умолчанию открывает к upstream новое соединение на каждый запрос. Чтобы переиспользовать их:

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

С 1.29.7 (и в стабильной ветке 1.30) keepalive к upstream и HTTP/1.1 включены по умолчанию; явная настройка выше работает в обеих версиях.

## Кэш ответов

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

Каталог `/var/cache/nginx` в пакете Ubuntu надо создать самому (`mkdir -p /var/cache/nginx`), иначе `nginx -t` падает с `mkdir() … failed`. Что кэшировать и на сколько, определяют заголовки `X-Accel-Expires`, `Cache-Control`, `Expires` и директива `proxy_cache_valid`. Ответ с `Set-Cookie` или `Cache-Control: private` не кэшируется.

## Ограничение частоты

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

`rate=1r/s` — это не «пачка в секунду», а интервал между запросами. `burst` разрешает всплеск, `nodelay` пропускает его без задержки. Код отказа меняет `limit_req_status 429;`.

## TLS и HTTP/2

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

Настоящие сертификаты получают у удостоверяющего центра, например через certbot (Let's Encrypt).

## Лучшие практики

- Один сайт — один файл; общее выносите в `include`.
- `nginx -t` перед каждым `reload`, в том числе в автоматизации.
- Передавайте приложению `Host`, `X-Forwarded-For`, `X-Forwarded-Proto` — см. [рецепт](../../recipes/nginx-reverse-proxy/basics.ru.md).
- Задайте `default_server`, который не отдаёт ничего лишнего.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Рецепт: Nginx как reverse proxy](../../recipes/nginx-reverse-proxy/advanced.ru.md)
- [Сети: балансировка, прокси и CDN](../../../networks/modules/11-load-balancing-and-cdn/overview.ru.md)
- [Сети: HTTP](../../../networks/modules/05-http/overview.ru.md)

## Источники

- [location](https://nginx.org/en/docs/http/ngx_http_core_module.html#location)
- [ngx_http_upstream_module](https://nginx.org/en/docs/http/ngx_http_upstream_module.html)
- [proxy_cache](https://nginx.org/en/docs/http/ngx_http_proxy_module.html#proxy_cache)
- [ngx_http_limit_req_module](https://nginx.org/en/docs/http/ngx_http_limit_req_module.html)
- [Configuring HTTPS servers](https://nginx.org/en/docs/http/configuring_https_servers.html)
