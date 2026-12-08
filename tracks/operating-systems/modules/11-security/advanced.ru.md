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
updated: 2026-12-08
---

# Защита и безопасность ОС: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Модели доступа

DAC: владелец сам раздаёт права. MAC: правила задаёт система, и владелец их не обходит. Пример меток по модели Белла — Лападулы:

```python
LEVELS = {"public": 0, "internal": 1, "secret": 2}

def read_ok(subject, obj):
    return LEVELS[subject] >= LEVELS[obj]          # no read up

def write_ok(subject, obj):
    return LEVELS[subject] <= LEVELS[obj]          # no write down

print(read_ok("secret", "public"), write_ok("secret", "public"), write_ok("public", "secret"))
```

```text
True False True
```

## Привилегии

Привилегированное действие выполняют в начале, затем права сбрасывают.

```python
class Process:
    def __init__(self):
        self.privileges = {"bind_low_port", "read_all", "change_user"}

    def drop(self, *keep):
        self.privileges &= set(keep)           # privileges can only shrink

p = Process()
socket = "bound :80" if "bind_low_port" in p.privileges else None
p.drop()                                        # do the privileged step first, then give it all up
print(socket, p.privileges)
```

```text
bound :80 set()
```

## Песочница

Процессу разрешают только нужные системные вызовы.

```python
ALLOWED = {"read", "write", "exit"}

def run(syscalls):
    for call in syscalls:
        if call not in ALLOWED:
            return f"killed on {call}"
    return "exited normally"

print(run(["read", "write", "exit"]))
print(run(["read", "execve", "exit"]))
```

```text
exited normally
killed on execve
```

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
