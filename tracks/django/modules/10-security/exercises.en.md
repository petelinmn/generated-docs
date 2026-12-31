---
title: "Exercises: 10 · Security"
lang: en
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

# Exercises: 10 · Security

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Find the errors

**Task:** what is wrong with the view?

```python
@csrf_exempt
def delete(request):
    Order.objects.raw(f"SELECT * FROM shop_order WHERE id = {request.GET['id']}")[0].delete()
    return redirect(request.GET["next"])
```

<details>
<summary>Solution</summary>


Four errors: no CSRF protection and no demand for `POST`; an SQL injection; the owner is not checked; an open redirect.

```python
@login_required
@require_POST
def delete(request, pk):
    get_object_or_404(Order, pk=pk, owner=request.user).delete()
    return redirect("orders")
```


</details>

## 2. Safe sorting

**Task:** let a list be sorted by price and date from the parameter `sort`.

<details>
<summary>Solution</summary>


```python
SORTS = {"price": "price", "-price": "-price", "date": "created_at"}
orders = orders.order_by(SORTS.get(request.GET.get("sort"), "-created_at"))
```


</details>

## 3. An unsubscribe link

**Task:** a letter needs a link that works without a login but only for its addressee and for 30 days.

<details>
<summary>Hint</summary>


`signing.dumps` and `max_age`.


</details>

<details>
<summary>Solution</summary>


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

Deletion is by a button: mail programs open links by themselves.


</details>
