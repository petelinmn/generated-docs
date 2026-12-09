---
title: "REST как архитектурный стиль: экспертная теория"
lang: ru
track: software-design
kind: module
doc: expert
slug: 15-rest-architecture
part: 3
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# REST как архитектурный стиль: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

- **Семантика методов определена в RFC 9110.** `GET`, `HEAD`, `OPTIONS` безопасны; `PUT` и `DELETE` идемпотентны; `POST` ни то ни другое; `PATCH` (RFC 5789) не обязан быть ни безопасным, ни идемпотентным. Идемпотентность относится к **состоянию сервера**, а не к тому, что ответ одинаков: повторный `DELETE` вернёт `404`, но состояние то же.
- **Валидаторы.** `ETag` — непрозрачная метка версии; `Last-Modified` — время с точностью до секунды. Сильный `ETag` (`"abc"`) означает побайтово одинаковое представление, слабый (`W/"abc"`) — семантически эквивалентное. `If-Match` использует сильное сравнение, `If-None-Match` — слабое.
- **Кэш и ключ.** Кэш ключует ответ по методу и адресу, а заголовки из `Vary` добавляют к ключу значения запроса. `Vary: *` делает ответ некэшируемым для повторного использования.
- **`304 Not Modified`** обязан нести заголовки, обновляющие сохранённый ответ (`ETag`, `Cache-Control`, `Vary` и др.), но не тело.
- **Ответы на `POST`** почти не кэшируются; результат создания возвращают с `Location`, а повтор защищают ключом идемпотентности (см. [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)).
- **Ссылки** выражают заголовком `Link` (RFC 8288) или внутри тела; имена отношений берут из реестра IANA или из своего пространства (URI).

## Справочник

### Методы

| Метод | Безопасный | Идемпотентный | Кэшируемый | Типичное применение |
|---|---|---|---|---|
| `GET` | да | да | да | чтение ресурса |
| `HEAD` | да | да | да | заголовки без тела |
| `OPTIONS` | да | да | нет | возможности ресурса, CORS |
| `PUT` | нет | да | нет | замена ресурса целиком, создание по известному адресу |
| `DELETE` | нет | да | нет | удаление |
| `POST` | нет | нет | почти нет | создание в коллекции, действия |
| `PATCH` | нет | нет (в общем случае) | нет | частичное изменение |

### Статус-коды в REST

| Код | Когда |
|---|---|
| 200 | успех с телом |
| 201 | создано; `Location` указывает на новый ресурс |
| 202 | принято в обработку; результат позже |
| 204 | успех без тела (удаление, `PUT` без ответа) |
| 303 | результат по другому адресу (после долгой операции) |
| 304 | условный `GET`: не изменилось |
| 400 | запрос синтаксически неверен |
| 401 / 403 | не аутентифицирован / нет прав |
| 404 / 410 | не найден / удалён навсегда |
| 405 | метод не поддерживается; обязательный `Allow` |
| 406 / 415 | нет подходящего представления (`Accept`) / неподдерживаемый тип запроса |
| 409 | конфликт с текущим состоянием ресурса |
| 412 | условие (`If-Match`) не выполнено |
| 422 | запрос понятен, но данные не прошли проверку |
| 428 | сервер требует условный запрос |
| 429 | слишком много запросов; `Retry-After` |
| 500 / 503 | внутренняя ошибка / временно недоступен |

### Заголовки

| Заголовок | Назначение |
|---|---|
| `Cache-Control` | `max-age`, `no-cache`, `no-store`, `private`, `public`, `must-revalidate` |
| `ETag`, `Last-Modified` | валидаторы версии |
| `If-None-Match`, `If-Modified-Since` | условный `GET` (304) |
| `If-Match`, `If-Unmodified-Since` | условное изменение (412) |
| `Location`, `Content-Location` | адрес созданного ресурса / адрес представления |
| `Retry-After` | когда повторить (429, 503, 202) |
| `Allow` | допустимые методы (405) |
| `Link` | типизированные ссылки |
| `Vary` | от каких заголовков запроса зависит ответ |
| `Deprecation`, `Sunset` | объявление устаревания и срок отключения |

### Форматы гипермедиа

