---
title: "Защита и безопасность ОС"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 11-security
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Защита и безопасность ОС

🌐 **Русский** · [English](overview.en.md)

## Коротко

ОС решает, кто и что может делать. Пользователи и права, роли и метки, привилегии, изоляция процессов и защита памяти образуют несколько слоёв. Главный принцип — минимальные привилегии: каждой программе только то, без чего она не работает.

## Ключевые идеи

- Аутентификация — кто ты, авторизация — что можно.
- DAC, MAC и RBAC — разные модели доступа.
- Минимальные привилегии и запрет по умолчанию.
- Права, выданные однажды, нужно уметь сбросить.
- Защита памяти затрудняет эксплуатацию ошибок.
- Ввод нельзя превращать в команды.

## Минимальный пример

```python
import stat

def allowed(mode, file_uid, file_gid, uid, gids, want):
    if uid == file_uid:
        bits = mode >> 6            # owner class only, even if others have more
    elif file_gid in gids:
        bits = mode >> 3
    else:
        bits = mode
    return bool(bits & {"r": 4, "w": 2, "x": 1}[want])

print(stat.filemode(0o100640))
print(allowed(0o640, 1000, 50, 1000, [], "w"), allowed(0o640, 1000, 50, 2000, [50], "r"),
      allowed(0o640, 1000, 50, 3000, [], "r"))
```

```text
-rw-r-----
True True False
```

## Когда применять, а когда нет

- ✅ Развёртывание сервисов и настройка прав.
- ✅ Запуск внешних программ и работа с файлами пользователей.
- ❌ Права ОС не заменяют проверки внутри приложения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пользователи, права, запрет по умолчанию |
| [2. Продвинутая теория](advanced.ru.md) | модели доступа, привилегии, изоляция |
| [3. Экспертная теория](expert.ru.md) | защита памяти, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 11-security level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 11-security level 6` |

## Связанные материалы

- Пререквизиты: [01 · Что делает ОС](../01-os-structure/overview.ru.md), [08 · Файловые системы](../08-file-systems/overview.ru.md)
- Дальше: [дорожная карта трека](../../overview.ru.md)
- Рядом: [криптография](../../../cryptography/overview.ru.md), [хранение паролей](../../../cryptography/modules/04-password-storage/overview.ru.md)
