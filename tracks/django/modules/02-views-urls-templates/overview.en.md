---
title: "02 · Views, URLs, templates"
lang: en
track: django
kind: module
doc: overview
slug: 02-views-urls-templates
part: 1
levels: [1, 2, 3, 4]
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Views, URLs, templates

🌐 [Русский](overview.ru.md) · **English**

> A URL is matched against a path pattern, the matching view receives the parameters and usually returns HTML built from a template and a context.

## In short

The module covers three parts of request handling: routes with converters and names, function views and class-based views, templates with inheritance and auto-escaping.

## Key ideas

- `path("catalog/<int:pk>/", view, name="detail")`: the type is checked before the view is called.
- Routes are tried in order, the first match wins.
- `render` joins the request, a template and a context dictionary.
- Template variables are escaped automatically.
- `View.as_view()` creates a new object for every request.

## Minimal example

```python
from django.conf import settings
from django.http import Http404
from django.shortcuts import render
from django.urls import path

PRODUCTS = {1: {"name": "Sencha", "price": 500, "in_stock": True},
            2: {"name": "Assam", "price": 400, "in_stock": False}}

TEMPLATES = {
    "base.html": "<title>{% block title %}Tea{% endblock %}</title>\n<main>{% block content %}{% endblock %}</main>",
    "list.html": (
        '{% extends "base.html" %}{% block title %}Catalog{% endblock %}'
        "{% block content %}<ul>\n{% for id, p in products.items %}"
        '<li><a href="{% url \'detail\' id %}">{{ p.name }}</a> {{ p.price }}'
        "{% if not p.in_stock %} (sold out){% endif %}</li>\n"
        "{% empty %}<li>Nothing yet</li>{% endfor %}</ul>{% endblock %}"
    ),
}

settings.configure(
    ROOT_URLCONF=__name__,
    ALLOWED_HOSTS=["testserver"],
    LOGGING_CONFIG=None,
    TEMPLATES=[{
        "BACKEND": "django.template.backends.django.DjangoTemplates",
        "OPTIONS": {"loaders": [("django.template.loaders.locmem.Loader", TEMPLATES)]},
    }],
)


def product_list(request):
    return render(request, "list.html", {"products": PRODUCTS})


def product_detail(request, pk):
    if pk not in PRODUCTS:
        raise Http404("No such product")
    return render(request, "base.html")


urlpatterns = [
    path("catalog/", product_list, name="list"),
    path("catalog/<int:pk>/", product_detail, name="detail"),
]

import django
from django.test import Client

django.setup()
client = Client()
print(client.get("/catalog/").content.decode())
for url in ["/catalog/1/", "/catalog/9/", "/catalog/abc/"]:
    print(url, client.get(url).status_code)
```

```text
<title>Catalog</title>
<main><ul>
<li><a href="/catalog/1/">Sencha</a> 500</li>
<li><a href="/catalog/2/">Assam</a> 400 (sold out)</li>
</ul></main>
/catalog/1/ 200
/catalog/9/ 404
/catalog/abc/ 404
```

## When to use it and when not

| Task | Choice |
|---|---|
| A page with unusual logic | a function |
| Several HTTP methods on one address, shared code | a `View` class |
| Standard list, detail, form | generic class-based views |
| A JSON API | [Django REST framework](../../overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | path parameters, `render`, variables and tags, inheritance |
| [2. Advanced](advanced.en.md) | class-based views, `redirect`, 404 handling, filters and custom tags |
| [3. Expert](expert.en.md) | reference, template lookup, `as_view`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 02-views-urls-templates level 5` |
| 6. Tests | not created yet — `/learn django 02-views-urls-templates level 6` |

## Related materials

- [01 · Project and apps](../01-project-and-apps/overview.en.md)
- [Python decorators](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [FastAPI track](../../../fastapi/overview.en.md)
- [09 · Middleware, signals, cache (Django)](../09-middleware-signals-cache/overview.en.md)
