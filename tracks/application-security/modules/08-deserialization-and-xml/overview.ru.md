---
title: "Десериализация и XML"
lang: ru
track: application-security
kind: module
doc: overview
slug: 08-deserialization-and-xml
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Десериализация и XML

🌐 **Русский** · [English](overview.en.md)

## Коротко

Десериализация превращает байты в объекты. Некоторые форматы позволяют этим байтам выбирать, какой код вызвать, и чужие данные превращаются в выполнение кода. XML добавляет свои опасности: внешние сущности читают файлы. Используй форматы, которые несут только данные, и явно задавай ожидаемые типы.

## Ключевые идеи

- `pickle` и `BinaryFormatter` нельзя применять к чужим данным.
- Тип объекта выбирает программа, а не входные данные.
- В XML отключай DTD и внешние ресурсы.
- Ограничивай размер и глубину вложенности.
- Подпись подтверждает источник, но не делает опасный формат безопасным для его автора.

## Минимальный пример

```python
import pickle

class Payload:
    def __reduce__(self):
        return (print, ("code ran while loading",))

pickle.loads(pickle.dumps(Payload()))
```

```text
code ran while loading
```

## Когда применять, а когда нет

- ✅ JSON, Protocol Buffers и подобные форматы с заданной схемой.
- ❌ Форматы, восстанавливающие произвольные типы, для данных извне.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | небезопасные форматы, pickle, что выбирать |
| [2. Продвинутая теория](advanced.ru.md) | XXE, расширение сущностей, полиморфный JSON |
| [3. Экспертная теория](expert.ru.md) | gadget chains, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 08-deserialization-and-xml level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 08-deserialization-and-xml level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы и модель угроз](../01-security-basics/overview.ru.md), [02 · Инъекции](../02-injection/overview.ru.md)
- Сериализация: [.NET](../../../csharp/overview.ru.md), [Python](../../../python/overview.ru.md)
- Следующий шаг: [09 · Секреты и конфигурация](../09-secrets-and-configuration/overview.ru.md)
- [Идентификация · SSO и федерация](../../../identity/modules/09-sso-and-federation/overview.ru.md)
