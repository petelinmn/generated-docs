---
title: "Диагностика и сетевая безопасность: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 12-troubleshooting-and-security
part: 2
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Диагностика и сетевая безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Захват пакетов

`tcpdump` читает пакеты с интерфейса; **фильтр** в синтаксисе pcap (`tcp port 443`, `host 203.0.113.10`, `icmp`) отсекает лишнее ещё в ядре. Полезные ключи: `-i` интерфейс, `-n` и `-nn` без разрешения имён и портов, `-c` число пакетов, `-w файл` запись в файл (его потом открывают в Wireshark), `-r файл` чтение. Пример: `tcpdump -nn -i any 'tcp port 443 and host 203.0.113.10'`. Захват обычно требует прав администратора.

Что искать:

- **Повторные SYN** без SYN-ACK — пакеты не доходят или порт отфильтрован.
- **RST в ответ на SYN** — порт закрыт, служба не слушает.
- **Повторные передачи** (retransmission) и дубликаты ACK — потери на пути ([управление перегрузкой](../10-congestion-control/overview.ru.md)).
- **Нулевое окно** — получатель не успевает читать.
- **Долгая пауза** между запросом и ответом — медленное приложение, а не сеть.

Если трафик зашифрован ([TLS](../06-tls/overview.ru.md)), содержимое не видно, но видны адреса, размеры, тайминги и рукопожатие.

## Межсетевой экран с состоянием

Фильтрация каждого пакета отдельно требовала бы правил и для запросов, и для ответов. **Stateful**-экран (с отслеживанием соединений) запоминает исходящие соединения и пропускает только ответы на них:

```python
class StatefulFirewall:
    """Outgoing connections are remembered, so only their replies are let back in."""

    def __init__(self):
        self.table = set()

    def outgoing(self, src, sport, dst, dport):
        self.table.add((dst, dport, src, sport))             # the reverse flow is now expected

    def incoming(self, src, sport, dst, dport):
        return (src, sport, dst, dport) in self.table


fw = StatefulFirewall()
fw.outgoing("10.0.0.5", 51000, "203.0.113.10", 443)
print("reply to our request:", fw.incoming("203.0.113.10", 443, "10.0.0.5", 51000))
print("unsolicited packet:  ", fw.incoming("203.0.113.99", 443, "10.0.0.5", 51000))
```

```text
reply to our request: True
unsolicited packet:   False
```

Ответ на наш запрос разрешён, а неожиданный пакет с другого адреса отбрасывается. Таблица соединений ограничена по размеру, а записи удаляются по тайм-ауту, поэтому слишком короткий тайм-аут рвёт долгие простаивающие соединения, а длинный раздувает таблицу (см. [упражнение](exercises.ru.md)). В Linux такую фильтрацию выполняют netfilter, а настраивают `nftables` (`nft list ruleset`) или `iptables` (`iptables -L -n -v`).

## VPN и MTU

**VPN** (virtual private network) строит защищённый канал через недоверенную сеть: исходный пакет шифруется, помещается внутрь нового пакета (**инкапсуляция**) и отправляется на другой конец, где его извлекают. Новые заголовки и служебные поля занимают место, поэтому максимальный размер внутреннего пакета уменьшается: если канал пропускает 1500 байт, а накладные расходы туннеля составляют `N` байт, внутренний MTU равен `1500 − N`. Точное `N` зависит от протокола. Слишком большие пакеты либо фрагментируются, либо теряются (см. подвох про MTU в [экспертной теории](expert.ru.md)).

Типы: VPN между сетями (site-to-site) и подключение отдельного клиента (remote access). Хорошая практика: разрешать через VPN только нужные сети (split tunnel) и использовать современные протоколы с проверенной криптографией, а не самодельные решения (см. [криптография: TLS](../../../cryptography/modules/09-tls/overview.ru.md)).

## SYN-флуд и SYN cookies

При получении SYN сервер хранит запись о «полуоткрытом» соединении, пока не придёт ACK. **SYN-флуд** — поток SYN с подделанными адресами, на которые SYN-ACK уходит впустую: очередь полуоткрытых соединений заполняется, и настоящие клиенты получают отказ. **SYN cookies** убирают состояние: начальный номер сервера вычисляется криптографически из адресов, портов и секрета; при получении ACK сервер пересчитывает значение и, если оно совпало, создаёт соединение. Запись хранить не пришлось. Модель:

