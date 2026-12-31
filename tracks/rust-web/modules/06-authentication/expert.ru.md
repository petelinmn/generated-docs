---
title: "06 · Аутентификация и безопасность: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 06-authentication
part: 2
tags: [rust, axum, authentication, jwt, password-hashing, cors]
versions: "Rust 1.101, axum 0.8, argon2 0.6, jsonwebtoken 12"
status: draft
updated: 2026-12-31
---

# 06 · Аутентификация и безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Угрозы и средства

| Угроза | Средство |
|---|---|
| CSRF: чужой сайт шлёт форму с вашей cookie | `SameSite`, проверка `Origin` у изменяющих запросов |
| перебор паролей | ограничение частоты по имени и адресу |
| кража cookie через XSS | `HttpOnly`, CSP, экранирование |
| фиксация сессии | новый идентификатор после входа |
| перехват | HTTPS, HSTS |
| тайминг: ответ быстрее для несуществующего имени | проверять подставной хеш |

В примере базовой теории имя сверяется **после** проверки хеша, поэтому время ответа не выдаёт его существование.

## TLS

Чаще всего HTTPS завершает обратный прокси или балансировщик, а сервис слушает внутренний адрес. Если прокси нет, `axum-server` с rustls принимает сертификат сам.

> ⚠️ Проверить: настройка `axum-server` здесь не показана и не запускалась.

За прокси настоящий адрес клиента приходит в `X-Forwarded-For`. Заголовку можно верить, только если запрос пришёл от вашего прокси: иначе его подделает кто угодно.

## Заголовки ответа

| Заголовок | Назначение |
|---|---|
| `Strict-Transport-Security` | только HTTPS |
| `Content-Security-Policy` | откуда разрешены скрипты |
| `X-Content-Type-Options: nosniff` | не угадывать тип |
| `Cache-Control: no-store` | не кэшировать личные ответы |

## Подвохи

- Сравнивать секреты (ключи API, подписи webhook) через `==` нельзя: время зависит от совпавшей части. Используйте `subtle::ConstantTimeEq` или хешируйте обе стороны.
- Параллельные входы по 19 МиБ на каждый могут исчерпать память: число одновременных проверок ограничивают `Semaphore`.
- Токен в `localStorage` доступен любому скрипту страницы.
- `Debug` у структуры с паролем выведет его в журнал.
- Ключ подписи хранят в секретах, а не в репозитории, и умеют менять: заголовок `kid` позволяет держать два ключа.

## Вопросы с собеседований

<details>
<summary>Чем аутентификация отличается от авторизации?</summary>


Первая устанавливает личность, вторая — права.


</details>

<details>
<summary>Почему для паролей нужен Argon2, а не SHA-256?</summary>


Он медленный и требует памяти, поэтому перебор дорог.


</details>

<details>
<summary>Зачем соль?</summary>


Одинаковые пароли дают разные хеши, готовые таблицы бесполезны.


</details>

<details>
<summary>Чем 401 отличается от 403?</summary>


Неизвестно, кто вы, и известно, но нельзя.


</details>

<details>
<summary>Как отозвать JWT?</summary>


До истечения — только списком отзыва; поэтому срок делают коротким.


</details>

<details>
<summary>Зашифрован ли JWT?</summary>


Нет, только подписан.


</details>

<details>
<summary>Защищает ли CORS сервер?</summary>


Нет, это ограничение браузера на чтение ответа.


</details>

<details>
<summary>Почему проверка пароля в `spawn_blocking`?</summary>


Она занимает процессор и остановила бы другие задачи.


</details>

<details>
<summary>Что делает `SameSite=Lax`?</summary>


Не отправляет cookie с межсайтовыми запросами, кроме переходов по ссылке.


</details>

<details>
<summary>Как проверить, что заказ принадлежит пользователю?</summary>


Условием в запросе к базе.


</details>

## Чек-лист code review

- Пароли и токены не попадают в журнал.
- Cookie имеет `HttpOnly`, `Secure`, `SameSite`.
- Алгоритм, `exp` и `aud` JWT проверяются.
- Доступ к объекту проверен, а не только роль.
- Вход ограничен по частоте.

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Аутентификация и безопасность (Go)](../../../go-web/modules/06-authentication/overview.ru.md)
- [Среда выполнения и задачи (Rust async)](../../../rust-async/modules/02-runtime-and-tasks/overview.ru.md)

## Источники

- [OWASP: session management](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [OWASP: CSRF prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html)
- [Validation](https://docs.rs/jsonwebtoken/12/jsonwebtoken/struct.Validation.html)
