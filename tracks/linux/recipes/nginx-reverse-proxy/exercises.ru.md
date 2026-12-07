---
title: "Упражнения: Nginx как reverse proxy"
lang: ru
track: linux
kind: recipe
doc: exercises
slug: nginx-reverse-proxy
part: 2
tags: [nginx, reverse-proxy, tls, load-balancing]
versions: "Ubuntu 26.04, nginx"
status: draft
updated: 2026-12-07
---

# Упражнения: Nginx как reverse proxy

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Статус-страница

**Задача:** добавьте `location = /healthz`, отвечающий `ok` без обращения к приложению.

**Ожидаемый результат:** `ok` при остановленных backend.

<details><summary>Подсказка</summary>

`return 200`.

</details>

<details><summary>Решение</summary>

```console
$ sed -i 's|    client_max_body_size 2m;|    client_max_body_size 2m;\n    location = /healthz { return 200 "ok\\n"; }|' /etc/nginx/sites-available/app
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 1
$ curl -s https://app.test/healthz
ok
```

</details>

## 2. Свой код лимита

**Задача:** сделайте так, чтобы лимит отвечал 429.

**Ожидаемый результат:** директива присутствует и конфиг проходит проверку.

<details><summary>Подсказка</summary>

`limit_req_status`.

</details>

<details><summary>Решение</summary>

```console
$ sed -i 's|zone=perip burst=10 nodelay;|zone=perip burst=10 nodelay;\n        limit_req_status 429;|' /etc/nginx/sites-available/app
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 3
$ for i in $(seq 1 30); do curl -s -o /dev/null -w '%{http_code}\n' https://app.test/; done | grep -c 429 | awk '{print ($1 > 0) ? "429 seen" : "no 429"}'
429 seen
```

</details>

## 3. Срок сертификата

**Задача:** выведите, истекает ли сертификат в ближайшие 40 дней.

**Ожидаемый результат:** «will expire».

<details><summary>Подсказка</summary>

`openssl x509 -checkend`.

</details>

<details><summary>Решение</summary>

```console
$ openssl x509 -in /etc/nginx/app.crt -noout -checkend $((40*86400))
Certificate will expire
```

</details>
