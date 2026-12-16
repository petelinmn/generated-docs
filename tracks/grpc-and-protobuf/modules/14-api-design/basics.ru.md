---
title: "Проектирование API: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Проектирование API: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Эволюция схемы](../06-schema-evolution/overview.ru.md), [Ошибки и дедлайны](../05-errors-and-deadlines/overview.ru.md) · **Время:** ~3 ч

Модуль о приёмах, описанных в Google API Improvement Proposals (AIP). Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Постраничная выдача

`library.proto`:

```protobuf
syntax = "proto3";
package library.v1;

import "google/protobuf/field_mask.proto";

message Book {
  int64 id = 1;
  string title = 2;
  string author = 3;
  uint32 year = 4;
}

message ListBooksRequest {
  uint32 page_size = 1;
  string page_token = 2;        // opaque for the client
}

message ListBooksResponse {
  repeated Book books = 1;
  string next_page_token = 2;   // empty on the last page
}

message UpdateBookRequest {
  Book book = 1;
  google.protobuf.FieldMask update_mask = 2;
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. library.proto
```

`paging.py`:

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

Токен непрозрачен для клиента, последняя страница отдаёт пустой токен, а сервер ограничивает размер страницы сам.

## Что запомнить

- Свой запрос и ответ
- Список всегда постраничный
- Обновление с маской
- Долгое — операция
- Версия в пакете

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Google API Improvement Proposals](https://google.aip.dev/general)
- [AIP-158: Pagination](https://google.aip.dev/158)
- [AIP-134: Update](https://google.aip.dev/134)
- [AIP-151: Long-running operations](https://google.aip.dev/151)
- [Buf style guide](https://buf.build/docs/best-practices/style-guide/)
