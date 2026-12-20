---
title: "Секреты и конфигурация"
lang: ru
track: application-security
kind: module
doc: overview
slug: 09-secrets-and-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Секреты и конфигурация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Секрет — пароль, ключ или токен, дающий доступ. Он не должен лежать в коде, образе или логе. Неправильная конфигурация (A02 в OWASP Top 10:2025) — это включённая отладка, лишние службы и значения по умолчанию, оставшиеся в рабочей среде.

## Ключевые идеи

- Секреты приходят из окружения или хранилища секретов, а не из репозитория.
- Попавший в git секрет считается утёкшим: его меняют, а не только удаляют.
- Лучший секрет — тот, которого нет: управляемые идентичности и короткоживущие токены.
- В рабочей среде не показывай подробности ошибок.
- Настройки по умолчанию должны быть безопасными.

## Минимальный пример

```python
import os

key = os.environ.get("API_KEY")
print("configured" if key else "API_KEY is not set")
```

Если переменная не задана, вывод такой:

```text
API_KEY is not set
```

## Когда применять, а когда нет

- ✅ Всегда: даже в учебном проекте репозиторий может стать публичным.
- ❌ Не считай переменные окружения хранилищем: они видны процессу и его потомкам.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | где хранить секреты, утечки в git, страницы ошибок |
| [2. Продвинутая теория](advanced.ru.md) | ротация, заголовки безопасности, диагностика без утечек |
| [3. Экспертная теория](expert.ru.md) | справочник заголовков, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 09-secrets-and-configuration level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 09-secrets-and-configuration level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы и модель угроз](../01-security-basics/overview.ru.md)
- Хранилища: [Key Vault и конфигурация в облаке](../../../cloud/modules/11-secrets-and-configuration/overview.ru.md), [секреты в CI/CD](../../../cicd/modules/06-secrets-and-environments/overview.ru.md), [ConfigMap и Secret](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)
- Шифрование: [управление ключами](../../../cryptography/overview.ru.md)
- Следующий шаг: [10 · Зависимости и цепочка поставок](../10-supply-chain/overview.ru.md)
- [Git: основы](../../../git/modules/01-basics/overview.ru.md) — почему секрет остаётся в истории
- Хуки против коммита секретов: [Git: 10 · Хуки и атрибуты](../../../git/modules/10-hooks-and-attributes/overview.ru.md)
- Удаление секрета из истории Git: [Git: 12 · Переписывание истории](../../../git/modules/12-rewriting-history/overview.ru.md)
- Подписи коммитов и цепочка поставок: [Git: 15 · Подписи и безопасность](../../../git/modules/15-signing-and-security/overview.ru.md)
- [Идентификация · Аутентификация API и сервисов](../../../identity/modules/10-service-authentication/overview.ru.md)
- [Безопасность инфраструктуры: управление секретами](../../../infrastructure-security/modules/04-secrets-management/overview.ru.md)
- C#: [Справочник DI, Options и Configuration](../../../csharp/modules/13a-di-options-configuration-catalog/overview.ru.md)
