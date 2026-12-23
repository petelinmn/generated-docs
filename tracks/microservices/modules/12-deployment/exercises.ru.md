---
title: "Упражнения: Развёртывание микросервисов"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Развёртывание микросервисов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Условие остановки

**Задача:** Реализуйте `should_halt(failures, total, threshold)`: остановить выпуск, если доля ошибок выше порога. Проверьте на 6 из 40 и 1 из 40 при пороге 5 %.

**Ожидаемый результат:**

True False

<details><summary>Подсказка</summary>

Сравните failures / total с порогом.

</details>

<details><summary>Решение</summary>

```python
def should_halt(failures, total, threshold):
    return total > 0 and failures / total > threshold

print(should_halt(6, 40, 0.05), should_halt(1, 40, 0.05))
```

```text
True False
```

6 из 40 даёт 15 % и останавливает выпуск, 1 из 40 даёт 2,5 % и не останавливает.

</details>

## 2. 🟡 Процентный выключатель

**Задача:** Реализуйте включение функции для доли пользователей: устойчиво (один пользователь всегда в одной группе) по хешу идентификатора.

**Ожидаемый результат:**

enabled for 303 of 1000 users at 30%

<details><summary>Подсказка</summary>

Возьмите стабильный хеш (md5 идентификатора) по модулю 100 и сравните с процентом.

</details>

<details><summary>Решение</summary>

```python
import hashlib

def enabled(user_id, percent):
    # stable: the same user always gets the same bucket
    bucket = int(hashlib.md5(user_id.encode()).hexdigest(), 16) % 100
    return bucket < percent

users = [f"user{i}" for i in range(1000)]
n = sum(enabled(u, 30) for u in users)
print(f"enabled for {n} of {len(users)} users at 30%")
```

```text
enabled for 303 of 1000 users at 30%
```

Вычисление зависит только от идентификатора, поэтому пользователь не «мигает» между вариантами; доля включённых близка к 30 %.

</details>

## 3. 🔴 Переименование столбца

**Задача:** Нужно переименовать столбец `name` в `full_name` без остановки сервиса при плавном обновлении. Опишите шаги.

<details><summary>Подсказка</summary>

Expand, перенос данных, contract.

</details>

<details><summary>Решение</summary>

1) **Expand**: добавить `full_name`, оставить `name`; новая версия кода пишет в оба столбца и читает из `full_name` с запасным чтением из `name`. 2) Выкатить новую версию плавным обновлением; перенести старые данные пакетами в `full_name`. 3) Когда все экземпляры используют `full_name` и данные перенесены, **contract**: выкатить версию без обращений к `name` и удалить столбец отдельной миграцией. Каждый шаг совместим с соседними версиями кода, поэтому откат возможен на любом шаге ([11 · Тестирование](../11-testing/overview.ru.md)).

</details>
