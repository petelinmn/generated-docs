---
title: "Упражнения: Sidecar и service mesh"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Sidecar и service mesh

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Прокси с повторами

**Задача:** Реализуйте прокси, повторяющий вызов до 3 раз при `ConnectionError`. Сервис падает на первых двух попытках. Выведите результат и число вызовов сервиса.

**Ожидаемый результат:**

ok after 3 calls

<details><summary>Подсказка</summary>

Цикл по попыткам, перехват исключения, счётчик вызовов в сервисе.

</details>

<details><summary>Решение</summary>

```python
class Flaky:
    def __init__(self): self.calls = 0
    def work(self):
        self.calls += 1
        if self.calls <= 2:
            raise ConnectionError("temporary")
        return "ok"

def proxy_call(service, retries=3):
    for attempt in range(retries + 1):
        try:
            return service.work()
        except ConnectionError:
            if attempt == retries:
                raise

svc = Flaky()
print(proxy_call(svc), "after", svc.calls, "calls")
```

```text
ok after 3 calls
```

Код сервиса не знает о повторах: их выполняет прокси.

</details>

## 2. 🟡 Веса маршрутизации

**Задача:** Реализуйте маршрутизатор: 90 % запросов в версию v1, 10 % в v2 (каждый десятый запрос по счётчику). Для 100 запросов выведите число обращений к v2.

**Ожидаемый результат:**

v2 got 10 of 100

<details><summary>Подсказка</summary>

Счётчик запросов и остаток от деления на 10.

</details>

<details><summary>Решение</summary>

```python
def route(i, v2_every=10):
    return "v2" if i % v2_every == 0 else "v1"

counts = {"v1": 0, "v2": 0}
for i in range(1, 101):
    counts[route(i)] += 1
print(f"v2 got {counts['v2']} of 100")
```

```text
v2 got 10 of 100
```

Веса задаются политикой маршрутизации, а не кодом сервисов; так работает канарейка в mesh ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)).

</details>

## 3. 🔴 Нужен ли mesh

**Задача:** В компании 6 сервисов на двух языках, одна команда, требуется mTLS между сервисами. Решите, нужен ли service mesh, и обоснуйте.

<details><summary>Подсказка</summary>

Сравните цену и выгоду.

</details>

<details><summary>Решение</summary>

Скорее **нет**: шесть сервисов и две языковые экосистемы поддерживаются библиотеками; mTLS можно обеспечить средствами платформы или библиотекой с автоматической выдачей сертификатов. Mesh добавит задержку, память и сложность эксплуатации без достаточной выгоды. Вернуться к решению стоит, когда сервисов и языков станет много и политики придётся менять часто для всех команд ([10 · Безопасность](../10-security/overview.ru.md)).

</details>
