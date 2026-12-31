---
title: "04 · Методы и коды ответа: экспертная теория"
lang: ru
track: rest
kind: module
doc: expert
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 04 · Методы и коды ответа: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

## Под капотом

Merge Patch по RFC 7396 — рекурсивный алгоритм:

```python
def merge_patch(target, patch):
    if not isinstance(patch, dict):
        return patch
    result = dict(target) if isinstance(target, dict) else {}
    for name, value in patch.items():
        if value is None:
            result.pop(name, None)
        else:
            result[name] = merge_patch(result.get(name), value)
    return result
```

Вложенные объекты объединяются, всё остальное заменяется. Патч, не являющийся объектом, заменяет ресурс целиком. Учебный сервер объединяет только верхний уровень.

## Справочник

| Метод | Тело запроса | Успех | Повтор |
|---|---|---|---|
| `GET` | нет смысла | `200`, `304` | безопасен |
| `POST` | данные | `201`, `200`, `202`, `303` | опасен без ключа |
| `PUT` | полное представление | `200`, `201`, `204` | безопасен |
| `PATCH` | описание изменений | `200`, `204` | зависит от патча |
| `DELETE` | нет смысла | `204`, `200`, `202` | безопасен |

| Операция JSON Patch | Действие |
|---|---|
| `add` | вставить или задать значение |
| `remove` | удалить |
| `replace` | заменить существующее |
| `move`, `copy` | переместить, скопировать из `from` |
| `test` | проверить равенство |

## Подвохи

### null внутри массива и объекта

В Merge Patch `{"tags": [null]}` не удаляет ничего: массив заменяет прежний как есть. А `{"meta": {"a": null}}` удаляет ключ `a` внутри `meta`.

### Отсутствие и null в модели языка

После разбора в объект с необязательными полями «поле не прислали» и «прислали null» часто неразличимы. Для `PATCH` разбирают сам JSON или тип, хранящий факт присутствия.

### Проверка только присланного

```bash
curl -X PUT http://127.0.0.1:8765/products/2 -H 'Content-Type: application/json' -d '{"name": "Assam", "price": -5, "color": "red"}' -w ' [%{http_code}]'
```

```text
{"name": "Assam", "price": -5, "color": "red"} [201]
```

Наличие полей проверено, значения — нет. Ответ `201` получил товар с отрицательной ценой.

## Чек-лист code review

- [ ] `PUT` не оставляет молча старые значения и не стирает серверные поля.
- [ ] `PATCH` объявляет формат и отклоняет другие.
- [ ] Изменения проверяются на итоговом объекте до записи.
- [ ] Список изменяемых клиентом полей задан явно.
- [ ] Конкурентные изменения защищены версией.
- [ ] `202` сопровождается адресом статуса.

## Компромиссы и альтернативы

`PUT` прост и предсказуем, но передаёт всё и легко затирает чужое без `If-Match`. Merge Patch удобен клиентам и не выражает операции с массивами. JSON Patch выразителен, но клиенту и серверу труднее. Отдельные подресурсы-команды многословны, зато имеют свои права, проверки и журнал.

## Вопросы с собеседований

**1. Чем PUT отличается от PATCH?**

<details><summary>Ответ</summary>

`PUT` передаёт новое состояние целиком и идемпотентен. `PATCH` передаёт описание изменений и идемпотентность не гарантирует.

</details>

**2. Может ли PUT создавать?**

<details><summary>Ответ</summary>

Да, если адрес выбирает клиент; тогда ответ `201`.

</details>

**3. Как удалить поле в Merge Patch?**

<details><summary>Ответ</summary>

Передать `null`.

</details>

**4. Что вернуть на PATCH с неизвестным типом?**

<details><summary>Ответ</summary>

`415` с `Accept-Patch`.

</details>

**5. 400, 409 или 422?**

<details><summary>Ответ</summary>

`400` — запрос не разобран или неправильно построен, `422` — разобран, но значения недопустимы, `409` — конфликт с текущим состоянием.

</details>

**6. Как избежать потерянного обновления?**

<details><summary>Ответ</summary>

`ETag` и `If-Match` с атомарной проверкой версии.

</details>

**7. Что значит 202?**

<details><summary>Ответ</summary>

Запрос принят, но не выполнен; результат узнают позже.

</details>

**8. Вопрос с подвохом: идемпотентен ли PATCH «price = 500»?**

<details><summary>Ответ</summary>

Этот патч по эффекту идемпотентен, но метод такой гарантии не даёт, и посредник не вправе повторять его сам.

</details>

**9. Чем опасно присваивание всех полей из тела?**

<details><summary>Ответ</summary>

Клиент изменит поля, которые не должен: роль, владельца, цену в заказе. Это массовое присваивание (mass assignment).

</details>

**10. Зачем 428?**

<details><summary>Ответ</summary>

Чтобы потребовать условный запрос там, где изменение вслепую опасно.

</details>

## Шпаргалка

```text
create, server picks the address   POST /products        -> 201 + Location
create or replace, client picks    PUT  /products/2      -> 201 / 200
change a part                      PATCH /products/2     -> 200
remove                             DELETE /products/2    -> 204
long operation                     POST /price-imports   -> 202 + Location
stale version                      If-Match              -> 412
```

## Связанные материалы

- [Ограничения REST: условные запросы](../02-rest-constraints/expert.ru.md)

## Источники

- [RFC 7396: JSON Merge Patch](https://www.rfc-editor.org/rfc/rfc7396.html)
- [RFC 9110: коды статуса](https://www.rfc-editor.org/rfc/rfc9110.html#name-status-codes)
