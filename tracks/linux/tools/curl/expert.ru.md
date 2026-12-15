---
title: "curl: экспертная теория"
lang: ru
track: linux
kind: library
doc: expert
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# curl: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/02-send-data.sh`](code/examples/02-send-data.sh), [`examples/04-redirects.sh`](code/examples/04-redirects.sh), [`examples/06-retry-timing-reuse.sh`](code/examples/06-retry-timing-reuse.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Под капотом

Для каждого URL curl разрешает имя, устанавливает TCP-соединение (или QUIC), выполняет TLS и обменивается по выбранному протоколу. В пределах **одного запуска** соединения переиспользуются:

```console
$ curl -s -o /dev/null -o /dev/null -w "%{num_connects}\n" $B/a $B/b
1
0
```

Второй запрос не открывал нового соединения. Отдельные запуски `curl` в цикле каждый раз платят за TCP и TLS. Версия HTTP согласуется при TLS через ALPN: по HTTPS curl обычно использует HTTP/2, по открытому `http://` — HTTP/1.1. `--http3` доступен, только если curl собран с поддержкой HTTP/3 (смотрите `curl -V`).

## Справочник

### Запрос

| Ключ | Действие |
|---|---|
| `-X` | название метода |
| `-H`; `-H "Имя:"`; `-H "Имя;"` | добавить; убрать; отправить пустой |
| `-A`, `-e` | User-Agent, Referer |
| `-d`, `--data-raw`, `--data-binary`, `--data-urlencode` | тело; `--data-raw` не читает `@` как файл |
| `--json` | JSON-тело и заголовки |
| `-F "поле=@файл"` | multipart |
| `--form-string` | поле без разбора `@` и `<` |
| `-T` | загрузить файл (PUT) |
| `-G` | данные в query string |
| `--variable`, `--expand-data` | подстановка переменных (8.3+) |

### Ответ и вывод

| Ключ | Действие |
|---|---|
| `-o`, `-O`, `-J`, `--output-dir` | куда сохранять; `-J` берёт имя из заголовка |
| `-D файл` | заголовки в файл |
| `-w` | формат сведений; `%{json}` — всё в JSON |
| `--compressed` | запросить сжатие и распаковать |
| `-C -` | докачать файл |

### Соединение

| Ключ | Действие |
|---|---|
| `--resolve host:port:addr` | подменить адрес без правки `/etc/hosts`; `Host` и SNI сохраняются |
| `--connect-to` | соединиться с другим хостом и портом |
| `--unix-socket` | HTTP через unix-сокет (Docker API) |
| `-x` | прокси; учитываются `HTTPS_PROXY`, `NO_PROXY` |
| `--cacert`, `--cert`, `--key` | свой CA и клиентский сертификат |
| `--tlsv1.3`, `--pinnedpubkey` | минимальная версия TLS, привязка ключа |
| `-Z`, `--parallel-max` | параллельные передачи |
| `--limit-rate`, `--rate` | скорость передачи; частота запросов |
| `-K файл` | ключи из файла; `~/.curlrc` читается сам, `-q` отключает |

### Несколько URL и шаблоны

```console
$ curl -s "$B/item/[1-3]" | jq -r .path
/item/1
/item/2
/item/3
$ curl -s "$B/{x,y}" | jq -r .path
/x
/y
$ curl -s -g "$B/a[1]" | jq -r .path
/a[1]
```

## Подвохи

### -d @файл удаляет переводы строк

```console
$ printf 'line1\nline2\n' > data.txt
$ curl -s -d @data.txt $B/u
{"method": "POST", "path": "/u", "type": "application/x-www-form-urlencoded", "body": "line1line2"}
$ curl -s --data-binary @data.txt $B/u
{"method": "POST", "path": "/u", "type": "application/x-www-form-urlencoded", "body": "line1\nline2\n"}
$ curl -s -T data.txt $B/files/
{"method": "PUT", "path": "/files/data.txt", "body": "line1\nline2\n"}
```

`-d` при чтении из файла вырезает переводы строк и возвраты каретки. Для точной передачи — `--data-binary` (или `--json @файл`).

### -X POST вместе с -L

После 303 curl должен перейти к GET, но `-X POST` оставляет название метода, а тело уже не отправляется — см. [продвинутую теорию](advanced.ru.md).

### Повторы и вывод в stdout

