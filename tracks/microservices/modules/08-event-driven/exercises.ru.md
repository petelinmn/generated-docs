---
title: "Упражнения: Событийно-ориентированная архитектура"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Событийно-ориентированная архитектура

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Состояние из событий

**Задача:** Реализуйте свёртку журнала событий для счёта: события `Deposited(amount)` и `Withdrawn(amount)`. Выведите баланс.

**Ожидаемый результат:**

balance = 70

<details><summary>Подсказка</summary>

Начните с нуля и применяйте события по порядку.

</details>

<details><summary>Решение</summary>

```python
events = [("Deposited", 100), ("Withdrawn", 30)]

def apply(balance, event):
    kind, amount = event
    return balance + amount if kind == "Deposited" else balance - amount

balance = 0
for e in events:
    balance = apply(balance, e)
print("balance =", balance)
```

```text
balance = 70
```

Баланс не хранится, а вычисляется из журнала.

</details>

## 2. 🟡 Оптимистичная блокировка

**Задача:** Реализуйте добавление события с проверкой ожидаемой версии: при несовпадении версии выбрасывайте ошибку.

**Ожидаемый результат:**

ok, rejected: expected version 0, actual 1

<details><summary>Подсказка</summary>

Версия — длина журнала; сравните её с ожидаемой перед добавлением.

</details>

<details><summary>Решение</summary>

```python
log = []

def append(event, expected_version):
    if len(log) != expected_version:
        raise ValueError(f"expected version {expected_version}, actual {len(log)}")
    log.append(event)

append("OrderPlaced", 0)
print("ok", end=", ")
try:
    append("OrderPlaced", 0)          # a concurrent writer with a stale version
except ValueError as e:
    print("rejected:", e)
```

```text
ok, rejected: expected version 0, actual 1
```

Вторая запись использовала устаревшую версию и отклонена: параллельное изменение не потеряно.

</details>

## 3. 🔴 Выбор подхода

**Задача:** Для справочника стран, меняющегося раз в год, и для платёжного счёта выберите подход к хранению (CRUD или event sourcing) и обоснуйте.

<details><summary>Подсказка</summary>

Подумайте, нужна ли история и аудит.

</details>

<details><summary>Решение</summary>

Справочник стран: **обычный CRUD**: история не нужна, изменения редки, сложность event sourcing не окупается. Платёжный счёт: **event sourcing** оправдан: нужны полный аудит операций, возможность восстановить баланс на любой момент и построить новые отчёты задним числом.

</details>
