---
title: "Межсайтовые запросы"
lang: ru
track: application-security
kind: module
doc: overview
slug: 04-cross-site-requests
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Межсайтовые запросы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Чужой сайт может заставить браузер пользователя отправить запрос на твой, и браузер приложит cookies. Same-origin policy не даёт чужой странице прочитать ответ, но не отменяет сам запрос. Отсюда CSRF. CORS это ограничение ослабляет, а не добавляет защиту.

## Ключевые идеи

- Origin — это схема, хост и порт; site шире: схема и регистрируемый домен.
- CSRF использует то, что cookies прикладываются автоматически.
- Защита от CSRF: проверка `Sec-Fetch-Site` или `Origin`, токен, `SameSite`.
- Изменять состояние по `GET` нельзя.
- CORS разрешает чужой странице читать ответ; это не авторизация.
- XSS на своей странице обходит всю защиту от CSRF.
- Встраивание во фрейм запрещает `frame-ancestors`.

## Минимальный пример

```python
ALLOWED = "https://bank.example"
for origin in ["https://bank.example", "https://bank.example.evil.net"]:
    print(origin, origin.startswith(ALLOWED), origin == ALLOWED)
```

```text
https://bank.example True True
https://bank.example.evil.net True False
```

Origin сравнивают целиком, а не по началу строки.

## Когда применять, а когда нет

- ✅ Защита от CSRF нужна, когда браузер сам прикладывает учётные данные: cookies, HTTP-аутентификацию, клиентский сертификат.
- ❌ API, которое принимает только токен в заголовке `Authorization`, от классического CSRF не страдает.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | origin и site, cookies, CSRF и его защита |
| [2. Продвинутая теория](advanced.ru.md) | Fetch Metadata, защита в ASP.NET Core, CORS, clickjacking |
| [3. Экспертная теория](expert.ru.md) | правила SameSite и CORS, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 04-cross-site-requests level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 04-cross-site-requests level 6` |

## Связанные материалы

- Пререквизиты: [HTTP](../../../networks/modules/05-http/overview.ru.md), [XSS](../03-xss/overview.ru.md)
- В браузере: [безопасность JavaScript](../../../javascript/modules/20-security/overview.ru.md), [fetch и DOM](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- Следующий шаг: [05 · Контроль доступа](../05-access-control/overview.ru.md)
- ASP.NET Core: [Аутентификация](../../../aspnet-core/modules/09-authentication/overview.ru.md)
- [Идентификация · Сессии и cookie](../../../identity/modules/03-sessions-and-cookies/overview.ru.md)
- [10 · Безопасность (Django)](../../../django/modules/10-security/overview.ru.md)
