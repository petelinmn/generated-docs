---
title: "Квиз: TCP и UDP"
lang: ru
track: networks
kind: module
doc: quiz
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Квиз: TCP и UDP

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что однозначно определяет TCP-соединение?

- A) только порт назначения
- B) IP и порт источника, IP и порт назначения
- C) только IP-адреса
- D) MAC-адреса

<details><summary>Ответ</summary>

**B.** Четвёрка адресов и портов. Поэтому тысячи клиентов подключаются к одному порту 443: у каждого своя четвёрка.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что произойдёт при подключении по TCP к порту, на котором никто не слушает?

- A) соединение зависнет навсегда
- B) придёт RST и connect сразу завершится отказом
- C) данные будут доставлены позже
- D) соединение установится, но данные потеряются

<details><summary>Ответ</summary>

**B.** В ответ на SYN ядро присылает RST; в Python это `ConnectionRefusedError`. (Если пакеты молча отбрасывает межсетевой экран, будет тайм-аут.)
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
import socket
import threading

srv = socket.socket()
srv.bind(("127.0.0.1", 0))
srv.listen()

def serve():
    conn, _ = srv.accept()
    with conn:
        conn.sendall(b"ab")
        conn.sendall(b"cd")

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(srv.getsockname())
buf = b""
while len(buf) < 4:
    buf += cli.recv(4 - len(buf))
print(buf)
cli.close()
t.join()
srv.close()
```

<details><summary>Ответ</summary>

```text
b'abcd'
```

TCP — поток байтов: цикл собирает ровно четыре байта, независимо от того, сколькими сегментами они пришли.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какие сегменты составляют тройное рукопожатие?

- A) SYN, ACK, FIN
- B) SYN, SYN-ACK, ACK
- C) SYN, ACK, ACK
- D) ACK, SYN, FIN

<details><summary>Ответ</summary>

**B.** Клиент шлёт SYN, сервер отвечает SYN-ACK, клиент подтверждает ACK.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какова максимальная скорость одного TCP-соединения при окне 65535 байт и RTT 50 мс?

- A) около 10,5 Мбит/с
- B) около 105 Мбит/с
- C) 1 Гбит/с
- D) не ограничена

<details><summary>Ответ</summary>

**A.** `65535 × 8 / 0,05` ≈ 10,5 Мбит/с, независимо от ширины канала. Для быстрых каналов нужен масштаб окна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что выведет код?

```python
def go_back_n(n_packets, window, lost):
    base, log, lost = 0, [], set(lost)
    while base < n_packets:
        sent = list(range(base, min(base + window, n_packets)))
        log.append(sent)
        acked = base
        for p in sent:
            if p in lost:
                lost.discard(p)
                break
            acked = p + 1
        base = acked
    return log

print(go_back_n(6, 3, {1}))
```

<details><summary>Ответ</summary>

```text
[[0, 1, 2], [1, 2, 3], [4, 5]]
```

Пакет 1 потерян: окно сдвигается до него, поэтому 1 и 2 отправлены повторно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выбери верные утверждения

- [ ] A) Подтверждения TCP кумулятивные: `ack = N` означает «получено всё до N−1»
- [ ] B) Алгоритм Нейгла включён по умолчанию
- [ ] C) UDP повторяет потерянные датаграммы
- [ ] D) Если буфер чтения меньше UDP-датаграммы, остаток отбрасывается

<details><summary>Ответ</summary>

**A, B, D.** C неверно: UDP ничего не повторяет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Для чего нужен `TIME_WAIT`?

- A) чтобы экономить память
- B) чтобы задержавшиеся пакеты старого соединения не попали в новое и можно было повторить последний ACK
- C) для шифрования
- D) для измерения RTT

<details><summary>Ответ</summary>

**B.** Сторона, закрывшая соединение первой, ждёт удвоенное максимальное время жизни сегмента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выведет код?

```python
import socket

rx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
rx.bind(("127.0.0.1", 0))
tx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
tx.sendto(b"two22", rx.getsockname())
print(rx.recvfrom(3)[0])
```

<details><summary>Ответ</summary>

```text
b'two'
```

Буфер в 3 байта меньше датаграммы: остаток `22` отбрасывается без ошибки.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Найди ошибку

```python
data = conn.recv(4)
length = int.from_bytes(data, "big")
```

Автор читает 4-байтовую длину сообщения (`conn` — принятое TCP-соединение).

<details><summary>Ответ</summary>

`recv(4)` может вернуть меньше четырёх байт: TCP не гарантирует совпадения границ. Нужен цикл `recv_exact`, который дочитывает до нужного числа байт и выбрасывает ошибку, если соединение закрыто раньше.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос

Сервис отвечает на мелкие запросы с задержкой около 40 мс, хотя сеть быстрая. Что подозреваешь и как проверишь?

<details><summary>Ключевые пункты ответа</summary>

- Взаимодействие алгоритма Нейгла и отложенных подтверждений получателя.
- Проверка: у клиента и сервера выставлен ли `TCP_NODELAY`; снимок трафика (паузы перед ответом).
- Решение: включить `TCP_NODELAY`, не отправлять запрос и тело отдельными мелкими записями (собирать в один вызов).

</details>
