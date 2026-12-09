---
title: "Балансировка, прокси и CDN: основы"
lang: ru
track: networks
kind: module
doc: basics
slug: 11-load-balancing-and-cdn
part: 1
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Балансировка, прокси и CDN: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [HTTP](../05-http/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Если сервис работает на одном сервере, его мощность ограничена этим сервером, а отказ сервера означает простой. Несколько серверов решают обе проблемы, но клиентам нужен один адрес и кто-то, кто распределит запросы и заметит, что сервер вышел из строя. Это и делает балансировщик нагрузки. Вертикальное и горизонтальное масштабирование в целом разобрано в [масштабируемости и балансировке](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md), здесь — сетевая сторона.

## Алгоритмы распределения

| Алгоритм | Как выбирает сервер | Когда подходит |
|---|---|---|
| По кругу (round robin) | серверы по очереди | однородные серверы и запросы |
| Взвешенный | чем больше вес, тем чаще | серверы разной мощности |
| Наименьшее число соединений | у кого меньше активных запросов | запросы разной длительности |
| Хэш адреса клиента (IP hash) | один клиент — один сервер | нужна «прилипчивость» без cookie |
| Консистентный хэш | ключ определяет сервер, при смене пула переезжает мало ключей | кэши, шардированные хранилища ([продвинутая теория](advanced.ru.md)) |

```python
import hashlib
from collections import Counter
from itertools import cycle

servers = ["a", "b", "c"]

# round robin: take servers in turn
rr = cycle(servers)
print(Counter(next(rr) for _ in range(9)))

# weighted round robin: a server with weight 3 gets three turns for one of the others
weighted = cycle([s for s, w in {"a": 3, "b": 1, "c": 1}.items() for _ in range(w)])
print(Counter(next(weighted) for _ in range(10)))

# least connections: send the request to the server with the fewest active requests
active = {"a": 5, "b": 2, "c": 7}
print(min(active, key=active.get))

# IP hash: the same client address always lands on the same server (while the pool is unchanged)
def by_ip(ip):
    return servers[int(hashlib.sha256(ip.encode()).hexdigest(), 16) % len(servers)]


print(by_ip("203.0.113.7") == by_ip("203.0.113.7"), by_ip("203.0.113.7") in servers)
```

```text
Counter({'a': 3, 'b': 3, 'c': 3})
Counter({'a': 6, 'b': 2, 'c': 2})
b
True True
```

Круговое распределение даёт по три запроса, взвешенное с весами 3:1:1 — шесть, два и два из десяти. Наименьшее число соединений выбирает сервер `b`, у которого сейчас две активные операции. Хэш адреса всегда отправляет одного клиента на один и тот же сервер, пока набор серверов не изменился.

## Проверки здоровья

Балансировщик периодически проверяет серверы: открывает TCP-соединение (**L4-проверка**) или запрашивает адрес вроде `/healthz` и ожидает `200` (**L7-проверка**). Чтобы единичный сбой не выводил сервер из пула, используют пороги: сервер считается неисправным после нескольких неудач подряд (`fall`) и возвращается после нескольких успехов (`rise`):

```python
class HealthChecker:
    """A server leaves the pool after `fall` failed checks in a row and returns after `rise` good ones."""

    def __init__(self, fall=3, rise=2):
        self.fall, self.rise = fall, rise
        self.healthy, self.streak = True, 0

    def observe(self, ok):
        if ok == self.healthy:
            self.streak = 0                      # the result confirms the current state
            return self.healthy
        self.streak += 1
        if self.streak >= (self.rise if not self.healthy else self.fall):
            self.healthy, self.streak = ok, 0
        return self.healthy


checker = HealthChecker()
results = [True, False, False, True, False, False, False, True, True, True]
print([("up" if checker.observe(ok) else "down") for ok in results])
```

```text
['up', 'up', 'up', 'up', 'up', 'up', 'down', 'down', 'up', 'up']
```

Три неудачи подряд вывели сервер из пула (шестая проверка), а возврат потребовал двух успешных проверок подряд. Одиночные сбои (вторая и третья проверки) состояние не изменили.

## L4 и L7

Балансировщик **уровня 4** (L4) работает с TCP-соединениями: видит адреса и порты, выбирает сервер и пересылает байты, не разбирая протокол. Это быстро и подходит для любого протокола ([TLS](../06-tls/overview.ru.md) проходит насквозь). Балансировщик **уровня 7** (L7) читает HTTP-запрос и может выбирать сервер по пути, заголовкам и cookie, терминировать TLS, переписывать заголовки и повторять неудачные запросы. L7-прокси на стандартной библиотеке: запросы на `/api/` он раздаёт двум серверам по кругу и добавляет заголовок `X-Forwarded-For`, а на остальные отвечает `404`; решение по пути возможно только потому, что прокси читает HTTP:

```python
import http.client
import json
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from itertools import cycle


def serve(handler):
    server = ThreadingHTTPServer(("127.0.0.1", 0), handler)
    threading.Thread(target=server.serve_forever, daemon=True).start()
    return server


def make_backend(name):
    class Backend(BaseHTTPRequestHandler):
        def do_GET(self):
            body = json.dumps({"backend": name, "path": self.path,
                               "x_forwarded_for": self.headers.get("X-Forwarded-For")}).encode()
            self.send_response(200)
            self.send_header("Content-Length", str(len(body)))
            self.end_headers()
            self.wfile.write(body)

        def log_message(self, *args):
            pass
    return serve(Backend)


backends = [make_backend("one"), make_backend("two")]
pool = cycle(b.server_address[1] for b in backends)


class Proxy(BaseHTTPRequestHandler):
    """An L7 reverse proxy: it reads the HTTP request, so it can route by path and add headers."""

    def do_GET(self):
        if not self.path.startswith("/api/"):
            self.send_error(404)                           # a decision only an L7 balancer can make
            return
        conn = http.client.HTTPConnection("127.0.0.1", next(pool))
        conn.request("GET", self.path, headers={"X-Forwarded-For": self.client_address[0]})
        upstream = conn.getresponse()
        data = upstream.read()
        conn.close()
        self.send_response(upstream.status)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def log_message(self, *args):
        pass


proxy = serve(Proxy)


def get(path):
    conn = http.client.HTTPConnection("127.0.0.1", proxy.server_address[1])
    conn.request("GET", path)
    resp = conn.getresponse()
    body = resp.read()
    conn.close()
    return resp.status, json.loads(body) if resp.status == 200 else None


print(get("/api/orders"))
print(get("/api/orders"))
print(get("/static/logo.png"))
```

```text
(200, {'backend': 'one', 'path': '/api/orders', 'x_forwarded_for': '127.0.0.1'})
(200, {'backend': 'two', 'path': '/api/orders', 'x_forwarded_for': '127.0.0.1'})
(404, None)
```

L4-прокси проще: он не знает, что внутри. Клиент отправляет байты любого протокола, а прокси копирует их на сервер и обратно:

```python
import socket
import threading


def relay(src, dst):
    """Copy bytes in one direction until the source closes; the proxy never parses them."""
    while data := src.recv(4096):
        dst.sendall(data)
    try:
        dst.shutdown(socket.SHUT_WR)
    except OSError:
        pass


def l4_proxy(listener, backend_addr):
    client, _ = listener.accept()
    backend = socket.create_connection(backend_addr)
    threading.Thread(target=relay, args=(client, backend), daemon=True).start()
    relay(backend, client)
    client.close(); backend.close()


def echo_upper(listener):
    conn, _ = listener.accept()
    with conn:
        while data := conn.recv(1024):
            conn.sendall(data.upper())


def listen():
    s = socket.socket()
    s.bind(("127.0.0.1", 0))
    s.listen()
    return s


backend_l, proxy_l = listen(), listen()
threading.Thread(target=echo_upper, args=(backend_l,), daemon=True).start()
threading.Thread(target=l4_proxy, args=(proxy_l, backend_l.getsockname()), daemon=True).start()

client = socket.create_connection(proxy_l.getsockname())
client.sendall(b"tls or any protocol: bytes are opaque to an L4 proxy")
client.shutdown(socket.SHUT_WR)
print(client.recv(4096))
```

```text
b'TLS OR ANY PROTOCOL: BYTES ARE OPAQUE TO AN L4 PROXY'
```

## Ошибки новичков

- ❌ Считать балансировщик «волшебным»: он сам может стать единой точкой отказа → ✅ дублировать его (пара с общим адресом, DNS, anycast).
- ❌ Выбирать «по кругу» при запросах разной длительности → ✅ наименьшее число соединений.
- ❌ Проверять здоровье только по открытому порту → ✅ проверять реальную работоспособность приложения (`/healthz` с проверкой зависимостей).
- ❌ Хранить сессию на одном сервере → ✅ общее хранилище сессий или токены.
- ❌ Брать адрес клиента из соединения за прокси → ✅ читать `X-Forwarded-For` у доверенного прокси.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [HTTP](../05-http/overview.ru.md), [TLS](../06-tls/overview.ru.md), [масштабируемость и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)

## Источники

- [NGINX: HTTP Load Balancing](https://docs.nginx.com/nginx/admin-guide/load-balancer/http-load-balancer/)
- [HAProxy: Configuration Manual](https://docs.haproxy.org/)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