```python
import hashlib
import hmac

SECRET = b"server-secret"


def cookie(src, sport, dst, dport):
    msg = f"{src}:{sport}>{dst}:{dport}".encode()
    return int.from_bytes(hmac.new(SECRET, msg, hashlib.sha256).digest()[:4], "big")   # becomes the server's ISN


class Server:
    def __init__(self, use_cookies, backlog=5):
        self.use_cookies, self.backlog, self.half_open = use_cookies, backlog, set()

    def syn(self, src, sport):
        if self.use_cookies:
            return True                                      # nothing is stored: the state lives in the cookie
        if len(self.half_open) >= self.backlog:
            return False                                     # backlog full, the SYN is dropped
        self.half_open.add((src, sport))
        return True

    def ack(self, src, sport, ack_number):
        if self.use_cookies:
            return ack_number == (cookie(src, sport, "server", 443) + 1) % 2**32
        return (src, sport) in self.half_open


for use_cookies in (False, True):
    server = Server(use_cookies)
    for port in range(1000, 1010):                           # a flood of forged SYNs that never complete
        server.syn("198.51.100.66", port)
    accepted = server.syn("10.0.0.5", 51000)
    print("cookies" if use_cookies else "backlog", "- legitimate SYN accepted:", accepted)

server = Server(True)
good = (cookie("10.0.0.5", 51000, "server", 443) + 1) % 2**32
print("valid ACK:", server.ack("10.0.0.5", 51000, good), "| guessed ACK:", server.ack("198.51.100.66", 1000, 12345))
```

```text
backlog - legitimate SYN accepted: False
cookies - legitimate SYN accepted: True
valid ACK: True | guessed ACK: False
```

Без cookies очередь забита фальшивыми SYN, и законный клиент отброшен; с cookies он принят, а подобранный наугад ACK не проходит проверку. В Linux этим управляет `net.ipv4.tcp_syncookies` ([Linux: сеть](../../../linux/modules/10-networking/overview.ru.md)); подробности реализации вне модели.

## Ограничение частоты запросов

Против перегрузки применяют ограничение частоты (rate limiting). Алгоритм **token bucket**: в ведре копятся «жетоны» со скоростью `rate`, но не больше `burst`; запрос забирает жетон, а без жетона отклоняется. Так допускаются короткие всплески и ограничивается средняя скорость:

```python
class TokenBucket:
    """Allows `rate` requests per second on average and bursts of up to `burst`."""

    def __init__(self, rate, burst):
        self.rate, self.burst, self.tokens, self.last = rate, burst, burst, 0.0

    def allow(self, now):
        self.tokens = min(self.burst, self.tokens + (now - self.last) * self.rate)   # refill since the last call
        self.last = now
        if self.tokens >= 1:
            self.tokens -= 1
            return True
        return False


bucket = TokenBucket(rate=5, burst=10)
print("at t=0:", sum(bucket.allow(0.0) for _ in range(15)), "of 15 allowed")
print("at t=1:", sum(bucket.allow(1.0) for _ in range(15)), "of 15 allowed")
```

```text
at t=0: 10 of 15 allowed
at t=1: 5 of 15 allowed
```

В момент 0 разрешены 10 запросов (ёмкость ведра), через секунду накопилось пять жетонов. Ограничение ставят на пограничном прокси или балансировщике ([балансировка](../11-load-balancing-and-cdn/overview.ru.md)); ключом служит IP-адрес, токен пользователя или ключ API. Нужно помнить: за общим NAT много пользователей имеют один адрес.

## Лучшие практики

- Диагностируйте по слоям и записывайте, что проверено; меняйте одну вещь за раз.
- Захватывайте с точными фильтрами и ограничением по числу пакетов; храните дампы как чувствительные данные (в них может быть содержимое).
- Правила экрана: запрет по умолчанию, минимально необходимые разрешения, комментарии к правилам, проверка порядка.
- Разрешайте нужные типы ICMP (в частности, «нужна фрагментация»), а не блокируйте ICMP целиком.
- Включайте защиту от подмены адреса (проверка обратного пути) на границе.
- Ограничивайте частоту на входе и мониторьте отказы, чтобы отличать атаку от всплеска нагрузки.

## Частые ошибки

- ❌ Блокировать весь ICMP «для безопасности» → ✅ оставить служебные типы, нужные для MTU и диагностики.
- ❌ Экран без состояния, из-за чего приходится открывать широкие диапазоны портов для ответов → ✅ stateful-экран.
- ❌ Длинная очередь полуоткрытых соединений как единственная защита от SYN-флуда → ✅ SYN cookies.
- ❌ Лимит по IP без учёта NAT → ✅ ключ по пользователю или токену, где это возможно.

## Сравнение с другими технологиями

- В облаках экран задают группами безопасности и сетевыми ACL; первые обычно с состоянием, вторые без. Точные свойства зависят от провайдера

> ⚠️ Проверить: точные свойства групп безопасности и сетевых ACL у конкретного облачного провайдера.
- В [Kubernetes](../../../kubernetes/overview.ru.md) трафик между подами ограничивают сетевыми политиками (NetworkPolicy), которые реализует сетевой плагин.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [управление перегрузкой](../10-congestion-control/overview.ru.md), [Linux: безопасность](../../../linux/modules/16-security/overview.ru.md)

## Источники

- [RFC 4987: TCP SYN Flooding Attacks and Common Mitigations](https://www.rfc-editor.org/rfc/rfc4987)
- [RFC 791: IP](https://www.rfc-editor.org/rfc/rfc791)
- [pcap-filter(7)](https://www.tcpdump.org/manpages/pcap-filter.7.html)
- [nftables wiki](https://wiki.nftables.org/)
- [RFC 2827: Network Ingress Filtering (BCP 38)](https://www.rfc-editor.org/rfc/rfc2827)
