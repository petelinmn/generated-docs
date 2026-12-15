---
title: "Реализация на Python: экспертная теория"
lang: ru
track: identity
kind: module
doc: expert
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
versions: "Python 3.14, PyJWT 2.15, FastAPI 0.168, Authlib 1.9"
status: draft
updated: 2026-12-15
---

# Реализация на Python: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**Проверка в PyJWT.** `jwt.decode(token, key, algorithms=[...], audience=..., issuer=...)` проверяет подпись и срок; `algorithms` обязателен — это белый список; `audience`/`issuer` включают проверки `aud`/`iss`; `leeway` — допуск; `options={"require": [...]}` делает утверждения обязательными. Ошибки — подклассы `jwt.PyJWTError` (`ExpiredSignatureError`, `InvalidAudienceError`, `InvalidSignatureError`, `InvalidAlgorithmError`). Проверено запуском: `alg=none` → `InvalidAlgorithmError`.

**Зависимости FastAPI.** Проверка токена выносится в зависимость (`Depends`), которую подключают к эндпойнтам; зависимость второго уровня (`require_scope`) строится поверх первой. Так проверка происходит один раз на запрос и не забывается: эндпойнт без зависимости открыт (проверено: `/public`).

**Коды ответов.** Нет или неверен токен → 401 с заголовком `WWW-Authenticate: Bearer`; токен верен, прав нет → 403.

**Ключи провайдера.** При асимметричной подписи ключ берут из JWKS по `kid` токена (`PyJWKClient` кеширует набор) и ограничивают алгоритмы (`RS256`).

**Клиент OIDC.** Authlib читает метаданные провайдера, создаёт `state`/`nonce` и PKCE (`code_challenge_method: S256`), разбирает ID-токен; функция PKCE даёт контрольный вектор RFC 7636. Хранение сессии — отдельно (cookie).

> ⚠️ Проверить: фрагмент с `PyJWKClient` не запускался (нужен сервер ключей; в этой среде нет Docker). Остальной код выше проверен запуском. Регистрация клиента Authlib проверена только до создания объекта: сам вход через провайдера не выполнялся.

## Справочник

| Задача | Средство |
|---|---|
| проверка JWT | `jwt.decode(..., algorithms, audience, issuer)` |
| ключи провайдера | `PyJWKClient` |
| защита эндпойнтов | `Depends(current_claims)` |
| область | `Depends(require_scope("..."))` |
| клиент OIDC | Authlib `OAuth.register(...)` |
| допуск по времени | `leeway=` |

## Подвохи

### Подвох 1. Декодирование без проверки

`verify_signature=False` или `jwt.decode(token, options={"verify_signature": False})` читает утверждения подделки; используйте только для отладки, не для решений.

### Подвох 2. Не задан `algorithms`

Параметр обязателен в современных версиях PyJWT; задавайте белый список явно.

### Подвох 3. Не включена проверка `aud`

Без `audience=` токен для другого сервиса пройдёт; проверено: `wrong audience 401`.

### Подвох 4. Забытая зависимость

Эндпойнт без `Depends` публичен; используйте общий роутер с зависимостью или проверку в тестах.

### Подвох 5. Утечка деталей в ошибке

В примере тип ошибки возвращается для обучения; в production не раскрывайте причину клиенту, пишите в журнал.

### Подвох 6. Скачивание JWKS на каждый запрос

Нужен кеш (`PyJWKClient` кеширует) и ограничение обновлений при неизвестном `kid`.

## Чек-лист code review

- [ ] `algorithms` — белый список; `audience` и `issuer` заданы; обязательные утверждения перечислены.
- [ ] Проверка в зависимости/общем роутере; нет эндпойнтов с забытой защитой.
- [ ] 401 с `WWW-Authenticate`, 403 для нехватки прав.
- [ ] Ключи из JWKS с кешем; симметричные ключи ≥ 256 бит из конфигурации.
- [ ] Нет `verify_signature=False` в коде решений.
- [ ] Секреты из окружения, не из репозитория.
- [ ] Тесты на 401/403 и на подделку (`none`, чужой `aud`).

## Вопросы с собеседований

**1. Что обязательно передать в `jwt.decode`?**

<details><summary>Ответ</summary>

Ключ и `algorithms`; для безопасности — `audience` и `issuer`.

</details>

**2. (Подвох) (Подвох) Что делает `verify_signature=False`?**

<details><summary>Ответ</summary>

Возвращает утверждения без проверки подписи, то есть любой подделки; нельзя использовать для решений.

</details>

**3. Как организовать проверку в FastAPI?**

<details><summary>Ответ</summary>

Зависимость `Depends`, подключаемая к эндпойнтам или роутеру; поверх неё — зависимости областей.

</details>

**4. 401 или 403?**

<details><summary>Ответ</summary>

401 — нет/неверен токен; 403 — нет прав.

</details>

**5. Зачем `WWW-Authenticate`?**

<details><summary>Ответ</summary>

Сообщает клиенту схему аутентификации (Bearer) в ответе 401.

</details>

**6. (Подвох) (Подвох) Что произойдёт с токеном `alg=none`?**

<details><summary>Ответ</summary>

Отвергается: `InvalidAlgorithmError`, так как алгоритма нет в белом списке.

</details>

**7. Как получить ключ для проверки токена провайдера?**

<details><summary>Ответ</summary>

`PyJWKClient`: набор ключей из JWKS, выбор по `kid`, кеш.

</details>

**8. Для чего Authlib?**

<details><summary>Ответ</summary>

Клиент OAuth/OIDC: метаданные провайдера, `state`/`nonce`, PKCE, разбор ID-токена.

</details>

**9. (Подвох) (Подвох) Что даёт `leeway`?**

<details><summary>Ответ</summary>

Допуск по времени для `exp`/`nbf`; токен чуть старше срока ещё принимается (проверено: `within leeway 200`).

</details>

**10. Как не забыть защитить эндпойнт?**

<details><summary>Ответ</summary>

Общий роутер с зависимостью и тесты, которые перечисляют маршруты без защиты.

</details>

## Шпаргалка

```text
jwt.decode(token, key, algorithms=[...], audience=, issuer=, leeway=)
Depends(current_claims) → Depends(require_scope(...))
401 + WWW-Authenticate: нет/неверен токен; 403: нет прав
PyJWKClient: JWKS + kid + кеш
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [Токены и JWT](../04-tokens-and-jwt/expert.ru.md), [OAuth 2.0](../06-oauth2/expert.ru.md)

## Источники

- [PyJWT: Usage examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [FastAPI: Security](https://fastapi.tiangolo.com/tutorial/security/)
- [Authlib: OAuth clients](https://docs.authlib.org/en/latest/client/index.html)
- [RFC 7636: PKCE](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
