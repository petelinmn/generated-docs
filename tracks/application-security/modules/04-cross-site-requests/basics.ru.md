---
title: "Межсайтовые запросы: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Межсайтовые запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTTP, cookies, [XSS](../03-xss/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Пользователь вошёл в банк, а потом открыл чужую страницу. Эта страница содержит форму, которая сама отправляется в банк. Браузер прикладывает cookie банка, и сервер видит обычный запрос вошедшего пользователя.

## Origin и site

| Сравниваем с `https://app.example.com` | Тот же origin? | Тот же site? |
|---|---|---|
| `https://app.example.com/a` | да | да |
| `https://api.example.com` | нет | да |
| `https://app.example.com:8443` | нет | да |
| `http://app.example.com` | нет | нет |
| `https://example.org` | нет | нет |

Same-origin policy не даёт странице читать ответы с другого origin. Отправить туда форму, картинку или часть запросов `fetch` всё равно можно.

## CSRF

CSRF (cross-site request forgery) — подделка запроса от имени пользователя. Атакующий не видит ответ, ему достаточно, чтобы действие выполнилось.

```html
<form method="post" action="https://bank.example/transfer">
  <input type="hidden" name="to" value="mallory">
  <input type="hidden" name="amount" value="100">
</form>
<script>document.forms[0].submit()</script>
```

## Атрибут SameSite

`SameSite` решает, прикладывать ли cookie к межсайтовым запросам.

| Значение | Когда cookie уходит с чужого сайта |
|---|---|
| `Strict` | никогда |
| `Lax` | только при переходе по ссылке и другой навигации верхнего уровня безопасным методом |
| `None` | всегда; требует `Secure` |

Проверка в Edge 159: сервер на `localhost` поставил три cookie (`lax`, `strict` и `plain` без `SameSite`), а страница на `127.0.0.1` обращалась к нему. Сервер записал:

```text
POST /form | cookies: - | Sec-Fetch-Site: cross-site
POST /text | cookies: - | Sec-Fetch-Site: cross-site
OPTIONS /json | cookies: - | Sec-Fetch-Site: cross-site
GET /link | cookies: lax plain | Sec-Fetch-Site: cross-site
POST /form-top | cookies: plain | Sec-Fetch-Site: cross-site
```

Это форма в скрытом фрейме, два вызова `fetch`, переход на страницу банка и форма, отправленная из всего окна. Обрати внимание на последнюю строку: cookie без `SameSite` ушла с межсайтовым `POST`. Edge считает её `Lax`, но только что поставленную cookie всё же отправляет при `POST`-навигации верхнего уровня. Указывай `SameSite` явно.

## Токен против CSRF

Сервер выдаёт странице случайное значение и требует вернуть его в запросе. Чужая страница не может прочитать это значение из-за same-origin policy. Фреймворки делают это сами: ASP.NET Core добавляет токен в формы и проверяет его.

## Ошибки новичка

- ❌ Удаление по ссылке `GET /delete?id=5` → ✅ `POST` или `DELETE`.
- ❌ «У нас JSON, значит CSRF невозможен» → ✅ проверяй `Content-Type` и источник запроса.
- ❌ Надеяться на поведение браузера по умолчанию → ✅ явный `SameSite` и защита на сервере.

## Связанные материалы

- [HTTP: cookies и заголовки](../../../networks/modules/05-http/overview.ru.md)
- [Безопасность JavaScript](../../../javascript/modules/20-security/overview.ru.md)

## Источники

- [OWASP: CSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html)
- [MDN: Set-Cookie](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)
- [MDN: Same-origin policy](https://developer.mozilla.org/en-US/docs/Web/Security/Defenses/Same-origin_policy)
