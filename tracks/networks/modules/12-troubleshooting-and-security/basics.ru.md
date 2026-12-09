---
title: "Диагностика и сетевая безопасность: основы"
lang: ru
track: networks
kind: module
doc: basics
slug: 12-troubleshooting-and-security
part: 1
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Диагностика и сетевая безопасность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md) · **Время:** ~1,5 ч

## Порядок диагностики

Идите снизу вверх и проверяйте по одной гипотезе:

1. **Адрес и локальная сеть.** Есть ли у машины адрес и маршрут по умолчанию (`ip addr`, `ip route`)?
2. **Имя.** Разрешается ли имя в адрес ([DNS](../04-dns/overview.ru.md); `dig +short имя`)?
3. **Связь по адресу.** Отвечает ли хост на `ping` (учитывая, что ICMP могут фильтровать)?
4. **Путь.** Где обрывается или замедляется маршрут (`mtr`, `traceroute`)?
5. **Порт.** Принимает ли служба TCP-соединение (`curl -v`, `ss -tln` на сервере)?
6. **Протокол приложения.** Что отвечает HTTP, [TLS](../06-tls/overview.ru.md) (`curl -v`)?
7. **Пакеты.** Если ничего не объясняет — смотрите на проводе (`tcpdump`).

Команды проверены по справке инструментов в Linux (iputils `ping` 20211215, iproute2 5.15, tcpdump 4.99.1, mtr 0.95, curl 7.81); названия и ключи в других системах могут отличаться.

## ICMP и ping

**ICMP** (Internet Control Message Protocol) — служебный протокол поверх IP, сообщения которого сообщают об ошибках и проверяют связь. Команда `ping` отправляет **эхо-запрос** (тип 8) и ждёт **эхо-ответ** (тип 0); по ответам считают потери и задержку. У ICMP-сообщения есть контрольная сумма: сумма 16-битных слов сообщения с «подогнанным» полем должна давать ноль при проверке.

Вспомогательный код — контрольная сумма и сборка эхо-запроса:

```python
import struct


def checksum(data: bytes) -> int:
    """Internet checksum (RFC 1071): ones' complement of the ones' complement sum of 16-bit words."""
    if len(data) % 2:
        data += b"\x00"                             # pad odd length with a zero byte
    total = sum(struct.unpack(f"!{len(data) // 2}H", data))
    while total >> 16:
        total = (total & 0xFFFF) + (total >> 16)    # fold the carry back in
    return ~total & 0xFFFF


def echo_request(ident, seq, payload=b"ping"):
    header = struct.pack("!BBHHH", 8, 0, 0, ident, seq)     # type 8 = echo request, checksum 0 for now
    csum = checksum(header + payload)
    return struct.pack("!BBHHH", 8, 0, csum, ident, seq) + payload
```

Собираем пакет и проверяем его:

```python
packet = echo_request(0x1234, 1)
print(packet.hex())
print("checksum of the whole packet:", checksum(packet))
damaged = bytearray(packet)
damaged[-1] ^= 0x01                                          # flip one bit in the payload
print("after one flipped bit:", checksum(bytes(damaged)))
```

```text
080006fa1234000170696e67
checksum of the whole packet: 0
after one flipped bit: 1
```

