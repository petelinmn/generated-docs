---
title: "Квиз: REST как архитектурный стиль"
lang: ru
track: software-design
kind: module
doc: quiz
slug: 15-rest-architecture
part: 4
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# Квиз: REST как архитектурный стиль

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

Вспомогательные функции для вопросов с кодом (из [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) теории):

```python
def cache_decision(response_headers, age_seconds):
    """What a cache may do with a stored response (simplified from RFC 9111)."""
    directives = {d.strip().split("=")[0]: d.strip().partition("=")[2]
                  for d in response_headers.get("Cache-Control", "").split(",") if d.strip()}
    if "no-store" in directives:
        return "do not store"
    if "no-cache" in directives:
        return "store, but revalidate before every use"
    if "max-age" in directives:
        lifetime = int(directives["max-age"])
        if age_seconds < lifetime:
            return f"fresh: serve from cache ({lifetime - age_seconds} s left)"
        return "stale: revalidate with If-None-Match" if "ETag" in response_headers else "stale: fetch again"
    return "no explicit lifetime: heuristics may apply"

```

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


```

## 1. 🟢 Что из перечисленного является ограничением REST?

- [ ] A) отсутствие состояния на сервере между запросами
- [ ] B) обязательное использование JSON
- [ ] C) единый интерфейс
- [ ] D) кэшируемость ответов

<details><summary>Ответ</summary>

**A, C, D.** Формат данных стилем не задан: JSON, XML и другие — это лишь представления.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое уровень 0 модели Ричардсона?

- A) HTTP используется как транспорт: один адрес, один метод, действие в теле
- B) у каждой сущности свой адрес
- C) используются методы HTTP по смыслу
- D) ответы содержат ссылки

<details><summary>Ответ</summary>

**A.** Это «RPC поверх HTTP»; B — уровень 1, C — уровень 2, D — уровень 3.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой адрес лучше соответствует REST для отмены заказа 42?

- A) `POST /cancelOrder?id=42`
- B) `GET /orders/42/cancel`
- C) `POST /orders/42/cancellation` (или смена состояния заказа)
- D) `POST /api` с `{"action": "cancel"}`

<details><summary>Ответ</summary>

**C.** Действие выражено ресурсом-существительным. A и D — глаголы и RPC, B — `GET` не должен менять состояние.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что вернёт сервер при создании ресурса через `POST /orders`?

- A) `200 OK` без заголовков
- B) `201 Created` и заголовок `Location` с адресом нового ресурса
- C) `204 No Content`
- D) `302 Found`

<details><summary>Ответ</summary>

**B.** `Location` позволяет клиенту сразу найти созданный ресурс.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Какой статус вернуть на `PATCH /orders/5`, если для ресурса разрешены только `GET`, `PUT`, `DELETE`?

- A) `404 Not Found`
- B) `400 Bad Request`
- C) `405 Method Not Allowed` с заголовком `Allow`
- D) `500 Internal Server Error`

<details><summary>Ответ</summary>

**C.** Ресурс существует, но метод не поддерживается; `Allow` перечисляет допустимые.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что выведет код?

```python
print(cache_decision({"Cache-Control": "max-age=30, must-revalidate"}, 45))
print(cache_decision({"Cache-Control": "max-age=30", "ETag": '"x"'}, 45))
```

<details><summary>Ответ</summary>

```text
stale: fetch again
stale: revalidate with If-None-Match
```

Ответ устарел в обоих случаях (возраст 45 > 30), но при наличии `ETag` его можно дёшево проверить условным запросом, а без `ETag` придётся скачивать заново.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой запрос вернёт `304 Not Modified`?

- A) `GET` с заголовком `If-None-Match`, совпадающим с текущим `ETag`
- B) `PUT` без заголовков
- C) `GET` с устаревшим `If-Match`
- D) `POST` с телом

<details><summary>Ответ</summary>

**A.** Условный `GET` с актуальным тегом: тело не передаётся, клиент берёт копию из кэша. Устаревший `If-Match` даёт `412`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Два клиента прочитали документ с одним `ETag`. Первый записал изменение с `If-Match`. Что получит второй с тем же заголовком?

- A) `200 OK`, его изменение перезапишет первое
- B) `412 Precondition Failed`
- C) `304 Not Modified`
- D) `409 Conflict` всегда

<details><summary>Ответ</summary>

**B.** Тег уже изменился: второй писатель узнает, что работал со старой версией, и может перечитать документ. Так предотвращается потерянное обновление.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как правильно начать долгую операцию?

- A) держать соединение открытым до конца
- B) вернуть `202 Accepted` с `Location` на ресурс-операцию и `Retry-After`
- C) вернуть `200` и «пустое» тело, а результат отправить по почте
- D) вернуть `500`, чтобы клиент повторил

<details><summary>Ответ</summary>

**B.** Клиент опрашивает ресурс-операцию, а после завершения получает результат (`303 See Other` или ссылку).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Какое изменение ответа сломает существующих клиентов?

- A) добавление необязательного поля
- B) удаление поля, которое клиенты читают
- C) добавление нового ресурса
- D) добавление нового необязательного заголовка

<details><summary>Ответ</summary>

**B.** Удаление и переименование полей, смена типа несовместимы; добавления обычно совместимы при «терпимых читателях».
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что выведет код?

```python
print(merge_patch({"a": 1, "b": {"c": 2}}, {"b": {"c": None}, "d": [1]}))
```

<details><summary>Ответ</summary>

```text
{'a': 1, 'b': {}, 'd': [1]}
```

`null` удаляет член `c`, но объект `b` остаётся (пустым), массив `d` добавлен целиком. Merge Patch не умеет менять отдельные элементы массива.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос

Ваш публичный API отдаёт JSON, у него десятки внешних клиентов. Нужно заменить поле `price` (число) объектом `{amount, currency}`. Как провести изменение, не сломав клиентов?

<details><summary>Ключевые пункты ответа</summary>

- Сначала совместимый путь: добавить новое поле (например, `money`) рядом со старым `price`, не удаляя его.
- Если нужна новая форма вместо старой, ввести новую версию представления (в адресе или в типе содержимого) и согласование содержимого с `Vary: Accept`.
- Объявить устаревание старой версии заголовками `Deprecation` и `Sunset`, опубликовать документацию и сроки.
- Измерять, кто ещё использует старую версию, и связываться с клиентами до отключения.
- Проверять совместимость автоматически (сравнением схем / контрактными тестами).

</details>
