---
title: "04 · Методы и коды ответа: продвинутая теория"
lang: ru
track: rest
kind: module
doc: advanced
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 04 · Методы и коды ответа: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

## Защита от потерянного обновления

Два менеджера открыли карточку и по очереди сохранили. Второй `PUT` молча стёр правки первого. Это **потерянное обновление** (lost update).

```mermaid
sequenceDiagram
    participant A
    participant S as Server
    participant B
    A->>S: GET -> ETag "v1"
    B->>S: GET -> ETag "v1"
    A->>S: PUT If-Match "v1" -> 200, ETag "v2"
    B->>S: PUT If-Match "v1" -> 412
```

Клиент присылает метку прочитанной версии в `If-Match`; сервер изменяет ресурс, только если метка совпадает, иначе отвечает `412 Precondition Failed`. Чтобы клиенты не забывали об условии, сервер может отвечать `428 Precondition Required` на изменение без него. Сравнение и запись должны быть атомарными, например `UPDATE ... WHERE id = ? AND version = ?`.

## Долгие операции

Пересчёт цен всего каталога не уложится в один ответ:

```text
POST /price-imports          -> 202 Accepted, Location: /price-imports/8
GET  /price-imports/8        -> 200 {"status": "running"}
GET  /price-imports/8        -> 200 {"status": "done", "updated": 120}
```

`202` означает только «принято»: успех ещё не обещан. Итог, включая ошибку, читают из ресурса задания.

## Ограничения Merge Patch

| Чего нельзя | Почему |
|---|---|
| записать значение `null` | `null` означает удаление |
| изменить элемент массива | массив заменяется целиком |
| сделать «увеличить на 1» | передаются значения, а не операции |

## JSON Patch

**JSON Patch** (`application/json-patch+json`) передаёт список операций с путями:

```text
[
  {"op": "test",    "path": "/price", "value": 450},
  {"op": "replace", "path": "/price", "value": 500},
  {"op": "add",     "path": "/tags/-", "value": "new"}
]
```

Операции выполняются по порядку и все вместе: неудачный `test` отменяет весь патч. `add` в конец массива не идемпотентен.

## Что возвращать после изменения

`200` с новым представлением избавляет от повторного чтения и показывает вычисленные сервером поля. `204` экономит трафик. Клиент может выразить пожелание заголовком `Prefer: return=minimal` или `return=representation`, если API это поддерживает.

## Лучшие практики

- Описать, что делает `PUT` с отсутствующими необязательными полями.
- Не позволять менять через `PATCH` поля, которые вычисляет сервер.
- Для изменений, где важна версия, требовать `If-Match`.
- Команды с побочными эффектами оформлять отдельными ресурсами.

## Частые ошибки

- ❌ Принимать `PATCH` с `application/json` без договорённости о смысле → ✅ объявить конкретный тип.
- ❌ Присваивать все поля из тела объекту базы → ✅ явный список изменяемых полей, иначе клиент поменяет и `role`.
- ❌ `201` на повторный `PUT` → ✅ `201` только при создании.

## Связанные материалы

- [Ограничения REST: кэш и ETag](../02-rest-constraints/basics.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/advanced.ru.md)

## Источники

- [RFC 9110: If-Match](https://www.rfc-editor.org/rfc/rfc9110.html#name-if-match)
- [RFC 6902: JSON Patch](https://www.rfc-editor.org/rfc/rfc6902.html)
- [RFC 6585: дополнительные коды](https://www.rfc-editor.org/rfc/rfc6585.html)
