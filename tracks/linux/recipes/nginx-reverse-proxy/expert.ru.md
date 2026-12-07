---
title: "Nginx как reverse proxy: экспертная теория"
lang: ru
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

# Nginx как reverse proxy: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

| Директива | Назначение |
|---|---|
| `listen … ssl`, `http2 on`, `server_name` | приём и выбор сервера |
| `location =`, `^~`, `~`, `~*`, префикс | порядок сопоставления путей |
| `proxy_pass`, `proxy_set_header`, `proxy_http_version` | проксирование |
| `proxy_connect_timeout`, `_send_`, `_read_` | таймауты (по умолчанию 60s) |
| `proxy_buffering`, `proxy_request_buffering` | буферизация (важна для SSE и потоков) |
| `upstream`: `least_conn`, `ip_hash`, `weight`, `max_fails`, `fail_timeout`, `backup`, `keepalive` | балансировка |
| `limit_req`, `limit_conn`, `limit_req_status` | ограничения |
| `client_max_body_size` (1m по умолчанию) | размер тела |
| `proxy_cache_path`, `proxy_cache` | кеширование |
| `gzip`, `add_header … always` | сжатие и заголовки |

WebSocket требует передачи `Upgrade`:

```nginx
proxy_http_version 1.1;
proxy_set_header Upgrade $http_upgrade;
proxy_set_header Connection "upgrade";
```

> ⚠️ Проверить: WebSocket, кеш и gzip здесь не проверялись; значения по умолчанию — по документации nginx.

## Как выбирается сервер

Nginx сначала выбирает блоки по адресу и порту, затем по `server_name`; если имя не подошло — берётся `default_server` (а без пометки — первый). Явный «сервер по умолчанию», закрывающий соединение, не отдаёт приложение по чужим именам:

```console
$ printf '%s\n' 'server { listen 80 default_server; return 444; }' > /etc/nginx/conf.d/default.conf
$ nginx -t -q && nginx -s reload 2>/dev/null && sleep 1
$ curl -s -H 'Host: other.test' http://127.0.0.1/; echo "exit=$?"
exit=52
$ curl -s -o /dev/null -w '%{http_code}\n' -H 'Host: app.test' http://127.0.0.1/
200
```

`reload` запускает новые рабочие процессы с новой конфигурацией, а старые доживают текущие соединения — поэтому он без простоя.

## Подвохи

- **`add_header` в `location` отменяет все унаследованные** `add_header` (то же с `proxy_set_header`).
- **Приложение доверяет `X-Forwarded-For` от кого угодно** — клиент может подделать; доверяйте только своему прокси.
- **Имена в `proxy_pass` разрешаются один раз** при старте; для динамических адресов нужен `resolver` и переменная.
- **`if` внутри `location`** ведёт себя неожиданно.
- **Пассивные проверки:** без коммерческой версии Nginx узнаёт о мёртвом узле по неудачному запросу.
- **Повторы к следующему узлу** для неидемпотентных запросов по умолчанию не делаются.

## Альтернативы

- **Caddy** — HTTPS по умолчанию и короткий конфиг.
- **HAProxy** — сильнее в балансировке и наблюдаемости.
- **Envoy** — динамическая конфигурация, service mesh.
- **YARP** — прокси внутри .NET-приложения.

## Вопросы с собеседований

<details><summary>1. Что делает `proxy_pass`?</summary>

Передаёт запрос другому серверу.

→ [основы](basics.ru.md#первый-прокси)

</details>

<details><summary>2. Зачем `proxy_set_header Host $host`?</summary>

Чтобы приложение видело исходное имя.

→ [основы](basics.ru.md#заголовки-клиента)

</details>

<details><summary>3. Что меняет слеш в конце `proxy_pass`?</summary>

Префикс `location` заменяется.

→ [основы](basics.ru.md#слеш-в-proxy_pass)

</details>

<details><summary>4. Что означает 502?</summary>

Прокси не получил корректный ответ от upstream.

→ [продвинутая](advanced.ru.md#балансировка-и-отказ)

</details>

<details><summary>5. Чем 504 отличается от 502?</summary>

Upstream не ответил вовремя.

→ [продвинутая](advanced.ru.md#лимиты-и-таймауты)

</details>

<details><summary>6. Какой код при превышении `limit_req`?</summary>

503 по умолчанию (меняется `limit_req_status`).

→ [продвинутая](advanced.ru.md#лимиты-и-таймауты)

</details>

<details><summary>7. Как выбирается `server`?</summary>

По адресу и порту, затем `server_name`, иначе default.

→ [эксперт](expert.ru.md#как-выбирается-сервер)

</details>

<details><summary>8. Почему `reload` без простоя?</summary>

Старые worker-процессы дорабатывают соединения.

→ [эксперт](expert.ru.md#как-выбирается-сервер)

</details>

<details><summary>9. Чем опасен `add_header` в `location`?</summary>

Отменяет унаследованные заголовки.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Можно ли доверять `X-Forwarded-For`?</summary>

Только значению, добавленному вашим прокси.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
