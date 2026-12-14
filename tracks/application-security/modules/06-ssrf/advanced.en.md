---
title: "SSRF: advanced"
lang: en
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

# SSRF: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Redirects

A checked address can answer `302` to an internal one. `HttpClient` follows by default:

```csharp
Console.WriteLine(await new HttpClient().GetStringAsync($"http://localhost:{port}/start"));
var noRedirect = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false });
Console.WriteLine((int)(await noRedirect.GetAsync($"http://localhost:{port}/start")).StatusCode);
```

Here `/start` redirects to `/internal`:

```text
internal data
302
```

## Checking after DNS

The name `public.example` may resolve to an internal address. Checking with a separate DNS query is useless: the name is resolved again on connect and the answer may differ (DNS rebinding). Check the addresses you connect to:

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

A request to `localhost` through such a handler:

```text
blocked address
```

For brevity only loopback is checked here. In production code allow only public addresses.

## What counts as internal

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

`100.64.0.1` (CGNAT) is not `private`, but not `global` either: check "is it public", not "is it private".

## Cloud metadata

The metadata service at `169.254.169.254` gives out information about the machine and temporary credentials of its role. In AWS turn on IMDSv2: reading requires a token obtained by a `PUT` request with a special header, which stops simple SSRF. Turn the old IMDSv1 off. This is an extra layer, not a replacement for the check.

## Best practices

- Do not accept a whole URL if an identifier is enough.
- A separate outbound proxy or a network with no access inwards for fetching foreign addresses.
- Limit response size, time and number of requests.
- Do not forward your authorization headers to a foreign address.
- Sign outgoing webhooks and log the addresses.

## Common mistakes

- ❌ Resolve DNS, check, then hand the name to the client → ✅ check at connect time.
- ❌ Checking the first address of the DNS answer → ✅ all of them.
- ❌ Assuming the internal network can be trusted → ✅ authentication there too.

## Related materials

- [TCP and UDP](../../../networks/modules/03-tcp-and-udp/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [Microsoft: SocketsHttpHandler.ConnectCallback](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.socketshttphandler.connectcallback)
- [Python: ipaddress](https://docs.python.org/3/library/ipaddress.html)
- [AWS: Instance metadata service](https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/configuring-instance-metadata-service.html)
