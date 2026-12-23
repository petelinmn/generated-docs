---
title: "Упражнения: Разбор целой системы"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Разбор целой системы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Идемпотентный запрос

**Задача:** Реализуйте `handle(key, amount)`, которая меняет баланс один раз для одного ключа. Вызовите дважды с одним ключом и один раз с другим; выведите баланс.

**Ожидаемый результат:**

balance = 15

<details><summary>Подсказка</summary>

Храните выполненные ключи в словаре и возвращайте сохранённый результат.

</details>

<details><summary>Решение</summary>

```python
balance = 0
done = {}

def handle(key, amount):
    global balance
    if key in done:
        return done[key]
    balance += amount
    done[key] = balance
    return balance

handle("a", 10)
handle("a", 10)        # a retry with the same key
handle("b", 5)
print("balance =", balance)
```

```text
balance = 15
```

Повтор с ключом `a` вернул прежний результат и не изменил баланс.

</details>

## 2. 🟡 Сага из двух шагов

**Задача:** Реализуйте сагу: шаги `reserve` и `charge`; если `charge` падает, выполняется `release`. Выведите журнал при падении оплаты.

**Ожидаемый результат:**

['reserve', 'charge failed', 'release']

<details><summary>Подсказка</summary>

Блок try/except вокруг второго шага, компенсация в обработчике.

</details>

<details><summary>Решение</summary>

```python
def run(charge_ok):
    log = []

    def reserve():
        log.append("reserve")

    def charge():
        if not charge_ok:
            log.append("charge failed")
            raise RuntimeError("card declined")
        log.append("charge")

    def release():
        log.append("release")        # compensation of the completed step

    reserve()
    try:
        charge()
    except RuntimeError:
        release()
    return log

print(run(False))
```

```text
['reserve', 'charge failed', 'release']
```

Компенсируются только выполненные шаги: резерв освобождён, оплата не проводилась.

</details>

## 3. 🔴 Выбор архитектуры

**Задача:** Компания: 3 команды, область пока неясна, платформы нет, раз в неделю выпускается всё приложение целиком. Какую архитектуру и порядок действий вы порекомендуете?

<details><summary>Подсказка</summary>

Используйте вопросы эвристики выбора.

</details>

<details><summary>Решение</summary>

Рекомендация: **модульный монолит**, а не микросервисы. Область неясна (границы пока не найдены), платформы нет (нет автоматического выпуска и наблюдаемости), а текущий недельный выпуск работает. План: выделить в монолите модули по бизнес-возможностям ([02 · Декомпозиция](../02-decomposition/overview.ru.md)); построить платформу (автоматический выпуск, логи, метрики, дежурства, [09 · Наблюдаемость](../09-observability/overview.ru.md), [12 · Развёртывание и релизы](../12-deployment/overview.ru.md)); измерять совместные изменения; когда границы устоятся и появится потребность в независимых релизах, извлекать части постепенно (strangler fig, [13 · Миграция с монолита](../13-migration/overview.ru.md)), начиная с наименее связанной.

</details>
