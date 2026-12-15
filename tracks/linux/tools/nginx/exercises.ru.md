---
title: "Упражнения: nginx"
lang: ru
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

# Упражнения: nginx

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

> Решения в виде запускаемых скриптов: [`code/solutions/`](code/solutions/). Каждый печатает `OK` для выполненной проверки.

## 1. 🟢 Свой статический сайт

**Задача:** отдайте каталог `/srv/site` на порту 8080; для неизвестных путей — 404.

**Ожидаемый результат:** `/` возвращает `<h1>home</h1>`, `/nope` — код 404.

<details><summary>Подсказка</summary>

`root` и `try_files`. Не забудьте `nginx -t`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Два экземпляра и резерв

**Задача:** распределяйте запросы 2:1 между портами 9001 и 9002, а 9003 держите в резерве.

**Ожидаемый результат:** из шести запросов четыре идут на 9001, два на 9002.

<details><summary>Подсказка</summary>

`weight`, `backup` и общая `zone`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Ограничить частоту

**Задача:** не более 1 запроса в секунду с адреса, но всплеск из трёх лишних запросов пропускайте сразу.

**Ожидаемый результат:** из шести быстрых запросов четыре успешны.

<details><summary>Подсказка</summary>

`limit_req_zone` в `http`, `limit_req … burst=3 nodelay` в `location`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Кэш без утечки чужих данных

**Задача:** кэшируйте ответы приложения, но никогда не используйте кэш для запросов с `Authorization`.

**Ожидаемый результат:** запросы с заголовком всегда доходят до приложения.

<details><summary>Подсказка</summary>

Две директивы с переменной `$http_authorization`.

</details>

<details><summary>Решение</summary>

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
