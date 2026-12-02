---
title: "Упражнения: антипаттерны"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 12-anti-patterns
part: 3
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: антипаттерны

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Найдите проглоченное исключение

**Задача:** функция `read_int(s)` возвращает `0` при любой ошибке. Перепишите её так, чтобы `"abc"` вызывало `ValueError`, а `"0"` возвращало `0`.

**Ожидаемый результат:** `read_int("0")` → `0`, `read_int("abc")` → ошибка.

<details><summary>Подсказка</summary>

Уберите `except Exception: return 0`.

</details>

<details><summary>Решение</summary>

```python
def read_int(s):
    return int(s)       # let ValueError propagate: it is the honest signal

print(read_int("0"))    # 0
try:
    read_int("abc")
except ValueError as e:
    print(e)            # invalid literal for int() with base 10: 'abc'
```

</details>

## 2. 🟢 Замените наследование композицией

**Задача:** класс `Queue(list)` предоставляет `push` и `pop_front`. Перепишите так, чтобы наружу были видны только эти операции и `len`.

**Ожидаемый результат:** у новой очереди нет метода `insert`.

<details><summary>Подсказка</summary>

Храните список в поле и реализуйте `__len__`.

</details>

<details><summary>Решение</summary>

```python
class Queue:
    def __init__(self): self._items = []
    def __len__(self): return len(self._items)
    def push(self, x): self._items.append(x)
    def pop_front(self): return self._items.pop(0)

q = Queue()
q.push(1); q.push(2)
print(q.pop_front(), len(q), hasattr(q, "insert"))   # 1 1 False
```

</details>

## 3. 🟡 Перенесите правило в сущность

**Задача:** `Wallet` — набор полей, а `WalletService.spend(wallet, amount)` проверяет баланс. Сделайте так, чтобы недопустимую трату нельзя было записать в обход метода.

**Ожидаемый результат:** `spend(50)` при балансе 10 вызывает ошибку, баланс остаётся 10.

<details><summary>Подсказка</summary>

Закройте поле и дайте метод `spend` у самого `Wallet`.

</details>

<details><summary>Решение</summary>

```python
class Wallet:
    def __init__(self, balance): self._balance = balance
    @property
    def balance(self): return self._balance
    def spend(self, amount):
        if amount > self._balance:
            raise ValueError("insufficient funds")
        self._balance -= amount

w = Wallet(10)
try:
    w.spend(50)
except ValueError as e:
    print(e, w.balance)   # insufficient funds 10
```

</details>

## 4. 🔴 Разделите божественный объект

**Задача:** `ReportManager` считает итог, сохраняет его и отправляет письмо. Разделите так, чтобы в тесте можно было подменить сохранение и письмо.

**Ожидаемый результат:** сценарий выполняется с подставными хранилищем и уведомителем, печатая вызовы.

<details><summary>Подсказка</summary>

Передайте зависимости через конструктор.

</details>

<details><summary>Решение</summary>

```python
class Report:
    def __init__(self, store, notifier):
        self.store, self.notifier = store, notifier
    def run(self, values):
        total = sum(values)
        self.store(total)
        self.notifier(total)
        return total

calls = []
r = Report(store=lambda t: calls.append(f"saved {t}"), notifier=lambda t: calls.append(f"mailed {t}"))
print(r.run([1, 2, 3]), calls)   # 6 ['saved 6', 'mailed 6']
```

</details>
