---
title: "Проектирование API"
lang: ru
track: grpc-and-protobuf
kind: module
doc: overview
slug: 14-api-design
part: 3
levels: [1, 2, 3, 4]
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Проектирование API

🌐 **Русский** · [English](overview.en.md)

## Коротко

Хороший gRPC API предсказуем: ресурсы и стандартные методы, **отдельные сообщения запроса и ответа**, постраничная выдача с непрозрачным токеном, частичное обновление через **FieldMask** и долгие операции вместо долгих вызовов.

## Ключевые идеи

- Свой запрос и ответ
- Список всегда постраничный
- Обновление с маской
- Долгое — операция
- Версия в пакете

## Минимальный пример

```python
import base64

import library_pb2 as pb

BOOKS = [pb.Book(id=i, title=f"Book {i}") for i in (1, 2, 4, 7, 9)]
MAX_PAGE = 100


def list_books(request):
    after = int(base64.urlsafe_b64decode(request.page_token) or 0) if request.page_token else 0
    size = min(request.page_size or 2, MAX_PAGE)
    rows = [b for b in BOOKS if b.id > after][: size + 1]          # one extra row shows "there is more"
    token = base64.urlsafe_b64encode(str(rows[size - 1].id).encode()).decode() if len(rows) > size else ""
    return pb.ListBooksResponse(books=rows[:size], next_page_token=token)


token = ""
while True:
    page = list_books(pb.ListBooksRequest(page_size=2, page_token=token))
    print([b.id for b in page.books], repr(page.next_page_token))
    token = page.next_page_token
    if not token:
        break
```

```text
[1, 2] 'Mg=='
[4, 7] 'Nw=='
[9] ''
```

## Когда это нужно

- **Публичный или общий API:** следуйте этим правилам с первого дня.
- **Внутренний прототип:** хотя бы пакет с версией и свои Request/Response.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | постраничная выдача |
| [2. Продвинутая](advanced.ru.md) | FieldMask, имена, долгие операции |
| [3. Экспертная](expert.ru.md) | идемпотентность, токены, версии |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: альтернативы](../15-alternatives/overview.ru.md)
- [Архитектура и system design: проектирование API](../../../system-design/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [PostgreSQL: пагинация по ключу](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
