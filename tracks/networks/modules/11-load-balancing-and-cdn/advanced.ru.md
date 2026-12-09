---
title: "Балансировка, прокси и CDN: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 11-load-balancing-and-cdn
part: 2
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Балансировка, прокси и CDN: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Обратный прокси

**Обратный прокси** (reverse proxy) стоит перед серверами приложения и обращается к ним от имени клиентов; клиент о бэкендах не знает. Помимо балансировки он обычно: терминирует [TLS](../06-tls/overview.ru.md) (сертификаты хранятся в одном месте), сжимает ответы, кэширует, ограничивает частоту запросов, защищает бэкенды от медленных клиентов (прокси быстро принимает запрос и ответ, а медленный клиент не занимает рабочий поток приложения), переписывает заголовки. Примеры: NGINX, HAProxy, Envoy, YARP (для .NET, см. [YARP](../../../system-design/libraries/yarp/overview.ru.md)). Примеры из [основ](basics.ru.md) показывают оба режима: L7 (разбор HTTP) и L4 (пересылка байтов).

## Консистентный хэш

Если выбирать сервер как `хэш(ключ) mod N`, то при изменении `N` почти все ключи переезжают на другие серверы: кэши разом «остывают», а шарды перераспределяются. **Консистентный хэш** размещает серверы на кольце (каждый — множеством виртуальных точек), а ключ достаётся ближайшему серверу по часовой стрелке. При добавлении сервера переезжает лишь доля ключей порядка `1/N`:

```python
import bisect
import hashlib


def h(text):
    return int(hashlib.sha256(text.encode()).hexdigest()[:12], 16)


class Ring:
    """Consistent hash ring: each server owns many points (virtual nodes) on a circle."""

    def __init__(self, servers, vnodes=100):
        self.points = sorted((h(f"{s}#{i}"), s) for s in servers for i in range(vnodes))
        self.keys = [p for p, _ in self.points]

    def server_for(self, key):
        i = bisect.bisect(self.keys, h(key)) % len(self.points)    # the next point clockwise
        return self.points[i][1]


keys = [f"user-{i}" for i in range(10_000)]
old = Ring(["a", "b", "c"])
new = Ring(["a", "b", "c", "d"])
moved_ring = sum(old.server_for(k) != new.server_for(k) for k in keys) / len(keys)

# the naive way: server = hash(key) mod N
mod = lambda k, n: ["a", "b", "c", "d"][h(k) % n]
moved_mod = sum(mod(k, 3) != mod(k, 4) for k in keys) / len(keys)
print(f"adding a 4th server moves {moved_ring:.0%} of keys with a ring, {moved_mod:.0%} with hash mod N")
```

```text
adding a 4th server moves 25% of keys with a ring, 75% with hash mod N
```

При добавлении четвёртого сервера кольцо переместило 25% ключей (ровно столько, сколько он забрал), а `mod N` — 75%. Виртуальные точки (здесь 100 на сервер) выравнивают нагрузку. Этот приём используют кэши (Memcached-клиенты), шардирование и распределённые хранилища.

## Проверки здоровья и слив соединений

Кроме проверок активных (балансировщик сам опрашивает), бывают **пассивные**: сервер временно исключают после нескольких ошибок в реальных запросах. Перед выключением сервера для обновления его **сливают** (connection draining): новых запросов не отправляют, а текущим дают завершиться:

```python
# a connection-draining model: stop sending NEW requests, let the running ones finish
active, pool = {"a": 3, "b": 2}, {"a", "b"}
pool.discard("a")                                # a is being drained
print("new requests go to:", sorted(pool), "| a still serves", active["a"], "requests")
active["a"] = 0
print("a can be stopped:", active["a"] == 0)
```

```text
new requests go to: ['b'] | a still serves 3 requests
a can be stopped: True
```

Слив нужен и при масштабировании вниз; без него пользователи видят обрывы. Для долгих соединений (WebSocket) задают предельное время слива.

## Заголовки прокси

