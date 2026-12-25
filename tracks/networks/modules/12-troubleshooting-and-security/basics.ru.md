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
updated: 2026-12-24
---

# Диагностика и сетевая безопасность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Предыдущие модули описали уровни, адреса, TCP, DNS, HTTP и TLS. Когда что-то не работает, эти знания превращаются в порядок проверки. К концу модуля читатель умеет:

- диагностировать сбой по уровням от физического к прикладному;
- читать результаты `ping` и `traceroute` и понимать их ограничения;
- отличать отказ (RST) от молчания (тайм-аут) и от ошибки приложения;
- описать, как работает межсетевой экран и почему важен порядок правил.

## Модель: проверка водопровода по участкам

Если вода не течёт, проверяют участки по порядку: есть ли вода в магистрали, открыт ли кран у дома, не засорена ли труба в квартире. В сети так же: нижний уровень проверяют первым, потому что сбой на нём делает бессмысленной проверку верхних. Порядок: **канальный** (есть ли связь с соседним узлом), **сетевой** (получен ли IP-адрес, есть ли маршрут и шлюз, доходит ли `ping`), **имена** ([DNS](../04-dns/basics.ru.md): разрешается ли имя), **транспорт** (открывается ли порт), **приложение** (отвечает ли сервис корректно). **ICMP** (`ping`) показывает достижимость и задержку; **traceroute** шлёт пакеты с растущим TTL, чтобы увидеть путь. Сам пакет можно разобрать анализатором (`tcpdump`, Wireshark): важны флаги TCP, коды HTTP, повторные передачи. **Межсетевой экран** (firewall) разрешает или запрещает пакеты по правилам (адрес, порт, протокол, направление): совпадение определяет действие.

```mermaid
flowchart TB
  A["1. Канал: интерфейс активен?"] --> B["2. IP: адрес, маршрут, шлюз, ping"]
  B --> C["3. DNS: имя -> адрес"]
  C --> D["4. TCP: порт открывается?"]
  D --> E["5. TLS и HTTP: сертификат, статус, тело"]
```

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

## Подготовка к сценарию

Нужен Python 3.12 или новее; библиотеки не требуются. Запуск: `python app.py`. Серверы работают на `127.0.0.1` на свободных портах; имя `no-such-host.invalid` в домене `.invalid` по стандарту не существует. На реальных системах те же шаги выполняют `nslookup`/`dig`, `ping`, `traceroute`, `curl -v`, `tcpdump`.

## Сценарий: диагностика «сервис недоступен» по уровням и правила фильтра

Функция `diagnose` поднимается по уровням стека и сообщает, на каком шаге сбой: разрешение имени (DNS), установка TCP-соединения, ответ приложения по HTTP. Проверяются пять ситуаций: несуществующее имя, порт без слушателя, слушатель, который принимает соединения и молчит, сервер с ошибкой 503 и исправный сервер. Вторая часть — модель пакетного фильтра (межсетевого экрана) с правилами «первое совпадение побеждает, по умолчанию запрет».

`app.py`:

```python
import http.client
import ipaddress
import socket
import threading
from http.server import BaseHTTPRequestHandler, HTTPServer

def diagnose(host, port, timeout=0.5):
    """Walk up the stack and report the first layer that fails."""
    try:
        ip = socket.getaddrinfo(host, port, socket.AF_INET, socket.SOCK_STREAM)[0][4][0]
    except socket.gaierror:
        return "DNS: the name does not resolve"
    try:
        sock = socket.create_connection((ip, port), timeout=timeout)
    except ConnectionRefusedError:
        return "TCP: the connection is refused (nobody listens on the port)"
    except socket.timeout:
        return "TCP: no answer (dropped by a firewall or a broken route)"
    sock.close()
    try:
        conn = http.client.HTTPConnection(ip, port, timeout=timeout)
        conn.request("GET", "/")
        status = conn.getresponse().status
    except (socket.timeout, TimeoutError):
        return "HTTP: connected, but the application does not answer in time"
    finally:
        conn.close()
    return "HTTP: ok" if status < 500 else f"HTTP: the server answered {status}"

class Healthy(BaseHTTPRequestHandler):
    def do_GET(self):
        self.send_response(200)
        self.send_header("Content-Length", "0")
        self.end_headers()

    def log_message(self, *a):
        pass

class Broken(Healthy):
    def do_GET(self):
        self.send_response(503)
        self.send_header("Content-Length", "0")
        self.end_headers()

def serve(handler):
    srv = HTTPServer(("127.0.0.1", 0), handler)
    threading.Thread(target=srv.serve_forever, daemon=True).start()
    return srv

good, bad = serve(Healthy), serve(Broken)

silent = socket.socket()                      # accepts connections, never answers
silent.bind(("127.0.0.1", 0))
silent.listen()

closed = socket.socket()
closed.bind(("127.0.0.1", 0))
closed_port = closed.getsockname()[1]
closed.close()                                # now nobody listens there

print(1, diagnose("no-such-host.invalid", 80))
print(2, diagnose("127.0.0.1", closed_port))
print(3, diagnose("127.0.0.1", silent.getsockname()[1]))
print(4, diagnose("127.0.0.1", bad.server_port))
print(5, diagnose("127.0.0.1", good.server_port))
for s in (good, bad):
    s.shutdown()
silent.close()

# --- a packet filter: first matching rule wins, the default is deny ------------
RULES = [("allow", "10.0.0.0/8", 22), ("deny", "10.9.0.0/16", 443), ("allow", "0.0.0.0/0", 443)]

def filter_packet(src, port, rules=RULES):
    for action, net, rule_port in rules:
        if ipaddress.ip_address(src) in ipaddress.ip_network(net) and port == rule_port:
            return action
    return "deny (default)"

for src, port in (("10.1.2.3", 22), ("8.8.8.8", 22), ("10.9.0.5", 443), ("8.8.8.8", 443)):
    print(f"{src:9} -> port {port:3}: {filter_packet(src, port)}")
```

