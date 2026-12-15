---
title: "nginx: экспертная теория"
lang: ru
track: linux
kind: library
doc: expert
slug: nginx
part: 2
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# nginx: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/04-load-balancing.sh`](code/examples/04-load-balancing.sh), [`examples/05-proxy-cache.sh`](code/examples/05-proxy-cache.sh), [`examples/07-inheritance-gotchas.sh`](code/examples/07-inheritance-gotchas.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Под капотом

Worker однопоточен и ждёт событий от всех своих соединений сразу (на Linux — `epoll`). Пока данных нет, соединение почти ничего не стоит. Отсюда правило: всё, что блокирует worker (медленный диск, тяжёлый модуль), останавливает все его соединения. Верхняя граница соединений — `worker_processes × worker_connections` (в пакете Ubuntu 768 на worker); при проксировании на один запрос клиента уходит два соединения.

Выбор `server`: сначала по паре адрес-порт из `listen`, затем по `Host`: точное имя → самое длинное с `*` в начале → самое длинное с `*` в конце → первое совпавшее регулярное выражение. Если ничего не подошло — `default_server`, а без него первый `server` для этого порта.

Запрос проходит фазы по порядку, и директивы выполняются по фазам, а не по порядку строк:

| Фаза | Что в ней |
|---|---|
| post-read | `set_real_ip_from` |
| server-rewrite | `rewrite`, `return`, `set` в `server` |
| find-config | выбор `location` |
| rewrite | `rewrite`, `return`, `set`, `if` в `location` |
| preaccess | `limit_req`, `limit_conn` |
| access | `allow`, `deny`, `auth_basic`, `auth_request` |
| precontent | `try_files`, `mirror` |
| content | `proxy_pass`, `fastcgi_pass`, отдача файлов |
| log | `access_log` |

## Справочник

### Управление

| Команда или сигнал | Действие |
|---|---|
| `-s reload` (HUP) | новая конфигурация, старые worker дослуживают запросы |
| `-s quit` (QUIT) | плавная остановка |
| `-s stop` (TERM) | немедленная остановка |
| `-s reopen` (USR1) | переоткрыть логи после ротации |
| USR2 | замена исполняемого файла на ходу |
| `-t`, `-T` | проверить; проверить и вывести конфигурацию |
| `-V` | версия и параметры сборки (какие модули есть) |

### location и пути

| Синтаксис | Смысл |
|---|---|
| `= /p` | только точный путь |
| `/p` | префикс |
| `^~ /p` | префикс, отменяющий регулярные выражения |
| `~ re`, `~* re` | регулярное выражение с учётом и без учёта регистра |
| `@name` | внутренний, для `try_files` и `error_page` |

### Проксирование

| Директива | По умолчанию | Смысл |
|---|---|---|
| `proxy_connect_timeout` | 60s | установка соединения |
| `proxy_send_timeout`, `proxy_read_timeout` | 60s | пауза между двумя операциями, не всё время ответа |
| `proxy_buffering` | on | читать ответ приложения целиком в буферы |
| `proxy_next_upstream` | `error timeout` | когда пробовать другой сервер; POST повторяется только с `non_idempotent` |
| `client_max_body_size` | 1m | иначе 413 |
| `proxy_cache_key` | `$scheme$proxy_host$request_uri` | ключ кэша |
| `proxy_cache_use_stale` | off | отдавать устаревшее при ошибках |
| `proxy_cache_lock` | off | один запрос к приложению на ключ |

Для WebSocket нужны `proxy_http_version 1.1`, `proxy_set_header Upgrade $http_upgrade` и `proxy_set_header Connection "upgrade"`.

Имена в `upstream` разрешаются при загрузке конфигурации. Чтобы следить за изменением DNS, нужны `resolver`, `zone` и параметр `resolve` у `server` (в открытой версии с 1.27.3).

### Прочее