| Формат | Тип содержимого | Особенности |
|---|---|---|
| HAL | `application/hal+json` | `_links` и `_embedded`, минимальный |
| JSON:API | `application/vnd.api+json` | строгие правила ресурсов, связей, ошибок |
| Siren | `application/vnd.siren+json` | описывает ещё и действия с полями |
| Hydra (JSON-LD) | `application/ld+json` | описание API на основе RDF |

### Частичные обновления: два формата PATCH

**JSON Merge Patch** (RFC 7396, `application/merge-patch+json`) — патч похож на документ: объекты сливаются, `null` удаляет член, всё остальное, включая массивы, заменяется целиком. **JSON Patch** (RFC 6902, `application/json-patch+json`) — список операций `add`, `remove`, `replace`, `move`, `copy`, `test` по JSON Pointer. Упрощённая реализация первого и подмножества второго:

```python
import copy


def merge_patch(target, patch):
    """JSON Merge Patch (RFC 7396): null deletes a member, objects merge, everything else replaces."""
    if not isinstance(patch, dict):
        return patch
    result = copy.deepcopy(target) if isinstance(target, dict) else {}
    for key, value in patch.items():
        if value is None:
            result.pop(key, None)
        else:
            result[key] = merge_patch(result.get(key), value)
    return result


def json_patch(doc, operations):
    """A tiny subset of JSON Patch (RFC 6902): add, remove, replace on objects and arrays."""
    doc = copy.deepcopy(doc)
    for op in operations:
        *parents, last = op["path"].strip("/").split("/")
        node = doc
        for part in parents:
            node = node[int(part)] if isinstance(node, list) else node[part]
        if isinstance(node, list):
            index = len(node) if last == "-" else int(last)
            if op["op"] == "add":
                node.insert(index, op["value"])
            elif op["op"] == "remove":
                node.pop(index)
            elif op["op"] == "replace":
                node[index] = op["value"]
        else:
            if op["op"] in ("add", "replace"):
                node[last] = op["value"]
            elif op["op"] == "remove":
                del node[last]
    return doc


# the example from RFC 7396, section 1
original = {"a": "b", "c": {"d": "e", "f": "g"}}
print(merge_patch(original, {"a": "z", "c": {"f": None}}))
print(merge_patch({"tags": ["x", "y"]}, {"tags": ["z"]}))        # arrays are replaced as a whole
print(json_patch({"tags": ["x"]}, [{"op": "add", "path": "/tags/-", "value": "y"}]))
```

```text
{'a': 'z', 'c': {'d': 'e'}}
{'tags': ['z']}
{'tags': ['x', 'y']}
```

Пример из RFC 7396: `c.f` удалён, `a` заменён, `c.d` сохранён; массив `tags` заменён целиком. У Merge Patch нет способа задать значение `null` и изменить один элемент массива; JSON Patch это умеет, но сложнее.

## Подвохи

### PATCH не обязан быть идемпотентным

```python
patch = [{"op": "add", "path": "/tags/-", "value": "new"}]
doc = {"tags": ["x"]}
once = json_patch(doc, patch)
twice = json_patch(once, patch)
print(once, twice, once == twice)               # PATCH is not required to be idempotent

merged_once = merge_patch(doc, {"title": "t"})
print(merge_patch(merged_once, {"title": "t"}) == merged_once)    # a merge patch of values is
```

```text
{'tags': ['x', 'new']} {'tags': ['x', 'new', 'new']} False
True
```

Операция JSON Patch `add` в конец массива при повторе добавляет второй элемент. Merge Patch значений идемпотентен, но при ретраях по таймауту `PATCH` с JSON Patch опасен: нужен `If-Match` или ключ идемпотентности.

### ETag из нестабильной сериализации

```python
import hashlib
import json

a = {"id": 1, "title": "x"}
b = {"title": "x", "id": 1}                      # the same data, keys in another order


def naive(obj):
    return hashlib.sha256(json.dumps(obj).encode()).hexdigest()[:8]


def canonical(obj):
    return hashlib.sha256(json.dumps(obj, sort_keys=True, separators=(",", ":")).encode()).hexdigest()[:8]


print(naive(a) == naive(b), canonical(a) == canonical(b))
```

```text
False True
```

Одни и те же данные с другим порядком ключей дают разные хэши: клиенты получат лишние `200` вместо `304`, а `If-Match` начнёт случайно давать `412`. Метку считают от канонического представления или от номера версии в БД.

