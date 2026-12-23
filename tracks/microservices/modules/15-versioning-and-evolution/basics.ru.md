---
title: "Версионирование и эволюция контрактов: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Версионирование и эволюция контрактов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Сервисы выпускаются независимо ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)), а потребители обновляются в своём темпе. Поставщик, который переименовал поле, ломает чужие системы. Модуль объясняет, как менять интерфейсы и события безопасно. К концу модуля читатель умеет:

- отличать совместимые изменения от несовместимых;
- читать данные «терпимо» (tolerant reader);
- проводить переименование через параллельное поле и устаревание;
- проверять совместимость схем событий.

Из прошлых модулей нужны контракты и вызовы между сервисами ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)), контрактные тесты ([11 · Тестирование](../11-testing/overview.ru.md)) и выпуски без остановки ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)).

## Контракт как обещание

Аналогия: розетка. Производители бытовой техники рассчитывают на форму вилки; если стандарт изменить, перестанет работать вся техника. Интерфейс сервиса — такая же розетка: его потребителей может быть много, и вы не управляете их выпусками.

**Контракт** — формат запроса и ответа, события, коды ошибок. Изменение контракта делится на:

- **совместимое**: добавление необязательного поля, новый необязательный параметр, новый тип события;
- **несовместимое**: удаление или переименование поля, смена типа, новое обязательное поле, изменение смысла.

## Tolerant reader

**Tolerant reader** («терпимый читатель») — правило потребителя: читать только нужные поля и игнорировать неизвестные. Тогда добавление полей поставщиком не ломает его.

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

### Разбор

- Строгий читатель падает на новом поле `vip` (`v2 strict -> ValueError`), хотя изменение совместимое. Терпимый читатель читает `name` и не замечает `vip`.
- Переименование (`v3`) ломает обоих: терпимый получает `KeyError 'name'`, потому что нужное поле исчезло. Терпимость защищает от добавлений, но не от удалений и переименований.
- Вывод: потребитель терпим к лишнему, поставщик не удаляет нужное.

## Переименование через параллельное поле

Переименование безопасно проводят в несколько шагов (идея «expand / contract», [12 · Развёртывание и релизы](../12-deployment/overview.ru.md)): сначала **добавляют** новое поле рядом со старым, переводят потребителей, и только потом **удаляют** старое.

```python
# Expand/contract for an API field: serve both names during the migration window.
def response(customer, version):
    base = {"id": customer["id"], "full_name": customer["name"]}
    if version == "1":
        base["name"] = customer["name"]        # deprecated alias, kept for old consumers
    return base

c = {"id": 1, "name": "Ada Lovelace"}
print("v1 consumer sees:", response(c, "1"))
print("v2 consumer sees:", response(c, "2"))

usage = {"1": 3, "2": 97}                       # share of calls per version, from metrics
print("calls still on v1:", f"{usage['1']}%", "->", "safe to remove" if usage["1"] == 0 else "keep alias")
```

Вывод:

```text
v1 consumer sees: {'id': 1, 'full_name': 'Ada Lovelace', 'name': 'Ada Lovelace'}
v2 consumer sees: {'id': 1, 'full_name': 'Ada Lovelace'}
calls still on v1: 3% -> keep alias
```

### Разбор

- Потребитель версии 1 видит оба поля: `full_name` и устаревший `name`. Потребитель версии 2 видит только `full_name`.
- Пока 3 % вызовов идут по версии 1, удалять `name` нельзя (`keep alias`). Решение принимают по метрикам использования ([09 · Наблюдаемость](../09-observability/overview.ru.md)), а не по ощущению.
- Когда доля станет нулевой, поле можно убрать: старые потребители не пострадают.

## Совместимость схем событий

События хранятся и читаются годами ([08 · Событийная архитектура](../08-event-driven/overview.ru.md)). Реестр схем проверяет изменение до публикации.

```python
# Event schema compatibility check: a registry rejects incompatible changes.
def compatible(old, new):
    """Full compatibility for independent releases: old and new code can read each other's data."""
    old_f, new_f = old["fields"], new["fields"]
    problems = []
    for name, spec in new_f.items():
        if name not in old_f and spec.get("required"):
            problems.append(f"new required field '{name}'")
    for name, spec in old_f.items():
        if name not in new_f:
            problems.append(f"removed field '{name}'")
        elif new_f[name]["type"] != spec["type"]:
            problems.append(f"type of '{name}' changed")
    return problems or ["ok"]

v1 = {"fields": {"id": {"type": "int", "required": True}, "amount": {"type": "int", "required": True}}}
v2 = {"fields": {**v1["fields"], "coupon": {"type": "str", "required": False}}}
v3 = {"fields": {**v1["fields"], "currency": {"type": "str", "required": True}}}
v4 = {"fields": {"id": v1["fields"]["id"]}}
print("v1->v2 add optional  :", compatible(v1, v2))
print("v1->v3 add required  :", compatible(v1, v3))
print("v1->v4 remove field  :", compatible(v1, v4))
```

