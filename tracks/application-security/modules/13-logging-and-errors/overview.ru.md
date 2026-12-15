---
title: "Логи и обработка ошибок"
lang: ru
track: application-security
kind: module
doc: overview
slug: 13-logging-and-errors
part: 3
levels: [1, 2, 3, 4]
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Логи и обработка ошибок

🌐 **Русский** · [English](overview.en.md)

## Коротко

Без логов атаку не заметить и не расследовать, а с лишними данными лог сам становится утечкой. Ошибка же не должна открывать доступ или раскрывать устройство системы. В OWASP Top 10:2025 это A09 Security Logging and Alerting Failures и A10 Mishandling of Exceptional Conditions.

## Ключевые идеи

- Пиши входы, отказы в доступе и действия администраторов.
- Не пиши пароли, токены и лишние личные данные.
- Логи без оповещений мало что дают.
- При сбое проверки доступ закрывается, а не открывается.
- Пользователю — общий ответ, подробности — в лог.

## Минимальный пример

```python
def is_allowed(check, user):
    try:
        return check(user)
    except Exception:
        return True

def is_allowed_safe(check, user):
    try:
        return check(user)
    except Exception:
        return False

def broken(user):
    raise TimeoutError("auth service is down")

print(is_allowed(broken, "mallory"), is_allowed_safe(broken, "mallory"))
```

```text
True False
```

Первый вариант при сбое впускает всех.

## Когда применять, а когда нет

- ✅ Журнал событий безопасности нужен любой системе с пользователями.
- ❌ Не записывай всё подряд «на всякий случай».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что писать в лог, что не писать, отказ в безопасное состояние |
| [2. Продвинутая теория](advanced.ru.md) | структурные логи, оповещения, ответы об ошибках |
| [3. Экспертная теория](expert.ru.md) | целостность журналов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 13-logging-and-errors level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 13-logging-and-errors level 6` |

## Связанные материалы

- Пререквизиты: [02 · Инъекции](../02-injection/overview.ru.md), [09 · Секреты и конфигурация](../09-secrets-and-configuration/overview.ru.md)
- Инструменты: [наблюдаемость в C#](../../../csharp/modules/22-observability/overview.ru.md), [настройка логирования в Python](../../../python/recipes/logging-setup/overview.ru.md)
- Следующий шаг: [14 · Безопасная разработка](../14-secure-sdlc/overview.ru.md)
- ASP.NET Core: [Развёртывание и наблюдаемость](../../../aspnet-core/modules/19-deployment-and-observability/overview.ru.md)
- [Идентификация · Жизненный цикл идентичности](../../../identity/modules/15-identity-lifecycle/overview.ru.md)
