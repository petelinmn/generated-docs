---
title: "Аутентификация в FastAPI: масштаб и грани"
lang: ru
track: python
kind: recipe
doc: expert
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-04
---

# Аутентификация в FastAPI: масштаб и грани

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md) и [production](advanced.ru.md). Примеры запускались на Python 3.15.2, PyJWT 2.15.1 (`pyjwt[crypto]`).

## Масштаб: несколько сервисов

Когда токены проверяют много сервисов, общий секрет HS256 неудобен: у каждого сервиса была бы возможность выпускать токены. Тогда используют асимметричные ключи.

## Асимметричные ключи и JWKS

```python
import jwt
from cryptography.hazmat.primitives.asymmetric import rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
public_key = private_key.public_key()

token = jwt.encode({"sub": "ann"}, private_key, algorithm="RS256", headers={"kid": "key-2026-01"})
print(jwt.get_unverified_header(token))
print(jwt.decode(token, public_key, algorithms=["RS256"]))          # services verify with the public key only
jwk = jwt.algorithms.RSAAlgorithm.to_jwk(public_key, as_dict=True)
print(sorted(jwk))                                                   # what a JWKS endpoint publishes
```

```text
{'alg': 'RS256', 'kid': 'key-2026-01', 'typ': 'JWT'}
{'sub': 'ann'}
['e', 'key_ops', 'kty', 'n']
```

Издатель (сервис входа) подписывает приватным ключом, остальные сервисы проверяют **публичным**, не имея возможности выпускать токены. Публичные ключи публикуют по адресу JWKS (`/.well-known/jwks.json`) в формате JWK; `kid` в заголовке указывает, каким ключом проверять — это и есть ротация ключей: новый ключ добавляют, старый убирают после истечения выданных токенов. PyJWT умеет скачивать JWKS (`PyJWKClient`).

## Подвохи

```python
import jwt

forged = jwt.encode({"sub": "admin"}, None, algorithm="none")        # an unsigned token
print(forged.endswith("."), "| signature part is empty")
try:
    jwt.decode(forged, "k" * 32, algorithms=["HS256"])
except jwt.InvalidTokenError as e:
    print("rejected:", type(e).__name__, "-", e)
```

```text
True | signature part is empty
rejected: InvalidAlgorithmError - The specified alg value is not allowed
```

- **Подмена алгоритма.** Если доверять `alg` из заголовка токена, злоумышленник подставит `none` (без подписи) или `HS256`, подписав токен *публичным* ключом как секретом. Защита: явный список `algorithms`, один ключ — один алгоритм.
- **Слабый ключ.** PyJWT предупреждает (`InsecureKeyLengthWarning`) при HMAC-ключе короче рекомендуемого (32 байта для HS256); ключ должен быть случайным, а не словом.
- **Нагрузка не секрет.** Токен читается без ключа; персональные данные — в базу, в токене только идентификатор.
- **Часы.** Рассинхронизация часов даёт ложные «токен ещё не действителен/истёк»: допускают небольшой `leeway`.
- **401 vs 403 vs 404.** Для чужих ресурсов иногда отвечают 404, чтобы не раскрывать их существование.
- **Тайминг.** Сравнение секретов — `secrets.compare_digest`, не `==`.
- **CORS не защита.** Он ограничивает браузер, а не доступ к API.
- **Доверие к токену из `kid`.** Не подгружайте ключи по произвольному URL из токена.

## Отзыв токенов

JWT без состояния действует до `exp`, и отозвать его сам по себе нельзя. Практики: короткий access (минуты) + отзываемый refresh; чёрный список `jti` в быстром хранилище (Redis) с TTL до `exp`; версия токена у пользователя (смена пароля увеличивает версию и обесценивает старые токены); смена ключа в крайнем случае. Каждый приём возвращает состояние — это компромисс «без состояния» против «управляемости».

## Хранение токена

- **`localStorage`/`sessionStorage`**: доступны любому скрипту на странице (XSS).
- **Cookie `HttpOnly; Secure; SameSite=…`**: недоступна JavaScript, но автоматически отправляется браузером, поэтому нужна защита от CSRF (`SameSite`, CSRF-токен).
- **Мобильные и серверные клиенты**: защищённое хранилище ОС / секреты.

Выбор зависит от модели угроз; для браузерного приложения на своём домене часто проще и безопаснее сессионная cookie.

## Альтернативы

