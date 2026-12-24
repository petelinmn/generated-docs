---
title: "Упражнения: Тестирование микросервисов"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 11-testing
part: 2
tags: [testing, contract-testing, test-pyramid, component-test, test-double, consumer-driven-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Тестирование микросервисов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Контракт на поля

**Задача:** Напишите `verify(response, needs)`, возвращающую список нарушений: отсутствующие поля и поля неверного типа.

**Ожидаемый результат:**

[] ['missing field name']

<details><summary>Подсказка</summary>

Пройдите по словарю needs и проверьте наличие поля и isinstance.

</details>

<details><summary>Решение</summary>

```python
def verify(response, needs):
    problems = []
    for field, typ in needs.items():
        if field not in response:
            problems.append(f"missing field {field}")
        elif not isinstance(response[field], typ):
            problems.append(f"wrong type {field}")
    return problems

needs = {"id": int, "name": str}
print(verify({"id": 1, "name": "Ada", "extra": 1}, needs), verify({"id": 1, "full_name": "Ada"}, needs))
```

```text
[] ['missing field name']
```

Лишнее поле не нарушает контракт, пропавшее нужное — нарушает.

</details>

## 2. 🟡 Fake вместо stub

**Задача:** Реализуйте fake-репозиторий клиентов в памяти и используйте его в функции приветствия.

**Ожидаемый результат:**

Hello, Ada

<details><summary>Подсказка</summary>

Сохраните клиентов в словаре и реализуйте метод `get`.

</details>

<details><summary>Решение</summary>

```python
class FakeCustomers:
    def __init__(self):
        self._data = {}
    def add(self, cid, name):
        self._data[cid] = {"id": cid, "name": name}
    def get(self, cid):
        return self._data[cid]

def greeting(customers, cid):
    return "Hello, " + customers.get(cid)["name"]

repo = FakeCustomers()
repo.add(1, "Ada")
print(greeting(repo, 1))
```

```text
Hello, Ada
```

Fake работает как настоящая упрощённая реализация, а не возвращает жёстко заданное значение.

</details>

## 3. 🔴 Стратегия тестирования

**Задача:** Команда выпускает 12 сервисов независимо и проверяет всё сквозными тестами на общем стенде: 40 минут, нестабильно. Предложите план.

<details><summary>Подсказка</summary>

Пирамида, контракты, безопасный выпуск.

</details>

<details><summary>Решение</summary>

Сместить вес в пирамиду: модульные и компонентные тесты на каждом сервисе. На стыках ввести контрактные тесты (consumer-driven) с проверкой поставщика в его сборке и проверкой «можно ли выпускать». Сквозных оставить несколько на главные сценарии, данные создавать внутри теста. Добавить синтетические проверки и канареечный выпуск с быстрым откатом ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)) и мониторинг ([09 · Наблюдаемость](../09-observability/overview.ru.md)).

</details>
