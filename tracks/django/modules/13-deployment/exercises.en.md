---
title: "Exercises: 13 · Deployment"
lang: en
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

# Exercises: 13 · Deployment

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Two checks

**Task:** divide `/health/` into liveness and readiness.

<details>
<summary>Solution</summary>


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

## 2. Removing a column

**Task:** the column `fax` is no longer needed. Make a plan without downtime.

<details>
<summary>Hint</summary>


Old code reads all columns of a model while the field is in it.


</details>

<details>
<summary>Solution</summary>


Release 1: make the field `null=True`, remove the accesses. Release 2: remove the field from the model through `SeparateDatabaseAndState` (only Django's state changes, the column stays). Release 3: drop the column when there are no old processes any more.


</details>

## 3. The number of processes

**Task:** a container with two cores and 1 GB of memory; a process takes 150 MB, the database allows 100 connections, there are four containers. How many processes and threads to set?

<details>
<summary>Solution</summary>


`2 × 2 + 1 = 5` processes take 750 MB: it fits with a reserve. With four threads it is 5 × 4 × 4 = 80 connections: less than 100, but during a release old and new containers work together, and there are up to 160. Two threads (40, during a release 80) or PgBouncer are needed. Then a measurement under load.


</details>