### Vary

```python
def shared_cache(vary):
    """A shared cache that stores GET /orders/1; `vary` says which request headers form the key."""
    store = {}

    def get(url, accept, origin):
        key = (url,) + ((accept,) if vary else ())
        if key not in store:
            store[key] = origin(url, accept)
        return store[key]
    return get


origin = lambda url, accept: "XML" if accept == "application/xml" else "JSON"
for vary in (False, True):
    get = shared_cache(vary)
    first = get("/orders/1", "application/xml", origin)
    second = get("/orders/1", "application/json", origin)
    print(f"Vary: Accept = {vary}:", first, second)
```

```text
Vary: Accept = False: XML XML
Vary: Accept = True: XML JSON
```

Без `Vary: Accept` общий кэш отдаёт всем первое сохранённое представление: клиент, запросивший JSON, получает XML. Это и ошибка корректности, и дыра безопасности (подмена содержимого для других пользователей).

### Прочее

- `404` вместо `403` иногда выбирают, чтобы не раскрывать существование ресурса, но тогда нужно делать это везде одинаково.
- `Location` может быть относительным; клиент разрешает его относительно адреса запроса.
- `If-Match: *` означает «ресурс существует»; `If-None-Match: *` в `PUT` — «создать, только если ресурса нет».
- `Last-Modified` с точностью до секунды не различает две правки в одну секунду: для конкурентности надёжнее `ETag`.
- `204` не должен содержать тело, `304` тоже; `HEAD` возвращает те же заголовки, что `GET`, без тела.
- Версия в адресе (`/v2/`) и согласование по `Accept` одновременно запутывают клиентов; выберите одну схему.

## Компромиссы и альтернативы

- **REST и RPC.** REST хорош для данных и долгоживущих публичных контрактов с кэшированием; RPC и gRPC лучше для внутренних вызовов с жёсткой схемой, стримингом и малой задержкой (см. [обмен в реальном времени и RPC](../../../networks/modules/09-realtime-and-rpc/advanced.ru.md)).
- **REST и GraphQL.** GraphQL экономит запросы при разнородных выборках, но теряет кэширование по адресам и усложняет контроль нагрузки.
- **Полный HATEOAS и «уровень 2».** Гипермедиа окупается при независимой эволюции многих клиентов и сложных состояниях; для двух собственных фронтендов чаще хватает уровня 2 и хорошей документации (OpenAPI).
- **Версия в адресе или в типе содержимого.** Адрес проще для людей и инструментов, тип содержимого точнее по модели, но сложнее в отладке.
- **Синхронный ответ или `202`.** Асинхронность усложняет клиентов; выбирайте её, когда операция реально долгая или зависит от внешних систем.

## Вопросы с собеседований

**1. Назовите ограничения REST.**

<details><summary>Ответ</summary>

Клиент-сервер, отсутствие состояния, кэширование, единый интерфейс, слоистая система и необязательный код по требованию. Единый интерфейс включает идентификацию ресурсов, работу через представления, самоописательные сообщения и гипермедиа (HATEOAS).

</details>

**2. Что означает «stateless» в REST?**

<details><summary>Ответ</summary>

Сервер не хранит состояние клиентской сессии между запросами: каждый запрос содержит всё нужное для обработки (например, токен). Состояние ресурсов, конечно, хранится, но состояние диалога — нет. Это позволяет любому экземпляру обслужить любой запрос.

</details>

**3. Что такое модель зрелости Ричардсона?**

<details><summary>Ответ</summary>

Шкала из четырёх уровней: 0 — HTTP как транспорт, 1 — ресурсы, 2 — методы и статус-коды, 3 — гипермедиа. Она описывает, насколько API использует возможности HTTP, но сама ничего не предписывает.

</details>

**4. Что такое HATEOAS и зачем он нужен?**

<details><summary>Ответ</summary>

Ответ содержит ссылки на допустимые действия, и клиент идёт по ним, а не по заранее известным адресам. Это снижает связанность клиента и сервера (сервер меняет адреса и правила переходов) и переносит логику «что можно сделать сейчас» на сервер.

</details>

**5. Чем `PUT` отличается от `PATCH` и `POST`?**

<details><summary>Ответ</summary>

