---
title: "Упражнения: Шлюз и обнаружение сервисов"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 05-gateway-and-discovery
part: 1
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Шлюз и обнаружение сервисов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Реестр с TTL

**Задача:** Реализуйте реестр, где запись исчезает, если её не продлили за `ttl` единиц времени.

**Ожидаемый результат:**

['a', 'b']  then  ['b']

<details><summary>Подсказка</summary>

Храните для каждой записи момент истечения и сравнивайте с текущим временем.

</details>

<details><summary>Решение</summary>

```python
class Registry:
    def __init__(self, ttl):
        self.ttl, self.now, self.expiry = ttl, 0, {}
    def register(self, addr):
        self.expiry[addr] = self.now + self.ttl
    def alive(self):
        return sorted(a for a, e in self.expiry.items() if e > self.now)

r = Registry(ttl=10)
r.register("a"); r.register("b")
print(r.alive())
r.now = 8
r.register("b")           # only "b" renews
r.now = 12
print(r.alive())
```

```text
['a', 'b']
['b']
```

Запись `a` истекла в момент 10 и больше не возвращается; `b` продлена до 18.

</details>

## 2. 🟡 BFF для партнёра

**Задача:** Добавьте BFF для партнёра, которому нужны только `id` и `status`. Сколько обращений к сервисам ему нужно?

**Ожидаемый результат:**

{'id': 7, 'status': 'paid'} calls = 1

<details><summary>Подсказка</summary>

Достаточно одного вызова сервиса заказов, доставка не нужна.

</details>

<details><summary>Решение</summary>

```python
ORDER = {"id": 7, "status": "paid", "lines": [], "customer": {}}
calls = 0

def orders_api(oid):
    global calls
    calls += 1
    return ORDER

def partner_bff(oid):
    order = orders_api(oid)
    return {"id": order["id"], "status": order["status"]}

print(partner_bff(7), "calls =", calls)
```

```text
{'id': 7, 'status': 'paid'} calls = 1
```

BFF вызывает только те сервисы, чьи данные нужны его клиенту.

</details>

## 3. 🔴 Проверки здоровья

**Задача:** Для сервиса заказов (зависит от базы данных и сервиса платежей) предложите, что включить в liveness и что в readiness, и объясните выбор.

<details><summary>Подсказка</summary>

Liveness не должна зависеть от внешних систем.

</details>

<details><summary>Решение</summary>

- **Liveness:** только состояние процесса (отвечает ли он, не завис ли основной цикл). Внешние системы не проверять: сбой базы не должен перезапускать все экземпляры.
- **Readiness:** готовность принимать запросы: прогрет ли кэш, есть ли соединение с базой. Недоступность платежей не выводит экземпляр из ротации: заказы можно принимать, платёж повторят позже (устойчивость вызова, 06 · Устойчивость).
- Итог: перезапуск лечит зависший процесс, а недоступность зависимостей лечится устойчивостью вызовов, а не перезапусками.

</details>
