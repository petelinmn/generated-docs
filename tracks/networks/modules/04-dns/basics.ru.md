---
title: "DNS: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 04-dns
part: 1
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# DNS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

[Модуль 02](../02-ip-and-routing/basics.ru.md) и [модуль 03](../03-tcp-and-udp/basics.ru.md) работали с IP-адресами и портами, но люди и конфигурации оперируют именами. DNS переводит имена в адреса. К концу модуля читатель умеет:

- описать иерархию имён и роли корневых, TLD и авторитетных серверов;
- различать рекурсивный резолвер и авторитетный сервер;
- читать типы записей и объяснять роль TTL;
- планировать смену адреса с учётом кэширования.

## Модель: телефонный справочник с несколькими уровнями

**DNS** (domain name system) — распределённая база «имя → данные». Аналогия — справочник, в котором нет единой книги: корневая книга отсылает к книгам доменов верхнего уровня (`test`, `com`), те — к книгам конкретных доменов, а в последней лежат сами записи. Имя читается справа налево: `www.example.test.`. Клиент спрашивает **рекурсивный резолвер** (провайдера, организации или публичный); тот обходит иерархию, получает ответ у **авторитетного сервера** владельца домена и возвращает итог. Ответ резолвер **кэширует** на срок **TTL** (time to live), указанный в записи. Тип записи определяет данные: `A` — адрес IPv4, `AAAA` — IPv6, `CNAME` — псевдоним, `MX` — почтовый сервер, `TXT` — текст.

```mermaid
sequenceDiagram
  participant C as Клиент
  participant R as Резолвер (кэш)
  participant A as Авторитетный сервер
  C->>R: shop.test?
  alt в кэше есть и TTL не истёк
    R-->>C: 10.0.0.1 (из кэша)
  else нет в кэше
    R->>A: shop.test?
    A-->>R: 10.0.0.1, TTL 60
    R-->>C: 10.0.0.1
  end
```

## Зачем это нужно

Люди помнят имена, сети работают с адресами. DNS связывает их и позволяет менять адрес сервера, не меняя имя. Когда сайт «не открывается» из-за неверного адреса, виноват часто DNS.

## Иерархия имён

Имя состоит из меток через точку и читается справа налево: `www.example.test.` Точка в конце — корень. Дальше идёт домен верхнего уровня (`test`), домен второго уровня (`example`) и узел (`www`). За каждый уровень отвечают свои серверы:

- **корневые серверы** знают, кто отвечает за домены верхнего уровня;
- **серверы TLD** знают, кто отвечает за конкретный домен;
- **авторитетные серверы** владельца домена хранят сами записи.

Клиент почти никогда не обходит иерархию сам. Он спрашивает **рекурсивный резолвер** (у провайдера, в организации или публичный), а тот ходит по серверам и возвращает итог.

## Как проходит разрешение имени

Упрощённая модель иерархии: каждый сервер либо отвечает, либо отсылает резолвер на нижестоящий:

```python
# Toy DNS hierarchy: each server either answers or refers the resolver to a lower level.
SERVERS = {
    "root":        {"test.": ("referral", "tld-test")},
    "tld-test":    {"example.test.": ("referral", "ns-example")},
    "ns-example":  {"www.example.test.": ("answer", "203.0.113.7"),
                    "mail.example.test.": ("answer", "203.0.113.9")},
}

def iterative_resolve(name, start="root"):
    name = name if name.endswith(".") else name + "."
    server, trace = start, []
    while True:
        table = SERVERS[server]
        if name in table:
            kind, value = table[name]
        else:
            match = [z for z in table if name.endswith("." + z) or name == z]
            if not match:
                trace.append(f"{server}: NXDOMAIN")
                return None, trace
            kind, value = table[max(match, key=len)]
        if kind == "answer":
            trace.append(f"{server}: {value}")
            return value, trace
        trace.append(f"{server}: refer to {value}")
        server = value

ip, trace = iterative_resolve("www.example.test")
print(ip)
for step in trace:
    print(step)
print(iterative_resolve("ghost.example.test")[1][-1])
```

```text
203.0.113.7
root: refer to tld-test
tld-test: refer to ns-example
ns-example: 203.0.113.7
ns-example: NXDOMAIN
```