Прокси подменяет адрес клиента своим, и бэкенд видит только адрес прокси. Настоящий адрес передаётся в заголовках `X-Forwarded-For` (де-факто) или `Forwarded` ([RFC 7239](https://www.rfc-editor.org/rfc/rfc7239)); схема исходного запроса — в `X-Forwarded-Proto`. Каждый прокси дописывает в список адрес своего собеседника. Подвох: клиент сам может прислать любой `X-Forwarded-For`, поэтому доверять можно только записям, добавленным **своими** прокси:

```python
def client_ip(xff_header, peer, trusted_proxies):
    """Walk X-Forwarded-For from the right and skip our own proxies; the first other address is the client."""
    chain = [a.strip() for a in xff_header.split(",") if a.strip()] + [peer]
    for address in reversed(chain):
        if address not in trusted_proxies:
            return address
    return chain[0]


# an attacker sends a fake header; our proxy (10.0.0.1) appends the real peer address
header = "1.2.3.4, 198.51.100.9"                 # "1.2.3.4" was forged by the client
print(client_ip(header, "10.0.0.1", {"10.0.0.1"}))
print(header.split(",")[0])                       # trusting the left-most entry is the classic bug
```

```text
198.51.100.9
1.2.3.4
```

Левая запись принадлежит клиенту и может быть подделана, поэтому берут первый справа адрес, который не принадлежит доверенному прокси.

## CDN

**CDN** хранит копии ответов на множестве **пограничных узлов** (edge) рядом с пользователями. Запрос проходит так: клиент попадает на ближайший узел; если в кэше есть свежий ответ, он отдаётся сразу (**hit**), иначе узел запрашивает **источник** (origin) и сохраняет ответ (**miss**). Что кэшируется и на какой срок, определяют заголовки `Cache-Control`, `ETag`, `Vary` (см. [REST как архитектурный стиль](../../../software-design/modules/15-rest-architecture/advanced.ru.md)) и настройки CDN. Модель узла со сроком жизни 60 секунд:

```python
class EdgeCache:
    """An edge node: serves from memory until the TTL ends, otherwise asks the origin."""

    def __init__(self, origin, ttl):
        self.origin, self.ttl, self.store, self.now = origin, ttl, {}, 0
        self.hits = self.misses = 0

    def get(self, url):
        entry = self.store.get(url)
        if entry and self.now - entry[1] < self.ttl:
            self.hits += 1
            return entry[0]
        self.misses += 1                                  # miss or expired: go to the origin
        value = self.origin(url)
        self.store[url] = (value, self.now)
        return self.store[url][0]


origin_calls = []
edge = EdgeCache(lambda url: origin_calls.append(url) or f"content of {url}", ttl=60)
for second, url in [(0, "/a.css"), (10, "/a.css"), (20, "/b.js"), (30, "/a.css"), (70, "/a.css"), (75, "/b.js")]:
    edge.now = second
    edge.get(url)
print(f"hits={edge.hits} misses={edge.misses} origin requests={len(origin_calls)}")
print(f"hit ratio {edge.hits / (edge.hits + edge.misses):.0%}")
```

```text
hits=3 misses=3 origin requests=3
hit ratio 50%
```

Из шести запросов три обслужены из кэша; запрос `/a.css` в момент 70 увидел устаревшую запись и пошёл к источнику. Показатель **hit ratio** (доля попаданий) главный для CDN: чем выше, тем меньше нагрузка на источник. Ключ кэша обычно включает адрес и значения заголовков из `Vary`; лишние параметры в адресе (метки рекламы) снижают hit ratio.

## Как запрос попадает на ближайший узел

- **DNS-направление:** авторитетный DNS отвечает разными адресами в зависимости от места клиента или запроса ([DNS](../04-dns/overview.ru.md)); точность ограничена тем, что DNS видит адрес резолвера, а не клиента.
- **Anycast:** один и тот же IP-адрес анонсируется из многих мест, и маршрутизация ([IP и маршрутизация](../02-ip-and-routing/overview.ru.md)) направляет клиента по кратчайшему пути. Если узел перестаёт анонсировать адрес, трафик переходит к следующему:

```python
# one IP address announced from several sites; routers pick the shortest path (here: fewest hops)
hops_from = {
    "Yerevan": {"Frankfurt": 4, "Singapore": 9, "Virginia": 8},
    "Tokyo": {"Frankfurt": 9, "Singapore": 5, "Virginia": 10},
    "Boston": {"Frankfurt": 7, "Singapore": 12, "Virginia": 3},
}
for client, sites in hops_from.items():
    print(client, "->", min(sites, key=sites.get))

# if a site stops announcing the address, traffic shifts to the next closest one
down = dict(hops_from["Yerevan"])
del down["Frankfurt"]
print("Yerevan, Frankfurt down ->", min(down, key=down.get))
```

```text
Yerevan -> Frankfurt
Tokyo -> Singapore
Boston -> Virginia
Yerevan, Frankfurt down -> Virginia
```

Anycast удобен для DNS и CDN, а с TCP требует осторожности: при смене маршрута посреди соединения пакеты могут попасть на другой узел, поэтому долгие соединения иногда привязывают другими средствами.

## Лучшие практики

- Балансировщик дублируйте; общий адрес — через виртуальный IP, DNS или anycast.
- Проверки здоровья делайте глубокими, но быстрыми, и разделяйте «жив» (liveness) и «готов принимать трафик» (readiness).
- Задавайте таймауты и ограниченное число повторов: повтор неидемпотентного запроса опасен (см. [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)).
- Не доверяйте `X-Forwarded-For` от неизвестных источников; прокси на границе должен перезаписывать заголовок, а не дописывать к клиентскому.
- Для CDN разделяйте статику (долгий `max-age`, версионированные имена) и динамику (`no-cache` + `ETag`).
- Следите за hit ratio, временем ответа источника и долей ошибок `5xx` на узлах.

## Частые ошибки

- ❌ `хэш mod N` для кэшей → ✅ консистентный хэш.
- ❌ Кэшировать в CDN ответы с персональными данными без `Vary`/ключа → ✅ `Cache-Control: private` или `no-store`.
- ❌ Резкое выключение сервера → ✅ слив соединений.
- ❌ Лавина запросов к источнику при истечении популярного объекта → ✅ объединение запросов и «устаревший, но отдавать, пока обновляется» (подробнее в [экспертной теории](expert.ru.md)).
- ❌ Балансировать долгоживущие соединения «по кругу» без учёта числа соединений → ✅ наименьшее число соединений.

## Сравнение с другими технологиями

- В [Kubernetes](../../../kubernetes/modules/06-services/overview.ru.md) за балансировку между подами отвечает Service (L4), а за L7-маршрутизацию — Ingress или Gateway API ([Ingress](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.ru.md)).
- В облаках балансировщики бывают L4 и L7 как управляемые сервисы; принципы те же.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [DNS](../04-dns/overview.ru.md), [TLS](../06-tls/overview.ru.md), [кэширование в system design](../../../system-design/modules/03-caching/overview.ru.md)

## Источники

- [Karger et al., Consistent Hashing and Random Trees (1997)](https://dl.acm.org/doi/10.1145/258533.258660)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 4786: Operation of Anycast Services](https://www.rfc-editor.org/rfc/rfc4786)
- [NGINX: HTTP Load Balancing](https://docs.nginx.com/nginx/admin-guide/load-balancer/http-load-balancer/)
