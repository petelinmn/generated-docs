---
title: "Проектирование API: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Проектирование API: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Частичное обновление

`mask.py`:

```python
from google.protobuf import field_mask_pb2

import library_pb2 as pb

stored = pb.Book(id=1, title="Dune", author="Herbert", year=1965)
request = pb.UpdateBookRequest(book=pb.Book(id=1, title="Dune (revised)"),
                               update_mask=field_mask_pb2.FieldMask(paths=["title"]))

request.update_mask.MergeMessage(request.book, stored, replace_message_field=True, replace_repeated_field=True)
print(stored, end="")

naive = pb.Book(id=1, title="Dune", author="Herbert", year=1965)
naive.CopyFrom(request.book)                      # without a mask the other fields are lost
print("---")
print(naive, end="")
```

```text
id: 1
title: "Dune (revised)"
author: "Herbert"
year: 1965
---
id: 1
title: "Dune (revised)"
```

С маской изменилось только `title`. Замена объекта целиком потеряла автора и год.

## Имена и структура

- пакет с версией: `library.v1`;
- сервис `LibraryService`, методы `GetBook`, `ListBooks`, `CreateBook`, `UpdateBook`, `DeleteBook`;
- у каждого метода свои `XxxRequest` и `XxxResponse`, чтобы добавлять поля без ломки;
- enum с `_UNSPECIFIED = 0`.

## Долгие операции

Если работа длится минуты, метод сразу возвращает операцию (`google.longrunning.Operation`), а клиент опрашивает её или подписывается. Вызов с огромным deadline хрупок: обрыв соединения теряет результат.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Google API Improvement Proposals](https://google.aip.dev/general)
- [AIP-158: Pagination](https://google.aip.dev/158)
- [AIP-134: Update](https://google.aip.dev/134)
- [AIP-151: Long-running operations](https://google.aip.dev/151)
- [Buf style guide](https://buf.build/docs/best-practices/style-guide/)
