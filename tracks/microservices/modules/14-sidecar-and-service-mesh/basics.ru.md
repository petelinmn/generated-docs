---
title: "Sidecar и service mesh: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Sidecar и service mesh: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В модулях про устойчивость ([06 · Устойчивость](../06-resilience/overview.ru.md)), безопасность ([10 · Безопасность](../10-security/overview.ru.md)) и наблюдаемость ([09 · Наблюдаемость](../09-observability/overview.ru.md)) каждый сервис должен уметь повторять вызовы, шифровать трафик и отдавать метрики. Если реализовывать всё это в каждом сервисе, получаются дублирование и расхождения. Модуль объясняет, как вынести эти задачи из кода. К концу модуля читатель умеет:

- объяснить паттерн sidecar и его выгоду;
- описать service mesh: плоскость данных и плоскость управления;
- оценить цену mesh и решить, нужен ли он.

Из прошлых модулей нужны повторы и таймауты ([06 · Устойчивость](../06-resilience/overview.ru.md)), mTLS ([10 · Безопасность](../10-security/overview.ru.md)), метрики и трассировка ([09 · Наблюдаемость](../09-observability/overview.ru.md)).

## Проблема: одни и те же задачи в каждом сервисе

Аналогия: у каждого отдела компании свой секретарь, который отправляет почту, ведёт журнал и проверяет пропуска. Дорого, и у каждого свои порядки. Лучше общая служба, но близко к отделу.

Все сервисы нуждаются в одном и том же: повторы, таймауты, шифрование, метрики, маршрутизация. Реализация в библиотеке работает, пока язык один; при десятке языков библиотеки приходится поддерживать десять раз, а обновление политики требует пересборки всех сервисов.

## Sidecar

**Sidecar** (дословно «коляска мотоцикла») — отдельный процесс рядом с экземпляром сервиса (в том же поде, [Kubernetes](../../../kubernetes/overview.ru.md)). Он перехватывает входящий и исходящий трафик сервиса и выполняет сквозные задачи. Сервис говорит только с локальным прокси.

```mermaid
flowchart LR
    subgraph Pod A
      A[Сервис заказов] --> SA[Sidecar]
    end
    subgraph Pod B
      SB[Sidecar] --> B[Сервис оплаты]
    end
    SA -->|mTLS, повторы, метрики| SB
```

```python
# Sidecar: a proxy next to the service handles retries and telemetry, so the service code stays plain.
import random
random.seed(5)

class Payment:                              # business code: knows nothing about retries or metrics
    def __init__(self): self.calls = 0
    def charge(self, amount):
        self.calls += 1
        if random.random() < 0.4:
            raise ConnectionError("temporary failure")
        return f"charged {amount}"

class Sidecar:                              # cross-cutting concerns live here
    def __init__(self, target, retries=3):
        self.target, self.retries = target, retries
        self.metrics = {"requests": 0, "retries": 0, "errors": 0}
    def call(self, method, *args):
        self.metrics["requests"] += 1
        for attempt in range(self.retries + 1):
            try:
                return getattr(self.target, method)(*args)
            except ConnectionError:
                if attempt < self.retries:
                    self.metrics["retries"] += 1
        self.metrics["errors"] += 1
        return "failed"

svc = Payment()
proxy = Sidecar(svc)
results = [proxy.call("charge", 10) for _ in range(20)]
print("ok:", sum(r.startswith("charged") for r in results), "of 20")
print("sidecar metrics:", proxy.metrics)
print("service saw calls:", svc.calls)
```

Вывод:

```text
ok: 20 of 20
sidecar metrics: {'requests': 20, 'retries': 12, 'errors': 0}
service saw calls: 32
```

### Разбор

- Сервис оплаты `Payment` содержит только бизнес-логику и иногда падает (`temporary failure`).
- `Sidecar` повторяет вызов до трёх раз и считает метрики. Все 20 вызовов завершились успешно, хотя сервис увидел 32 вызова: 12 из них — повторы (`retries: 12`).
- Код оплаты не менялся: повторы и метрики вынесены наружу. Если политику повторов изменить, пересобирать оплату не нужно.
- Оборотная сторона: повторы множат нагрузку на сервис (32 вызова вместо 20): правила из модуля [06 · Устойчивость](../06-resilience/overview.ru.md) про шторм повторов применимы и к прокси.

## Service mesh

Один sidecar — паттерн. Когда такие прокси стоят у всех сервисов и ими управляет общий компонент, получается **service mesh** (сервисная сетка). Она состоит из двух частей:

- **плоскость данных** (data plane): прокси рядом с сервисами, через них идёт весь трафик;
- **плоскость управления** (control plane): компонент, который знает все прокси и раздаёт им политики.