| Тема | Директивы |
|---|---|
| Сжатие | `gzip on;` сжимает только `text/html`, остальные типы — в `gzip_types` |
| Переменные по таблице | `map $http_user_agent $kind { default browser; ~*curl cli; }` |
| Ошибки | `error_page 502 503 /50x.html;` |
| Доступ | `allow`, `deny`, `auth_basic`, `auth_request` |
| Статистика | `stub_status;` |
| TCP и UDP | блок `stream { }` (в Ubuntu модуль динамический) |
| HTTP/3 | `listen 443 quic reuseport;` и заголовок `Alt-Svc` |

```console
$ curl -s http://127.0.0.1:8089/
Active connections: 1
server accepts handled requests
 80 80 79
Reading: 0 Writing: 1 Waiting: 0
```

## Подвохи

### Без zone каждый worker балансирует сам

Тот же `upstream`, что в [продвинутой теории](advanced.ru.md), но без строки `zone`, на машине с 12 worker отдал все шесть запросов первому серверу:

```text
9001 9001 9001 9001 9001 9001
```

У каждого worker своя очередь, и каждый начинает с первого сервера. `zone` делает состояние общим.

### return выполняется раньше проверки доступа

```console
$ # location /closed/ { deny all; return 200 "open anyway\n"; }
$ curl -s http://127.0.0.1:8090/closed/x
open anyway
$ # location /files/ { deny all; }
$ curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8090/files/x
403
```

`return` относится к фазе rewrite, `deny` и `limit_req` — к более поздним, до которых запрос не доходит.

### add_header заменяется, а не дополняется

```nginx
server {
    listen 8086;
    add_header X-Frame-Options DENY;
    location /a { return 200 "a\n"; }
    location /b { add_header X-Extra 1; return 200 "b\n"; }
}
```

```console
$ curl -sI http://127.0.0.1:8086/a | grep ^X-
X-Frame-Options: DENY
$ curl -sI http://127.0.0.1:8086/b | grep ^X-
X-Extra: 1
```

Стоит добавить один `add_header` на уровне ниже — все унаследованные пропадают. То же с `proxy_set_header`. С 1.29.3 есть `add_header_inherit merge;`. Кроме того, без параметра `always` заголовок не добавляется к ответам с ошибкой: в `location /err { add_header X-A 1; add_header X-B 2 always; return 404; }` клиент получает только `X-B`.

### Кэш не различает пользователей

```console
$ curl -s -D - -o /dev/null -H "Authorization: Bearer ann" http://127.0.0.1:8084/me | grep X-Cache
X-Cache: MISS
$ curl -s -D - -o /dev/null -H "Authorization: Bearer bob" http://127.0.0.1:8084/me | grep X-Cache
X-Cache: HIT
```

Боб получил ответ, сохранённый для Анны: `Authorization` не входит в ключ кэша и сам по себе не отключает кэш. Для личных данных добавляйте `proxy_cache_bypass $http_authorization;` и `proxy_no_cache $http_authorization;` или пусть приложение отвечает `Cache-Control: private`.

### Регулярный location и путь в proxy_pass

`location ~ ^/x { proxy_pass http://127.0.0.1:9001/y; }` не проходит проверку:

```text
[emerg] "proxy_pass" cannot have URI part in location given by regular expression, or inside named location, or inside "if" statement, or inside "limit_except" block
```

### Коды 499, 502 и 504

| Код | Что случилось |
|---|---|
| 499 | клиент закрыл соединение раньше ответа (пишется только в лог) |
| 502 | приложение отказало в соединении или вернуло не HTTP |
| 504 | приложение не успело за `proxy_read_timeout` |

### if внутри location

`if` относится к модулю rewrite. Внутри `location` предсказуемо работают только `return` и `rewrite … last`; остальное переносите в `map` или отдельные `location`.

## Компромиссы и альтернативы

| Инструмент | Сильная сторона | Цена |
|---|---|---|
| nginx | статика, прокси и кэш в одном процессе | активные проверки здоровья и API — в коммерческой версии |
| HAProxy | балансировка L4 и L7, подробная статистика | не веб-сервер для файлов |
| Caddy | автоматический HTTPS | меньше распространён |
| Envoy | динамическая конфигурация по API | сложнее настраивать вручную |

## Вопросы с собеседований

