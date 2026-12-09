---
title: "Диагностика и сетевая безопасность: квиз"
lang: ru
track: networks
kind: module
doc: quiz
slug: 12-troubleshooting-and-security
part: 4
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Диагностика и сетевая безопасность: квиз

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз**

## Подготовка

Для вопросов с кодом нужны эти функции:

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

```python
import ipaddress


def decide(rules, proto, src, dport):
    """First matching rule wins; no match means deny."""
    for action, p, net, port in rules:
        if p == proto and ipaddress.ip_address(src) in ipaddress.ip_network(net) and port in (None, dport):
            return action
    return "deny"
```

## 🟢 Базовые

**1.** Хост не отвечает на `ping`. Что верно?

- A. Хост точно выключен
- B. Возможно, ICMP фильтруется, а служба работает
- C. Порт 443 точно закрыт
- D. DNS сломан

<details>
<summary>Ответ</summary>

**B.** ICMP часто фильтруют, и это ничего не говорит о службе; проверяйте порт (`curl -v`). Остальные выводы ниоткуда не следуют. См. [основы](basics.ru.md).
</details>

**2.** Что делает маршрутизатор, когда TTL пакета достиг нуля?

- A. Пересылает пакет дальше
- B. Отбрасывает пакет и отправляет отправителю ICMP «время истекло»
- C. Увеличивает TTL
- D. Шифрует пакет

<details>
<summary>Ответ</summary>

**B.** На этом основан traceroute. См. [основы](basics.ru.md).
</details>

**3.** Что значит `R` в ответ на SYN?

- A. Порт закрыт
- B. Соединение установлено
- C. Пакет потерян в сети
- D. Включён SYN cookies

<details>
<summary>Ответ</summary>

**A.** RST означает сброс: слушающей службы нет. Потеря выглядела бы как отсутствие ответа. См. [основы](basics.ru.md).
</details>

**4.** Что выведет код (пример из RFC 1071)?

```python
data = bytes([0x00, 0x01, 0xF2, 0x03, 0xF4, 0xF5, 0xF6, 0xF7])    # the example from RFC 1071, section 3
print(hex(checksum(data)))
```

```text
0x220d
```

<details>
<summary>Ответ</summary>

Контрольная сумма 16-битных слов `0001 f203 f4f5 f6f7`: сумма с переносом даёт `ddf2`, а инверсия — `220d`. См. [экспертную теорию](expert.ru.md).
</details>

**5.** Что выведет код и почему?

```python
RULES = [
    ("allow", "tcp", "0.0.0.0/0", 443),
    ("deny", "tcp", "203.0.113.0/24", None),
]
print(decide(RULES, "tcp", "203.0.113.7", 443), decide(RULES, "tcp", "203.0.113.7", 80))
```

```text
allow deny
```

<details>
<summary>Ответ</summary>

Для порта 443 срабатывает первое правило (разрешение для всех), и запрет сети `203.0.113.0/24` не действует; для порта 80 первое правило не подходит, срабатывает второе. Порядок правил важен. См. [основы](basics.ru.md).
</details>

## 🟡 Продвинутые

**6.** Какую проблему решают SYN cookies?

- A. Утечку памяти в приложении
- B. Переполнение очереди полуоткрытых соединений при SYN-флуде
- C. Подделку DNS-ответов
- D. Фрагментацию пакетов

<details>
<summary>Ответ</summary>

**B.** Сервер не хранит состояние до получения валидного ACK. См. [продвинутую теорию](advanced.ru.md).
</details>

**7.** Чем stateful-экран лучше stateless для ответов на исходящие запросы?

<details>
<summary>Ответ</summary>

Он запоминает исходящее соединение и пропускает только соответствующие ответы, не требуя широких разрешающих правил для входящего трафика. См. [продвинутую теорию](advanced.ru.md).
</details>

**8.** Какие утверждения о token bucket верны? (несколько верных)

- A. Допускает короткие всплески до размера ведра
- B. Ограничивает среднюю скорость
- C. Не позволяет никаких всплесков
- D. Жетоны копятся бесконечно

<details>
<summary>Ответ</summary>

**A и B.** Ведро ограничено размером `burst` (D неверно) и допускает всплески (C неверно). См. [продвинутую теорию](advanced.ru.md).
</details>

**9.** Почему VPN уменьшает эффективный MTU?

<details>
<summary>Ответ</summary>

Туннель инкапсулирует пакет, добавляя заголовки и служебные поля, поэтому для внутреннего пакета остаётся `MTU канала − накладные расходы`. См. [продвинутую теорию](advanced.ru.md).
</details>

**10.** Какой ключ `tcpdump` отключает разрешение имён и портов?

<details>
<summary>Ответ</summary>

`-n` отключает разрешение имён, `-nn` также и имён портов. См. [продвинутую теорию](advanced.ru.md).
</details>

## 🔴 Экспертные

**11.** `ping` работает, HTTPS-страница не загружается. Какую гипотезу проверить первой и как?

<details>
<summary>Ответ</summary>

«Чёрная дыра» MTU: малые пакеты проходят, большие теряются при фильтрации ICMP «нужна фрагментация». Проверка: `ping -M do -s размер хост`, подбор размера; решение — пропустить ICMP или подогнать MSS. См. [экспертную теорию](expert.ru.md).
</details>

**12.** Почему строгая проверка обратного пути может ломать сеть?

<details>
<summary>Ответ</summary>

При асимметричной маршрутизации легитимные пакеты приходят не по интерфейсу, через который идёт маршрут к их источнику, и отбрасываются. Применяют ослабленный режим. См. [экспертную теорию](expert.ru.md).
</details>

**13.** Звёздочки в середине traceroute, но на конечном узле потерь нет. Это проблема?

<details>
<summary>Ответ</summary>

Скорее нет: промежуточный маршрутизатор не отвечает на служебные сообщения, но пересылает транзитный трафик. См. [экспертную теорию](expert.ru.md).
</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [упражнения](exercises.ru.md)

## Источники

- [RFC 1071: Computing the Internet Checksum](https://www.rfc-editor.org/rfc/rfc1071)
- [RFC 4987: TCP SYN Flooding Attacks and Common Mitigations](https://www.rfc-editor.org/rfc/rfc4987)
