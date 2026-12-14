---
title: "Упражнения: межсайтовые запросы"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Упражнения: межсайтовые запросы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Фильтр запросов

**Задача:** по методу и заголовкам реши, пропустить ли запрос. Безопасные методы пропускай. Для остальных: если есть `Sec-Fetch-Site`, разрешены `same-origin` и `none`; иначе, если есть `Origin`, он должен совпасть с `https://app.example`; иначе пропусти.

**Ожидаемый результат:**

```text
True
False
False
True
```

<details><summary>Подсказка</summary>

Три проверки по порядку, каждая заканчивается `return`.

</details>

<details><summary>Решение</summary>

```python
def allowed(method, headers):
    if method in ("GET", "HEAD", "OPTIONS", "TRACE"):
        return True
    site = headers.get("Sec-Fetch-Site")
    if site is not None:
        return site in ("same-origin", "none")
    origin = headers.get("Origin")
    return origin is None or origin == "https://app.example"

print(allowed("GET", {"Sec-Fetch-Site": "cross-site"}))
print(allowed("POST", {"Sec-Fetch-Site": "same-site"}))
print(allowed("POST", {"Origin": "https://evil.example"}))
print(allowed("POST", {}))
```

Запрос без обоих заголовков пришёл не из современного браузера, поэтому CSRF здесь не действует.

</details>

## 2. 🟡 Cookie сессии

**Задача:** собери заголовок `Set-Cookie` для cookie сессии с префиксом `__Host-`, который не читается скриптом и не уходит с чужими `POST`.

**Ожидаемый результат:**

```text
__Host-session=abc; Path=/; Secure; HttpOnly; SameSite=Lax
```

<details><summary>Подсказка</summary>

У `__Host-` не может быть `Domain`.

</details>

<details><summary>Решение</summary>

```python
def session_cookie(value):
    return f"__Host-session={value}; Path=/; Secure; HttpOnly; SameSite=Lax"

print(session_cookie("abc"))
```

`Lax` оставляет работающими переходы по ссылкам; для особо важных действий добавь токен.

</details>

## 3. 🟡 Выбор origin для CORS

**Задача:** функция получает `Origin` и возвращает заголовки ответа. Разрешены два точных origin, учётные данные включены.

**Ожидаемый результат:**

```text
{'Access-Control-Allow-Origin': 'https://app.example', 'Access-Control-Allow-Credentials': 'true', 'Vary': 'Origin'}
{'Vary': 'Origin'}
```

<details><summary>Подсказка</summary>

Множество и проверка `in`; `Vary` нужен в обоих случаях.

</details>

<details><summary>Решение</summary>

```python
ALLOWED = {"https://app.example", "https://admin.example"}

def cors_headers(origin):
    headers = {}
    if origin in ALLOWED:
        headers["Access-Control-Allow-Origin"] = origin
        headers["Access-Control-Allow-Credentials"] = "true"
    headers["Vary"] = "Origin"
    return headers

print(cors_headers("https://app.example"))
print(cors_headers("https://app.example.evil.net"))
```

`Vary: Origin` не даёт кэшу отдать ответ для одного origin другому.

</details>

## 4. 🔴 Токен со сроком действия

**Задача:** добавь в подписанный CSRF-токен время выдачи и отклоняй токены старше 3600 секунд. Время передавай параметром.

**Ожидаемый результат:**

```text
True
False
False
```

<details><summary>Подсказка</summary>

Время должно входить в подписываемую строку, иначе его подменят.

</details>

<details><summary>Решение</summary>

```python
import hashlib, hmac

KEY = b"demo-key-load-it-from-a-secret-store"

def sign(session_id, issued):
    return hmac.new(KEY, f"{session_id}!{issued}".encode(), hashlib.sha256).hexdigest()

def issue(session_id, now):
    return f"{now}.{sign(session_id, now)}"

def check(session_id, token, now):
    issued, _, mac = token.partition(".")
    if not issued.isdecimal() or not hmac.compare_digest(mac.encode(), sign(session_id, issued).encode()):
        return False
    return 0 <= now - int(issued) <= 3600

t = issue("alice", 1000)
print(check("alice", t, 1500))
print(check("alice", t, 5000))
print(check("alice", "4000." + t.partition(".")[2], 5000))
```

Подпись проверяется раньше срока, а сравнение идёт за постоянное время.

</details>
