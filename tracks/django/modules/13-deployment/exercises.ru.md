---
title: "Упражнения: 13 · Развёртывание"
lang: ru
track: django
kind: module
doc: exercises
slug: 13-deployment
part: 3
tags: [django, deployment, wsgi, asgi, static-files, docker, zero-downtime]
versions: "Django 6.1, Gunicorn 27, WhiteNoise 6.12; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Упражнения: 13 · Развёртывание

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Две проверки

**Задача:** разделите `/health/` на liveness и readiness.

<details>
<summary>Решение</summary>


```python
def live(request):
    return HttpResponse("ok")


def ready(request):
    try:
        with connection.cursor() as cursor:
            cursor.execute("SELECT 1")
    except OperationalError:
        return JsonResponse({"database": "down"}, status=503)
    return JsonResponse({"database": "ok"})
```


</details>

## 2. Удаление столбца

**Задача:** столбец `fax` больше не нужен. Составьте план без простоя.

<details>
<summary>Подсказка</summary>


Старый код читает все столбцы модели, пока поле в ней есть.


</details>

<details>
<summary>Решение</summary>


Выпуск 1: сделать поле `null=True`, убрать обращения. Выпуск 2: убрать поле из модели через `SeparateDatabaseAndState` (меняется только состояние Django, столбец остаётся). Выпуск 3: удалить столбец, когда старых процессов уже нет.


</details>

## 3. Число процессов

**Задача:** контейнер с двумя ядрами и 1 ГБ памяти; процесс занимает 150 МБ, база разрешает 100 соединений, контейнеров четыре. Сколько процессов и потоков поставить?

<details>
<summary>Решение</summary>


`2 × 2 + 1 = 5` процессов займут 750 МБ: помещается с запасом. С четырьмя потоками выйдет 5 × 4 × 4 = 80 соединений: меньше 100, но во время выпуска работают старые и новые контейнеры, и их станет до 160. Нужны два потока (40, при выпуске 80) или PgBouncer. Дальше — измерение под нагрузкой.


</details>
