---
title: "Версионирование и эволюция контрактов: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Версионирование и эволюция контрактов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): совместимые и несовместимые изменения, tolerant reader, параллельное поле, реестр схем.

## Виды совместимости

| Вид | Что означает | Нужно, когда |
|---|---|---|
| обратная (backward) | новый читатель читает старые данные | потребители обновляются раньше поставщиков или читают архив |
| прямая (forward) | старый читатель читает новые данные | поставщики обновляются раньше потребителей |
| полная (full) | обе | независимые выпуски в любом порядке |

Для хранимых событий нужна обратная совместимость (новый код читает старые записи), для независимых выпусков — полная.

## Стратегии версионирования API

| Способ | Пример | Замечание |
|---|---|---|
| в пути | `/v2/orders` | просто, заметно, дублирует маршруты |
| в заголовке | `Api-Version: 2` | чистые URL, сложнее кэшировать |
| в типе содержимого | `application/vnd.shop.v2+json` | гибко, сложнее для клиентов |
| без версий (эволюция) | только совместимые изменения | требует дисциплины и tolerant reader |

## События: что менять осторожно

- Добавлять необязательные поля со значением по умолчанию.
- Не менять смысл и тип существующих полей.
- Для несовместимого изменения публиковать **новое событие** (`OrderPaidV2`) или параллельный топик и мигрировать потребителей.
- Хранимые события приводят к текущей форме при чтении (upcasting, [08 · Событийная архитектура](../08-event-driven/overview.ru.md)).

## Устаревание на практике

Сигналы устаревания: пометка в документации, заголовок `Deprecation`/`Sunset` в ответе, предупреждения в логах для вызывающих. Срок сообщают заранее; использование измеряют по клиентам.

## Потребитель-ориентированные контракты

Контрактные тесты ([11 · Тестирование](../11-testing/overview.ru.md)) фиксируют, какие поля реально используют потребители. Поставщик проверяет изменение против них и видит, кого оно затронет, до выпуска.

## Совместимость в обе стороны

При поэтапной выкладке и при чтении старых сообщений важны два вопроса: прочитает ли новый читатель старое сообщение и прочитает ли старый читатель новое. Модель отвечает на них для схемы из имён полей и значений по умолчанию.

```python
# Can a new schema and an old one read each other's messages?
def can_read(reader, writer):
    """reader and writer: field -> default value, or REQUIRED."""
    return [f for f, default in reader.items() if f not in writer and default is REQUIRED]

REQUIRED = object()
v1 = {"id": REQUIRED, "total": REQUIRED}
changes = {
    "add optional field": {**v1, "note": ""},
    "add required field": {**v1, "currency": REQUIRED},
    "remove field": {"id": REQUIRED},
    "rename field": {"id": REQUIRED, "amount": REQUIRED},
}

print(f"{'change':<20}{'new reads old':<16}{'old reads new'}")
for name, v2 in changes.items():
    backward = "yes" if not can_read(v2, v1) else "no"
    forward = "yes" if not can_read(v1, v2) else "no"
    print(f"{name:<20}{backward:<16}{forward}")
```

Вывод:

```text
change              new reads old   old reads new
add optional field  yes             yes
add required field  no              yes
remove field        yes             no
rename field        no              no
```

| Совместимо | Что это позволяет выкладывать первым |
|---|---|
| новый читает старое (backward) | потребителей |
| старый читает новое (forward) | поставщика |
| в обе стороны (full) | в любом порядке |

Переименование несовместимо в обе стороны: для читателя это удаление одного поля и добавление другого. Его делают через добавление нового поля, период записи обоих и удаление старого. Реальные форматы имеют свои правила (в Protocol Buffers поле определяется номером, а не именем), поэтому проверку поручают реестру схем или линтеру своего формата.

## Когда использовать

| Ситуация | Подход |
|---|---|
| независимые выпуски в любом порядке | полная совместимость |
| хранимые события | обратная совместимость и upcasting |
| публичный API с внешними клиентами | версия и срок поддержки |
| внутренний API с известными потребителями | эволюция и контрактные тесты |
| не подходит: менять смысл поля при том же имени | потребители молча ломаются |

## Попробуйте сами

1. Какая совместимость нужна для событий, которые читают из архива?
2. Что сообщает заголовок `Sunset`?
3. Как несовместимое изменение события провести без остановки потребителей?

<details><summary>Ответы</summary>

1. Обратная: новый код читает старые записи.
2. Дату, после которой ресурс или версия перестанут поддерживаться.
3. Публиковать новое событие или параллельный топик, мигрировать потребителей и удалить старое по метрикам.

</details>

## Типичные ошибки

- ❌ Смена смысла поля при том же имени.
- ❌ Версия API без срока поддержки старой.
- ❌ Событие несовместимо меняют «на месте».

## Связанные материалы

- [Предыдущий модуль: sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md)
- Следующий модуль: [16 · Организация и владение](../16-organization/overview.ru.md)
- [Тестирование: контрактные тесты](../11-testing/overview.ru.md)
- [Событийная архитектура](../08-event-driven/overview.ru.md)
- [Развёртывание](../12-deployment/overview.ru.md)

## Источники

- [Martin Fowler. TolerantReader](https://martinfowler.com/bliki/TolerantReader.html)
- [Confluent. Schema Evolution and Compatibility](https://docs.confluent.io/platform/current/schema-registry/fundamentals/schema-evolution.html)
- [Microsoft. REST API design: versioning](https://learn.microsoft.com/azure/architecture/best-practices/api-design#versioning-a-restful-web-api)
- [Semantic Versioning 2.0.0](https://semver.org/)
