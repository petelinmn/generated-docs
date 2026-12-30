---
title: "02 · Views, URLs, templates: basics"
lang: en
track: django
kind: module
doc: basics
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Views, URLs, templates: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-project-and-apps/basics.en.md): project, app, URLconf; basic HTML · **Time:** ~2 h

## What this module is about

In module 01 the view returned a fixed string. The "Tea Stall" catalogue needs a list page and a product page, so the address must carry a parameter and the HTML must be built from data. By the end of the module the reader can:

- pass parameters from the URL into a view;
- render HTML from a template;
- use template inheritance, `for`, `if` and `url`;
- return 404.

## Model: a form and its data

A **template** is HTML with blanks and simple constructs. A **context** is a dictionary with the data for those blanks. The view picks the form, fills it and returns it. Logic stays in Python, markup in HTML.

```mermaid
flowchart LR
  U["/catalog/1/"] --> R["URLconf: <int:pk>"] --> V["view(request, pk=1)"]
  V --> C["context"]
  T["template"] --> H["HTML"]
  C --> H
```

## Everything together

The example is a single file: settings, templates, views and routes. In a project, templates live in `catalog/templates/catalog/*.html` and the `APP_DIRS = True` setting finds them; here they are a dictionary so that the file runs without folders.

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

Walkthrough:

- `<int:pk>` lets only digits through and passes a number to the view. `/catalog/abc/` matched no route — 404 without calling any code.
- `/catalog/9/` matched, but there is no such product: the view raises `Http404`.
- `{% extends "base.html" %}` takes the skeleton and replaces its `title` and `content` blocks.
- `{% url 'detail' id %}` builds an address from the route name.
- Assam is marked "sold out" by the `{% if %}` condition.

## Templates in a project

In a project, templates are separate files in the `templates` folder inside an app. One more folder with the app name goes inside it: all `templates` folders are searched as one, and without it the catalogue's `list.html` and the orders' `list.html` would shadow each other.

```text
catalog/
├── __init__.py
└── templates/
    └── catalog/
        ├── list.html
        └── _item.html
```

`list.html`:

```django
<h1>{{ title }}</h1>
<ul>{% for product in products %}
  {% include "catalog/_item.html" %}{% endfor %}
</ul>
```

The repeated fragment is moved to `_item.html` and pulled in with the `include` tag; it sees the loop variables.

```django
<li>{{ product.name|upper }}: {{ product.price }}</li>
```

`render_to_string` is the same as `render` but returns a string without a response object, which is handy for checking a template or preparing an email.

```python
from django.conf import settings

settings.configure(
    INSTALLED_APPS=["catalog"],
    TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates", "APP_DIRS": True}],
)

import django
from django.template.loader import render_to_string

django.setup()
products = [{"name": "Sencha", "price": 500}, {"name": "Assam", "price": 400}]
print(render_to_string("catalog/list.html", {"title": "Tea", "products": products}))
```

```text
<h1>Tea</h1>
<ul>
  <li>SENCHA: 500</li>

  <li>ASSAM: 400</li>

</ul>
```

The `APP_DIRS` setting found the template by the path `catalog/list.html` inside an installed app. Remove `catalog` from `INSTALLED_APPS` and you get `TemplateDoesNotExist`.

## The template language

| Construct | Example |
|---|---|
| variable | `{{ product.name }}` |
| filter | `{{ name\|upper }}`, `{{ price\|default:"—" }}` |
| tag | `{% for %}…{% empty %}…{% endfor %}`, `{% if %}…{% endif %}` |
| inheritance | `{% extends %}`, `{% block %}`, `{% include %}` |
| comment | `{# text #}` |

A dot in `{{ a.b }}` tries in turn a dictionary key, an attribute and a list index. A missing variable gives an empty string, not an error. Values are escaped by default: HTML coming from data will not execute.

```python
from django.conf import settings

settings.configure(TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates"}])

import django
from django.template import Context, Template

django.setup()
template = Template("plain: {{ text }}\nsafe: {{ text|safe }}\nmissing: [{{ nothing }}]")
print(template.render(Context({"text": "<script>alert(1)</script>"})))
```

```text
plain: &lt;script&gt;alert(1)&lt;/script&gt;
safe: <script>alert(1)</script>
missing: []
```

The `safe` filter turns the protection off. It is applied only to markup whose origin is beyond doubt, otherwise the result is an XSS vulnerability.

## When to use

**Fits:** server-side rendering of sites and internal systems, emails, simple reports.

**Does not fit:** an interface with a lot of client state — use [React](../../../react/overview.en.md) and an API.

| Approach | Where HTML is built | When |
|---|---|---|
| Django templates | on the server | content sites, back offices |
| SPA + API | in the browser | rich interaction |
| Templates + htmx | on the server, in fragments | moderate interaction without an SPA |

## Try it yourself

<details>
<summary>What does the list template print if `PRODUCTS = {}`?</summary>


The `{% empty %}` branch fires: `<li>Nothing yet</li>`.


</details>

<details>
<summary>What happens if the `detail` route is renamed to `product` and the template is not changed?</summary>


`NoReverseMatch` while rendering the list: the `url` tag cannot find the name. The error shows only on a page where the tag runs.


</details>

## Beginner mistakes

- ❌ Writing addresses as strings in templates → ✅ `{% url %}` by name.
- ❌ Moving calculations into the template → ✅ prepare the data in the view.
- ❌ Putting a template at `templates/list.html` → ✅ `templates/catalog/list.html`, otherwise same-named files of apps shadow each other.
- ❌ `|safe` on user input → ✅ keep auto-escaping.

## Summary

- Path converters validate and convert parameters.
- `render(request, template, context)` is the usual end of a view.
- Templates inherit through blocks; logic in them is minimal.
- `Http404` is the standard way to say "not found".

**Next:** the data is still in a dictionary. [Module 03](../03-models-and-migrations/overview.en.md) moves it into a database.

## Related materials

- [01 · Project and apps](../01-project-and-apps/overview.en.md)
- [Python decorators](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [FastAPI track](../../../fastapi/overview.en.md)

## Sources

- [URL dispatcher](https://docs.djangoproject.com/en/6.1/topics/http/urls/)
- [Templates](https://docs.djangoproject.com/en/6.1/topics/templates/)
- [The Django template language](https://docs.djangoproject.com/en/6.1/ref/templates/language/)
