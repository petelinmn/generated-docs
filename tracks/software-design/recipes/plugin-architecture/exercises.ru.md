---
title: "Упражнения: архитектура плагинов"
lang: ru
track: software-design
kind: recipe
doc: exercises
slug: plugin-architecture
part: 3
tags: [plugin,extensibility,registry,reflection,discovery,versioning,dependency-inversion]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Упражнения: архитектура плагинов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на [минимальное решение](basics.ru.md).

## 1. 🟢 Приоритеты плагинов

**Задача:** добавьте плагинам поле `priority` и запускайте их по возрастанию приоритета.

**Ожидаемый результат:** сначала плагин с меньшим числом.

<details><summary>Подсказка</summary>

Отсортируйте список перед запуском: `sorted(plugins, key=...)`.

</details>

<details><summary>Решение</summary>

```python
class P:
    def __init__(self, name, priority, f): self.name, self.priority, self.f = name, priority, f

plugins = [P("b", 2, lambda s: s + "B"), P("a", 1, lambda s: s + "A")]
text = ""
for p in sorted(plugins, key=lambda p: p.priority):
    text = p.f(text)
print(text)   # AB
```

</details>

## 2. 🟡 Плагин с ошибкой в журнале

**Задача:** запустите три плагина, один из которых бросает исключение. Хост должен выдать результат остальных и записать ошибку.

**Ожидаемый результат:** результат двух рабочих плагинов и одна запись в журнале.

<details><summary>Подсказка</summary>

`try/except Exception` вокруг каждого вызова.

</details>

<details><summary>Решение</summary>

```python
def run_all(plugins, text, log):
    for name, f in plugins:
        try:
            text = f(text)
        except Exception as e:
            log.append(f"{name} failed: {e}")
    return text

def bad(_): raise RuntimeError("boom")

log = []
print(run_all([("up", str.upper), ("bad", bad), ("ex", lambda s: s + "!")], "hi", log), log)
# HI! ['bad failed: boom']
```

</details>

## 3. 🔴 Контракт с версией

**Задача:** хост принимает плагины только с `api_version == 3`. Отклонённые плагины должны попадать в список отказов с причиной.

**Ожидаемый результат:** список отказов содержит имя и версию отклонённого плагина.

<details><summary>Подсказка</summary>

Проверка при загрузке, а не при вызове.

</details>

<details><summary>Решение</summary>

```python
def load(plugins, host_version):
    accepted, rejected = [], []
    for name, version in plugins:
        (accepted if version == host_version else rejected).append((name, version))
    return accepted, rejected

print(load([("a", 3), ("b", 2)], 3))   # ([('a', 3)], [('b', 2)])
```

</details>
