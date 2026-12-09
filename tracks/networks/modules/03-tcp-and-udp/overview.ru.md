---
title: "TCP и UDP"
lang: ru
track: networks
kind: module
doc: overview
slug: 03-tcp-and-udp
part: 1
levels: [1, 2, 3, 4]
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TCP и UDP

🌐 **Русский** · [English](overview.en.md)

## Коротко

IP доставляет пакеты машинам, а **транспортный уровень** доставляет данные нужной программе: адрес программы — это **порт**. Есть два основных протокола. **TCP** создаёт надёжный упорядоченный поток байтов поверх ненадёжного IP: подтверждает получение, повторяет потерянное, не даёт отправителю захлестнуть получателя. **UDP** почти ничего не добавляет к IP: отдельные датаграммы без гарантий, зато без задержек на установку соединения.

## Ключевые идеи

- Соединение определяется четвёркой: адрес и порт источника, адрес и порт назначения.
- TCP устанавливает соединение **тройным рукопожатием** (SYN, SYN-ACK, ACK) и закрывает его обменом FIN.
- Надёжность TCP строится на **номерах последовательности** и **подтверждениях**; потерянное повторяется после тайм-аута или по сигналам получателя.
- **Окно** ограничивает объём неподтверждённых данных (управление потоком); от окна и RTT зависит максимальная скорость.
- TCP — **поток байтов** без границ сообщений: два `send` могут прийти одним `recv`, и наоборот.
- UDP сохраняет границы датаграмм, но не гарантирует ни доставку, ни порядок.
- UDP выбирают, когда важна скорость или своя логика надёжности: DNS, игры, потоковое видео, QUIC.

## Минимальный пример

```python
import socket
import threading

srv = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
srv.bind(("127.0.0.1", 0))
srv.listen()
port = srv.getsockname()[1]

def serve():
    conn, addr = srv.accept()
    with conn:
        data = conn.recv(1024)
        conn.sendall(data.upper())

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
cli.sendall(b"hello tcp")
print(cli.recv(1024))
cli.close()
t.join()
srv.close()
```

```text
b'HELLO TCP'
```

## Когда применять, а когда нет

- ✅ TCP — когда нужны полнота и порядок: веб, почта, базы данных, передача файлов.
- ✅ UDP — когда допустимы потери или надёжность реализуется выше: DNS-запросы, голос, игры, QUIC.
- ❌ Не стоит на UDP вручную повторять всё, что уже умеет TCP, если нет причины: готовая реализация надёжнее.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | порты, TCP и UDP на сокетах, рукопожатие, поток байтов |
| [2. Продвинутая теория](advanced.ru.md) | окно и скорость, повторная передача, состояния и TIME_WAIT, алгоритм Нейгла, надёжность поверх UDP |
| [3. Экспертная теория](expert.ru.md) | заголовки TCP и UDP, опции, состояния, подвохи, вопросы с собеседований |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | не создан — `/learn networks 03-tcp-and-udp level 5` |
| 6. Тесты | не создан — `/learn networks 03-tcp-and-udp level 6` |

## Связанные материалы

- Пререквизиты: [Уровни и модели](../01-layers-and-model/overview.ru.md), [IP и маршрутизация](../02-ip-and-routing/overview.ru.md)
- Дальше: [DNS](../04-dns/overview.ru.md); [HTTP](../05-http/overview.ru.md), [программирование сокетов](../08-sockets/overview.ru.md) и [управление перегрузкой](../10-congestion-control/overview.ru.md) (в дорожной карте [трека](../../overview.ru.md)); [диагностика и сетевая безопасность](../12-troubleshooting-and-security/overview.ru.md)
- В других треках: [операционные системы](../../../operating-systems/overview.ru.md), [Linux](../../../linux/overview.ru.md), [Python](../../../python/overview.ru.md)
