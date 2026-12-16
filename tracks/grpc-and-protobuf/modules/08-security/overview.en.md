---
title: "Security"
lang: en
track: grpc-and-protobuf
kind: module
doc: overview
slug: 08-security
part: 2
levels: [1, 2, 3, 4]
tags: [grpc, tls, mtls, authentication, authorization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Protecting gRPC means **TLS** for the channel, **mTLS** for mutual checking of services, **tokens** in metadata for the user and **authorization** on every method.

## Key ideas

- TLS protects the channel
- mTLS identifies a service, a token a user
- Certificate checking is not switched off
- Rights for every object
- Secrets outside code

## Minimal example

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

## When you need this

- **Always:** TLS and authorization.
- **mTLS:** between your own services when mutual checking is needed.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | TLS, mTLS and a token in one program |
| [2. Advanced](advanced.en.md) | roles of the means, authorization |
| [3. Expert](expert.en.md) | ALPN, certificate checking, proxies |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: retries and resilience](../09-retries-and-resilience/overview.en.md)
- [Cryptography: TLS and certificates](../../../cryptography/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Identity: tokens](../../../identity/overview.en.md)
- [Infrastructure security](../../../infrastructure-security/overview.en.md)
- [Track glossary](../../glossary.en.md)