Вывод:

```text
v1->v2 add optional  : ['ok']
v1->v3 add required  : ["new required field 'currency'"]
v1->v4 remove field  : ["removed field 'amount'"]
```

### Разбор

- Добавление необязательного поля (`coupon`) допустимо: `ok`.
- Новое **обязательное** поле (`currency`) нарушает совместимость: старые данные его не содержат.
- Удаление поля (`amount`) тоже нарушает: потребители старой схемы ожидают его.
- Проверка идёт в сборке поставщика: несовместимое изменение не доходит до публикации.

## Версионирование API

Если несовместимое изменение необходимо, выпускают новую версию: в пути (`/v2/orders`), заголовке или типе содержимого. Версионирование — крайняя мера: каждая версия — это поддержка двух реализаций. Сначала пробуют сделать изменение совместимым.

## Устаревание

Порядок вывода старого: 1) **объявить** устаревшим (документация, заголовок в ответе); 2) **измерить** использование; 3) связаться с потребителями; 4) **убрать** при нулевом использовании или по сроку, объявленному заранее.

## Когда использовать

| Ситуация | Подход |
|---|---|
| нужно добавить данные в ответ | добавить необязательное поле |
| нужно переименовать поле | параллельное поле, миграция, удаление |
| потребители вне вашего контроля | версия API и срок поддержки |
| события в брокере | реестр схем с проверкой совместимости |
| не подходит: удалять поле «потому что никто не использует» без метрик | поломка неизвестного потребителя |

Сравнение подходов:

| Критерий | Новая версия API | Совместимое изменение | Одновременный выпуск всех |
|---|---|---|---|
| независимость выпусков | да | да | нет |
| затраты поддержки | высокие (две версии) | низкие | разовые, но рискованные |
| риск поломки | низкий | низкий | высокий |
| когда уместно | несовместимое изменение | почти всегда | одна команда и один выпуск |

## Попробуйте сами

1. В модели tolerant reader добавьте ещё одно поле `tags` в ответ. Что вернёт терпимый читатель?
2. В модели параллельного поля установите долю версии 1 равной 0. Что покажет вывод?
3. В модели схем измените тип `amount` с `int` на `str`. Что вернёт проверка?

<details><summary>Ответы</summary>

1. То же `Ada`: лишние поля игнорируются.
2. `calls still on v1: 0% -> safe to remove`: старое поле можно убирать.
3. `type of 'amount' changed`: смена типа несовместима.

</details>

## Типичные ошибки новичков

- ❌ Переименовать поле в один шаг.
- ❌ Строгие потребители, падающие на лишних полях.
- ❌ Новая версия API на каждое изменение.
- ❌ Удалять устаревшее без измерения использования.
- ❌ Не проверять совместимость схем событий до публикации.

## Итоги

- Совместимое изменение добавляет; несовместимое удаляет, переименовывает, меняет тип.
- Tolerant reader защищает потребителя от добавлений.
- Переименование: параллельное поле, миграция, удаление по метрикам.
- Реестр схем проверяет совместимость событий до публикации.
- Версия API — крайняя мера; устаревание проводят по процедуре.

**Дальше:** как устроены команды и ответственность за сервисы — в модуле 16 · Организация и владение.

## Связанные материалы

- [Предыдущий модуль: sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md)
- Следующий модуль: 16 · Организация и владение
- [Тестирование: контрактные тесты](../11-testing/overview.ru.md)
- [Событийная архитектура](../08-event-driven/overview.ru.md)
- [Развёртывание](../12-deployment/overview.ru.md)

## Источники

- [Martin Fowler. TolerantReader](https://martinfowler.com/bliki/TolerantReader.html)
- [Confluent. Schema Evolution and Compatibility](https://docs.confluent.io/platform/current/schema-registry/fundamentals/schema-evolution.html)
- [Microsoft. REST API design: versioning](https://learn.microsoft.com/azure/architecture/best-practices/api-design#versioning-a-restful-web-api)
- [Semantic Versioning 2.0.0](https://semver.org/)