Адрес `203.0.113.7` взят из диапазона для документации. Имя, которого нет в зоне, даёт ответ **NXDOMAIN** («такого имени не существует»).

## Типы записей

| Тип | Что хранит |
|---|---|
| `A` | IPv4-адрес |
| `AAAA` | IPv6-адрес |
| `CNAME` | псевдоним: имя указывает на другое имя |
| `MX` | почтовый сервер домена |
| `NS` | серверы, отвечающие за зону |
| `TXT` | произвольный текст (проверки владения, SPF) |
| `PTR` | обратный поиск: имя по адресу |

## Системный резолвер

Программы обычно не формируют DNS-запросы сами, а вызывают `getaddrinfo`, который учитывает файл `hosts`, настройки резолвера и кеш системы:

```python
import socket

print(socket.getaddrinfo("localhost", 80, socket.AF_INET, socket.SOCK_STREAM)[0][4])
print(socket.gethostbyname("localhost"))
try:
    socket.getaddrinfo("name.invalid", 80)
except socket.gaierror as e:
    print(type(e).__name__)
```

```text
('127.0.0.1', 80)
127.0.0.1
gaierror
```

Домен `.invalid` зарезервирован и никогда не существует, поэтому ошибка гарантирована. Ошибка разрешения имени в Python — `socket.gaierror`.

## Сообщение DNS

Запрос и ответ имеют один формат: заголовок из 12 байт, затем секции вопроса, ответа, полномочных серверов и дополнительная. Имя кодируется метками: перед каждой стоит её длина, в конце — нулевой байт.

```python
import struct

def encode_name(name):
    out = b""
    for label in name.rstrip(".").split("."):
        out += bytes([len(label)]) + label.encode()
    return out + b"\x00"

def build_query(name, qtype=1, ident=0x1234):
    header = struct.pack("!HHHHHH", ident, 0x0100, 1, 0, 0, 0)     # RD (recursion desired) flag set
    return header + encode_name(name) + struct.pack("!HH", qtype, 1)

q = build_query("example.test")
print(len(q), q.hex())
```

```text
30 123401000001000000000000076578616d706c6504746573740000010001
```

Заголовок: идентификатор `1234`, флаги `0100` (бит «желательна рекурсия»), по одному вопросу и ноль записей в остальных секциях. Затем идёт имя `7example4test0`, тип `0001` (A) и класс `0001` (IN, интернет).

## Кеш и TTL

В каждой записи есть **TTL** (time to live) — сколько секунд ответ можно хранить. Пока TTL не истёк, резолвер отвечает из кеша, не обращаясь к авторитетным серверам:

```python
class Resolver:
    """Caching resolver with a fake clock: answers are reused until their TTL expires."""
    def __init__(self, upstream):
        self.upstream, self.cache, self.now, self.upstream_calls = upstream, {}, 0, 0

    def resolve(self, name):
        hit = self.cache.get(name)
        if hit and hit[1] > self.now:
            return hit[0]
        ip, ttl = self.upstream[name]
        self.upstream_calls += 1
        self.cache[name] = (ip, self.now + ttl)
        return ip

r = Resolver({"www.example.test": ("203.0.113.7", 300)})
for t in (0, 100, 299, 300, 301):
    r.now = t
    r.resolve("www.example.test")
    print(t, r.upstream_calls)
```

```text
0 1
100 1
299 1
300 2
301 2
```

С момента 0 до 299 с резолвер обращался к авторитетному серверу один раз; на 300-й секунде TTL истёк, и запрос ушёл снова. Поэтому после смены адреса часть клиентов ещё до TTL секунд видит старый.

## Ошибки новичка

- ❌ Менять запись и ждать мгновенного эффекта → ✅ учитывать TTL: заранее уменьшить его, затем менять.
- ❌ Путать «имя не существует» (NXDOMAIN) и «сервер не ответил» → ✅ это разные ситуации с разными причинами.
- ❌ Думать, что `ping` и DNS — одно и то же → ✅ `ping` использует DNS только для получения адреса.

## Подготовка к сценарию

Нужен Python 3.12 или новее; библиотеки не требуются. Запуск: `python app.py`. Классы `Authoritative` и `Resolver` — модель; настоящие запросы можно сделать командами `nslookup` и `dig`.

## Сценарий: смена адреса сервера и TTL

