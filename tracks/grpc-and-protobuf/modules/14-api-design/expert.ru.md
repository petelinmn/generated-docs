---
title: "Проектирование API: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Проектирование API: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Идемпотентность создания

Клиент передаёт `request_id`; повтор с тем же значением возвращает прежний результат. Это делает безопасными [повторы](../09-retries-and-resilience/basics.ru.md).

## Почему не offset

Токен по последнему ключу не пропускает и не повторяет строки при вставках и не замедляется на дальних страницах, в отличие от смещения.

## Версионирование

Мажорная версия в пакете; совместимые изменения — внутри версии; ломающие — новый пакет, обе версии работают параллельно.

## Справочник

| Метод | Запрос | Ответ |
|---|---|---|
| `Get` | имя или id | ресурс |
| `List` | `page_size`, `page_token`, фильтр | список, `next_page_token` |
| `Create` | ресурс, `request_id` | ресурс |
| `Update` | ресурс, `update_mask` | ресурс |
| `Delete` | id | пусто или ресурс |

| Готовый тип | Для чего |
|---|---|
| `Timestamp`, `Duration` | время |
| `FieldMask` | какие поля менять |
| `Empty` | нет данных (лучше свой пустой ответ) |

## Подвохи

### Подвох 1. `List` без постраничности

Добавить её позже — ломающее изменение поведения.

### Подвох 2. Ресурс в качестве запроса

Некуда добавить параметры метода.

### Подвох 3. `Update` без маски

Клиент со старой схемой обнуляет новые поля.

## Чек-лист code review

- [ ] Пакет с версией
- [ ] Свои Request и Response
- [ ] Списки постраничные с пределом
- [ ] Обновление с маской
- [ ] Создание идемпотентно
- [ ] Долгая работа — операция
- [ ] Ошибки с понятными кодами

## Пример code review 1: Первый вариант сервиса

Плохо:

```protobuf
service Books {
  rpc GetAll(google.protobuf.Empty) returns (BookList);
  rpc Save(Book) returns (google.protobuf.Empty);
}
```

Замечания ревьюера: нет пакета с версией; `GetAll` без страниц; `Save` смешивает создание и изменение и не даёт добавить параметры; ответ пустой — клиент не узнает присвоенный id.

Лучше:

```protobuf
package library.v1;

service LibraryService {
  rpc ListBooks(ListBooksRequest) returns (ListBooksResponse);
  rpc CreateBook(CreateBookRequest) returns (Book);
  rpc UpdateBook(UpdateBookRequest) returns (Book);
}
```

## Вопросы с собеседований

**1. Зачем свои Request и Response?**

<details><summary>Ответ</summary>

Чтобы расширять без ломки.

</details>

**2. Как устроить пагинацию?**

<details><summary>Ответ</summary>

`page_size`, `page_token`, `next_page_token`.

</details>

**3. Почему токен непрозрачный?**

<details><summary>Ответ</summary>

Сервер волен менять его содержимое.

</details>

**4. Что такое FieldMask?**

<details><summary>Ответ</summary>

Список путей полей для обновления.

</details>

**5. Что такое долгая операция?**

<details><summary>Ответ</summary>

Объект, отслеживающий выполнение.

</details>

**6. Подвох: пустая страница значит конец?**

<details><summary>Ответ</summary>

Нет, конец — пустой `next_page_token`.

</details>

**7. Как сделать создание идемпотентным?**

<details><summary>Ответ</summary>

Идентификатор запроса.

</details>

**8. Где версия API?**

<details><summary>Ответ</summary>

В имени пакета.

</details>

**9. Чем плох `Empty` в ответе?**

<details><summary>Ответ</summary>

Нельзя добавить поля без смены типа.

</details>

**10. Что ограничивает сервер в `List`?**

<details><summary>Ответ</summary>

Максимальный размер страницы.

</details>

## Шпаргалка

```text
package name.v1; XxxRequest/XxxResponse per method
List: page_size, page_token, next_page_token (opaque, capped)
Update: FieldMask; Create: request_id
minutes of work -> long-running operation
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Google API Improvement Proposals](https://google.aip.dev/general)
- [AIP-158: Pagination](https://google.aip.dev/158)
- [AIP-134: Update](https://google.aip.dev/134)
- [AIP-151: Long-running operations](https://google.aip.dev/151)
- [Buf style guide](https://buf.build/docs/best-practices/style-guide/)
