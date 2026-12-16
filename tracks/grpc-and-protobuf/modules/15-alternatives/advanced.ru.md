---
title: "Альтернативы: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, fastavro, msgpack"
status: draft
updated: 2026-12-16
---

# Альтернативы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сравнение форматов

| Формат | Схема | Особенность | Где силён |
|---|---|---|---|
| JSON | не обязательна | читается человеком | публичные API |
| MessagePack | не обязательна | бинарный JSON | кэш, простой обмен |
| Protocol Buffers | обязательна | номера полей | RPC между сервисами |
| Avro | нужна при чтении | схема рядом с данными или в реестре | конвейеры данных |
| Thrift | обязательна | свои RPC и форматы | существующие системы |
| FlatBuffers, Cap'n Proto | обязательна | доступ без распаковки | игры, низкие задержки |

> ⚠️ Проверить: Thrift, FlatBuffers, Cap'n Proto и Connect здесь не запускались; описания — по документации.

## Connect

Connect использует те же `.proto` и может говорить по протоколам Connect, gRPC и gRPC-Web. Унарный вызов Connect — обычный POST с JSON или protobuf, его можно сделать `curl`. Официальной библиотеки для .NET у проекта нет среди основных.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Apache Avro specification](https://avro.apache.org/docs/current/specification/)
- [Apache Thrift](https://thrift.apache.org/docs/)
- [FlatBuffers](https://flatbuffers.dev/)
- [Cap'n Proto](https://capnproto.org/)
- [Connect protocol](https://connectrpc.com/docs/protocol/)
- [MessagePack](https://msgpack.org/)
