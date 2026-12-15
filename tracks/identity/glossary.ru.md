---
title: "Словарь: идентификация и управление доступом"
lang: ru
track: identity
kind: track
doc: glossary
slug: identity
tags: [identity, authentication, authorization, glossary]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# Словарь: идентификация и управление доступом

🌐 **Русский** · [English](glossary.en.md)

Краткие объяснения понятий. На сайте эти слова слегка подсвечены в тексте, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Аутентификация

<!-- match: аутентификация, аутентификации, аутентификацию, вход -->

Процесс подтверждения того, кто такой субъект: пароль, код, ключ. Ответ на вопрос «кто ты?». [Подробнее](modules/01-authn-vs-authz/basics.ru.md)

## Авторизация

<!-- match: авторизация, авторизации, авторизацию -->

Решение о том, что уже опознанному субъекту разрешено делать с ресурсом. Ответ на вопрос «что тебе можно?». [Подробнее](modules/01-authn-vs-authz/basics.ru.md)

## Многофакторная аутентификация

<!-- match: MFA, 2FA, многофакторная, двухфакторная, многофакторной -->

Аутентификация с факторами разных видов (знание, владение, свойство), чтобы кражи одного было недостаточно. [Подробнее](modules/02-passwords-and-mfa/basics.ru.md)

## TOTP

<!-- match: TOTP, HOTP -->

Одноразовый код, вычисляемый из общего секрета и текущего времени (RFC 6238); HOTP использует счётчик (RFC 4226). [Подробнее](modules/02-passwords-and-mfa/basics.ru.md)

## Passkey

<!-- match: passkey, passkeys, WebAuthn -->

Устойчивый к фишингу учётные данные на основе пары ключей, хранящейся на устройстве пользователя (WebAuthn). [Подробнее](modules/02-passwords-and-mfa/basics.ru.md)

## Сессия

<!-- match: сессия, сессии, сессию, сессией -->

Запись на сервере о вошедшем пользователе, на которую ссылается непрозрачный идентификатор в cookie. [Подробнее](modules/03-sessions-and-cookies/basics.ru.md)

## Фиксация сессии

<!-- match: фиксация сессии, фиксации сессии, фиксацию сессии -->

Атака, при которой жертва входит с идентификатором, выбранным атакующим. Защита: новый идентификатор после входа. [Подробнее](modules/03-sessions-and-cookies/basics.ru.md)

## HttpOnly

<!-- match: `HttpOnly` -->

Атрибут cookie, скрывающий её от скриптов (`document.cookie`). [Подробнее](modules/03-sessions-and-cookies/basics.ru.md)

## SameSite

<!-- match: `SameSite` -->

Атрибут cookie (Strict, Lax, None): отправляется ли она в межсайтовых запросах. [Подробнее](modules/03-sessions-and-cookies/basics.ru.md)

## JWT

<!-- match: JWT, JWS -->

Подписанный токен из трёх частей в Base64url (заголовок, нагрузка, подпись) с утверждениями. Нагрузку читает любой; подпись защищает целостность. [Подробнее](modules/04-tokens-and-jwt/basics.ru.md)

## JWKS

<!-- match: JWKS, JWK, kid -->

Опубликованный набор публичных ключей издателя; `kid` в заголовке токена указывает, каким ключом проверять подпись. [Подробнее](modules/04-tokens-and-jwt/basics.ru.md)

## Refresh-токен

<!-- match: refresh-токен, refresh-токена, refresh-токены -->

Долгоживущий токен для получения нового access-токена; ротируется при каждом использовании с обнаружением повторного предъявления. [Подробнее](modules/04-tokens-and-jwt/basics.ru.md)

## RBAC

<!-- match: RBAC, ролевая модель -->

Авторизация по ролям: пользователям назначают роли, роли несут разрешения. [Подробнее](modules/05-authorization-models/basics.ru.md)

## ABAC

<!-- match: ABAC, атрибутная модель -->

