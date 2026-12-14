---
title: "Безопасность API: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# Безопасность API: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTTP, REST, [контроль доступа](../05-access-control/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Мобильное приложение показывает три поля профиля, а API возвращает двадцать, включая хеш пароля и признак администратора. Атакующий читает не экран, а ответ.

## OWASP API Security Top 10 (2023)

| № | Риск | Суть |
|---|---|---|
| API1 | Broken Object Level Authorization | чужой объект по идентификатору |
| API2 | Broken Authentication | слабая проверка личности |
| API3 | Broken Object Property Level Authorization | чтение или изменение запрещённых полей |
| API4 | Unrestricted Resource Consumption | нет лимитов |
| API5 | Broken Function Level Authorization | доступ к чужим функциям |
| API6 | Unrestricted Access to Sensitive Business Flows | автоматизация покупок, регистраций |
| API7 | Server Side Request Forgery | [SSRF](../06-ssrf/overview.ru.md) |
| API8 | Security Misconfiguration | неверные настройки |
| API9 | Improper Inventory Management | забытые версии и хосты |
| API10 | Unsafe Consumption of APIs | доверие чужим API |

## Только нужные поля

```python
user = {"id": 7, "name": "eve", "password_hash": "x", "is_admin": False}

def public_view(u):
    return {"id": u["id"], "name": u["name"]}

print(public_view(user))
```

```text
{'id': 7, 'name': 'eve'}
```

Явный список полей безопаснее удаления лишних: новое поле не утечёт само.

## Аутентификация

API обычно принимает токен в заголовке `Authorization`. Проверяй подпись, издателя, получателя и срок. Ключ API идентифицирует приложение, а не пользователя.

## Ошибки новичка

- ❌ Возвращать сущность базы как есть → ✅ DTO ответа.
- ❌ Защитить `GET`, но забыть `DELETE` → ✅ права на каждый метод.
- ❌ Ключ в строке запроса → ✅ в заголовке.

## Связанные материалы

- [JWT в ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [OWASP API Security Top 10 2023](https://api-security.owasp.org/editions/2023/en/0x11-t10)
- [OWASP: REST Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
