---
title: "Упражнения: проектирование для тестируемости"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 14-designing-for-testability
part: 3
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: проектирование для тестируемости

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Подмените случайность

**Задача:** функция `roll()` возвращает случайное число от 1 до 6. Перепишите так, чтобы тест мог задать результат.

**Ожидаемый результат:** `roll(lambda: 4)` возвращает `4`.

<details><summary>Подсказка</summary>

Передайте генератор параметром; по умолчанию — `random.randint`.

</details>

<details><summary>Решение</summary>

```python
import random

def roll(rng=lambda: random.randint(1, 6)):
    return rng()

print(roll(lambda: 4))   # 4
print(1 <= roll() <= 6)  # True
```

</details>

## 2. 🟢 Шпион для уведомлений

**Задача:** напишите шпиона для уведомителя и проверьте, что при оформлении заказа уведомление ушло ровно один раз.

**Ожидаемый результат:** `spy.calls == ["order 7"]`.

<details><summary>Подсказка</summary>

Шпион хранит список вызовов.

</details>

<details><summary>Решение</summary>

```python
class SpyNotifier:
    def __init__(self): self.calls = []
    def notify(self, text): self.calls.append(text)

def place_order(order_id, notifier):
    notifier.notify(f"order {order_id}")

spy = SpyNotifier()
place_order(7, spy)
print(spy.calls)   # ['order 7']
```

</details>

## 3. 🟡 Выделите чистое ядро

**Задача:** функция читает числа из строки, суммирует и печатает. Выделите чистую функцию `parse_and_sum(text)` и оставьте печать в оболочке.

**Ожидаемый результат:** `parse_and_sum("1 2 3")` → `6`.

<details><summary>Подсказка</summary>

`sum(int(x) for x in text.split())`.

</details>

<details><summary>Решение</summary>

```python
def parse_and_sum(text):
    return sum(int(x) for x in text.split())

# imperative shell
print(parse_and_sum("1 2 3"))   # 6
```

</details>

## 4. 🔴 Подделка вместо мока

**Задача:** напишите репозиторий в памяти (подделку) и проверьте через него, что сохранённый пользователь находится по идентификатору.

**Ожидаемый результат:** после `save` метод `get(1)` возвращает сохранённое.

<details><summary>Подсказка</summary>

Словарь внутри класса.

</details>

<details><summary>Решение</summary>

```python
class InMemoryUsers:
    def __init__(self): self._data = {}
    def save(self, id, name): self._data[id] = name
    def get(self, id): return self._data.get(id)

repo = InMemoryUsers()
repo.save(1, "Ann")
print(repo.get(1), repo.get(2))   # Ann None
```

</details>
