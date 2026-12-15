---
title: "Токены и JWT: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 04-tokens-and-jwt
part: 1
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
versions: ".NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14, RFC 7519, RFC 7515, RFC 8725, RFC 9068"
status: draft
updated: 2026-12-15
---

# Токены и JWT: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Асимметричная подпись и ключи издателя

`HS256` требует один общий секрет у всех, кто проверяет; тогда любой проверяющий может и **выдавать** токены. Для нескольких сервисов используют `RS256` или `ES256`: приватный ключ остаётся у издателя, проверяющим раздают публичный. RFC 7518 требует для `HS256` ключ не короче 256 бит (размер выхода хэша).

Публичные ключи издатель публикует как **JWKS** (набор JWK, RFC 7517) по адресу из документа обнаружения; в заголовке токена `kid` указывает, каким ключом проверять. Это позволяет менять ключи без остановки: в наборе одновременно лежат старый и новый.

Проверено: подпись `RS256` над 2048-битным ключом занимает 256 байт — токен заметно длиннее, чем с `HS256` (32 байта).

## Подмена алгоритма

Если проверяющий выбирает алгоритм по заголовку токена, а ключ у него один, атакующий выдаёт токен с `alg=HS256` и подписывает его HMAC, где «секрет» — **публичный** ключ издателя. Проверено на модели:

```text
legit, naive  : ada
forged, naive : root
forged, strict: rejected: alg HS256 not allowed
legit, strict : ada
RS256 signature length: 256 bytes
```

Защита из двух частей: алгоритм фиксируется настройкой (белый список), а ключ привязан к своему семейству алгоритмов. Тот же принцип закрывает `alg=none`: проверено выше (`alg=none     rejected: alg 'none' not allowed`).

## Проверка утверждений

Недостаточно проверить подпись. Обязательные проверки по RFC 8725 и практике: издатель (`iss`) — тот, которому доверяем; получатель (`aud`) — именно этот сервис; срок (`exp`, `nbf`); тип токена там, где путают виды токенов (`typ`, для JWT-access-токенов — `at+jwt`, RFC 9068). Проверка `aud` не даёт токену, выпущенному для сервиса A, работать на сервисе B (проверено в .NET: `SecurityTokenInvalidAudienceException`).

## Refresh-токены: ротация и обнаружение повторного использования

Ротация: каждое обновление отдаёт новый refresh-токен и гасит прежний. Если «погашенный» токен предъявлен снова — вероятно, его украли; безопасная реакция — отозвать всё семейство токенов этого входа. Проверено на модели:

```python
def refresh(self, t):
    rec = self.tokens.get(t)
    if rec is None or rec["family"] in self.dead_families:
        raise PermissionError("unknown or revoked")
    if rec["used"]:                                  # a used token came back: theft is likely
        self.dead_families.add(rec["family"])        # kill the whole family
        raise PermissionError("reuse detected, family revoked")
    rec["used"] = True
    return self.issue(rec["user"], rec["family"])
```

```text
rotated: True
replay: reuse detected, family revoked
legit after replay: unknown or revoked
```

Побочный эффект: законный клиент тоже теряет доступ и должен войти заново — это цена обнаружения кражи.

## Отзыв

Самодостаточный токен проверяют без обращения к серверу, поэтому он действует до `exp`. Способы:

| Способ | Цена |
|---|---|
| короткий срок (минуты) | частое обновление |
| список отозванных `jti` до их `exp` | проверка на каждый запрос, хранилище состояния |
| интроспекция на сервере | обращение к серверу на каждый запрос |
| отзыв refresh-токена | access-токен живёт до конца срока |

Если мгновенный отзыв обязателен, а система одна — серверная сессия проще ([сессии](../03-sessions-and-cookies/advanced.ru.md)).

## Где хранить на клиенте

В браузере токены в `localStorage` и `sessionStorage` не кладут: их прочитает любой скрипт страницы (XSS). Для веб-клиента надёжнее cookie с `HttpOnly` ([сессии и cookie](../03-sessions-and-cookies/advanced.ru.md)); для мобильных и серверных клиентов — защищённое хранилище платформы.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Безопасность приложений · безопасность API](../../../application-security/modules/11-api-security/basics.ru.md).

## Источники

- [RFC 7518: JSON Web Algorithms (JWA), раздел 3.2](https://www.rfc-editor.org/rfc/rfc7518)
- [RFC 7517: JSON Web Key (JWK)](https://www.rfc-editor.org/rfc/rfc7517)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [RFC 9068: JWT Profile for OAuth 2.0 Access Tokens](https://www.rfc-editor.org/rfc/rfc9068)
