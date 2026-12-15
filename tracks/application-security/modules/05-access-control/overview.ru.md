---
title: "Контроль доступа"
lang: ru
track: application-security
kind: module
doc: overview
slug: 05-access-control
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Контроль доступа

🌐 **Русский** · [English](overview.en.md)

## Коротко

Аутентификация отвечает на вопрос «кто это», авторизация — «можно ли ему это». Нарушения контроля доступа стоят первыми в OWASP Top 10:2025. Типичная ошибка проста: сервер проверяет, что пользователь вошёл, но не проверяет, что объект принадлежит ему.

## Ключевые идеи

- Проверка прав выполняется на сервере, при каждом запросе и для каждого объекта.
- По умолчанию доступ запрещён.
- Скрытая кнопка в интерфейсе не является защитой.
- Неугадываемый идентификатор не заменяет проверку.
- Не привязывай тело запроса прямо к модели с чувствительными полями.
- Правила лучше держать в одном месте и покрывать тестами.

## Минимальный пример

```python
orders = {1: ("alice", 10), 2: ("bob", 99)}

def get_order(user, order_id):
    owner, total = orders[order_id]
    return total if owner == user else None

print(get_order("alice", 1), get_order("alice", 2))
```

```text
10 None
```

## Когда применять, а когда нет

- ✅ Всегда, когда у разных пользователей разные права на данные.
- ❌ Не заменяй проверку объекта проверкой роли: роль «покупатель» не даёт права на чужой заказ.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | аутентификация и авторизация, IDOR, отказ по умолчанию |
| [2. Продвинутая теория](advanced.ru.md) | модели доступа, fallback policy, массовое присваивание |
| [3. Экспертная теория](expert.ru.md) | мультитенантность, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 05-access-control level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 05-access-control level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы и модель угроз](../01-security-basics/overview.ru.md), [04 · Межсайтовые запросы](../04-cross-site-requests/overview.ru.md)
- Вход и токены: [JWT в ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.ru.md), [вход в FastAPI](../../../python/recipes/fastapi-auth/overview.ru.md)
- Права в инфраструктуре: [RBAC в Kubernetes](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- Следующий шаг: [06 · SSRF](../06-ssrf/overview.ru.md)
- ASP.NET Core: [Авторизация](../../../aspnet-core/modules/10-authorization/overview.ru.md)
- [Идентификация · Аутентификация и авторизация](../../../identity/modules/01-authn-vs-authz/overview.ru.md)
- [Идентификация · Модели авторизации](../../../identity/modules/05-authorization-models/overview.ru.md)
- [Идентификация · Zero Trust и авторизация в масштабе](../../../identity/modules/14-zero-trust-and-authz-at-scale/overview.ru.md)
