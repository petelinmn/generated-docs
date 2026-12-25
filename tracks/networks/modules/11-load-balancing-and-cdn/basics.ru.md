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
updated: 2026-12-24
---

# Балансировка, прокси и CDN: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [HTTP](../05-http/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

[Модуль 05](../05-http/basics.ru.md) показал запрос и ответ, [модуль 10](../10-congestion-control/basics.ru.md) — что расстояние (RTT) ограничивает скорость. Один сервер ограничен по мощности и надёжности, а далёкие пользователи получают большую задержку. Балансировщик и CDN решают обе задачи. К концу модуля читатель умеет:

- выбрать алгоритм распределения запросов;
- объяснить проверки здоровья и разницу между балансировкой на уровнях L4 и L7;
- понимать согласованное хеширование;
- оценить эффект кэша и CDN.

## Модель: распорядитель очереди и склады поблизости

**Балансировщик нагрузки** (load balancer) принимает запросы по одному адресу и распределяет их по группе серверов. Он решает две задачи: масштабирование (больше серверов — больше запросов) и отказоустойчивость (упавший сервер исключается). Алгоритмы: по кругу (round robin), по наименьшему числу соединений, с учётом весов, по хешу (чтобы один клиент или ключ попадал на один сервер). **Проверка здоровья** (health check) периодически опрашивает серверы и выводит неработающие из ротации. **L4**-балансировщик смотрит на адреса и порты ([модуль 03](../03-tcp-and-udp/basics.ru.md)), **L7** — на содержимое HTTP (путь, заголовки, cookie). **CDN** (content delivery network) — сеть кэширующих серверов по миру: статический контент отдаётся с ближайшего узла, а к исходному серверу (origin) идут только промахи.

```mermaid
flowchart LR
  U["пользователи"] --> LB["балансировщик<br/>L4 / L7"]
  LB --> A["сервер a"]
  LB --> B["сервер b"]
  LB --> C["сервер c"]
  U2["пользователь далеко"] --> E["узел CDN<br/>(кэш)"]
  E -->|промах| O["исходный сервер"]
```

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

## Подготовка к сценарию

Нужен Python 3.12 или новее; библиотеки не требуются (`hashlib`, `bisect`, `collections`). Запуск: `python app.py`. Все четыре опыта — модели без сети; числа детерминированы.

## Сценарий: три сервера, отказ одного, кластер кэшей и CDN

Четыре опыта на моделях. Первый: 24 запроса, каждый третий в девять раз тяжелее, распределяются по трём серверам по кругу и по наименьшей нагрузке. Второй: проверка здоровья исключает упавший сервер. Третий: на какой сервер попадает ключ кэша, если число серверов растёт (хеш по модулю и кольцо согласованного хеширования). Четвёртый: доля запросов, которую обслуживает кэш на границе (как CDN) при перекошенной популярности объектов.

`app.py`:

```python
import bisect
import hashlib
from collections import OrderedDict

# --- 1. Distributing requests: every third request is heavy ------------------
COSTS = [1, 1, 9] * 8                 # 24 requests; the heavy ones are 9 times costlier

def round_robin(costs, servers=3):
    load = [0] * servers
    for i, c in enumerate(costs):
        load[i % servers] += c
    return load

def least_loaded(costs, servers=3):
    load = [0] * servers
    for c in costs:
        load[load.index(min(load))] += c    # an approximation of "least connections"
    return load

print("round robin   load per server:", round_robin(COSTS))
print("least loaded  load per server:", least_loaded(COSTS))

# --- 2. A health check removes a failed server ------------------------------
def spread(requests, healthy):
    counts = {s: 0 for s in healthy}
    for i in range(requests):
        counts[healthy[i % len(healthy)]] += 1
    return counts

print("3 healthy:", spread(30, ["a", "b", "c"]))
print("b failed :", spread(30, ["a", "c"]))

# --- 3. Which server holds which key? hash mod N vs consistent hashing ------
def h(text):
    return int(hashlib.md5(text.encode()).hexdigest(), 16)

def mod_owner(key, servers):
    return servers[h(key) % len(servers)]

class Ring:
    def __init__(self, servers, replicas=100):
        self.points = sorted((h(f"{s}#{i}"), s) for s in servers for i in range(replicas))
        self.keys = [p for p, _ in self.points]

    def owner(self, key):
        i = bisect.bisect(self.keys, h(key)) % len(self.points)
        return self.points[i][1]

KEYS = [f"user:{i}" for i in range(2000)]
four = ["s1", "s2", "s3", "s4"]
five = four + ["s5"]
moved_mod = sum(mod_owner(k, four) != mod_owner(k, five) for k in KEYS) / len(KEYS)
r4, r5 = Ring(four), Ring(five)
moved_ring = sum(r4.owner(k) != r5.owner(k) for k in KEYS) / len(KEYS)
print(f"keys that move when a 5th server is added: hash mod N {moved_mod:.0%}, ring {moved_ring:.0%}")

# --- 4. A cache in front of the origin ----------------------------------------
def stream(n=1000):
    """Skewed popularity: small numbers are requested far more often."""
    return [1 + int(100 * ((i * 7919 % 1000) / 1000) ** 3) for i in range(n)]

def hit_ratio(requests, capacity):
    cache, hits = OrderedDict(), 0
    for key in requests:
        if key in cache:
            hits += 1
            cache.move_to_end(key)
        else:
            cache[key] = True
            if len(cache) > capacity:
                cache.popitem(last=False)       # evict the least recently used
    return hits / len(requests)

reqs = stream()
print("distinct objects:", len(set(reqs)))
for cap in (5, 20, 50):
    ratio = hit_ratio(reqs, cap)
    print(f"cache of {cap:2} objects: hit ratio {ratio:.0%}, origin gets {1 - ratio:.0%} of requests")
```

