---
title: "nginx: базовая теория"
lang: ru
track: linux
kind: library
doc: basics
slug: nginx
part: 2
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# nginx: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/01-static-site.sh`](code/examples/01-static-site.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

Примеры проверены в контейнере Ubuntu 26.04 (`apt install nginx`, версия 1.28.3). Сайт лежит в `/srv/site`, стандартный сайт `/etc/nginx/sites-enabled/default` удалён.

## Как устроен

```mermaid
flowchart LR
    C[Клиент] --> W[worker]
    M[master: читает конфигурацию] -. управляет .-> W
    W --> F[(файлы)]
    W --> A[приложение]
```

**master** работает от root: открывает порты, читает конфигурацию, запускает и останавливает рабочие процессы. **worker** работает от непривилегированного пользователя и обслуживает соединения. Обычно `worker_processes auto` — по одному на ядро.

## Конфигурация

Главный файл — `/etc/nginx/nginx.conf`. Он состоит из **директив** (`listen 8080;`) и **блоков** (`server { … }`):

| Блок | Что настраивает |
|---|---|
| верхний уровень (main) | пользователь, число worker, модули |
| `events` | соединения на worker |
| `http` | всё про HTTP, общее для сайтов |
| `server` | один виртуальный сервер |
| `location` | обработку группы путей |

В пакете Ubuntu `nginx.conf` подключает файлы из `/etc/nginx/conf.d/*.conf` и `/etc/nginx/sites-enabled/*`. Отдельный сайт кладут туда.

## Статический сайт

```nginx
server {
    listen 8080;
    root /srv/site;

    location / {
        try_files $uri $uri/ =404;
    }
}
```

`root` задаёт каталог, `try_files` перебирает варианты: файл по пути запроса, затем каталог с таким именем, иначе код 404.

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

## Проверка и применение

```bash
nginx -t            # check the syntax and referenced files
nginx -s reload     # apply without dropping connections
nginx -T            # print the whole effective configuration
```

Ошибочная конфигурация при `reload` не применяется: продолжает работать прежняя.

```console
$ nginx -t
2026/12/14 19:09:14 [emerg] 67#67: unexpected "}" in /etc/nginx/conf.d/bad.conf:1
nginx: configuration file /etc/nginx/nginx.conf test failed
$ nginx -s reload
2026/12/14 19:09:14 [emerg] 68#68: unexpected "}" in /etc/nginx/conf.d/bad.conf:1
$ curl -s http://127.0.0.1:8080/
<h1>home</h1>
```

Это безопасно, но коварно: `systemctl reload nginx` может не показать ошибку, и вы будете считать, что изменения действуют. Всегда сначала `nginx -t`.

## Логи

- `/var/log/nginx/access.log` — по строке на запрос: адрес, время, запрос, код, размер, клиент.
- `/var/log/nginx/error.log` — причины ошибок: нет файла, недоступно приложение, ошибка конфигурации.

Увидели 404, 502 или 403 — сначала читайте `error.log`.

## Типичные ошибки

- ❌ Забыта `;` или `}` → `nginx -t` называет файл и строку.
- ❌ 403 на статике → у пользователя `www-data` нет права читать файл или войти в один из каталогов пути.
- ❌ Изменили файл и не сделали `reload`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Файлы и права](../../modules/04-files-and-permissions/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)

## Источники

- [Beginner's Guide](https://nginx.org/en/docs/beginners_guide.html)
- [Controlling nginx](https://nginx.org/en/docs/control.html)
- [Command-line parameters](https://nginx.org/en/docs/switches.html)