Магазин `shop.test` переезжает на новый сервер, и запись меняет адрес с `10.0.0.1` на `10.0.0.2`. Кэширующий резолвер хранит ответ столько секунд, сколько указано в TTL записи; клиент за кэшем спрашивает адрес каждую секунду. Модель работает на условных часах (секунды), без сети. Измеряется, через сколько секунд после смены клиент увидит новый адрес и сколько запросов придётся обработать авторитетному серверу.

`app.py`:

```python
class Authoritative:
    """The owner's name server: records with their TTL; counts queries."""
    def __init__(self, records):
        self.records = records            # name -> (ip, ttl)
        self.queries = 0

    def ask(self, name):
        self.queries += 1
        return self.records.get(name)     # None means NXDOMAIN

class Resolver:
    """A caching recursive resolver driven by a simulated clock."""
    NEGATIVE_TTL = 30

    def __init__(self, upstream):
        self.upstream = upstream
        self.cache = {}                   # name -> (answer, expires_at)

    def resolve(self, name, now):
        hit = self.cache.get(name)
        if hit and now < hit[1]:
            return hit[0]
        answer = self.upstream.ask(name)
        ttl = answer[1] if answer else self.NEGATIVE_TTL
        self.cache[name] = (answer[0] if answer else None, now + ttl)
        return answer[0] if answer else None

def migrate(ttl, lower_at=None, lower_to=30, change_at=4000):
    """Seconds between the address change and the moment a client sees it.

    A client asks the cache every second; the owner optionally lowers the TTL
    at `lower_at` and changes the address at `change_at`.
    """
    ns = Authoritative({"shop.test.": ("10.0.0.1", ttl)})
    resolver = Resolver(ns)
    for now in range(0, 20_000):
        if now == lower_at:
            ns.records["shop.test."] = ("10.0.0.1", lower_to)
        if now == change_at:
            ip, current_ttl = ns.records["shop.test."]
            ns.records["shop.test."] = ("10.0.0.2", current_ttl)
        if resolver.resolve("shop.test.", now) == "10.0.0.2":
            return now - change_at, ns.queries

# 1. a cache absorbs repeated questions
ns = Authoritative({"shop.test.": ("10.0.0.1", 60)})
r = Resolver(ns)
answers = [r.resolve("shop.test.", t) for t in (0, 5, 10, 59)]
print("4 lookups inside the TTL ->", ns.queries, "upstream query")
r.resolve("shop.test.", 60)
print("after the TTL expires    ->", ns.queries, "upstream queries")

# 2. a name that does not exist is cached too
print("unknown name:", r.resolve("nope.test.", 100), r.resolve("nope.test.", 110), "->",
      ns.queries - 2, "extra upstream query (negative cache)")

# 3. changing an address: the cached TTL is the delay clients experience
cases = (("TTL 3600, no preparation", 3600, None),
         ("TTL 3600, lowered to 30 at t=0", 3600, 0),
         ("TTL 3600, lowered to 30 too late (t=3900)", 3600, 3900),
         ("TTL 60 all the time", 60, None))
for label, ttl, lower_at in cases:
    delay, queries = migrate(ttl, lower_at, lower_to=30)
    print(f"{label:44} new address after {delay:5} s, upstream queries: {queries}")
```

```text
4 lookups inside the TTL -> 1 upstream query
after the TTL expires    -> 2 upstream queries
unknown name: None None -> 1 extra upstream query (negative cache)
TTL 3600, no preparation                     new address after  3200 s, upstream queries: 3
TTL 3600, lowered to 30 at t=0               new address after    20 s, upstream queries: 135
TTL 3600, lowered to 30 too late (t=3900)    new address after  3200 s, upstream queries: 3
TTL 60 all the time                          new address after    20 s, upstream queries: 68
```

### Разбор

