---
title: "Упражнения: SSRF"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: SSRF

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Разрешённый хост

**Задача:** разреши только `https` и точные хосты `api.example.com` и `files.example.com`.

**Ожидаемый результат:**

```text
True False False False
```

<details><summary>Подсказка</summary>

`urlsplit(url).hostname` и множество.

</details>

<details><summary>Решение</summary>

```python
from urllib.parse import urlsplit

ALLOWED = {"api.example.com", "files.example.com"}

def allowed(url):
    p = urlsplit(url)
    return p.scheme == "https" and p.hostname in ALLOWED and p.port in (None, 443)

print(allowed("https://api.example.com/v1"), allowed("http://api.example.com/"),
      allowed("https://api.example.com@evil.example/"), allowed("https://api.example.com:8443/"))
```

Порт тоже часть цели: на соседнем порту может быть другая служба.

</details>

## 2. 🟡 Только публичные адреса

**Задача:** напиши `is_public(address)`, которая отклоняет частные, multicast и IPv6 со встроенным IPv4.

**Ожидаемый результат:**

```text
True False False False False False
```

<details><summary>Подсказка</summary>

У объекта IPv6 есть `ipv4_mapped` и `sixtofour`; диапазон NAT64 проверь через `ip_network`.

</details>

<details><summary>Решение</summary>

```python
import ipaddress

NAT64 = ipaddress.ip_network("64:ff9b::/96")

def is_public(address):
    ip = ipaddress.ip_address(address)
    if ip.version == 6 and (ip.ipv4_mapped or ip.sixtofour or ip in NAT64):
        return False
    return ip.is_global and not ip.is_multicast

print(*(is_public(a) for a in ["93.184.216.34", "10.0.0.5", "224.0.0.1", "64:ff9b::7f00:1", "::ffff:8.8.8.8", "100.64.0.1"]))
```

Такие IPv6 отклоняются даже с публичным IPv4 внутри: это проще и безопаснее.

</details>

## 3. 🟡 Все адреса имени

**Задача:** функция получает список адресов, в которые разрешилось имя. Разреши соединение, только если список не пуст и все адреса публичные.

**Ожидаемый результат:**

```text
True False False
```

<details><summary>Подсказка</summary>

`all` от пустого списка равен `True`.

</details>

<details><summary>Решение</summary>

```python
import ipaddress

def may_connect(addresses):
    return bool(addresses) and all(ipaddress.ip_address(a).is_global for a in addresses)

print(may_connect(["93.184.216.34"]), may_connect(["93.184.216.34", "127.0.0.1"]), may_connect([]))
```

Один внутренний адрес в ответе — повод отклонить всё: клиент может выбрать именно его.

</details>

## 4. 🔴 Перенаправления вручную

**Задача:** пройди по перенаправлениям сам (не больше 3), проверяя каждый адрес. Вместо сети — словарь ответов.

**Ожидаемый результат:**

```text
ok
blocked: http://169.254.169.254/
too many redirects
```

<details><summary>Подсказка</summary>

Проверка должна стоять внутри цикла, до «запроса».

</details>

<details><summary>Решение</summary>

```python
from urllib.parse import urlsplit

WEB = {"https://a.example/": "https://b.example/", "https://b.example/": "ok",
       "https://c.example/": "http://169.254.169.254/", "https://d.example/": "https://d.example/"}
ALLOWED = {"a.example", "b.example", "c.example", "d.example"}

def fetch(url, limit=3):
    for _ in range(limit + 1):
        p = urlsplit(url)
        if p.scheme != "https" or p.hostname not in ALLOWED:
            return f"blocked: {url}"
        answer = WEB[url]
        if not answer.startswith("http"):
            return answer
        url = answer
    return "too many redirects"

for start in ["https://a.example/", "https://c.example/", "https://d.example/"]:
    print(fetch(start))
```

В настоящем клиенте выключи автоматические перенаправления и повторяй те же проверки, что и для первого адреса.

</details>
