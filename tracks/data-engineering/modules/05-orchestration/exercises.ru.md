---
title: "Упражнения: Оркестрация"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (по документации)"
status: draft
updated: 2026-12-30
---

# Упражнения: Оркестрация

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Новая задача

**Задача:** добавить `cleanup`, зависящую от `send_report`, с правилом «всегда».

**Ожидаемый результат:** `success` даже после сбоя.

<details><summary>Подсказка</summary>

Отдельный набор таких задач.

</details>

<details><summary>Решение</summary>

```python
dag["cleanup"] = {"send_report"}
ALWAYS = {"cleanup"}
# in run(): replace the condition
#   if name not in ALWAYS and any(state[d] != "success" for d in dag[name]):
```

</details>

## 2. 🟡 Волны

**Задача:** вывести задачи, которые можно выполнять одновременно.

**Ожидаемый результат:** сначала две выгрузки.

<details><summary>Подсказка</summary>

`get_ready()` возвращает всю волну.

</details>

<details><summary>Решение</summary>

```python
order = TopologicalSorter(dag)
order.prepare()
while order.is_active():
    wave = sorted(order.get_ready())
    print(wave)
    order.done(*wave)
```

</details>

## 3. 🔴 Не повторять постоянные ошибки

**Задача:** повторять только `ConnectionError`.

**Ожидаемый результат:** одна попытка `daily_revenue`.

<details><summary>Подсказка</summary>

Два блока `except`.

</details>

<details><summary>Решение</summary>

```python
def execute(name, retries=2):
    for attempt in range(1, retries + 2):
        try:
            run_task(name)
            return "success"
        except ConnectionError as error:
            print(f"  {name}, attempt {attempt}: {error}")
        except Exception as error:
            print(f"  {name}, permanent: {error}")
            break
    return "failed"

attempts.clear()
print(execute("extract_payments"), execute("daily_revenue"))
```

</details>
