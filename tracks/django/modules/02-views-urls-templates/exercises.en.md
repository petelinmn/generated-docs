---
title: "Exercises: 02 · Views, URLs, templates"
lang: en
track: django
kind: module
doc: exercises
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 02 · Views, URLs, templates

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Catalogue search

**Task:** a page `/search/?q=…` listing matching names; `nothing found` when there are none.

**Expected result:** `Sencha, Assam` for `q=a`, all names for an empty query.

<details>
<summary>Hint</summary>


`request.GET.get("q", "")` and a lower-case comparison.


</details>

<details>
<summary>Solution</summary>


```python
from django.conf import settings
from django.http import HttpResponse
from django.urls import path

settings.configure(ROOT_URLCONF=__name__, ALLOWED_HOSTS=["testserver"], LOGGING_CONFIG=None)

NAMES = ["Sencha", "Assam", "Oolong"]


def search(request):
    query = request.GET.get("q", "").lower()
    found = [name for name in NAMES if query in name.lower()]
    return HttpResponse(", ".join(found) or "nothing found")


urlpatterns = [path("search/", search)]

import django
from django.test import Client

django.setup()
client = Client()
for url in ["/search/?q=a", "/search/?q=xyz", "/search/"]:
    print(client.get(url).content.decode())
```

```text
Sencha, Assam
nothing found
Sencha, Assam, Oolong
```


</details>

## 2. Template inheritance

**Task:** in the example from the basics, make a separate `detail.html` that shows the product name and price in the `content` block and the name in the `title` block.

**Expected result:** `/catalog/1/` contains `<title>Sencha</title>` and the price 500.

<details>
<summary>Hint</summary>


Pass `product` in the context and add the template to the dictionary.


</details>

<details>
<summary>Solution</summary>


```python
TEMPLATES["detail.html"] = (
    '{% extends "base.html" %}{% block title %}{{ product.name }}{% endblock %}'
    "{% block content %}<p>{{ product.price }}</p>{% endblock %}"
)

def product_detail(request, pk):
    if pk not in PRODUCTS:
        raise Http404("No such product")
    return render(request, "detail.html", {"product": PRODUCTS[pk]})
```


</details>

## 3. A custom filter

**Task:** a `stock` filter that turns `True` into `in stock` and `False` into `sold out`.

<details>
<summary>Hint</summary>


`@register.filter` in a `templatetags` module.


</details>

<details>
<summary>Solution</summary>


```python
from django import template

register = template.Library()


@register.filter
def stock(value):
    return "in stock" if value else "sold out"
```

In a template: `{% load shop_tags %}{{ p.in_stock|stock }}`.


</details>

## 4. A cart as a class

**Task:** add item removal to `CartView`: `POST /cart/remove/` with an `item` field, then a redirect to the cart. A missing item gives 404.

<details>
<summary>Hint</summary>


A separate class with a `post` method and `raise Http404`.


</details>

<details>
<summary>Solution</summary>


```python
from django.http import Http404


class RemoveView(View):
    def post(self, request):
        item = request.POST.get("item", "")
        if item not in CART:
            raise Http404("not in the cart")
        CART.remove(item)
        return redirect("cart")

# urlpatterns += [path("cart/remove/", RemoveView.as_view(), name="remove")]
```


</details>