Сообщение шестнадцатеричной записью: тип `08`, код `00`, контрольная сумма `06fa`, идентификатор `1234`, номер `0001` и данные `ping`. Проверка целого пакета даёт `0`, а любое искажение (здесь изменён один бит) даёт ненулевое значение, и получатель отбрасывает такой пакет. Контрольная сумма Интернета описана в [RFC 1071](https://www.rfc-editor.org/rfc/rfc1071).

## Traceroute

В заголовке IP есть поле **TTL** (time to live): каждый маршрутизатор уменьшает его на единицу, а при нуле отбрасывает пакет и отправляет отправителю ICMP «время истекло» (тип 11). `traceroute` посылает пробные пакеты с TTL 1, 2, 3… и по ответам узнаёт маршрутизаторы на пути; когда пакет доходит до адресата, тот отвечает сам. На месте маршрутизатора, не отвечающего на такие сообщения, выводится звёздочка. Модель из [обзора](overview.ru.md) показывает ровно эту логику:

```python
# A path of routers; None is a router that does not send ICMP "time exceeded".
PATH = ["192.168.0.1", "10.1.0.1", None, "198.51.100.1"]
DESTINATION = "198.51.100.77"


def send_probe(ttl):
    """Every router decrements the TTL; the one that sees it reach 0 drops the packet and reports."""
    for router in PATH:
        ttl -= 1
        if ttl == 0:
            return ("time-exceeded", router)
    return ("echo-reply", DESTINATION)


for ttl in range(1, 6):
    kind, who = send_probe(ttl)
    print(ttl, who or "*", kind if who else "(no answer)")
```

```text
1 192.168.0.1 time-exceeded
2 10.1.0.1 time-exceeded
3 * (no answer)
4 198.51.100.1 time-exceeded
5 198.51.100.77 echo-reply
```

`mtr` объединяет `ping` и `traceroute`: непрерывно измеряет потери и задержку на каждом участке. Звёздочка в середине пути ещё не значит, что пакеты теряются: часто маршрутизатор просто не отвечает на служебные сообщения, но пересылает транзитный трафик.

## Что видно в пакете

Захват пакетов (`tcpdump`, Wireshark) разбирает заголовки по слоям: IP (адреса, TTL, протокол), TCP (порты, номера, флаги). Флаги TCP: `S` — SYN (начало соединения), `.` — ACK, `F` — FIN, `R` — RST (сброс), `P` — PSH. Разбор заголовков вручную, в формате, похожем на вывод `tcpdump`:

Вспомогательный код — сборка и разбор заголовков IPv4 и TCP:

```python
import socket
import struct


def build(src, dst, sport, dport, seq, flags, ack=0):
    tcp = struct.pack("!HHIIBBHHH", sport, dport, seq, ack, 5 << 4, flags, 64240, 0, 0)
    ip = struct.pack("!BBHHHBBH4s4s", 0x45, 0, 20 + len(tcp), 0x1C46, 0x4000, 64, 6, 0,
                     socket.inet_aton(src), socket.inet_aton(dst))
    return ip + tcp


def describe(packet):
    """A tcpdump-like one-line summary of an IPv4 + TCP packet."""
    ver_ihl, _, total, _, _, ttl, _, _, src, dst = struct.unpack("!BBHHHBBH4s4s", packet[:20])
    ihl = (ver_ihl & 0x0F) * 4                              # header length is counted in 32-bit words
    sport, dport, seq, ack, offset, flags, win, _, _ = struct.unpack("!HHIIBBHHH", packet[ihl:ihl + 20])
    names = "".join(n for bit, n in ((0x02, "S"), (0x01, "F"), (0x04, "R"), (0x08, "P")) if flags & bit)
    if flags & 0x10:
        names += "."                                         # tcpdump writes ACK as a dot
    payload = total - ihl - (offset >> 4) * 4
    return (f"IP {socket.inet_ntoa(src)}.{sport} > {socket.inet_ntoa(dst)}.{dport}: "
            f"Flags [{names}], seq {seq}, ack {ack}, win {win}, ttl {ttl}, length {payload}")
```

Собираем два пакета и выводим их:

```python
syn = build("10.0.0.5", "203.0.113.10", 51000, 443, 1000, 0x02)
synack = build("203.0.113.10", "10.0.0.5", 443, 51000, 7000, 0x12, ack=1001)
print(len(syn), "bytes")
print(describe(syn))
print(describe(synack))
```

```text
40 bytes
IP 10.0.0.5.51000 > 203.0.113.10.443: Flags [S], seq 1000, ack 0, win 64240, ttl 64, length 0
IP 203.0.113.10.443 > 10.0.0.5.51000: Flags [S.], seq 7000, ack 1001, win 64240, ttl 64, length 0
```

Первый пакет — SYN клиента, второй — SYN-ACK сервера с подтверждением `ack 1001` (на единицу больше начального номера клиента). Это тот самый трёхшаговый обмен из [TCP и UDP](../03-tcp-and-udp/overview.ru.md). Типичные признаки проблем: повторяющиеся SYN без ответа (пакет теряется или порт отфильтрован), `R` в ответ на SYN (порт закрыт), долгие паузы между пакетами.

## Межсетевой экран

**Межсетевой экран** (firewall) решает по правилам, пропустить ли пакет. Основные принципы:

- правила проверяются **по порядку**, срабатывает **первое** совпавшее;
- если ни одно не подошло, действует правило **по умолчанию** — лучше «запретить» (default deny);
- правило описывает протокол, адреса, порты и действие.

```python
import ipaddress

# (action, protocol, source network, destination port or None for any): the FIRST match wins
RULES = [
    ("deny", "tcp", "203.0.113.0/24", None),
    ("allow", "tcp", "0.0.0.0/0", 443),
    ("allow", "tcp", "10.0.0.0/8", 22),
]


def decide(rules, proto, src, dport):
    for action, p, net, port in rules:
        if p == proto and ipaddress.ip_address(src) in ipaddress.ip_network(net) and port in (None, dport):
            return action
    return "deny"                                            # default deny


for args in [("tcp", "198.51.100.5", 443), ("tcp", "203.0.113.7", 443), ("tcp", "10.1.2.3", 22),
             ("tcp", "198.51.100.5", 22), ("udp", "198.51.100.5", 443)]:
    print(args, "->", decide(RULES, *args))
```

```text
('tcp', '198.51.100.5', 443) -> allow
('tcp', '203.0.113.7', 443) -> deny
('tcp', '10.1.2.3', 22) -> allow
('tcp', '198.51.100.5', 22) -> deny
('udp', '198.51.100.5', 443) -> deny
```

Пакет от `203.0.113.7` на порт 443 запрещён, потому что запрещающее правило стоит раньше разрешающего; пакет на порт 22 снаружи не подходит ни под одно правило и отбрасывается по умолчанию.

## Типичные ошибки новичков

- ❌ Считать недоступным хост, который не отвечает на `ping` → ✅ проверить порт службы (`curl -v`, `nc`).
- ❌ Ставить разрешающее правило перед запрещающим для той же сети → ✅ порядок имеет значение.
- ❌ Открывать порты «на всякий случай» → ✅ разрешать только нужное, остальное запрещено по умолчанию.
- ❌ Искать проблему сразу в приложении → ✅ пройти по слоям снизу вверх.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md)
- [Linux: сеть](../../../linux/modules/10-networking/overview.ru.md)

## Источники

- [RFC 792: Internet Control Message Protocol](https://www.rfc-editor.org/rfc/rfc792)
- [RFC 1071: Computing the Internet Checksum](https://www.rfc-editor.org/rfc/rfc1071)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [tcpdump(1) и pcap-filter(7)](https://www.tcpdump.org/manpages/tcpdump.1.html)
