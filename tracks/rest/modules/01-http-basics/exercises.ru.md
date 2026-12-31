---
title: "Упражнения: 01 · HTTP для API"
lang: ru
track: rest
kind: module
doc: exercises
slug: 01-http-basics
part: 1
tags: [rest, http, http-methods, status-codes, headers, curl]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 01 · HTTP для API

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Все упражнения выполняются на сервере из [базовой теории](basics.ru.md).

## 1. 🟢 Прочитать обмен

**Задача:** запросите несуществующий товар `99` и выпишите из вывода метод, путь, код и тип тела.

<details><summary>Подсказка</summary>

Ключ `-v`.

</details>

<details><summary>Решение</summary>

```bash
curl -v http://127.0.0.1:8765/products/99
```

Метод `GET`, путь `/products/99`, код `404`, тип `application/json`.

</details>

## 2. 🟡 Поддержать HEAD

**Задача:** добавьте в сервер `HEAD`: те же заголовки, что у `GET`, но без тела.

**Ожидаемый результат:**

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 41
```

<details><summary>Подсказка</summary>

`self.command` хранит метод. Тело не нужно записывать в `wfile`.

</details>

<details><summary>Решение</summary>

```python
    # in send_json, replace the last line with:
        if self.command != "HEAD":
            self.wfile.write(data)

    # add to Handler:
    do_HEAD = do_GET
```

`Content-Length` остаётся длиной тела, которое вернул бы `GET`.

</details>

## 3. 🟡 405 вместо 501

**Задача:** на `PATCH` к существующему товару верните `405` с заголовком `Allow`, а к несуществующему — `404`.

<details><summary>Подсказка</summary>

Нужен `do_PATCH`. Тело запроса всё равно надо прочитать.

</details>

<details><summary>Решение</summary>

```python
    def do_PATCH(self):
        self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.product_id() not in products:
            return self.send_json(404, {"error": "not found"})
        self.send_json(405, {"error": "method not allowed"}, [("Allow", "GET, DELETE")])
```

Непрочитанное тело осталось бы в соединении и сломало бы разбор следующего запроса. Если добавлен `HEAD` из упражнения 2, его тоже включают в `Allow`.

</details>