```text
round robin   load per server: [8, 8, 72]
least loaded  load per server: [31, 33, 24]
3 healthy: {'a': 10, 'b': 10, 'c': 10}
b failed : {'a': 15, 'c': 15}
keys that move when a 5th server is added: hash mod N 81%, ring 16%
distinct objects: 100
cache of  5 objects: hit ratio 13%, origin gets 87% of requests
cache of 20 objects: hit ratio 30%, origin gets 70% of requests
cache of 50 objects: hit ratio 70%, origin gets 30% of requests
```

### Разбор

- Распределение по кругу дало нагрузку `[8, 8, 72]`: период тяжёлых запросов совпал с числом серверов, и все тяжёлые попали на третий сервер. Выбор менее загруженного сервера выровнял нагрузку: `[31, 33, 24]`. Алгоритм «по кругу» считает запросы, а не их стоимость, поэтому при неравных запросах нужен учёт нагрузки.
- После проверки здоровья распределение по двум живым серверам стало `{'a': 15, 'c': 15}`: трафик упавшего сервера перешёл на остальных, а пользователи не увидели ошибок. Остальные серверы должны выдерживать добавленную нагрузку.
- При добавлении пятого сервера хеш по модулю переместил 81% ключей, а кольцо — 16% (теоретически около 1/5): почти весь кэш хеша по модулю становится ненужным, а кольцо сохраняет большую часть. Ключи на кольце привязываются к ближайшей точке сервера; множество «виртуальных узлов» (по 100 на сервер) выравнивает доли.
- Кэш на 50 из 100 объектов отдаёт 70% запросов, на 20 — 30%, на 5 — 13%: при перекошенной популярности небольшой кэш снимает значительную нагрузку, но прирост убывает. Остальные запросы идут на исходный сервер (origin).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| одинаковые короткие запросы | по кругу | сложные алгоритмы без нужды |
| запросы разной стоимости, долгие соединения | по наименьшему числу соединений или нагрузке | по кругу |
| состояние в памяти сервера (сессия) | привязка по хешу или внешнее хранилище сессий | случайное распределение |
| кластер кэшей, шардированная БД | согласованное хеширование | хеш по модулю числа серверов |
| маршрутизация по пути, заголовку, A/B | L7-балансировщик | L4 |
| максимальная скорость на уровне TCP, не-HTTP протоколы | L4-балансировщик | L7: лишние накладные расходы |
| статика, видео, глобальная аудитория | CDN | один сервер в одном регионе |

Сравнение с аналогами: L4 быстрее и проще, но не видит содержимое; L7 гибче (маршрутизация, завершение TLS, сжатие, ограничения скорости), но дороже по ресурсам. Хеш по модулю прост, но при изменении числа серверов перемещает почти все ключи; согласованное хеширование перемещает долю порядка 1/N. CDN снижает задержку и нагрузку на origin, но вводит проблему устаревания кэша (TTL, инвалидация). Те же идеи лежат в основе Ingress и Service в [Kubernetes](../../../kubernetes/overview.ru.md), а схемы масштабирования — в треке [проектирования систем](../../../system-design/overview.ru.md).

## Попробуйте сами

1. Замените `COSTS` на `[1, 1, 1, 9] * 6`. Какая нагрузка у круга и у наименьшей нагрузки?
2. Задайте `Ring(..., replicas=1)`. Как распределятся ключи между пятью серверами?
3. Увеличьте кэш до 100 объектов. Какова доля попаданий и почему не 100%?

<details>
<summary>Ответы</summary>

1. Круг даст `[24, 24, 24]`: период 4 не кратен числу серверов 3, тяжёлые запросы распределились равномерно, а наименьшая нагрузка даст `[21, 24, 27]`. Результат круга зависит от случайного совпадения периодов, а не от алгоритма.
2. Ключи распределятся неравномерно: от 56 до 576 на сервер при 2000 ключей (при 100 виртуальных узлах — от 329 до 459). Мало точек на кольце дают большие различия долей.
3. 90%: все 100 объектов помещаются, но каждый объект хотя бы раз запрашивается впервые (промах) — это 100 из 1000 запросов.

</details>

## Итоги

- Балансировщик распределяет запросы и исключает упавшие серверы по проверкам здоровья.
- Алгоритм «по кругу» не учитывает стоимость запросов; при неравных запросах нужен учёт нагрузки.
- L4 видит адреса и порты, L7 — содержимое HTTP; L7 гибче и дороже.
- Согласованное хеширование перемещает при смене числа серверов долю порядка 1/N ключей, хеш по модулю — почти все.
- Кэш на границе (CDN) снижает нагрузку на origin и задержку; остаётся вопрос свежести данных.

**Дальше:** что делать, когда сеть не работает как задумано, — диагностика и безопасность в [модуле 12](../12-troubleshooting-and-security/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [HTTP](../05-http/overview.ru.md), [TLS](../06-tls/overview.ru.md), [масштабируемость и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)

## Источники

- [NGINX: HTTP Load Balancing](https://docs.nginx.com/nginx/admin-guide/load-balancer/http-load-balancer/)
- [HAProxy: Configuration Manual](https://docs.haproxy.org/)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
