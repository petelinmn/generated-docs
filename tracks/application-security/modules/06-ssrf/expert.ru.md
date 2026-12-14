---
title: "SSRF: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# SSRF: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Между строкой и соединением есть несколько этапов, и каждый может понять адрес по-своему.

```mermaid
flowchart LR
    U[URL string] --> P[URL parser] --> D[DNS] --> IP[IP address] --> C[Connect] --> R[Redirect?] --> P
```

## Справочник

### Диапазоны, которые не должны быть целью

| Диапазон | Что это |
|---|---|
| `127.0.0.0/8`, `::1` | loopback |
| `10/8`, `172.16/12`, `192.168/16`, `fc00::/7` | частные сети |
| `169.254.0.0/16`, `fe80::/10` | link-local, в том числе метаданные |
| `100.64.0.0/10` | CGNAT |
| `0.0.0.0/8`, `::` | «этот хост» |
| `224.0.0.0/4`, `ff00::/8` | multicast |
| `::ffff:0:0/96`, `64:ff9b::/96`, `2002::/16` | IPv6 со встроенным IPv4 |

### Где может появиться URL

Webhooks, загрузка по ссылке, предпросмотр ссылок, импорт RSS и файлов, генерация PDF из HTML, SVG и XML с внешними ссылками, настройки интеграций.

## Подвохи

### Одна цель, разные записи

```csharp
foreach (var u in new[] { "http://2130706433/", "http://127.1/", "https://api.example.com@evil.example/", "http://[::ffff:127.0.0.1]/" })
    Console.WriteLine($"{u} host={new Uri(u).Host} loopback={new Uri(u).IsLoopback}");
```

```text
http://2130706433/ host=127.0.0.1 loopback=True
http://127.1/ host=127.0.0.1 loopback=True
https://api.example.com@evil.example/ host=evil.example loopback=False
http://[::ffff:127.0.0.1]/ host=[::ffff:127.0.0.1] loopback=True
```

Проверка строки на `127.0.0.1` пропустит первые две. `IPAddress.TryParse` тоже принимает такие формы:

```csharp
foreach (var s in new[] { "127.1", "2130706433", "0x7f000001", "017700000001" })
    Console.WriteLine($"{s} -> {IPAddress.Parse(s)}");
```

```text
127.1 -> 127.0.0.1
2130706433 -> 127.0.0.1
0x7f000001 -> 127.0.0.1
017700000001 -> 127.0.0.1
```

### is_global не значит «безопасно»

```python
import ipaddress

for a in ["224.0.0.1", "64:ff9b::7f00:1"]:
    ip = ipaddress.ip_address(a)
    print(a, ip.is_global, ip.is_multicast)
```

```text
224.0.0.1 True True
64:ff9b::7f00:1 True False
```

Multicast и NAT64 с адресом `127.0.0.1` внутри проходят проверку `is_global`. Их нужно отсекать отдельно.

### Прокси меняет картину

Если клиент ходит через прокси, DNS разрешает прокси, и проверка адреса в приложении ничего не видит. Либо отключай прокси, либо фильтруй на нём.

## Компромиссы и альтернативы

- Список разрешённых надёжен, но не подходит, когда адрес задаёт клиент (webhooks).
- Фильтрация IP в приложении гибка, но её легко сделать неполной; исходящий прокси с правилами проще проверять.
- Изоляция загрузчика в отдельной сети защищает и от ошибок разбора.
- Сетевые политики не защищают от запросов к самому себе по loopback.

## Вопросы с собеседований

**1. Что такое SSRF?**

<details><summary>Ответ</summary>

Атакующий заставляет сервер отправить запрос по выбранному им адресу.

</details>

**2. Чем слепой SSRF отличается от обычного?**

<details><summary>Ответ</summary>

Атакующий не видит ответ и судит по побочным эффектам.

</details>

**3. Почему список запрещённых адресов слаб?**

<details><summary>Ответ</summary>

Много записей одного адреса, особые диапазоны, перенаправления и DNS.

</details>

**4. Что такое DNS rebinding?**

<details><summary>Ответ</summary>

Имя при проверке разрешается в публичный адрес, а при соединении — во внутренний.

</details>

**5. Как от него защититься?**

<details><summary>Ответ</summary>

Проверять и использовать один и тот же результат разрешения: соединяться с проверенным IP.

</details>

**6. Чем опасны перенаправления?**

<details><summary>Ответ</summary>

Проверяется первый адрес, а клиент переходит на второй.

</details>

**7. Зачем IMDSv2?**

<details><summary>Ответ</summary>

Требует токен через `PUT` с заголовком, что простой SSRF обычно сделать не может.

</details>

**8. К какой категории OWASP Top 10:2025 относится SSRF?**

<details><summary>Ответ</summary>

A01 Broken Access Control.

</details>

**9. Какие функции приложения проверить в первую очередь?**

<details><summary>Ответ</summary>

Всё, что принимает URL: webhooks, импорт, предпросмотр, генерацию документов.

</details>

**10. Достаточно ли HTTPS?**

<details><summary>Ответ</summary>

Нет: HTTPS защищает канал, но не выбор получателя.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| известные получатели | выбор по имени из списка |
| чужие адреса | только `https`, проверка IP при соединении |
| перенаправления | выключить |
| сеть | исходящий прокси, запрет внутренних диапазонов |
| облако | IMDSv2, минимальные права роли |

## Связанные материалы

- [DNS](../../../networks/modules/04-dns/overview.ru.md)
- [Облачная идентичность и доступ](../../../cloud/modules/02-identity-and-access/overview.ru.md)

## Источники

- [OWASP Top 10:2025, A01](https://owasp.org/Top10/2025/A01_2025-Broken_Access_Control/)
- [IANA: IPv4 Special-Purpose Address Registry](https://www.iana.org/assignments/iana-ipv4-special-registry/iana-ipv4-special-registry.xhtml)
- [IANA: IPv6 Special-Purpose Address Registry](https://www.iana.org/assignments/iana-ipv6-special-registry/iana-ipv6-special-registry.xhtml)
