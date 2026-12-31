---
title: "10 · Безопасность: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 10-security
part: 2
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Как работает CSRF-защита

Секрет лежит в cookie `csrftoken`, а в форму попадает тот же секрет, замаскированный случайными байтами, — поэтому токен каждый раз выглядит иначе. Маска защищает от атаки BREACH на сжатые ответы. Кроме токена проверяется `Origin`, а при HTTPS без него — `Referer`. При входе секрет меняется.

## HTTPS за прокси

Прокси расшифровывает TLS и передаёт запрос по HTTP. Чтобы Django знал об этом, задают `SECURE_PROXY_SSL_HEADER = ("HTTP_X_FORWARDED_PROTO", "https")`. Прокси обязан **перезаписывать** этот заголовок: иначе клиент подделает его. Без настройки `SECURE_SSL_REDIRECT` даёт бесконечное перенаправление.

## Справочник настроек

| Настройка | Зачем |
|---|---|
| `ALLOWED_HOSTS` | подделка `Host` в ссылках писем |
| `SECRET_KEY_FALLBACKS` | смена ключа без выхода всех пользователей |
| `SECURE_HSTS_SECONDS` | браузер ходит только по HTTPS; откатить трудно |
| `SESSION_COOKIE_HTTPONLY` | сценарий не прочитает cookie (включено) |
| `SECURE_CONTENT_TYPE_NOSNIFF` | запрет угадывать тип (включено) |
| `DATA_UPLOAD_MAX_MEMORY_SIZE` | предел тела запроса, 2,5 МБ, без файлов |

## Подвохи

- `extra()`, `RawSQL`, `raw()` и `cursor.execute` с f-строкой — все места инъекций. Имя столбца параметром передать нельзя: сверяйте со списком разрешённых.
- `order_by(request.GET["sort"])` позволяет сортировать по `user__password` и по порядку строк узнавать секрет: нужен список.
- `filter(**request.GET.dict())` даёт доступ к связанным полям тем же способом.
- Экранирование не помогает внутри `<script>` и в атрибуте без кавычек.
- `ModelForm` с `fields = "__all__"` примет и поле `is_paid`.
- CSP с `'unsafe-inline'` для сценариев почти ничего не защищает.
- HSTS с `preload` и поддоменами заблокирует сайт, у которого какой-то поддомен без HTTPS.

## Вопросы с собеседований

<details>
<summary>От чего Django защищает сам?</summary>


XSS в шаблонах, SQL через ORM, CSRF, рамки, подбор хеша медленным алгоритмом.


</details>

<details>
<summary>Что делает `|safe`?</summary>


Отключает экранирование: ответственность за содержимое на авторе.


</details>

<details>
<summary>Почему ORM устойчив к инъекциям?</summary>


SQL и значения передаются базе отдельно.


</details>

<details>
<summary>Нужен ли CSRF-токен API с заголовком `Authorization`?</summary>


Нет: браузер не добавляет этот заголовок сам. С cookie — нужен.


</details>

<details>
<summary>Почему `GET` не должен менять данные?</summary>


Для него токен не проверяется, а ссылку может открыть кто угодно, даже поисковик.


</details>

<details>
<summary>Что даёт nonce?</summary>


Разрешает конкретный встроенный сценарий, не открывая остальные.


</details>

<details>
<summary>Чем подпись отличается от шифрования?</summary>


Данные видны, но изменить их незаметно нельзя.


</details>

<details>
<summary>Что раскрывает `DEBUG = True`?</summary>


Код, пути, переменные и часть настроек на странице ошибки.


</details>

<details>
<summary>Что такое IDOR?</summary>


Чужой объект по номеру в адресе; лечится отбором по владельцу.


</details>

<details>
<summary>Как сменить `SECRET_KEY`?</summary>


Новый ключ, старый — в `SECRET_KEY_FALLBACKS`, позже убрать.


</details>

## Чек-лист code review

- Каждый `|safe`, `mark_safe` и `csrf_exempt` обоснован.
- В SQL нет подстановки строк.
- Имена полей из запроса сверены со списком.
- Объекты выбираются с учётом владельца.
- Секретов нет в репозитории, `check --deploy` входит в CI.

## Связанные материалы

- [Аутентификация и права](../06-auth-and-permissions/overview.ru.md)
- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [XSS](../../../application-security/modules/03-xss/overview.ru.md)
- [Межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
- [Безопасность в браузере](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [Django: how CSRF protection works](https://docs.djangoproject.com/en/6.1/ref/csrf/#how-it-works)
- [Django: settings](https://docs.djangoproject.com/en/6.1/ref/settings/#security)