```python
# Service mesh control plane: one policy change reaches every sidecar without redeploying services.
class Sidecar:
    def __init__(self, name): self.name, self.policy = name, {"retries": 1, "mtls": False}
    def apply(self, policy): self.policy = {**self.policy, **policy}

class ControlPlane:
    def __init__(self): self.proxies = []
    def register(self, proxy): self.proxies.append(proxy)
    def push(self, policy):
        for p in self.proxies:
            p.apply(policy)

cp = ControlPlane()
fleet = [Sidecar(n) for n in ("orders", "stock", "payment", "shipping")]
for s in fleet:
    cp.register(s)
print("before:", [(s.name, s.policy["mtls"], s.policy["retries"]) for s in fleet][:2], "...")
cp.push({"mtls": True})                      # enable mTLS everywhere
cp.push({"retries": 3})
print("after :", [(s.name, s.policy["mtls"], s.policy["retries"]) for s in fleet][:2], "...")
print("all mtls:", all(s.policy["mtls"] for s in fleet), "| proxies updated:", len(fleet))
```

Вывод:

```text
before: [('orders', False, 1), ('stock', False, 1)] ...
after : [('orders', True, 3), ('stock', True, 3)] ...
all mtls: True | proxies updated: 4
```

### Разбор

- Сначала у прокси нет mTLS и один повтор.
- Одно обращение к плоскости управления (`push`) включило mTLS и установило три повтора у всех четырёх прокси (`proxies updated: 4`). Сервисы не пересобирались и не перезапускались.
- Это главная выгода mesh: политика безопасности и трафика меняется централизованно. Примеры реализаций: Istio, Linkerd.

## Цена

Mesh не бесплатен.

```python
# The price of a sidecar: every call passes two extra proxies (client side and server side).
PROXY_MS = 1.5          # assumed added latency per proxy hop, measure it in your own mesh
APP_MS = 20             # time spent in the service itself

def chain_latency(services, mesh):
    hops = services - 1                      # calls between services
    network = hops * (2 * PROXY_MS if mesh else 0)
    return services * APP_MS + network

for n in (2, 5, 10):
    plain, meshed = chain_latency(n, False), chain_latency(n, True)
    print(f"{n:2} services: without mesh {plain:5.1f} ms, with mesh {meshed:5.1f} ms (+{meshed - plain:.1f})")
sidecars, mem = 200, 50
print(f"{sidecars} pods x {mem} MB sidecar = {sidecars * mem / 1024:.1f} GB extra memory")
```

Вывод:

```text
 2 services: without mesh  40.0 ms, with mesh  43.0 ms (+3.0)
 5 services: without mesh 100.0 ms, with mesh 112.0 ms (+12.0)
10 services: without mesh 200.0 ms, with mesh 227.0 ms (+27.0)
200 pods x 50 MB sidecar = 9.8 GB extra memory
```

### Разбор

- Каждый вызов между сервисами проходит два дополнительных прокси (на стороне клиента и сервера). При допущении 1,5 мс на прокси цепочка из 10 сервисов получает +27 мс (с 200 до 227 мс). Значения задержки предположительные: в реальной сетке их измеряют.
- Каждый экземпляр получает свой прокси: 200 подов по 50 МБ дают около 9,8 ГБ дополнительной памяти.
- К этому добавляется сложность: ещё один слой, который нужно настраивать, обновлять и отлаживать.

## Сценарий: единая политика для двадцати сервисов

Магазин вырос до двадцати сервисов на трёх языках. Служба безопасности требует: весь трафик между сервисами шифруется, неудачные вызовы повторяются не более трёх раз, а каждый сервис отдаёт метрики в едином формате. Посмотрим, как это выглядит без mesh и с ним.

### Без mesh

Каждая команда подключает библиотеку своего языка. В трёх языках три разные библиотеки с разными настройками. Требование «не более трёх повторов» превращается в двадцать мест с настройками, и половина команд пропускает обновление. Через полгода выясняется, что в одном сервисе повторы вообще отключены, а в другом — десять попыток, и при сбое оплаты он создаёт шторм ([06 · Устойчивость](../06-resilience/overview.ru.md)). Чтобы включить шифрование, нужно собрать и выпустить все сервисы.

### С mesh

Рядом с каждым сервисом работает прокси, а плоскость управления хранит политику: «mTLS обязателен», «повторы не более трёх для идемпотентных вызовов», «метрики включены». Изменение политики — одно изменение в плоскости управления, которое доходит до всех прокси без пересборки сервисов. Наблюдаемость единая: все прокси отдают метрики одинаково ([09 · Наблюдаемость](../09-observability/overview.ru.md)).

### Что остаётся за сервисами