```console
$ curl -s -w "%{http_code} retries=%{num_retries}\n" --retry 1 --retry-delay 1 $B/flaky
busy
busy
503 retries=1
```

Тело каждой неудачной попытки попало в вывод: stdout нельзя «отмотать». С `-o файл` файл перед повтором обрезается. Добавьте `-f`, чтобы тела ошибок не выводились.

### Квадратные и фигурные скобки

curl сам разворачивает `[1-3]` и `{a,b}` в URL. Если скобки — часть адреса (например, `a[0]=1` в параметрах), нужен `-g` (`--globoff`).

### -d меняет Content-Type

`-d` всегда объявляет форму. Если сервер ждёт JSON, используйте `--json` или задайте `-H "Content-Type: application/json"`.

### Прогресс в пайпе

Без `-s` индикатор прогресса пишется в stderr, когда stdout перенаправлен. `-sS` убирает его, но оставляет ошибки.

## Компромиссы и альтернативы

| Инструмент | Сильная сторона | Цена |
|---|---|---|
| curl | есть везде, все детали протокола | многословные ключи |
| wget | рекурсивное скачивание, докачка | мало подходит для API |
| HTTPie, xh | краткий синтаксис и цвета | надо устанавливать |
| Клиент в коде (libcurl, HttpClient, requests) | логика и пул соединений | программа вместо одной строки |

## Вопросы с собеседований

**1. Почему скрипт с curl «успешен», хотя сервер отвечает 500?**

<details><summary>Ответ</summary>

Код возврата отражает передачу, а не HTTP-статус. Нужен `-f` или `--fail-with-body`, либо проверка `%{http_code}`.

</details>

**2. Как понять, на каком этапе тормозит запрос?**

<details><summary>Ответ</summary>

`-w` с `time_namelookup`, `time_connect`, `time_appconnect`, `time_starttransfer`, `time_total`; разности соседних значений дают длительность этапов.

</details>

**3. Чем -d отличается от --data-binary?**

<details><summary>Ответ</summary>

При чтении из файла `-d` удаляет переводы строк, `--data-binary` передаёт байты как есть.

</details>

**4. Как проверить новый сервер до переключения DNS?**

<details><summary>Ответ</summary>

`--resolve example.com:443:203.0.113.10` или `--connect-to`: имя, SNI и проверка сертификата остаются настоящими.

</details>

**5. Чем опасен -k?**

<details><summary>Ответ</summary>

Отключает проверку сертификата, то есть защиту от подмены сервера. Шифрование остаётся, но неизвестно, с кем.

</details>

**6. Какие запросы можно безопасно повторять?**

<details><summary>Ответ</summary>

Идемпотентные. Повтор POST после таймаута может создать дубликат, потому что сервер мог его уже выполнить.

</details>

**7. Почему 100 вызовов curl медленнее одного со 100 URL?**

<details><summary>Ответ</summary>

Каждый запуск заново открывает TCP и TLS; в одном запуске соединение переиспользуется.

</details>

**8. Подвох: что отправит `curl -I -X POST url`?**

<details><summary>Ответ</summary>

Запрос с методом POST, но curl ведёт себя как при HEAD и не читает тело. Для заголовков POST-ответа лучше `-D - -o /dev/null`.

</details>

**9. Как передать секрет, не светя его в `ps`?**

<details><summary>Ответ</summary>

Через файл: `-K`, `-n` с `.netrc`, `-H @файл` или `--variable` с чтением из переменной окружения.

</details>

**10. Что делает -s и почему к нему добавляют -S?**

<details><summary>Ответ</summary>

`-s` прячет и прогресс, и ошибки; `-S` возвращает сообщения об ошибках.

</details>

## Шпаргалка

```bash
curl -sS --fail-with-body "$URL"                          # scripts
curl -sv -o /dev/null "$URL"                              # what is really sent
curl -s -o /dev/null -w '%{http_code} %{time_total}\n' "$URL"
curl --resolve host:443:10.0.0.5 https://host/            # bypass DNS
curl --unix-socket /var/run/docker.sock http://localhost/version
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [nginx: экспертная теория](../nginx/expert.ru.md)
- [HTTP/2 и HTTP/3](../../../networks/modules/07-http2-http3/overview.ru.md)

## Источники

- [curl man page](https://curl.se/docs/manpage.html)
- [Everything curl: connection reuse](https://everything.curl.dev/transfers/conn/reuse.html)
- [TLS certificate verification](https://curl.se/docs/sslcerts.html)
