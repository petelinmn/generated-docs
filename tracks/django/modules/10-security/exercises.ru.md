---
title: "Упражнения: 10 · Безопасность"
lang: ru
track: django
kind: module
doc: exercises
slug: 10-security
part: 2
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Упражнения: 10 · Безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Найдите ошибки

**Задача:** что не так с представлением?

```python
@csrf_exempt
def delete(request):
    Order.objects.raw(f"SELECT * FROM shop_order WHERE id = {request.GET['id']}")[0].delete()
    return redirect(request.GET["next"])
```

<details>
<summary>Решение</summary>


Четыре ошибки: нет CSRF-защиты и требования `POST`; SQL-инъекция; не проверен владелец; открытое перенаправление.

```python
@login_required
@require_POST
def delete(request, pk):
    get_object_or_404(Order, pk=pk, owner=request.user).delete()
    return redirect("orders")
```


</details>

## 2. Безопасная сортировка

**Задача:** дайте сортировать список по цене и дате из параметра `sort`.

<details>
<summary>Решение</summary>


```python
SORTS = {"price": "price", "-price": "-price", "date": "created_at"}
orders = orders.order_by(SORTS.get(request.GET.get("sort"), "-created_at"))
```


</details>

## 3. Ссылка для отписки

**Задача:** в письме нужна ссылка, работающая без входа, но только для своего адресата и 30 дней.

<details>
<summary>Подсказка</summary>


`signing.dumps` и `max_age`.


</details>

<details>
<summary>Решение</summary>


```python
def unsubscribe(request, token):
    try:
        data = signing.loads(token, salt="unsubscribe", max_age=timedelta(days=30))
    except signing.BadSignature:  # SignatureExpired is its subclass
        return HttpResponse("The link is not valid any more.", status=400)
    if request.method == "POST":
        Subscriber.objects.filter(pk=data["subscriber"]).delete()
        return HttpResponse("Done.")
    return render(request, "unsubscribe.html")
```

Удаление — по кнопке: почтовые программы открывают ссылки сами.


</details>