`PUT` заменяет ресурс целиком и идемпотентен. `PATCH` применяет частичное изменение и в общем случае не идемпотентен. `POST` создаёт в коллекции или запускает действие, не идемпотентен.

</details>

**6. Как работают `ETag` и `If-None-Match`?**

<details><summary>Ответ</summary>

Сервер отдаёт `ETag`, клиент сохраняет его и при повторном `GET` отправляет в `If-None-Match`. Если версия не изменилась, сервер отвечает `304` без тела, и клиент использует копию из кэша.

</details>

**7. Как предотвратить «потерянное обновление» в REST?**

<details><summary>Ответ</summary>

Оптимистичная конкурентность: клиент передаёт `If-Match` с `ETag`, прочитанным ранее; если версия изменилась, сервер отвечает `412 Precondition Failed`, а сервер может требовать заголовок, отвечая `428`.

</details>

**8. Чем `no-cache` отличается от `no-store`?**

<details><summary>Ответ</summary>

`no-cache` разрешает хранить ответ, но требует проверки на сервере перед каждым использованием. `no-store` запрещает хранить ответ вообще.

</details>

**9. Как выразить долгую операцию?**

<details><summary>Ответ</summary>

`POST` возвращает `202 Accepted` с `Location` на ресурс-операцию и `Retry-After`. Клиент опрашивает ресурс, а по завершении получает `303 See Other` на результат или ссылку на него в теле. Операцию можно отменить через `DELETE`.

</details>

**10. Как менять API, не ломая клиентов?**

<details><summary>Ответ</summary>

Вносить только совместимые изменения (новые необязательные поля и ресурсы), требовать от клиентов терпимого чтения, а при несовместимых изменениях выпускать новую версию (в адресе или в типе содержимого) и заранее объявлять устаревание заголовками `Deprecation` и `Sunset`.

</details>

**11. (С подвохом) `DELETE` вернул `204`, а при повторе `404`. Нарушена идемпотентность?**

<details><summary>Ответ</summary>

Нет. Идемпотентность относится к состоянию сервера: после первого и после второго вызова ресурса нет. Ответы могут отличаться.

</details>

**12. (С подвохом) Ответ зависит от `Accept`, но `Vary` не указан. Что произойдёт?**

<details><summary>Ответ</summary>

Общий кэш сохранит первое представление и отдаст его всем клиентам независимо от `Accept`. Нужен `Vary: Accept`, чтобы кэш различал представления.

</details>

**13. (С подвохом) JSON Merge Patch `{"tags": ["z"]}` применили к `{"tags": ["x", "y"]}`. Что получится?**

<details><summary>Ответ</summary>

`{"tags": ["z"]}`: массивы заменяются целиком, а не сливаются поэлементно.

</details>

**14. Когда HATEOAS не стоит усилий?**

<details><summary>Ответ</summary>

Когда у API мало клиентов под вашим контролем, состояния простые, а клиенты и так выпускаются вместе с сервером. Тогда достаточно уровня 2 и документации (например, OpenAPI).

</details>

## Шпаргалка

- Ограничения: клиент-сервер, stateless, кэш, единый интерфейс, слои (+ код по требованию).
- Ричардсон: 0 одна точка, 1 ресурсы, 2 методы и статусы, 3 гипермедиа.
- `GET` безопасен; `PUT` и `DELETE` идемпотентны; `POST` и обычно `PATCH` нет.
- Кэш: `max-age`, `no-cache` (проверять), `no-store` (не хранить), `Vary`, `ETag` + `If-None-Match` → 304.
- Конкурентность: `If-Match` → 412; требование условного запроса → 428.
- Долгая операция: 202 + `Location` + `Retry-After`, затем 303 на результат.
- Эволюция: совместимые изменения, согласование содержимого, `Deprecation` и `Sunset`.

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
- [HTTP](../../../networks/modules/05-http/overview.ru.md), [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 5789: PATCH Method for HTTP](https://www.rfc-editor.org/rfc/rfc5789)
- [RFC 7396: JSON Merge Patch](https://www.rfc-editor.org/rfc/rfc7396)
- [RFC 6902: JSON Patch](https://www.rfc-editor.org/rfc/rfc6902)
- [RFC 8288: Web Linking](https://www.rfc-editor.org/rfc/rfc8288)
- [RFC 6585: Additional HTTP Status Codes](https://www.rfc-editor.org/rfc/rfc6585)
