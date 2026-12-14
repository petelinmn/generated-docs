---
title: "Диагностика и сетевая безопасность: экспертная теория"
lang: ru
track: networks
kind: module
doc: expert
slug: 12-troubleshooting-and-security
part: 3
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Диагностика и сетевая безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Справочник

### Сообщения ICMP (IPv4)

| Тип | Код | Значение | Где используется |
|---|---|---|---|
| 0 | 0 | эхо-ответ (echo reply) | ответ на ping |
| 3 | 0, 1, 3 | сеть, хост, порт недостижимы (для UDP-порта код 3) | сообщение о закрытом UDP-порте |
| 3 | 4 | нужна фрагментация, а бит DF установлен | обнаружение MTU пути |
| 8 | 0 | эхо-запрос (echo request) | ping |
| 11 | 0 | TTL истёк при передаче | traceroute |

Для IPv6 используется ICMPv6 с другими номерами типов (например, «пакет слишком велик» — тип 2); в IPv6 маршрутизаторы не фрагментируют транзитные пакеты, поэтому эти сообщения критичны ([RFC 4443](https://www.rfc-editor.org/rfc/rfc4443)).

### Флаги TCP в выводе tcpdump

| Обозначение | Флаг | Смысл |
|---|---|---|
| `S` | SYN | начало соединения |
| `.` | ACK | подтверждение |
| `S.` | SYN+ACK | ответ на начало соединения |
| `F` | FIN | завершение |
| `R` | RST | сброс |
| `P` | PSH | немедленная передача данных приложению |

### Фильтры pcap

| Фильтр | Выбирает |
|---|---|
| `host 203.0.113.10` | пакеты от/к адресу |
| `src net 10.0.0.0/8` | источник из сети |
| `tcp port 443` | TCP с портом 443 на любой стороне |
| `tcp dst port 22` | TCP на порт 22 |
| `icmp` | ICMP |
| `tcp[tcpflags] & tcp-syn != 0` | пакеты с флагом SYN |
| `a and b`, `a or b`, `not a` | комбинации |

### Инструменты (Linux)

| Задача | Команда |
|---|---|
| адреса и маршруты | `ip addr`, `ip route` |
| слушающие TCP-порты и процессы | `ss -tlnp` |
| разрешение имени | `dig +short имя` |
| проверка порта и HTTP | `curl -v URL` |
| эхо-запросы | `ping -c 4 -n хост` |
| путь и потери | `mtr -n -r -c 10 хост` |
| захват | `tcpdump -nn -i интерфейс 'фильтр'` |
| правила экрана | `nft list ruleset`, `iptables -L -n -v` |
| проверка MTU пути | `ping -M do -s размер хост` |

> ⚠️ Проверить: аналоги в Windows и macOS (`tracert`, `ping -n`, `ping -f -l`, `pathping`) и их ключи — они не запускались при подготовке материала; сверяйтесь со справкой своей системы.

### Типовые атаки и защиты

| Атака | Суть | Защита |
|---|---|---|
| Подмена адреса (spoofing) | пакеты с фальшивым адресом источника | проверка обратного пути, фильтрация на границе ([RFC 2827](https://www.rfc-editor.org/rfc/rfc2827)) |
| SYN-флуд | поток SYN без завершения рукопожатия | SYN cookies, ограничение частоты |
| Усиление (amplification) | короткий запрос с подменённым адресом вызывает большой ответ жертве | закрыть открытые резолверы, фильтрация подмены |
| Сканирование портов | перебор портов для поиска служб | минимум открытых портов, обнаружение по логам |
| Подмена ARP | ложные ответы привязывают чужой IP к своему MAC в локальной сети | защита коммутаторов, шифрование (TLS) |
| Перехват трафика | прослушивание или изменение пакетов на пути | шифрование ([TLS](../06-tls/overview.ru.md), VPN) |

## Внутреннее устройство

**Контрольная сумма.** Сообщение разбивается на 16-битные слова, их сумма сворачивается с переносом, результат инвертируется ([RFC 1071](https://www.rfc-editor.org/rfc/rfc1071)). Поле суммы при расчёте равно нулю; получатель суммирует всё сообщение, включая поле, и ожидает ноль. Сумма обнаруживает случайные искажения, но не защищает от злонамеренной подмены. Функция `checksum` (код из [основ](basics.ru.md)):

Функция `checksum` (код из [основ](basics.ru.md)):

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

Пример из RFC 1071, раздел 3:

```python
data = bytes([0x00, 0x01, 0xF2, 0x03, 0xF4, 0xF5, 0xF6, 0xF7])    # the example from RFC 1071, section 3
print(hex(checksum(data)))
```

```text
0x220d
```

**Обнаружение MTU пути (PMTUD).** Отправитель ставит в пакеты бит DF (don't fragment). Маршрутизатор, у которого следующий канал меньше пакета, отбрасывает его и отправляет ICMP «нужна фрагментация» (тип 3, код 4) с MTU следующего звена. Отправитель уменьшает размер. Если ICMP фильтруется, отправитель не узнаёт причину потери: «чёрная дыра».

**Таблица соединений.** Netfilter отслеживает потоки по кортежу (адреса, порты, протокол) и связывает ответы с запросами; записи живут ограниченное время и удаляются по тайм-ауту. Переполнение таблицы приводит к отбрасыванию новых соединений.

**Traceroute и асимметрия.** Прямой и обратный пути могут различаться; ICMP-ответы вернутся другим маршрутом, и задержка на «звене» включает обратный путь. Поэтому измерения нужно сравнивать с обеих сторон.

## Подвохи

### 1. `ping` и порт — независимые вещи

```python
# What the firewall of each host lets through
HOSTS = {
    "web-1": {"icmp": True, "tcp": {443}},
    "web-2": {"icmp": False, "tcp": {443}},       # ICMP filtered, the service works
    "web-3": {"icmp": True, "tcp": set()},        # answers ping, the port is blocked
}

for name, rules in HOSTS.items():
    ping = "ok" if rules["icmp"] else "no reply"
    connect = "ok" if 443 in rules["tcp"] else "timeout"
    print(f"{name}: ping {ping:8} | tcp/443 {connect}")
```

```text
web-1: ping ok       | tcp/443 ok
web-2: ping no reply | tcp/443 ok
web-3: ping ok       | tcp/443 timeout
```

`web-2` не отвечает на ping, но служба работает; `web-3` отвечает на ping, но порт закрыт. Проверяйте тот протокол, который нужен.

### 2. «Чёрная дыра» MTU

```python
PATH_MTU = 1400


def send(size, icmp_allowed, df=True):
    """Returns what the sender learns about a packet of `size` bytes with the Don't Fragment bit set."""
    if size <= PATH_MTU:
        return "delivered"
    if df and icmp_allowed:
        return f"ICMP 'fragmentation needed', next-hop MTU {PATH_MTU}"
    return "silently lost"                          # a black hole: the sender never learns why


for icmp_allowed in (True, False):
    print("ICMP allowed:" if icmp_allowed else "ICMP blocked:")
    for size in (1500, 1400, 100):
        print(f"  {size:5} bytes -> {send(size, icmp_allowed)}")
```

```text
ICMP allowed:
   1500 bytes -> ICMP 'fragmentation needed', next-hop MTU 1400
   1400 bytes -> delivered
    100 bytes -> delivered
ICMP blocked:
   1500 bytes -> silently lost
   1400 bytes -> delivered
    100 bytes -> delivered
```

Малые пакеты (рукопожатие, запросы) проходят, а большие (ответы, загрузки) пропадают: соединение устанавливается, но «зависает» на передаче данных. Признак: работает `ping`, но не работает HTTPS или загрузка файла. Выход: пропускать ICMP «нужна фрагментация», подгонять MSS (ограничение размера сегмента TCP) на границе туннеля.

### 3. Проверка обратного пути

```python
import ipaddress

ROUTES = {"10.0.0.0/8": "eth1", "0.0.0.0/0": "eth0"}        # internal networks are behind eth1, the rest via eth0


def best_interface(ip):
    nets = [n for n in ROUTES if ipaddress.ip_address(ip) in ipaddress.ip_network(n)]
    return ROUTES[max(nets, key=lambda n: ipaddress.ip_network(n).prefixlen)]   # longest prefix wins


def accept(src, arrived_on):
    """Strict reverse path check: the reply to the source must go out the interface the packet came in on."""
    return best_interface(src) == arrived_on


print(accept("203.0.113.9", "eth0"))      # an ordinary outside client
print(accept("10.0.0.5", "eth0"))         # an "internal" address arriving from outside: spoofed
print(accept("10.0.0.5", "eth1"))         # a real internal host
```

```text
True
False
True
```

Пакет с «внутренним» адресом, пришедший снаружи, отбрасывается: маршрут к этому адресу ведёт через другой интерфейс. Строгая проверка может ломать асимметричную маршрутизацию, поэтому в таких сетях применяют ослабленный режим.

### 4. Звёздочки в traceroute — не обязательно потери

Маршрутизатор может не отвечать на служебные сообщения, но пересылать транзитный трафик. Смотрите, есть ли потери на последующих узлах и в конечной точке.

### 5. Захват на том же хосте не показывает всё

Захват видит пакеты до фильтрации экраном или после неё в зависимости от точки; при аппаратной разгрузке контрольных сумм (checksum offload) на исходящих пакетах сумма в захвате может выглядеть неверной, хотя на проводе она корректна. Это известный артефакт; сравнивайте с захватом на другой стороне.

### 6. Ограничение частоты за NAT

Лимит по IP-адресу блокирует всех пользователей за общим адресом из-за одного нарушителя; ключ лучше выбирать по аутентифицированному субъекту.

## Компромиссы и альтернативы

- **Stateful против stateless:** с состоянием удобнее и безопаснее, но таблица потребляет память и уязвима к переполнению; без состояния быстрее и проще на высоких скоростях, но правила для ответов приходится писать вручную.
- **VPN против zero trust:** VPN даёт доступ к сети целиком, подход «нулевого доверия» проверяет каждый запрос к приложению; на практике их сочетают.
- **Глубокая инспекция пакетов** видит содержимое, но не работает с шифрованным трафиком без терминации TLS и усложняет эксплуатацию.

## Вопросы с собеседований

<details>
<summary>1. Опишите порядок диагностики «сайт не открывается».</summary>

Снизу вверх: адрес и маршрут, разрешение имени, связь по адресу, путь, порт, протокол приложения, захват пакетов. На каждом шаге одна гипотеза. См. [основы](basics.ru.md).
</details>

<details>
<summary>2. Как работает traceroute?</summary>

Посылает пакеты с TTL 1, 2, 3…; каждый маршрутизатор уменьшает TTL, а тот, что получил ноль, отбрасывает пакет и отправляет ICMP «время истекло». По отправителям этих сообщений строится список узлов.
</details>

<details>
<summary>3. (С подвохом) Хост не отвечает на ping. Значит ли это, что он недоступен?</summary>

Нет. ICMP могут фильтровать, а служба при этом работает. Проверяйте порт.
</details>

<details>
<summary>4. Что такое TTL и зачем он нужен?</summary>

Счётчик «времени жизни» в заголовке IP, уменьшаемый каждым маршрутизатором; при нуле пакет отбрасывается. Он защищает от бесконечного хождения пакетов по петлям маршрутизации и используется в traceroute.
</details>

<details>
<summary>5. Что значит `R` в ответ на SYN?</summary>

Порт закрыт: на машине нет слушающей службы, и ядро сбрасывает соединение. Если ответа нет вообще, пакет, скорее всего, отброшен экраном или потерян.
</details>

<details>
<summary>6. Как работает контрольная сумма ICMP и что она не защищает?</summary>

Инвертированная свёрнутая сумма 16-битных слов; при проверке всего сообщения получается ноль. Находит случайные искажения, но не злонамеренные изменения: злоумышленник пересчитает сумму.
</details>

<details>
<summary>7. Чем stateful-экран отличается от stateless?</summary>

Stateful запоминает соединения и пропускает ответы на исходящие запросы, а неожиданные входящие пакеты отбрасывает; stateless проверяет каждый пакет по правилам независимо.
</details>

<details>
<summary>8. Почему порядок правил в экране важен?</summary>

Срабатывает первое совпавшее правило. Разрешающее правило перед запрещающим для той же сети сделает запрет бесполезным.
</details>

<details>
<summary>9. Как работают SYN cookies?</summary>

Сервер не хранит состояние полуоткрытого соединения: начальный номер вычисляется криптографически из адресов, портов и секрета. Пришедший ACK пересчитывается и проверяется; фальшивые ACK не проходят.
</details>

<details>
<summary>10. (С подвохом) Работает ping, но HTTPS-страница не загружается. Что проверить?</summary>

MTU пути: малые пакеты проходят, большие теряются, а ICMP «нужна фрагментация» фильтруется. Проверьте `ping -M do -s размер`, уменьшите MSS или пропустите ICMP.
</details>

<details>
<summary>11. Что такое token bucket?</summary>

Ведро с жетонами, пополняемое с постоянной скоростью до предела; запрос забирает жетон. Допускает всплески до размера ведра и ограничивает среднюю скорость.
</details>

<details>
<summary>12. Как защититься от подмены адреса источника?</summary>

Проверка обратного пути (uRPF) и фильтрация на границе сети ([RFC 2827](https://www.rfc-editor.org/rfc/rfc2827)): пакеты с адресом, маршрут к которому ведёт через другой интерфейс, отбрасываются.
</details>

<details>
<summary>13. Что такое атака усиления (amplification)?</summary>

Злоумышленник отправляет короткий запрос от имени жертвы открытому серверу, который отвечает гораздо большим сообщением на адрес жертвы. Защита: закрыть открытые резолверы и фильтровать подмену.
</details>

<details>
<summary>14. Почему VPN уменьшает MTU?</summary>

Туннель добавляет заголовки и служебные поля, поэтому внутри остаётся меньше места: `MTU канала − накладные расходы`.
</details>

## Шпаргалка

- Диагностика снизу вверх: адрес → имя → связь → путь → порт → приложение → пакеты.
- `ping` ≠ служба; проверяйте порт.
- `*` в traceroute — молчащий маршрутизатор, а не обязательно потеря.
- SYN без ответа — фильтр или потеря; `R` — порт закрыт.
- Правила экрана: первое совпадение, запрет по умолчанию, stateful.
- Работает ping, не работает HTTPS → MTU и ICMP.
- SYN cookies против SYN-флуда; token bucket для лимитов; uRPF против подмены.

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md), [упражнения](exercises.ru.md)
- [Linux: сеть](../../../linux/modules/10-networking/overview.ru.md), [Linux: безопасность](../../../linux/modules/16-security/overview.ru.md)

## Источники

- [RFC 792: ICMP](https://www.rfc-editor.org/rfc/rfc792)
- [RFC 4443: ICMPv6](https://www.rfc-editor.org/rfc/rfc4443)
- [RFC 1071: Computing the Internet Checksum](https://www.rfc-editor.org/rfc/rfc1071)
- [RFC 1191: Path MTU Discovery](https://www.rfc-editor.org/rfc/rfc1191)
- [RFC 4987: TCP SYN Flooding Attacks and Common Mitigations](https://www.rfc-editor.org/rfc/rfc4987)
- [RFC 2827: Network Ingress Filtering](https://www.rfc-editor.org/rfc/rfc2827)
- [pcap-filter(7)](https://www.tcpdump.org/manpages/pcap-filter.7.html)