**1. Почему nginx держит много соединений с малым числом процессов?**

<details><summary>Ответ</summary>

Событийный цикл и неблокирующий ввод-вывод: соединение не занимает поток, пока по нему нет данных.

</details>

**2. Что происходит при reload?**

<details><summary>Ответ</summary>

Master проверяет конфигурацию, запускает новые worker и просит старые завершиться после текущих запросов. В это время видны процессы `worker process is shutting down`. При ошибке остаётся старая конфигурация.

</details>

**3. Имеет ли значение порядок location?**

<details><summary>Ответ</summary>

Только между регулярными выражениями. Префиксные выбираются по длине.

</details>

**4. Чем root отличается от alias?**

<details><summary>Ответ</summary>

`root` дописывает URI целиком, `alias` заменяет совпавшую часть пути.

</details>

**5. Что означает 502 в отличие от 504?**

<details><summary>Ответ</summary>

502 — не удалось получить корректный ответ (чаще отказ в соединении), 504 — истёк таймаут ожидания.

</details>

**6. Почему веса «не работают» на стенде?**

<details><summary>Ответ</summary>

Нет `zone`: состояние балансировки у каждого worker своё. При малом числе запросов это сильно заметно.

</details>

**7. Как приложению узнать настоящий адрес клиента?**

<details><summary>Ответ</summary>

nginx передаёт `X-Forwarded-For` и `X-Real-IP`. Доверять им можно только от своих прокси: клиент может прислать такой заголовок сам.

</details>

**8. Повторит ли nginx неудачный POST на другом сервере?**

<details><summary>Ответ</summary>

По умолчанию нет, если запрос уже отправлен: POST не идемпотентен. Это разрешает `proxy_next_upstream … non_idempotent`.

</details>

**9. Зачем burst у limit_req?**

<details><summary>Ответ</summary>

Без него отклоняется всё, что пришло чаще заданного интервала, даже обычная загрузка страницы с несколькими ресурсами.

</details>

**10. Подвох: в server стоят заголовки безопасности, но на одном пути их нет. Почему?**

<details><summary>Ответ</summary>

В этом `location` есть свой `add_header`, и он заменил весь унаследованный список. Или ответ — ошибка, а `always` не указан.

</details>

**11. Что такое default_server?**

<details><summary>Ответ</summary>

Сервер для запросов, чей `Host` не подошёл ни под один `server_name` на этом порту. Без явного указания им становится первый.

</details>

**12. Чем $uri отличается от $request_uri?**

<details><summary>Ответ</summary>

`$request_uri` — исходный путь с query string, `$uri` — нормализованный и, возможно, переписанный, без query string.

</details>

## Шпаргалка

```bash
nginx -t && nginx -s reload          # check, then apply
nginx -T | less                      # effective configuration
tail -f /var/log/nginx/error.log     # reasons of 4xx/5xx
curl -sI -H 'Host: app.test' http://127.0.0.1/   # test a virtual host
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [curl: экспертная теория](../curl/expert.ru.md)
- [Рецепт: Nginx как reverse proxy](../../recipes/nginx-reverse-proxy/expert.ru.md)
- [Blazor: развёртывание за reverse proxy](../../../blazor/modules/19-deployment/overview.ru.md)
- [ASP.NET Core: Kestrel и протоколы](../../../aspnet-core/modules/16-kestrel-and-protocols/overview.ru.md)

## Источники

- [How nginx processes a request](https://nginx.org/en/docs/http/request_processing.html)
- [Development guide: HTTP phases](https://nginx.org/en/docs/dev/development_guide.html#http_phases)
- [ngx_http_proxy_module](https://nginx.org/en/docs/http/ngx_http_proxy_module.html)
- [add_header](https://nginx.org/en/docs/http/ngx_http_headers_module.html#add_header)
- [ngx_http_rewrite_module](https://nginx.org/en/docs/http/ngx_http_rewrite_module.html)
- [Keep-alive to upstreams by default in 1.29.7](https://blog.nginx.org/blog/keep-alive-to-upstreams-is-now-default-in-nginx-1-29-7)
