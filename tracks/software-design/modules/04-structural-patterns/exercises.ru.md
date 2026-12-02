---
title: "Упражнения: структурные паттерны"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: структурные паттерны

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Адаптер платёжной системы

**Задача:** приложение ожидает интерфейс `charge(amount_in_rubles)`, а сторонний класс принимает `pay(kopecks)`. Напишите адаптер.

**Ожидаемый результат:** `charge(12.5)` вызывает `pay(1250)`.

<details><summary>Подсказка</summary>

Хранить чужой объект в поле и перевести единицы (`round(amount * 100)`). См. `st_adapter` в [основах](basics.ru.md#adapter--приведение-интерфейса).

</details>

<details><summary>Решение</summary>

```python
class VendorGateway:
    def pay(self, kopecks: int) -> None:
        print(f"paid {kopecks}")

class GatewayAdapter:
    def __init__(self, gateway: VendorGateway) -> None:
        self._gateway = gateway

    def charge(self, amount: float) -> None:
        self._gateway.pay(round(amount * 100))

GatewayAdapter(VendorGateway()).charge(12.5)   # paid 1250
```

</details>

## 2. 🟢 Размер дерева

**Задача:** реализуйте композит «заметка» и «папка с заметками»: метод `count()` возвращает число заметок во всём поддереве.

**Ожидаемый результат:** для папки из двух заметок и вложенной папки с одной — `3`.

<details><summary>Подсказка</summary>

У листа `count()` возвращает 1, у папки — сумму по детям.

</details>

<details><summary>Решение</summary>

```python
class Note:
    def count(self) -> int:
        return 1

class NoteFolder:
    def __init__(self, *children) -> None:
        self.children = children

    def count(self) -> int:
        return sum(child.count() for child in self.children)

print(NoteFolder(Note(), Note(), NoteFolder(Note())).count())   # 3
```

</details>

## 3. 🟡 Декоратор логирования

**Задача:** оберните любой объект с методом `save(data)` декоратором, который перед вызовом печатает `saving <data>`, а после — `saved`. Затем добавьте второй декоратор, считающий вызовы.

**Ожидаемый результат:** оба декоратора работают друг с другом и с исходным объектом без изменений.

<details><summary>Подсказка</summary>

Декоратор реализует тот же интерфейс (`save`) и хранит `inner`.

</details>

<details><summary>Решение</summary>

```python
class Repo:
    def save(self, data):
        print(f"repo got {data}")

class Logged:
    def __init__(self, inner): self.inner = inner
    def save(self, data):
        print(f"saving {data}")
        self.inner.save(data)
        print("saved")

class Counted:
    def __init__(self, inner): self.inner, self.calls = inner, 0
    def save(self, data):
        self.calls += 1
        self.inner.save(data)

repo = Counted(Logged(Repo()))
repo.save("x")
print(repo.calls)   # 1
```

</details>

## 4. 🟡 Ленивый прокси

**Задача:** напишите виртуальный прокси «тяжёлого отчёта»: объект создаётся только при первом обращении, а не при создании прокси.

**Ожидаемый результат:** после создания прокси счётчик созданных отчётов равен `0`, после первого `render()` — `1`, после второго — по-прежнему `1`.

<details><summary>Подсказка</summary>

Хранить `None` и создавать реальный объект внутри метода при первом вызове.

</details>

<details><summary>Решение</summary>

```python
created = []

class HeavyReport:
    def __init__(self):
        created.append(1)
    def render(self):
        return "report"

class LazyReport:
    def __init__(self):
        self._real = None
    def render(self):
        if self._real is None:
            self._real = HeavyReport()
        return self._real.render()

lazy = LazyReport()
print(len(created))     # 0
lazy.render()
lazy.render()
print(len(created))     # 1
```

</details>

## 5. 🔴 Прозрачный прокси со `len`

**Задача:** доработайте прокси на `__getattr__` так, чтобы работали и `proxy.count(2)`, и `len(proxy)`, и `for x in proxy`.

**Ожидаемый результат:** для `Proxy([1, 2, 2])` — `count(2) == 2`, `len(proxy) == 3`, итерация даёт `1, 2, 2`.

<details><summary>Подсказка</summary>

Специальные методы нужно определить в самом классе прокси.

</details>

<details><summary>Решение</summary>

```python
class Proxy:
    def __init__(self, target):
        self._target = target
    def __getattr__(self, name):
        return getattr(self._target, name)
    def __len__(self):
        return len(self._target)
    def __iter__(self):
        return iter(self._target)

proxy = Proxy([1, 2, 2])
print(proxy.count(2), len(proxy), list(proxy))   # 2 3 [1, 2, 2]
```

</details>
