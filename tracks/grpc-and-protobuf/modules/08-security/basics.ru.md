---
title: "Безопасность: базовая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: basics
slug: 08-security
part: 2
tags: [grpc, tls, mtls, authentication, authorization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Метаданные и перехватчики](../07-metadata-and-interceptors/overview.ru.md) · **Время:** ~3 ч

Модуль о шифровании, удостоверении сторон и правах. Вывод скопирован из запуска: .NET SDK 11 с `Grpc.AspNetCore` 2.85 и `Grpc.Tools`, Python с `grpcio` 1.86 и `protobuf` 7.37 (protoc 35.1). Серверы слушают свободный порт на loopback.

## Три слоя в одной программе

Программа создаёт свой удостоверяющий центр, сертификаты сервера и клиента, поднимает сервер с обязательным клиентским сертификатом и проверяет токен.

`Program.cs`:

```csharp
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Greet;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Https;

// a throwaway CA, a server certificate and a client certificate, all in memory
var ca = Certs.CreateCa();
var serverCert = Certs.Issue(ca, "localhost", "1.3.6.1.5.5.7.3.1");   // server authentication
var clientCert = Certs.Issue(ca, "orders-service", "1.3.6.1.5.5.7.3.2"); // client authentication

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, o => o.UseHttps(https =>
{
    https.ServerCertificate = serverCert;
    https.ClientCertificateMode = ClientCertificateMode.RequireCertificate;   // mTLS
    https.ClientCertificateValidation = (cert, _, _) => Certs.IssuedBy(cert, ca);
})));
builder.Services.AddGrpc();
var app = builder.Build();
app.MapGrpcService<GreeterService>();
await app.StartAsync();
var address = app.Urls.First().Replace("127.0.0.1", "localhost");

async Task Call(string label, X509Certificate2? certificate, string? token)
{
    var handler = new SocketsHttpHandler();
    handler.SslOptions.RemoteCertificateValidationCallback =
        (_, cert, _, errors) => (errors & SslPolicyErrors.RemoteCertificateNameMismatch) == 0
                                && Certs.IssuedBy((X509Certificate2)cert!, ca);
    if (certificate is not null)
        handler.SslOptions.ClientCertificates = [certificate];
    using var channel = GrpcChannel.ForAddress(address, new() { HttpHandler = handler });

    var headers = new Metadata();
    if (token is not null) headers.Add("authorization", $"Bearer {token}");
    try
    {
        var reply = await new Greeter.GreeterClient(channel).SayHelloAsync(
            new HelloRequest { Name = "Ann" }, headers, DateTime.UtcNow.AddSeconds(5));
        Console.WriteLine($"{label}: {reply.Message}");
    }
    catch (RpcException e)
    {
        Console.WriteLine($"{label}: {e.StatusCode}");
    }
}

await Call("certificate and token", clientCert, "demo-token");
await Call("no token", clientCert, null);
await Call("no certificate", null, "demo-token");
await app.StopAsync();

class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        // a fixed token only for the demo; real services validate a signed token
        if (context.RequestHeaders.GetValue("authorization") != "Bearer demo-token")
            throw new RpcException(new Status(StatusCode.Unauthenticated, "bad token"));
        var caller = context.GetHttpContext().Connection.ClientCertificate!.Subject;
        return Task.FromResult(new HelloReply { Message = $"Hello, {request.Name} (caller {caller})" });
    }
}

static class Certs
{
    public static X509Certificate2 CreateCa()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var request = new CertificateRequest("CN=demo-ca", key, HashAlgorithmName.SHA256);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
        return Reload(request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(2)));
    }

    public static X509Certificate2 Issue(X509Certificate2 ca, string name, string usage)
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256);
        request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension([new Oid(usage)], false));
        var san = new SubjectAlternativeNameBuilder();
        san.AddDnsName(name);
        request.CertificateExtensions.Add(san.Build());
        var cert = request.Create(ca, DateTimeOffset.UtcNow.AddHours(-1), DateTimeOffset.UtcNow.AddDays(1),
            RandomNumberGenerator.GetBytes(16));
        return Reload(cert.CopyWithPrivateKey(key));
    }

    public static bool IssuedBy(X509Certificate2 cert, X509Certificate2 ca)
    {
        using var chain = new X509Chain();
        chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
        chain.ChainPolicy.CustomTrustStore.Add(ca);
        chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
        return chain.Build(cert);
    }

    // Windows TLS needs the private key in a key container, not an ephemeral one
    private static X509Certificate2 Reload(X509Certificate2 cert) =>
        X509CertificateLoader.LoadPkcs12(cert.Export(X509ContentType.Pfx), null);
}
```

```text
certificate and token: Hello, Ann (caller CN=orders-service)
no token: Unauthenticated
no certificate: Unavailable
```

- Без токена — `Unauthenticated`: соединение установлено, но вызывающий не опознан.
- Без клиентского сертификата — `Unavailable`: TLS-соединение не состоялось, до приложения запрос не дошёл.

Самоподписанный центр и постоянный токен — только для демонстрации.

## Что запомнить

- Канал защищает TLS
- mTLS удостоверяет сервис, токен — пользователя
- Проверку сертификата не отключают
- Права — на каждом объекте
- Секреты вне кода

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC: Authentication](https://grpc.io/docs/guides/auth/)
- [Security considerations in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/security)
- [Authentication and authorization in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/authn-and-authz)
- [Certificate authentication in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/certauth)
