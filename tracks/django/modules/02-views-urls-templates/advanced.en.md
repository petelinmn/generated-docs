---
title: "02 · Views, URLs, templates: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Views, URLs, templates: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Class-based views

A function with `if request.method == ...` branches grows fast. A `View` class calls the method named after the HTTP method (`get`, `post`) and answers 405 with the allowed list to the rest. The example also shows **Post/Redirect/Get**: after changing data the server redirects, so that reloading the page does not submit the form again.

```python
from django.conf import settings
from django.http import HttpResponse
from django.shortcuts import redirect
from django.urls import path, reverse
from django.views import View

settings.configure(ROOT_URLCONF=__name__, ALLOWED_HOSTS=["testserver"], LOGGING_CONFIG=None)

CART = []


class CartView(View):
    def get(self, request):
        return HttpResponse(f"items: {CART}")

    def post(self, request):
        CART.append(request.POST["item"])
        return redirect("cart")  # Post/Redirect/Get


urlpatterns = [path("cart/", CartView.as_view(), name="cart")]

import django
from django.test import Client

django.setup()
client = Client()
response = client.post("/cart/", {"item": "sencha"})
print(response.status_code, response["Location"])
print(client.get(response["Location"]).content.decode())
response = client.delete("/cart/")
print(response.status_code, response["Allow"])
```

```text
302 /cart/
items: ['sencha']
405 GET, POST, HEAD, OPTIONS
```

`OPTIONS` appears in `Allow` because `View` implements it itself. `redirect` accepts a route name, a URL or an object with `get_absolute_url`.

## Generic class-based views

| Class | What it does | What to set |
|---|---|---|
| `TemplateView` | renders a template | `template_name` |
| `RedirectView` | redirects | `pattern_name` or `url` |
| `ListView` | a list of model objects | `model`, `paginate_by` |
| `DetailView` | one object by `pk` or `slug` | `model` |
| `CreateView`, `UpdateView`, `DeleteView` | a form and a change | `model`, `fields`, `success_url` |

Data is added by overriding `get_context_data`, the selection by `get_queryset`. Models appear in [module 03](../03-models-and-migrations/basics.en.md).

## Shortcuts for 404

`get_object_or_404(Model, pk=pk)` and `get_list_or_404` replace the "query, then raise `Http404`" pair. In production (`DEBUG = False`) the `404.html` template from the template root is rendered.

## Custom filters and tags

A module in `app/templatetags/` registers filters (they transform a value) and tags (they compute something). A template loads them with `{% load %}`.

```python
from django import template

register = template.Library()


@register.filter
def money(value, currency="RUB"):
    return f"{value:,}".replace(",", " ") + f" {currency}"


@register.simple_tag
def total(items):
    return sum(item["price"] * item["qty"] for item in items)
```

```python
from django.conf import settings

settings.configure(
    INSTALLED_APPS=["shop"],
    TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates", "APP_DIRS": True}],
)

import django
from django.template import Context, Template

django.setup()
items = [{"price": 500, "qty": 2}, {"price": 400, "qty": 1}]
template = Template(
    '{% load shop_tags %}{% total items as sum %}{{ sum|money }} / {{ sum|money:"EUR" }}\n'
    '{{ items|length }} position{{ items|length|pluralize }}, first: {{ items.0.price }}'
)
print(template.render(Context({"items": items})))
```

```text
1 400 RUB / 1 400 EUR
2 positions, first: 500
```

A filter takes at most one argument; when more are needed, write a tag.

## Reusing markup

| Tool | When |
|---|---|
| `{% extends %}` + `{% block %}` | a common page skeleton; `{{ block.super }}` adds to the parent's content |
| `{% include "catalog/_card.html" with p=product %}` | a repeated fragment |
| `inclusion_tag` | a fragment that prepares its own data |

## Typical mistakes

- `{% extends %}` not being the first tag of a template — a syntax error.
- Database queries from a template in a loop (`{{ p.category.name }}`) — the N+1 problem, covered in module 11.
- A forgotten `{% csrf_token %}` in a POST form — a 403 response ([module 10 in the roadmap](../../overview.en.md)).

## Related materials

- [01 · Project and apps](../01-project-and-apps/overview.en.md)
- [Python decorators](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [FastAPI track](../../../fastapi/overview.en.md)

## Sources

- [Class-based views](https://docs.djangoproject.com/en/6.1/topics/class-based-views/)
- [Custom template tags and filters](https://docs.djangoproject.com/en/6.1/howto/custom-template-tags/)
- [Django shortcut functions](https://docs.djangoproject.com/en/6.1/topics/http/shortcuts/)