Авторизация правилом над атрибутами субъекта, ресурса, действия и контекста. [Подробнее](modules/05-authorization-models/basics.ru.md)

## ReBAC

<!-- match: ReBAC, отношения, Zanzibar -->

Авторизация, выводимая из отношений в графе (команда → папка → документ). [Подробнее](modules/05-authorization-models/basics.ru.md)

## IDOR

<!-- match: IDOR -->

Доступ к чужому объекту подменой идентификатора в запросе из-за отсутствия проверки принадлежности. [Подробнее](modules/05-authorization-models/basics.ru.md)

## OAuth 2.0

<!-- match: OAuth, OAuth 2.0 -->

Протокол делегирования доступа: приложение получает ограниченный токен от сервера авторизации. [Подробнее](modules/06-oauth2/basics.ru.md)

## PKCE

<!-- match: PKCE, code_verifier, code_challenge -->

Привязывает обмен кода авторизации к клиенту, начавшему поток: украденный код бесполезен. [Подробнее](modules/06-oauth2/basics.ru.md)

## redirect_uri

<!-- match: `redirect_uri` -->

Адрес, на который сервер возвращает пользователя с кодом; должен точно совпадать с зарегистрированным. [Подробнее](modules/06-oauth2/basics.ru.md)

## OpenID Connect

<!-- match: OpenID Connect, OIDC, ID-токен -->

Слой идентификации поверх OAuth 2.0: ID-токен сообщает приложению, кто вошёл. [Подробнее](modules/07-openid-connect/basics.ru.md)

## Провайдер идентификации

<!-- match: провайдер идентификации, IdP, Keycloak, Entra ID, Auth0 -->

Сервис, который хранит учётные записи, аутентифицирует и выдаёт токены (Keycloak, Microsoft Entra ID, Auth0). [Подробнее](modules/08-identity-providers/basics.ru.md)

## SSO

<!-- match: SSO, единый вход, SAML -->

Один вход у IdP, которому доверяют многие приложения (SAML или OIDC). [Подробнее](modules/09-sso-and-federation/basics.ru.md)

## SCIM

<!-- match: SCIM, провижининг -->

Протокол автоматического создания, обновления и отключения учётных записей в приложениях. [Подробнее](modules/09-sso-and-federation/basics.ru.md)

## mTLS

<!-- match: mTLS, взаимный TLS -->

TLS, где клиент тоже предъявляет сертификат; токены можно привязать к нему (`cnf`). [Подробнее](modules/10-service-authentication/basics.ru.md)

## Обмен токенов

<!-- match: обмен токенов, RFC 8693 -->

Обмен токена на другой — для другого получателя или с более узкими правами. [Подробнее](modules/10-service-authentication/basics.ru.md)

## Идентичность нагрузки

<!-- match: идентичность нагрузки, идентичность рабочей нагрузки -->

Короткоживущий токен, выдаваемый платформой сервису вместо долгоживущего секрета. [Подробнее](modules/10-service-authentication/basics.ru.md)

## Mix-up

<!-- match: mix-up -->

Атака подмены ответа одного провайдера ответом другого; защита — проверка `iss`. [Подробнее](modules/13-oauth-attacks-and-defences/basics.ru.md)

## Zero Trust

<!-- match: Zero Trust, нулевое доверие, PDP, PEP -->

Не доверять по расположению в сети: проверять каждый запрос, давать минимум доступа. [Подробнее](modules/14-zero-trust-and-authz-at-scale/basics.ru.md)

## JIT-доступ

<!-- match: JIT, доступ на время, PAM -->

Привилегированный доступ на ограниченное время с записанной причиной. [Подробнее](modules/15-identity-lifecycle/basics.ru.md)

## Joiner–mover–leaver

<!-- match: joiner, mover, leaver -->

События жизненного цикла учётной записи: приём, перевод, увольнение; каждое меняет права. [Подробнее](modules/15-identity-lifecycle/basics.ru.md)
