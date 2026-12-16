---
title: "Первый сервис: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 03-first-service
part: 1
tags: [grpc, unary, csharp, python, code-generation]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Первый сервис: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Что генерируется

| Для C# | Что это |
|---|---|
| `HelloRequest`, `HelloReply` | классы сообщений |
| `Greeter.GreeterBase` | базовый класс сервера |
| `Greeter.GreeterClient` | клиент |

Метод базового класса, который вы не переопределили, отвечает статусом `Unimplemented`.

## Синхронные и асинхронные вызовы

`SayHelloAsync` возвращает `AsyncUnaryCall<T>`: его можно ждать через `await`, а также получить заголовки ответа, статус и trailers. У клиента есть и блокирующий `SayHello`; в асинхронном коде он занимает поток.

## Потоки Python-сервера

Синхронный `grpc.server` выполняет обработчики в пуле потоков: долгий вызов занимает поток. Для асинхронного кода есть `grpc.aio`.

## Справочник

| Настройка | Где | Смысл |
|---|---|---|
| `AddGrpc(o => ...)` | сервер | лимиты, перехватчики, подробности ошибок |
| `MapGrpcService<T>()` | сервер | подключить сервис |
| `GrpcChannel.ForAddress` | клиент | канал |
| `deadline:` | вызов | крайний срок |
| `csharp_namespace` | `.proto` | пространство имён C# |
| `add_insecure_port` | Python | порт без TLS |

## Подвохи

### Подвох 1. `http://` без HTTP/2

Без TLS нет ALPN, поэтому Kestrel должен быть настроен на `Http2` явно, иначе вызовы не пройдут.

### Подвох 2. Сгенерированный код в репозитории

В .NET он создаётся при сборке в `obj/`; правки руками потеряются.

### Подвох 3. Импорт в `*_pb2_grpc.py`

Генератор пишет `import greet_pb2` — модуль должен быть в `sys.path`, как в `client.py`.

## Чек-лист code review

- [ ] `.proto` — общий источник для клиента и сервера
- [ ] Канал переиспользуется
- [ ] Вызовы асинхронные и с deadline
- [ ] Без TLS только локально
- [ ] Сгенерированные файлы не правятся
- [ ] Версия пакета есть в `package`

## Пример code review 1: Клиент в обработчике запроса

Плохо:

```csharp
app.MapGet("/hello/{name}", (string name) =>
{
    var channel = GrpcChannel.ForAddress("http://greeter:5000");
    var reply = new Greeter.GreeterClient(channel).SayHello(new HelloRequest { Name = name });
    return reply.Message;
});
```

Замечания ревьюера: канал создаётся на каждый запрос и не освобождается; вызов блокирующий; нет deadline и отмены; адрес зашит в код.

Лучше:

```csharp
builder.Services.AddGrpcClient<Greeter.GreeterClient>(o =>
    o.Address = new Uri(builder.Configuration["Greeter:Url"]!));

app.MapGet("/hello/{name}", async (string name, Greeter.GreeterClient client, CancellationToken ct) =>
{
    var reply = await client.SayHelloAsync(new HelloRequest { Name = name },
        deadline: DateTime.UtcNow.AddSeconds(2), cancellationToken: ct);
    return reply.Message;
});
```

Этот фрагмент не запускался; он использует пакет `Grpc.Net.ClientFactory`.

## Вопросы с собеседований

**1. Что задаёт `GrpcServices`?**

<details><summary>Ответ</summary>

Генерировать сервер, клиент, оба или только сообщения.

</details>

**2. Как добавить сервис в ASP.NET Core?**

<details><summary>Ответ</summary>

`AddGrpc` и `MapGrpcService`.

</details>

**3. Что вернёт непереопределённый метод?**

<details><summary>Ответ</summary>

`Unimplemented`.

</details>

**4. Переиспользуют ли канал?**

<details><summary>Ответ</summary>

Да.

</details>

**5. Время жизни сервиса по умолчанию?**

<details><summary>Ответ</summary>

Экземпляр на вызов.

</details>

**6. Что создаёт `grpc_tools.protoc`?**

<details><summary>Ответ</summary>

`*_pb2.py` и `*_pb2_grpc.py`.

</details>

**7. Может ли клиент быть на другом языке?**

<details><summary>Ответ</summary>

Да, при том же контракте.

</details>

**8. Подвох: почему не работает `http://` с HTTP/1.1 и HTTP/2 на одном порту?**

<details><summary>Ответ</summary>

Без TLS нет согласования протокола, нужен отдельный порт с `Http2`.

</details>

**9. Что такое stub?**

<details><summary>Ответ</summary>

Клиентский объект с методами сервиса.

</details>

**10. Где лимиты сообщений?**

<details><summary>Ответ</summary>

В настройках `AddGrpc` и `GrpcChannelOptions`.

</details>

## Шпаргалка

```text
<Protobuf Include="x.proto" GrpcServices="Both|Server|Client|None"/>
server: AddGrpc + MapGrpcService<T>; override methods of XBase
client: reuse GrpcChannel; await XAsync(request, deadline: ...)
python: python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. x.proto
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Tutorial: Create a gRPC client and server in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/tutorials/grpc/grpc-start)
- [gRPC services with C#](https://learn.microsoft.com/en-us/aspnet/core/grpc/basics)
- [gRPC Python basics](https://grpc.io/docs/languages/python/basics/)
- [Call gRPC services with the .NET client](https://learn.microsoft.com/en-us/aspnet/core/grpc/client)
