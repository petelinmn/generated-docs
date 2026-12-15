---
title: "Атаки на OAuth и защита"
lang: ru
track: identity
kind: module
doc: overview
slug: 13-oauth-attacks-and-defences
part: 3
levels: [1, 2, 3, 4]
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
versions: "RFC 9700, RFC 9207, RFC 7636, Python 3.14"
status: draft
updated: 2026-12-15
---

# Атаки на OAuth и защита

🌐 **Русский** · [English](overview.en.md)

## Коротко

Поток OAuth проходит через браузер, перенаправления и адреса, поэтому у него типовые уязвимости: подмена `redirect_uri`, перехват кода, понижение защиты PKCE, подделка запроса при входе (login CSRF), подмена провайдера (mix-up), утечка токенов. Защиты известны и собраны в RFC 9700: точное сравнение адресов, обязательный PKCE, `state` и `nonce`, проверка издателя, короткоживущие и ограниченные токены. Модуль показывает каждую атаку на модели сервера с включаемыми защитами.

## Ключевые идеи

- Подмена `redirect_uri`: код уходит атакующему; защита — точное сравнение строки.
- Перехват кода: вор без `code_verifier` не получит токен; защита — PKCE.
- Понижение PKCE: сервер обязан требовать `code_challenge`.
- Login CSRF: защита — `state`, привязанный к сессии.
- Mix-up: защита — отдельные настройки провайдера и проверка издателя (`iss`).
- Утечка токена: короткий срок, `aud`, привязка к отправителю, ротация refresh.
- Источник рекомендаций — RFC 9700.

## Минимальный пример

```python
registered = "https://app.example/cb"
evil = "https://app.example/cb/../../evil"
print(evil.startswith(registered), evil == registered)
```

```text
True False
```

## Когда применять, а когда нет

- ✅ Проверка собственной реализации потока и конфигурации провайдера.
- ✅ Ревью кода и настроек OAuth/OIDC.
- ❌ Считать, что наличие PKCE на клиенте закрывает понижение: нужен PKCE на сервере.
- ❌ Использовать шаблоны в `redirect_uri` и токены в адресе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | подмена `redirect_uri`, перехват кода, понижение PKCE |
| [2. Продвинутая](advanced.ru.md) | login CSRF, mix-up, утечка токенов |
| [3. Экспертная](expert.ru.md) | рекомендации RFC 9700, чек-лист, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- - Предыдущий модуль: [Реализация на Python](../12-implementation-in-python/overview.ru.md)
- - Протокол: [OAuth 2.0](../06-oauth2/overview.ru.md), [OpenID Connect](../07-openid-connect/overview.ru.md)
- - Токены: [Токены и JWT](../04-tokens-and-jwt/overview.ru.md)
- - Межсайтовые запросы: [Безопасность приложений · CSRF](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
- - [Словарь трека](../../glossary.ru.md)
