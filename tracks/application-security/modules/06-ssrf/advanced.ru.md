---
title: "SSRF: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# SSRF: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Перенаправления

Проверенный адрес может ответить `302` на внутренний. `HttpClient` по умолчанию переходит сам:

```csharp
Console.WriteLine(await new HttpClient().GetStringAsync($"http://localhost:{port}/start"));
var noRedirect = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false });
Console.WriteLine((int)(await noRedirect.GetAsync($"http://localhost:{port}/start")).StatusCode);
```

Здесь `/start` перенаправляет на `/internal`:

```text
internal data
302
```

## Проверка после DNS

Имя `public.example` может разрешаться во внутренний адрес. Проверять отдельным запросом DNS бесполезно: при соединении имя разрешат заново и ответ может быть другим (DNS rebinding). Проверяй те адреса, с которыми соединяешься:

```csharp
var guarded = new SocketsHttpHandler
{
    AllowAutoRedirect = false, UseProxy = false,
    ConnectCallback = async (context, token) =>
    {
        var addresses = await Dns.GetHostAddressesAsync(context.DnsEndPoint.Host, token);
        if (addresses.Any(IPAddress.IsLoopback)) throw new HttpRequestException("blocked address");
        var socket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        await socket.ConnectAsync(addresses, context.DnsEndPoint.Port, token);
        return new NetworkStream(socket, ownsSocket: true);
    }
};
```

Запрос к `localhost` через такой обработчик:

```text
blocked address
```

Здесь для краткости проверяется только loopback. В рабочем коде разрешай лишь публичные адреса.

## Что считать внутренним

```python
import ipaddress

for a in ["127.0.0.1", "10.0.0.5", "169.254.169.254", "100.64.0.1", "::1", "::ffff:127.0.0.1", "fd00:ec2::254"]:
    ip = ipaddress.ip_address(a)
    print(a, ip.is_global, ip.is_private)
```

```text
127.0.0.1 False True
10.0.0.5 False True
169.254.169.254 False True
100.64.0.1 False False
::1 False True
::ffff:127.0.0.1 False True
fd00:ec2::254 False True
```

`100.64.0.1` (CGNAT) не `private`, но и не `global`: проверяй «является ли публичным», а не «является ли частным».

## Метаданные облака

Служба метаданных по адресу `169.254.169.254` выдаёт сведения о машине и временные учётные данные её роли. В AWS включай IMDSv2: перед чтением нужен токен, полученный запросом `PUT` с особым заголовком, что отсекает простой SSRF. Старый IMDSv1 отключай. Это дополнительный слой, а не замена проверке.

## Лучшие практики

- Не принимай целый URL, если достаточно идентификатора.
- Отдельный исходящий прокси или сеть без доступа внутрь для загрузки чужих адресов.
- Ограничивай размер ответа, время и число запросов.
- Не пересылай на чужой адрес свои заголовки авторизации.
- Подписывай исходящие webhooks и пиши адреса в лог.

## Частые ошибки

- ❌ Разрешить DNS, проверить, а потом отдать имя клиенту → ✅ проверка при соединении.
- ❌ Проверить первый адрес из ответа DNS → ✅ все.
- ❌ Считать, что внутренней сети можно доверять → ✅ аутентификация и там.

## Связанные материалы

- [TCP и UDP](../../../networks/modules/03-tcp-and-udp/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [Microsoft: SocketsHttpHandler.ConnectCallback](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.socketshttphandler.connectcallback)
- [Python: ipaddress](https://docs.python.org/3/library/ipaddress.html)
- [AWS: Instance metadata service](https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/configuring-instance-metadata-service.html)
