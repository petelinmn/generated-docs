---
title: "Межсайтовые запросы: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Межсайтовые запросы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Браузер решает три разных вопроса по трём разным правилам.

| Вопрос | Правило |
|---|---|
| можно ли скрипту прочитать ответ | same-origin policy и CORS |
| прикладывать ли cookie | `SameSite`, `Domain`, `Path`, `Secure` |
| нужен ли preflight | метод, заголовки, `Content-Type` |

```mermaid
sequenceDiagram
    participant E as evil.example
    participant B as Browser
    participant S as bank.example
    E->>B: fetch PUT, credentials include
    B->>S: OPTIONS, Origin: evil.example
    S-->>B: no Access-Control-Allow-Origin
    Note over B: PUT is never sent
```

## Справочник

### Префиксы cookie

| Префикс | Требования |
|---|---|
| `__Secure-` | атрибут `Secure`, установлена по HTTPS |
| `__Host-` | `Secure`, без `Domain`, `Path=/` |

`__Host-` не даёт поддомену подменить твою cookie.

### Заголовки CORS

| Заголовок | Назначение |
|---|---|
| `Access-Control-Allow-Origin` | один origin или `*` |
| `Access-Control-Allow-Credentials` | разрешить cookies; с ним `*` не действует |
| `Access-Control-Allow-Methods` | методы для preflight |
| `Access-Control-Allow-Headers` | заголовки запроса |
| `Access-Control-Expose-Headers` | какие заголовки ответа видит скрипт |
| `Access-Control-Max-Age` | сколько кэшировать preflight |

Если сервер выбирает origin по запросу, добавляй `Vary: Origin`, иначе кэш отдаст чужой ответ.

### Заголовки Fetch Metadata

| Заголовок | Значения |
|---|---|
| `Sec-Fetch-Site` | `same-origin`, `same-site`, `cross-site`, `none` |
| `Sec-Fetch-Mode` | `navigate`, `cors`, `no-cors`, `same-origin`, `websocket` |
| `Sec-Fetch-Dest` | `document`, `iframe`, `image`, `empty` и другие |

## Подвохи

### AllowAnyOrigin с учётными данными

```csharp
c.AllowAnyOrigin().AllowCredentials()
```

Приложение на .NET 11 не заработает и выдаст:

```text
The CORS protocol does not allow specifying a wildcard (any) origin and credentials at the same time. Configure the CORS policy by listing individual origins if credentials needs to be supported.
```

Обход через `SetIsOriginAllowed(_ => true)` ошибки не даёт, а дыру оставляет: любой сайт читает данные пользователя.

### Сравнение origin по части строки

```python
ALLOWED = "https://bank.example"
for origin in ["https://bank.example", "https://bank.example.evil.net", "https://evilbank.example", "null"]:
    print(origin, origin.startswith(ALLOWED), origin.endswith("bank.example"), origin == ALLOWED)
```

```text
https://bank.example True True True
https://bank.example.evil.net True False False
https://evilbank.example False True False
null False False False
```

### Same-site не значит доверенный

`evil.example.com` и `app.example.com` — один site. Захваченный поддомен отправляет запросы с cookie `Strict` и может перезаписать cookie для всего домена.

### SameSite не различает порты

`http://localhost:8001` и `http://localhost:8002` — один site, но разные origin. Локальные сервисы на соседних портах получают cookies друг друга: cookies не изолированы по портам.

### WebSocket

Same-origin policy не ограничивает открытие WebSocket, а cookie прикладываются по обычным правилам. Сервер обязан сам проверить `Origin` при подключении, иначе возможен перехват соединения с чужой страницы (cross-site WebSocket hijacking).

## Компромиссы и альтернативы

- `Strict` ломает вход по ссылке из письма: пользователь кажется неавторизованным. Часто делают две cookie: `Lax` для чтения и `Strict` для изменений.
- Токен в заголовке `Authorization` снимает CSRF, но его надо где-то хранить, и тогда растёт ущерб от XSS.
- Проверка Fetch Metadata проще токенов и не требует состояния, но опирается на браузер.
- Общий домен для фронтенда и API (через reverse proxy) делает CORS ненужным.

## Вопросы с собеседований

**1. Что такое CSRF?**

<details><summary>Ответ</summary>

Чужая страница заставляет браузер отправить запрос с учётными данными пользователя.

</details>

**2. Защищает ли CORS от CSRF?**

<details><summary>Ответ</summary>

Нет. Простой запрос доходит до сервера, CORS лишь прячет ответ.

</details>

**3. Чем origin отличается от site?**

<details><summary>Ответ</summary>

Origin — схема, хост, порт. Site — схема и регистрируемый домен; порт и поддомены не важны.

</details>

**4. Что делает `SameSite=Lax`?**

<details><summary>Ответ</summary>

Отправляет cookie с чужого сайта только при навигации верхнего уровня безопасным методом.

</details>

**5. Когда API не нужна защита от CSRF?**

<details><summary>Ответ</summary>

Когда учётные данные не прикладываются браузером сами: например, токен в `Authorization`.

</details>

**6. Почему XSS сильнее защиты от CSRF?**

<details><summary>Ответ</summary>

Скрипт работает на своём origin: читает токен и шлёт запросы, которые выглядят своими.

</details>

**7. Что такое preflight?**

<details><summary>Ответ</summary>

Запрос `OPTIONS`, которым браузер спрашивает разрешение до отправки непростого запроса.

</details>

**8. Почему `*` нельзя с учётными данными?**

<details><summary>Ответ</summary>

Иначе любой сайт читал бы данные вошедшего пользователя; браузер такой ответ отклоняет.

</details>

**9. Зачем привязывать CSRF-токен к сессии?**

<details><summary>Ответ</summary>

Иначе атакующий подставит жертве свой действительный токен.

</details>

**10. Что такое clickjacking и как защититься?**

<details><summary>Ответ</summary>

Клик по невидимой странице во фрейме. Защита — `frame-ancestors` и `X-Frame-Options`.

</details>

**11. Безопасен ли вход в систему без защиты от CSRF?**

<details><summary>Ответ</summary>

Нет: жертву можно войти в учётную запись атакующего и получить введённые ею данные.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| изменение состояния | не `GET`, проверка `Sec-Fetch-Site` и `Origin`, токен |
| cookie сессии | `__Host-`, `Secure`, `HttpOnly`, `SameSite=Lax` или `Strict` |
| фронтенд на другом origin | точный список origin в CORS |
| WebSocket | проверка `Origin` |
| фреймы | `frame-ancestors` |

## Связанные материалы

- [HTTP](../../../networks/modules/05-http/overview.ru.md)
- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)

## Источники

- [MDN: Set-Cookie, cookie prefixes](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)
- [MDN: Sec-Fetch-Site](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Sec-Fetch-Site)
- [OWASP: Clickjacking Defense Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Clickjacking_Defense_Cheat_Sheet.html)
- [OWASP: WebSocket Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/WebSocket_Security_Cheat_Sheet.html)
