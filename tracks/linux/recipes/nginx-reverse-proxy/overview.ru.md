---
title: "Nginx как reverse proxy"
lang: ru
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

# Nginx как reverse proxy

🌐 **Русский** · [English](overview.en.md)

> Рецепт: поставить Nginx перед приложением — один вход для клиентов, TLS, несколько экземпляров и защита.

## Коротко

Приложение слушает локальный порт, а наружу смотрит **Nginx**: принимает HTTPS, передаёт запрос внутрь (`proxy_pass`), добавляет заголовки о настоящем клиенте, балансирует между экземплярами, ограничивает частоту и размер запросов. Сертификаты в production получают у удостоверяющего центра (Let's Encrypt через certbot); здесь используется самоподписанный.

## Ключевые идеи

- `server` выбирается по порту и `Host`; `location` — по пути.
- Без `proxy_set_header Host` приложение видит адрес upstream.
- Слеш в конце `proxy_pass` меняет путь.
- Всегда проверяйте конфиг: `nginx -t`, затем `reload`.
- Приложение должно слушать только `127.0.0.1` (или сокет).

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| TLS и виртуальные хосты на одной VM | Nginx |
| Автоматические сертификаты без настройки | Caddy |
| Динамические сервисы в контейнерах | Traefik, Ingress |
| Управляемый облачный вход | балансировщик провайдера |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проксирование на локальное приложение, заголовки |
| [2. Продвинутая теория](advanced.ru.md) | TLS, несколько экземпляров, таймауты, лимиты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux nginx-reverse-proxy level 5` |
| 6. Тесты | пока не создан — `/learn linux nginx-reverse-proxy level 6` |

## Связанные материалы

- [10 · Сеть](../../modules/10-networking/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [systemd-сервис для приложения](../../recipes/systemd-service-for-app/overview.ru.md)
- [Kubernetes: Ingress и Gateway API](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.ru.md)
- [Инструмент: nginx](../../tools/nginx/overview.ru.md)
- [Инструмент: curl](../../tools/curl/overview.ru.md)