Mesh не знает бизнеса. Он не поймёт, безопасно ли повторять запрос на списание денег: это знает сервис ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)). Он не заменит авторизацию «клиент читает только свои заказы» ([10 · Безопасность](../10-security/overview.ru.md)). Он не передаст контекст трассы из входящего запроса в исходящий. Поэтому в сервисах остаются идемпотентность, авторизация и передача контекста.

### Как выбрать между библиотекой и mesh

| Вопрос | Склоняет к библиотеке | Склоняет к mesh |
|---|---|---|
| число сервисов | единицы | десятки и больше |
| число языков | один-два | много |
| команда платформы | нет | есть |
| требования к задержке | очень строгие | умеренные |
| частота смены политик | редко | часто |

### Что учесть при внедрении

- Измерить задержку и память до и после на реальном сервисе, а не по рекламным цифрам.
- Включать mesh постепенно: сначала один сервис или namespace, затем остальные.
- Продумать отказ плоскости управления: прокси должны продолжать работу с последней конфигурацией.
- Подготовить процедуру обновления прокси: оно требует перезапуска подов.
- Подготовить диагностику: ошибка может быть в приложении, прокси, политике или сертификате.

### Типичная последовательность

1. Включить сбор метрик через прокси (малый риск, большая польза).
2. Включить mTLS в режиме «разрешающий» (принимает и шифрованный, и обычный трафик).
3. Перейти в «строгий» режим, когда все сервисы под управлением mesh.
4. Добавить политики маршрутизации, повторов и таймаутов.
5. Использовать маршрутизацию по весам для канареечных выпусков ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)).

Такая лесенка снижает риск: каждый шаг можно остановить и вернуть.

## Когда использовать

| Ситуация | Подход |
|---|---|
| десятки сервисов на разных языках | service mesh |
| один-два языка, мало сервисов | библиотека в коде |
| нужен mTLS и политика для всех без правки кода | mesh |
| очень строгая задержка | библиотека или без прокси |
| не подходит: добавлять mesh «на всякий случай» | цена без выгоды |

Сравнение подходов:

| Критерий | Библиотека в коде | Sidecar-mesh | Шлюз на границе |
|---|---|---|---|
| поддержка многих языков | сложно | да | да (только вход) |
| централизованная политика | нет | да | частично |
| задержка и ресурсы | малые | выше | на одном узле |
| сложность эксплуатации | низкая | высокая | средняя |
| сервис-сервис трафик | да | да | нет |

Шлюз на границе — [05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md); платформа — [Kubernetes](../../../kubernetes/overview.ru.md).

## Попробуйте сами

1. В модели sidecar поставьте `retries=0`. Сколько вызовов закончится успехом?
2. Почему в модели цены задержка растёт на 3 мс для двух сервисов и на 27 мс для десяти?
3. Что изменится в механизме `push`, если добавить пятый прокси после рассылки?

<details><summary>Ответы</summary>

1. 14 из 20: без повторов ошибки сервиса доходят до клиента (6 ошибок); сервис получает ровно 20 вызовов.
2. Переходов между сервисами на один меньше, чем сервисов (1 и 9), и каждый добавляет два прокси по 1,5 мс: 3 и 27 мс.
3. Он получит политику только после следующего `push` (или при регистрации): плоскость управления должна выдавать политику вновь зарегистрированным прокси.

</details>

## Типичные ошибки новичков

- ❌ Внедрять mesh в системе из трёх сервисов.
- ❌ Складывать повторы в коде и в прокси: нагрузка умножается.
- ❌ Не измерить задержку и память прокси.
- ❌ Считать, что mesh заменяет авторизацию в сервисе.
- ❌ Не продумать отказ плоскости управления.

## Итоги

- Sidecar выносит сквозные задачи из кода в прокси рядом с сервисом.
- Service mesh = плоскость данных (прокси) + плоскость управления (политики).
- Политику меняют централизованно, без пересборки сервисов.
- Цена: задержка на переходах, память, сложность эксплуатации.
- Mesh оправдан при многих сервисах и языках.

**Дальше:** как развивать API и события, не ломая потребителей, — в модуле [15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md).

## Связанные материалы

- [Предыдущий модуль: миграция с монолита](../13-migration/overview.ru.md)
- Следующий модуль: [15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)
- [Устойчивость](../06-resilience/overview.ru.md)
- [Безопасность](../10-security/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Microsoft. Sidecar pattern](https://learn.microsoft.com/azure/architecture/patterns/sidecar)
- [Microsoft. Ambassador pattern](https://learn.microsoft.com/azure/architecture/patterns/ambassador)
- [Istio. What is Istio?](https://istio.io/latest/about/service-mesh/)
- [Linkerd. What is a service mesh?](https://linkerd.io/what-is-a-service-mesh/)
