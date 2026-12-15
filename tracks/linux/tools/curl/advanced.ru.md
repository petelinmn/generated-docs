---
title: "curl: продвинутая теория"
lang: ru
track: linux
kind: library
doc: advanced
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# curl: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/03-errors-and-exit-codes.sh`](code/examples/03-errors-and-exit-codes.sh), [`examples/04-redirects.sh`](code/examples/04-redirects.sh), [`examples/05-cookies-and-auth.sh`](code/examples/05-cookies-and-auth.sh), [`examples/06-retry-timing-reuse.sh`](code/examples/06-retry-timing-reuse.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## HTTP-ошибки и код возврата

```console
$ curl -s $B/missing; echo "exit $?"
{"error":"not found"}
exit 0
$ curl -sS -f $B/missing; echo "exit $?"
curl: (22) The requested URL returned error: 404
exit 22
$ curl -sS --fail-with-body $B/missing; echo "exit $?"
curl: (22) The requested URL returned error: 404
{"error":"not found"}
exit 22
```

Без `-f` ответ 404 — это успешная передача данных. `-f` возвращает код 22 и прячет тело, `--fail-with-body` возвращает тот же код и тело сохраняет.

## Сетевые ошибки

```console
$ curl -sS http://127.0.0.1:1/; echo "exit $?"
curl: (7) Failed to connect to 127.0.0.1 port 1 after 0 ms: Could not connect to server
exit 7
$ curl -sS http://no-such-host.invalid/; echo "exit $?"
curl: (6) Could not resolve host: no-such-host.invalid
exit 6
$ curl -sS -m 1 $B/slow; echo "exit $?"
curl: (28) Operation timed out after 1001 milliseconds with 0 bytes received
exit 28
```

| Код | Причина |
|---|---|
| 6 | имя не разрешилось |
| 7 | не удалось соединиться |
| 22 | HTTP 400 и выше (с `-f`) |
| 28 | истёк таймаут |
| 35, 60 | ошибка TLS; сертификату не доверяют |

`--connect-timeout` ограничивает только установку соединения, `-m` (`--max-time`) — всю операцию.

## Перенаправления

```console
$ curl -s -o /dev/null -w "%{http_code} -> %{redirect_url}\n" $B/old
302 -> http://127.0.0.1:8000/new
$ curl -s -L -d x=1 $B/old          # 302: the POST became a GET
{"method": "GET", "path": "/new"}
$ curl -s -L -d x=1 $B/moved307     # 307: method and body are kept
{"method": "POST", "path": "/new", "type": "application/x-www-form-urlencoded", "body": "x=1"}
$ curl -s -L -d x=1 $B/moved303
{"method": "GET", "path": "/new"}
$ curl -s -L -X POST -d x=1 $B/moved303
{"method": "POST", "path": "/new"}
```

После 301, 302 и 303 curl с `-L` превращает POST в GET, после 307 и 308 сохраняет метод и тело. `-X POST` заставляет писать `POST` и дальше, причём без тела, — поэтому с `-L` он вреден.

## Cookie и аутентификация

```console
$ curl -s -c jar.txt $B/login
in
$ grep sid jar.txt
#HttpOnly_127.0.0.1	FALSE	/	FALSE	0	sid	abc123
$ curl -s -b jar.txt $B/me
{"method": "GET", "path": "/me", "cookie": "sid=abc123"}
$ curl -s -u ann:s3cret $B/me
{"method": "GET", "path": "/me", "auth": "Basic YW5uOnMzY3JldA=="}
```

`-c` записывает cookie в файл, `-b` отправляет их. `-u` формирует заголовок Basic — это base64, а не шифрование, поэтому нужен HTTPS. Токен передают так: `-H "Authorization: Bearer $TOKEN"`. При переходе на другой хост curl не переносит учётные данные.

## Повторы

```console
$ # /flaky answers 503, 503, 200 in turn
$ curl -sS -f --retry 3 --retry-delay 1 $B/flaky; echo "exit $?"
curl: (22) The requested URL returned error: 503
ok
exit 0
```

`--retry` повторяет при временных ошибках: таймаутах и кодах 408, 429, 500, 502, 503, 504 (и 522, 524). Между попытками пауза растёт, если не задан `--retry-delay`; `Retry-After` учитывается.

## Замеры времени

```console
$ curl -s -o /dev/null -w "dns=%{time_namelookup} connect=%{time_connect} ttfb=%{time_starttransfer} total=%{time_total}\n" $B/slow
dns=0.000013 connect=0.000093 ttfb=3.000696 total=3.000740
```

`-w` печатает переменные после передачи: `time_namelookup`, `time_connect`, `time_appconnect` (TLS), `time_starttransfer` (первый байт), `time_total`. Значения накопительные от начала запроса.

## Надёжный вызов в скрипте

```bash
curl -sS --fail-with-body \
     --connect-timeout 3 --max-time 10 \
     --retry 3 \
     -H "Authorization: Bearer ${TOKEN:?}" \
     -o response.json \
     "https://api.example.com/items"
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [09 · Bash-скрипты](../../modules/09-bash-scripting/overview.ru.md)
- [TLS](../../../networks/modules/06-tls/overview.ru.md)

## Источники

- [Exit codes](https://curl.se/libcurl/c/libcurl-errors.html)
- [--retry](https://curl.se/docs/manpage.html#--retry)
- [--write-out](https://curl.se/docs/manpage.html#-w)
- [Redirects](https://everything.curl.dev/http/redirects.html)