- **Сессии на сервере** (cookie + хранилище): простой отзыв, но состояние на сервере.
- **OAuth2/OIDC провайдеры** (Keycloak, Auth0, Entra ID, Google): вход, MFA, ключи и отзыв — на стороне провайдера; приложение проверяет токены (Authlib).
- **Opaque-токены + introspection**: случайная строка, сервер спрашивает хранилище; отзыв мгновенный.
- **PASETO**: токены с более строгими правилами выбора алгоритмов.
- **fastapi-users, Authlib**: готовые решения регистрации, подтверждения почты и сброса пароля.

## Вопросы с собеседований

<details><summary>1. Чем аутентификация отличается от авторизации?</summary>

Аутентификация — кто вы (проверка пароля/токена, ответ 401); авторизация — что вам можно (роли, права, ответ 403).

→ [basics](basics.ru.md#задача)

</details>

<details><summary>2. Почему пароли хранят хэшем argon2, а не SHA-256?</summary>

Обычный быстрый хэш перебирается миллиардами попыток в секунду; argon2/bcrypt/scrypt — намеренно медленные и требуют памяти, с солью на каждый пароль.

→ [basics](basics.ru.md#хэш-пароля)

</details>

<details><summary>3. Что внутри JWT и кто его может прочитать?</summary>

Три части: заголовок, полезная нагрузка (claims), подпись. Нагрузка лишь закодирована base64url — читается любым; подпись защищает от подделки, но не от чтения. Секретов в токен не кладут.

→ [basics](basics.ru.md#что-такое-jwt)

</details>

<details><summary>4. Какие утверждения проверять при декодировании?</summary>

Подпись и алгоритм (список `algorithms`), срок `exp`, а также издателя `iss` и аудиторию `aud`; обязательные поля — `options={"require": [...]}`.

→ [advanced](advanced.ru.md#утверждения-и-срок)

</details>

<details><summary>5. Когда 401, а когда 403?</summary>

401 — не удалось определить, кто вы (нет/плохой токен), добавляют `WWW-Authenticate`; 403 — вы известны, но прав недостаточно.

→ [advanced](advanced.ru.md#роли)

</details>

<details><summary>6. Зачем refresh-токены и как их защищать?</summary>

Access-токен короткий (минуты), refresh — долгий: пользователь не вводит пароль заново. Refresh хранят в хранилище, делают одноразовым (ротация), с типом `typ` и возможностью отзыва.

→ [advanced](advanced.ru.md#refresh-токены)

</details>

<details><summary>7. Что такое атака подменой алгоритма?</summary>

Если сервер доверяет `alg` из заголовка, злоумышленник подставит `none` или `HS256` с публичным ключом как секретом. Всегда явно задавайте `algorithms=[...]`.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>8. Как отозвать JWT до истечения срока?</summary>

Сам по себе он без состояния и действует до `exp`. Варианты: короткий срок + refresh, список отозванных `jti` (в Redis), версия токена у пользователя, смена ключа.

→ [expert](expert.ru.md#отзыв-токенов)

</details>

<details><summary>9. Чем RS256 лучше HS256 в нескольких сервисах?</summary>

Подписывает приватный ключ только у издателя; остальные сервисы проверяют публичным (JWKS), не имея возможности выпускать токены. С HS256 общий секрет есть у всех.

→ [expert](expert.ru.md#асимметричные-ключи-и-jwks)

</details>

<details><summary>10. Где хранить токен в браузере?</summary>

`localStorage` доступен любому XSS-скрипту; cookie `HttpOnly; Secure; SameSite` недоступна JavaScript, но требует защиты от CSRF. Универсального ответа нет — выбирайте по модели угроз.

→ [expert](expert.ru.md#хранение-токена)

</details>


## Связанные материалы

- [Production](advanced.ru.md)
- [Рецепт: фоновые задачи](../background-tasks/overview.ru.md)
- [C#: JWT-аутентификация](../../../csharp/recipes/jwt-auth/overview.ru.md)

## Источники

- [PyJWT: Usage — asymmetric keys, JWKS, PyJWKClient](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [RFC 7517: JSON Web Key (JWK)](https://www.rfc-editor.org/rfc/rfc7517)
- [RFC 8725: JSON Web Token Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [OWASP: JSON Web Token Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html)
- [OWASP: Session Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [Authlib: OAuth 2 / OIDC](https://docs.authlib.org/en/latest/)
