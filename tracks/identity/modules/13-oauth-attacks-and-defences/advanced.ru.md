---
title: "Атаки на OAuth и защита: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
versions: "RFC 9700, RFC 9207, RFC 7636, Python 3.14"
status: draft
updated: 2026-12-15
---

# Атаки на OAuth и защита: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как атаки сочетаются

Реальные атаки — цепочки: открытый редирект на доверенном домене + префиксное сравнение `redirect_uri` → перехват кода; отсутствие PKCE на сервере → обмен кода; отсутствие `state` → login CSRF. Достаточно одного пропущенного звена. Поэтому защиты проверяют вместе, а не по отдельности.

## Приоритеты защит

1. Точное `redirect_uri` на сервере (первая линия).
2. PKCE, обязательный на сервере, для всех клиентов.
3. `state`/`nonce` на клиенте.
4. Короткие, ограниченные по `aud` токены; ротация refresh.
5. Привязка токенов к отправителю там, где ущерб велик.
6. Проверка `iss` при нескольких провайдерах.

## Open redirect в клиенте

Открытое перенаправление в самом приложении (`/go?url=...`) позволяет вывести код с доверенного адреса. Перенаправляйте только на проверенные пути внутри приложения.

## Журналирование и обнаружение

Повторное использование кода, несовпадение `state`, отказ PKCE, выдача токенов с необычных адресов — признаки атаки. Записывайте такие события ([логирование](../../../application-security/modules/13-logging-and-errors/overview.ru.md)).

## Проверка конфигурации провайдера

Периодически проверяйте консоль: нет ли шаблонов в `redirect_uri`, включён ли обязательный PKCE, не разрешены ли implicit и пароль владельца, каков срок токенов.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Безопасность приложений · API](../../../application-security/modules/11-api-security/advanced.ru.md).

## Источники

- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700)
- [RFC 9207: OAuth 2.0 Authorization Server Issuer Identification](https://www.rfc-editor.org/rfc/rfc9207)
- [RFC 7636: Proof Key for Code Exchange](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 6819: OAuth 2.0 Threat Model and Security Considerations](https://www.rfc-editor.org/rfc/rfc6819)
- [OWASP: OAuth 2.0 Protocol Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/OAuth2_Cheat_Sheet.html)
