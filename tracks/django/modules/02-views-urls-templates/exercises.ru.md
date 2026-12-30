---
title: "Упражнения: 02 · Представления, URL, шаблоны"
lang: ru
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

# Упражнения: 02 · Представления, URL, шаблоны

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Поиск по каталогу

**Задача:** страница `/search/?q=…` со списком подходящих названий; без совпадений — `nothing found`.

**Ожидаемый результат:** для `q=a` — `Sencha, Assam`, для пустого запроса — все названия.

<details>
<summary>Подсказка</summary>


`request.GET.get("q", "")` и сравнение в нижнем регистре.


</details>

<details>
<summary>Решение</summary>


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

## 2. Наследование шаблонов

**Задача:** в примере из базовой теории сделайте отдельный `detail.html`, выводящий название и цену товара в блоке `content` и название в блоке `title`.

**Ожидаемый результат:** `/catalog/1/` содержит `<title>Sencha</title>` и цену 500.

<details>
<summary>Подсказка</summary>


Передайте в контекст `product` и добавьте шаблон в словарь.


</details>

<details>
<summary>Решение</summary>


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

## 3. Свой фильтр

**Задача:** фильтр `stock`, превращающий `True` в `в наличии`, `False` в `нет`.

<details>
<summary>Подсказка</summary>


`@register.filter` в модуле `templatetags`.


</details>

<details>
<summary>Решение</summary>


```python
from django import template

register = template.Library()


@register.filter
def stock(value):
    return "в наличии" if value else "нет"
```

В шаблоне: `{% load shop_tags %}{{ p.in_stock|stock }}`.


</details>

## 4. Корзина классом

**Задача:** добавьте в `CartView` удаление позиции: `POST /cart/remove/` с полем `item`, затем перенаправление на корзину. Отсутствующая позиция — 404.

<details>
<summary>Подсказка</summary>


Отдельный класс с методом `post` и `raise Http404`.


</details>

<details>
<summary>Решение</summary>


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
