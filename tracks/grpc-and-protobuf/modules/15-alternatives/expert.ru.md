---
title: "Альтернативы: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, fastavro, msgpack"
status: draft
updated: 2026-12-16
---

# Альтернативы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как эволюционируют

Protobuf и Thrift опираются на номера полей. Avro сопоставляет схему писателя и читателя по именам и использует значения по умолчанию; поэтому в потоках применяют реестр схем.

## Zero-copy

FlatBuffers и Cap'n Proto раскладывают данные так, что поле читается по смещению прямо из буфера. Платой становятся размер из-за выравнивания и менее удобный API.

## Как выбирать

Кто клиенты, нужна ли читаемость, где живут данные (запрос или хранилище), какие языки, что уже используется в команде. Замена формата дорога: данные и клиенты живут долго.

## Справочник

| Задача | Разумный выбор |
|---|---|
| сервис-сервис | gRPC + protobuf |
| публичный веб-API | REST + JSON |
| события в Kafka | Avro или protobuf с реестром схем |
| чтение без разбора | FlatBuffers, Cap'n Proto |
| protobuf и простые HTTP-клиенты | Connect или JSON transcoding |

## Подвохи

### Подвох 1. Выбор по одному бенчмарку

Результат зависит от формы данных и языка.

### Подвох 2. Avro без схемы писателя

Байты нельзя прочитать: имён и номеров там нет.

### Подвох 3. «Бинарный, значит защищённый»

Любой формат читается при наличии схемы, а часто и без неё; нужен TLS.

## Чек-лист code review

- [ ] Выбор обоснован требованиями
- [ ] Учтены все потребители
- [ ] Есть план эволюции схемы
- [ ] Размер и скорость измерены на своих данных
- [ ] Сжатие учтено
- [ ] Инструменты и отладка доступны команде

## Вопросы с собеседований

**1. Чем Avro отличается от protobuf?**

<details><summary>Ответ</summary>

Нет номеров в данных, нужна схема писателя.

</details>

**2. Что такое zero-copy?**

<details><summary>Ответ</summary>

Чтение полей прямо из буфера.

</details>

**3. Что такое MessagePack?**

<details><summary>Ответ</summary>

Бинарный аналог JSON.

</details>

**4. Что такое Thrift?**

<details><summary>Ответ</summary>

Фреймворк RPC и сериализации от Facebook, теперь Apache.

</details>

**5. Что даёт Connect?**

<details><summary>Ответ</summary>

Protobuf-API поверх обычного HTTP и совместимость с gRPC.

</details>

**6. Подвох: всегда ли protobuf самый компактный?**

<details><summary>Ответ</summary>

Нет, Avro без схемы меньше, а сжатие меняет картину.

</details>

**7. Где нужен реестр схем?**

<details><summary>Ответ</summary>

В потоках с Avro или protobuf.

</details>

**8. Когда REST лучше?**

<details><summary>Ответ</summary>

Публичные и браузерные клиенты.

</details>

**9. Что важнее размера?**

<details><summary>Ответ</summary>

Эволюция, инструменты, экосистема.

</details>

**10. Можно ли смешивать?**

<details><summary>Ответ</summary>

Да: gRPC внутри, REST снаружи.

</details>

## Шпаргалка

```text
protobuf: numbers in data; avro: writer schema needed
flatbuffers/capnp: read without parsing
connect: protobuf APIs over plain HTTP, gRPC compatible
measure on your data
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Apache Avro specification](https://avro.apache.org/docs/current/specification/)
- [Apache Thrift](https://thrift.apache.org/docs/)
- [FlatBuffers](https://flatbuffers.dev/)
- [Cap'n Proto](https://capnproto.org/)
- [Connect protocol](https://connectrpc.com/docs/protocol/)
- [MessagePack](https://msgpack.org/)
