---
title: "Защита и безопасность ОС: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Защита и безопасность ОС: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Модели доступа

DAC: владелец сам раздаёт права. MAC: правила задаёт система, и владелец их не обходит. Пример меток по модели Белла — Лападулы:

Уровни: `public` < `internal` < `secret`. Правила — «не читать выше» и «не писать ниже»:

| Субъект | Объект | Читать | Писать |
|---|---|---|---|
| `secret` | `public` | да | нет |
| `public` | `secret` | нет | да |

## Привилегии

Привилегированное действие выполняют в начале, затем права сбрасывают.

```mermaid
flowchart LR
    S["старт с привилегиями: порт ниже 1024, чтение всего, смена пользователя"] --> B["занять порт 80"] --> D["сбросить все привилегии"] --> W["обслуживать запросы без прав"]
```

Набор привилегий может только уменьшаться: после сброса вернуть их нельзя, а открытый сокет остаётся рабочим.

## Песочница

Процессу разрешают только нужные системные вызовы.

Разрешены `read`, `write`, `exit`:

| Вызовы процесса | Результат |
|---|---|
| `read`, `write`, `exit` | обычное завершение |
| `read`, `execve`, … | процесс убит на `execve` |

## Секреты

```python
import hashlib, hmac, secrets, os

token = secrets.token_urlsafe(32)
print(len(token) >= 40, token != secrets.token_urlsafe(32))

salt = os.urandom(16)
stored = hashlib.scrypt(b"correct horse", salt=salt, n=2**14, r=8, p=1)
attempt = hashlib.scrypt(b"correct horse", salt=salt, n=2**14, r=8, p=1)
print(hmac.compare_digest(stored, attempt))
```

```text
True True
True
```

## Лучшие практики

- Отдельный непривилегированный пользователь на службу.
- Аудит привилегированных действий.
- Своевременные обновления ядра и пакетов.

## Частые ошибки

- ❌ Хранить секреты в коде или образе → ✅ менеджер секретов.
- ❌ Временный файл с предсказуемым именем → ✅ `mkstemp`.

## Сравнение с другими треками

Windows использует ACL с отдельными разрешающими и запрещающими записями; в [Kubernetes](../../../kubernetes/overview.ru.md) применяется RBAC.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Контейнеры и изоляция](../10-virtualization/overview.ru.md)

## Источники

- [Linux man-pages: capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Microsoft: Access Control Lists](https://learn.microsoft.com/en-us/windows/win32/secauthz/access-control-lists)