- Четыре обращения в пределах TTL (0, 5, 10 и 59 с при TTL 60) породили один запрос к авторитетному серверу: остальные ответил кэш. На 60-й секунде запись истекла, и пришлось спросить снова (`2 upstream queries`). Кэш экономит запросы и сокращает задержку, но ответ может быть устаревшим на время TTL.
- Несуществующее имя тоже кэшируется (отрицательный кэш, здесь 30 с): повторный вопрос за `nope.test.` не создал нового запроса. Так в реальных резолверах ответ «такого имени нет» (NXDOMAIN) не нагружает серверы.
- Без подготовки при TTL 3600 клиент увидел новый адрес лишь через 3200 с (около 53 минут) после смены: кэш был заполнен перед изменением и держал старый ответ. Авторитетный сервер при этом получил всего 3 запроса.
- Если TTL заранее понижен до 30 с (в момент `t=0`, задолго до смены), задержка составила 20 с, но за то же время сервер обработал 135 запросов: цена короткого TTL — нагрузка. TTL, понижённый слишком поздно (на `t=3900`, после того как кэш получил запись с TTL 3600), не помог: снова 3200 с. Понижать TTL нужно не позднее чем за срок старого TTL до смены, а после переезда вернуть большое значение.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сменить сервер без смены имени | запись `A` с небольшим TTL перед переездом | адреса в конфигурации клиентов |
| несколько имён на один сервис | `CNAME` на основное имя | дублирование адресов |
| вывести почту домена | запись `MX` | A-запись |
| распределить нагрузку между серверами | несколько `A` или DNS-балансировка ([модуль 11](../11-load-balancing-and-cdn/overview.ru.md)) | DNS как единственный механизм отказоустойчивости: кэш замедляет переключение |
| подтвердить владение доменом | запись `TXT` | файл на сервере |
| диагностика «сайт не открывается» | `dig`, `nslookup`, сравнение резолверов | перезагрузка компьютера |

Сравнение с аналогами: DNS ускоряется кэшем, но платит устареванием: смена записи доходит до клиентов за время TTL (и дольше, если резолверы нарушают TTL). Файл `hosts` и прямые адреса исключают DNS, но не масштабируются. Служебные имена внутри кластера обслуживает свой DNS ([Kubernetes](../../../kubernetes/overview.ru.md)). DNS по умолчанию не шифруется и не подписан; защита — DNSSEC (подпись записей) и DNS поверх TLS или HTTPS ([модуль 12](../12-troubleshooting-and-security/overview.ru.md)). Следующий шаг после получения адреса — HTTP ([модуль 05](../05-http/overview.ru.md)).

## Попробуйте сами

1. Установите TTL 10 вместо 60 в первом опыте. Сколько запросов получит авторитетный сервер при обращениях на 0, 5, 10, 59 с?
2. Понизьте TTL в `t=3590` вместо `t=0`. Через сколько секунд клиент увидит новый адрес? А при `t=3610`?
3. Сколько запросов в сутки сделает один резолвер для одного имени при TTL 30 и при TTL 3600?

<details>
<summary>Ответы</summary>

1. Три: на 0 с (кэш пуст), на 10 с (запись истекла, `now < expires` ложно) и на 59 с. Обращение на 5 с обслужено из кэша.
2. При `t=3590` — через 20 с: кэш обновится на `t=3600` и получит TTL 30. При `t=3610` — через 3200 с: кэш уже взял запись с TTL 3600 и держит её до 7200. Понижение должно дойти до кэша до смены.
3. При TTL 30 — около 2880 запросов (86 400 / 30), при TTL 3600 — около 24. Короткий TTL гибче, но нагружает серверы и увеличивает долю медленных ответов.

</details>

## Итоги

- DNS — иерархическая распределённая база имён; имя читается справа налево.
- Клиент спрашивает рекурсивный резолвер, тот обходит корневые, TLD и авторитетные серверы.
- Ответ кэшируется на TTL, включая отрицательные ответы (NXDOMAIN).
- Смена записи доходит до клиентов не быстрее срока TTL: TTL понижают заранее.
- Короткий TTL гибок, но создаёт нагрузку; длинный экономит запросы, но замедляет смену.

**Дальше:** что передаётся по найденному адресу — протокол HTTP в [модуле 05](../05-http/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 1034: Domain Names — Concepts and Facilities](https://www.rfc-editor.org/rfc/rfc1034)
- [RFC 1035: Domain Names — Implementation and Specification](https://www.rfc-editor.org/rfc/rfc1035)
- [RFC 2606: Reserved Top Level DNS Names](https://www.rfc-editor.org/rfc/rfc2606)
- [Python: socket.getaddrinfo](https://docs.python.org/3/library/socket.html#socket.getaddrinfo)
