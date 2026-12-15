---
title: "Упражнения: curl"
lang: ru
track: linux
kind: library
doc: exercises
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Упражнения: curl

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

> Решения в виде запускаемых скриптов: [`code/solutions/`](code/solutions/). Каждый печатает `OK` для выполненной проверки.

## 1. 🟢 Отправить JSON

**Задача:** отправьте `{"name":"ann"}` на `$B/u` с правильным `Content-Type`.

**Ожидаемый результат:** в ответе `"type": "application/json"`.

<details><summary>Подсказка</summary>

Один ключ заменяет два заголовка.

</details>

<details><summary>Решение</summary>

```console
$ curl -s --json "{\"name\":\"ann\"}" $B/u
{"method": "POST", "path": "/u", "type": "application/json", "body": "{\"name\":\"ann\"}"}
```

</details>

## 2. 🟡 Скрипт, который замечает ошибки

**Задача:** запросите несуществующий путь так, чтобы получить и тело ошибки, и ненулевой код возврата.

**Ожидаемый результат:** `exit 22` и JSON с ошибкой.

<details><summary>Подсказка</summary>

`-sS` и ключ из двух слов про fail.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🟡 Сессия с cookie

**Задача:** войдите через `$B/login` и выполните следующий запрос с полученной cookie.

**Ожидаемый результат:** сервер видит `sid=abc123`.

<details><summary>Подсказка</summary>

`-c` и `-b`.

</details>

<details><summary>Решение</summary>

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

</details>

## 4. 🔴 Измерить этапы

**Задача:** выведите время разрешения имени, соединения, первого байта и общее для `$B/slow`.

**Ожидаемый результат:** почти всё время — ожидание первого байта.

<details><summary>Подсказка</summary>

`-o /dev/null` и `-w`.

</details>

<details><summary>Решение</summary>

```console
$ curl -s -o /dev/null -w "dns=%{time_namelookup} connect=%{time_connect} ttfb=%{time_starttransfer} total=%{time_total}\n" $B/slow
dns=0.000013 connect=0.000093 ttfb=3.000696 total=3.000740
```

</details>
