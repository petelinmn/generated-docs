---
title: "Версионирование и эволюция контрактов"
lang: ru
track: microservices
kind: module
doc: overview
slug: 15-versioning-and-evolution
part: 3
levels: [1, 2, 3, 4]
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Версионирование и эволюция контрактов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Сервисы выпускаются независимо, поэтому их интерфейсы должны меняться без поломки потребителей. Безопасные изменения добавляют, а не удаляют и не переименовывают: потребитель читает только нужное (tolerant reader), старое поле живёт параллельно с новым, пока им пользуются. Для событий и API проверяют совместимость схем автоматически, а устаревание проводят по явной процедуре: объявили, измерили использование, убрали.

## Ключевые идеи

- Контракт — обещание потребителям; нарушение обещания ломает чужие выпуски.
- Совместимое изменение — добавление необязательного; несовместимое — удаление, переименование, смена типа, новое обязательное поле.
- Tolerant reader: потребитель читает только нужные поля и игнорирует лишнее.
- Параллельное изменение: старое и новое поле живут вместе на время миграции.
- Версия в URL или заголовке нужна для действительно несовместимых изменений; её используют редко.
- Совместимость схем событий проверяет реестр схем до публикации.
- Устаревание: объявить, измерить использование, убрать при нуле.

## Минимальный пример

```python
# Tolerant reader: a consumer that ignores unknown fields survives additive changes.
import json

def strict(payload):                       # breaks on any new field
    allowed = {"id", "name"}
    data = json.loads(payload)
    extra = set(data) - allowed
    if extra:
        raise ValueError(f"unexpected fields: {sorted(extra)}")
    return data["name"]

def tolerant(payload):                     # reads only what it needs
    return json.loads(payload)["name"]

v1 = '{"id": 1, "name": "Ada"}'
v2 = '{"id": 1, "name": "Ada", "vip": true}'     # additive change
v3 = '{"id": 1, "full_name": "Ada"}'             # breaking: rename

for label, payload in (("v1", v1), ("v2", v2), ("v3", v3)):
    for reader in (strict, tolerant):
        try:
            result = reader(payload)
        except (ValueError, KeyError) as e:
            result = f"{type(e).__name__} {e}"
        print(f"{label} {reader.__name__:8} -> {result}")
```

Вывод:

```text
v1 strict   -> Ada
v1 tolerant -> Ada
v2 strict   -> ValueError unexpected fields: ['vip']
v2 tolerant -> Ada
v3 strict   -> ValueError unexpected fields: ['full_name']
v3 tolerant -> KeyError 'name'
```

## Когда применять, а когда нет

- ✅ Сервисы выпускаются независимо и имеют потребителей, которых вы не контролируете.
- ✅ События живут долго: схемы должны развиваться совместимо.
- ❌ Не создавать новую версию API на каждое изменение: версии множат поддержку.
- ❌ Не удалять поля без измерения использования.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | совместимые изменения, tolerant reader, параллельное поле, проверка схем на моделях |
| [2. Продвинутая](advanced.ru.md) | виды совместимости, версионирование API, события, устаревание |
| [3. Экспертная](expert.ru.md) | подвохи эволюции, хранилища и миграции, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md)
- Следующий модуль: [16 · Организация и владение](../16-organization/overview.ru.md)
- [Тестирование: контрактные тесты](../11-testing/overview.ru.md)
- [Событийная архитектура](../08-event-driven/overview.ru.md)
- [Развёртывание](../12-deployment/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
