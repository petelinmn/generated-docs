---
title: "curl: базовая теория"
lang: ru
track: linux
kind: library
doc: basics
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# curl: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/01-basics.sh`](code/examples/01-basics.sh), [`examples/02-send-data.sh`](code/examples/02-send-data.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

Примеры проверены на curl 8.18.0. `$B` — учебный сервер `http://127.0.0.1:8000`, который в ответ возвращает полученный запрос в JSON.

## Запрос и ответ

```console
$ curl -s $B/hello
{"method": "GET", "path": "/hello"}
$ curl -i -s $B/hello
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.14.4
Date: Mon, 14 Dec 2026 19:11:20 GMT
Content-Length: 36

{"method": "GET", "path": "/hello"}
```

| Ключ | Что делает |
|---|---|
| `-i` | показать заголовки ответа вместе с телом |
| `-I` | отправить HEAD — только заголовки |
| `-v` | подробный ход обмена |
| `-s`, `-S` | не показывать прогресс; но сообщения об ошибках оставить |
| `-o файл`, `-O` | сохранить в файл; под именем из URL |
| `-H "Имя: значение"` | добавить или заменить заголовок |

## Что на самом деле происходит

```console
$ curl -v -s -o /dev/null $B/hello
*   Trying 127.0.0.1:8000...
* Established connection to 127.0.0.1 (127.0.0.1 port 8000) from 127.0.0.1 port 43988
* using HTTP/1.x
> GET /hello HTTP/1.1
> Host: 127.0.0.1:8000
> User-Agent: curl/8.18.0
> Accept: */*
>
* Request completely sent off
< HTTP/1.1 200 OK
< Server: BaseHTTP/0.6 Python/3.14.4
< Date: Mon, 14 Dec 2026 19:11:20 GMT
< Content-Length: 36
<
{ [36 bytes data]
* Connection #0 to host 127.0.0.1:8000 left intact
```

`>` — отправлено, `<` — получено, `*` — пояснения curl.

## Отправка данных

```console
$ curl -s -d "name=ann&age=30" $B/u
{"method": "POST", "path": "/u", "type": "application/x-www-form-urlencoded", "body": "name=ann&age=30"}
$ curl -s --json "{\"name\":\"ann\"}" $B/u
{"method": "POST", "path": "/u", "type": "application/json", "body": "{\"name\":\"ann\"}"}
$ curl -s -G --data-urlencode "q=a b&c" $B/search
{"method": "GET", "path": "/search?q=a+b%26c"}
$ curl -s -X DELETE $B/u/1
{"method": "DELETE", "path": "/u/1"}
```

- `-d` отправляет тело как форму и делает метод POST.
- `--json` ставит `Content-Type` и `Accept` в `application/json`.
- `-G` переносит данные из `-d` в query string.
- `--data-urlencode` сам кодирует пробелы и `&`.
- `-X` меняет только название метода; для GET и POST он не нужен.

## Типичные ошибки

- ❌ URL с `&` или `?` без кавычек → оболочка разрежет команду. ✅ `curl "http://host/a?x=1&y=2"`.
- ❌ `-k` «чтобы заработало» → проверка сертификата отключена. ✅ укажите свой CA: `--cacert ca.pem`.
- ❌ Пароль в командной строке виден в истории и списке процессов. ✅ `-n` и файл `.netrc` или `-K файл`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Сеть](../../modules/10-networking/overview.ru.md)
- [HTTP](../../../networks/modules/05-http/overview.ru.md)

## Источники

- [curl man page](https://curl.se/docs/manpage.html)
- [Everything curl: HTTP](https://everything.curl.dev/http/index.html)