```text
1 DNS: the name does not resolve
2 TCP: the connection is refused (nobody listens on the port)
3 HTTP: connected, but the application does not answer in time
4 HTTP: the server answered 503
5 HTTP: ok
10.1.2.3  -> port  22: allow
8.8.8.8   -> port  22: deny (default)
10.9.0.5  -> port 443: deny
8.8.8.8   -> port 443: allow
```

### Разбор

- Несуществующее имя сразу даёт отказ на уровне DNS: до сети дело не дошло, искать причину нужно в имени, резолвере или записи ([модуль 04](../04-dns/basics.ru.md)).
- Порт без слушателя — отказ на TCP (`connection is refused`): ядро ответило сегментом RST ([модуль 03](../03-tcp-and-udp/basics.ru.md)), значит машина достижима, но программа не слушает. Если бы пакеты отбрасывал межсетевой экран, ответа не было бы совсем (тайм-аут), и это другая причина.
- Слушатель, который принимает соединения и молчит, проходит проверку TCP (соединение устанавливает ядро) и ломается на HTTP: «подключается» не значит «работает». Здоровая проверка должна делать полный запрос.
- Ответ `503` — уровень приложения: сеть исправна, ошибка внутри сервера. Только `HTTP: ok` означает, что всё прошло от имени до ответа.
- Фильтр применяет правила по порядку: `10.1.2.3` на порт 22 разрешён первым правилом; `8.8.8.8` на порт 22 не подпадает ни под одно правило и отклоняется по умолчанию; `10.9.0.5` на 443 попадает под запрещающее правило раньше общего разрешающего; `8.8.8.8` на 443 — разрешён последним правилом. Порядок правил меняет смысл набора.

## Когда что использовать

| Симптом | Вероятная причина | Что проверить |
|---|---|---|
| имя не разрешается | DNS, резолвер, запись | `dig`, `nslookup`, другой резолвер |
| `ping` по адресу не идёт, соседи работают | маршрут, шлюз, ICMP запрещён | таблица маршрутов, `traceroute` |
| соединение отвергнуто сразу | нет слушателя, неверный порт | `ss -tlnp`, порт и адрес привязки |
| тайм-аут при подключении | межсетевой экран, обрыв маршрута | правила фильтра, группы безопасности |
| соединение есть, ответа нет | приложение зависло или перегружено | логи, `curl -v`, нагрузка |
| ошибка сертификата | цепочка, срок, имя ([модуль 06](../06-tls/overview.ru.md)) | `openssl s_client`, срок действия |
| 5xx | ошибка сервиса | логи приложения, зависимости |

Сравнение с аналогами: `ping` блокируют многие сети, поэтому его отсутствие не доказывает недоступность; `traceroute` показывает путь только в одном направлении и может сбиваться на балансировщиках. Анализатор пакетов даёт истину, но требует доступа и привычки читать. Метрики и трассировка ([observability](../../../observability/overview.ru.md)) заранее показывают, на каком шаге растёт задержка. Фильтры бывают без состояния (проверяют каждый пакет) и с состоянием (запоминают соединения: ответ допускается автоматически). Безопасность приложений — отдельная тема ([application security](../../../application-security/overview.ru.md)); сетевые политики кластера — в [Kubernetes](../../../kubernetes/overview.ru.md).

## Попробуйте сами

1. Добавьте правило `("deny", "8.8.8.8/32", 443)` перед последним. Что произойдёт с `8.8.8.8` на порт 443?
2. Что вернёт фильтр для `10.9.0.5` на порт 22 и почему?
3. Почему `diagnose` не заметил бы сбоя в случае 3, если бы проверял только соединение TCP?

<details>
<summary>Ответы</summary>

1. Запрос будет отклонён: правила проверяются сверху вниз, а запрещающее правило оказалось раньше общего разрешающего. Порядок правил важен.
2. `allow`: адрес входит в `10.0.0.0/8`, первое правило разрешает порт 22, и более конкретное запрещающее правило для порта 443 к нему не относится. Правила сопоставляются по адресу и порту вместе.
3. Соединение с «молчащим» слушателем устанавливает ядро, не спрашивая приложение: TCP-проверка успешна, а сервис не работает. Поэтому проверки здоровья делают запрос приложения.

</details>

## Итоги

- Диагностика идёт по уровням снизу вверх: канал, IP, DNS, TCP, TLS и HTTP.
- Отказ в соединении (RST), тайм-аут (молчание) и ошибка приложения (5xx) — разные причины.
- Успешное TCP-соединение не доказывает, что приложение работает.
- `ping` и `traceroute` полезны, но ограничены фильтрами и балансировщиками.
- Межсетевой экран применяет правила по порядку, порядок меняет смысл; безопасная основа — запрет по умолчанию.

**Дальше:** это завершающий модуль трека; продолжить можно [безопасностью приложений](../../../application-security/overview.ru.md), [наблюдаемостью](../../../observability/overview.ru.md) или [криптографией](../../../cryptography/overview.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md)
- [Linux: сеть](../../../linux/modules/10-networking/overview.ru.md)

## Источники

- [RFC 792: Internet Control Message Protocol](https://www.rfc-editor.org/rfc/rfc792)
- [RFC 1071: Computing the Internet Checksum](https://www.rfc-editor.org/rfc/rfc1071)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [tcpdump(1) и pcap-filter(7)](https://www.tcpdump.org/manpages/tcpdump.1.html)
