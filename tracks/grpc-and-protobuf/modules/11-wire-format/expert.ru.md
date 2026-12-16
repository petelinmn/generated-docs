---
title: "Формат на проводе: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Формат на проводе: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Типы на проводе

| Тип | Значение | Для чего |
|---|---|---|
| 0 | varint | `int32`, `int64`, `uint32`, `sint*`, `bool`, `enum` |
| 1 | 8 байт | `fixed64`, `sfixed64`, `double` |
| 2 | длина + байты | `string`, `bytes`, сообщения, packed-списки |
| 5 | 4 байта | `fixed32`, `sfixed32`, `float` |

Типы 3 и 4 — устаревшие группы.

## Что из этого следует

- Вложенное сообщение неотличимо на проводе от строки или байтов: тип решает схема.
- Если скалярное поле встретилось дважды, берётся последнее значение; сообщения сливаются.
- Повторяющиеся числа в proto3 упакованы (packed) в одну запись.

## HPACK

Заголовки HTTP/2 сжимаются: повторяющиеся пути и метаданные во втором вызове занимают намного меньше. Поэтому содержимое `HEADERS` нельзя прочитать без состояния соединения — пример показывает только типы кадров.

## Справочник

| Число | Выгодный тип |
|---|---|
| малое неотрицательное | `int32`, `uint32` |
| часто отрицательное | `sint32`, `sint64` |
| большое случайное (хеш, id) | `fixed32`, `fixed64` |

| Префикс gRPC | Размер |
|---|---|
| флаг сжатия | 1 байт |
| длина сообщения (big-endian) | 4 байта |

## Подвохи

### Подвох 1. Отрицательные числа в `int32`

Занимают 11 байт с тегом; берите `sint32`.

### Подвох 2. Разбор чужой схемой «успешен»

Типы 2 взаимозаменяемы: байты можно принять за вложенное сообщение.

### Подвох 3. Один `DATA` — одно сообщение

Это не гарантировано: большое сообщение режется на несколько кадров, а в одном кадре может быть несколько.

## Чек-лист code review

- [ ] Типы чисел выбраны по диапазону
- [ ] Частые поля имеют номера 1–15
- [ ] Списки чисел упакованы
- [ ] Никто не полагается на порядок полей
- [ ] Отладочные прокси не остаются в продакшене
- [ ] Секреты не попадают в дампы трафика

## Вопросы с собеседований

**1. Что такое varint?**

<details><summary>Ответ</summary>

Переменная длина числа: 7 бит на байт.

</details>

**2. Как устроен тег?**

<details><summary>Ответ</summary>

Номер поля и тип на проводе.

</details>

**3. Зачем ZigZag?**

<details><summary>Ответ</summary>

Чтобы малые отрицательные были короткими.

</details>

**4. Сколько байт у префикса сообщения gRPC?**

<details><summary>Ответ</summary>

Пять.

</details>

**5. Подвох: видно ли имя поля в байтах?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Чем строка отличается от вложенного сообщения на проводе?**

<details><summary>Ответ</summary>

Ничем по типу.

</details>

**7. Что такое packed?**

<details><summary>Ответ</summary>

Все элементы списка в одной записи.

</details>

**8. Где `grpc-status`?**

<details><summary>Ответ</summary>

В завершающем `HEADERS`.

</details>

**9. Что такое HPACK?**

<details><summary>Ответ</summary>

Сжатие заголовков HTTP/2.

</details>

**10. Что такое stream в HTTP/2?**

<details><summary>Ответ</summary>

Независимая последовательность кадров внутри соединения.

</details>

## Шпаргалка

```text
tag = field << 3 | wire_type; varint = 7 bits per byte
negative int32 is 10 bytes; sint32 uses zigzag
gRPC message = 1 flag byte + 4 length bytes + protobuf
call = HEADERS, DATA..., HEADERS (trailers)
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC over HTTP/2](https://github.com/grpc/grpc/blob/master/doc/PROTOCOL-HTTP2.md)
- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113.html)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541.html)
