---
title: "02 · Views, URLs, templates: expert"
lang: en
track: django
kind: module
doc: expert
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Views, URLs, templates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1.5 h

## Reference: routes

| Converter | What it lets through | Python type |
|---|---|---|
| `str` | a non-empty string without `/` (default) | `str` |
| `int` | zero and positive integers | `int` |
| `slug` | ASCII letters, digits, `-`, `_` | `str` |
| `uuid` | a UUID in canonical form | `UUID` |
| `path` | a non-empty string including `/` | `str` |

A custom converter is a class with `regex`, `to_python` and `to_url`; a `ValueError` from `to_python` means "this route does not match". `re_path` takes a regular expression, and its groups arrive as strings.

```python
from django.conf import settings
from django.urls import path, re_path, register_converter, resolve, reverse

settings.configure(ROOT_URLCONF=__name__)

import django


class SkuConverter:
    regex = "[A-Z]{2}-[0-9]{3}"

    def to_python(self, value):
        prefix, number = value.split("-")
        return prefix, int(number)

    def to_url(self, value):
        return f"{value[0]}-{value[1]:03d}"


register_converter(SkuConverter, "sku")


def view(request, **kwargs):
    pass


urlpatterns = [
    path("item/<sku:code>/", view, name="item"),
    path("page/<slug:slug>/", view, name="page"),
    re_path(r"^archive/(?P<year>[0-9]{4})/$", view, name="archive"),
]

django.setup()
print(resolve("/item/TE-007/").kwargs)
print(reverse("item", args=[("TE", 42)]))
print(resolve("/archive/2026/").kwargs)
```

```text
{'code': ('TE', 7)}
/item/TE-042/
{'year': '2026'}
```

## Gotcha: route order

```python
from django.conf import settings
from django.urls import path, resolve

settings.configure(ROOT_URLCONF=__name__)

import django

django.setup()


def by_slug(request, slug):
    pass


def new(request):
    pass


urlpatterns = [
    path("tea/<slug:slug>/", by_slug),
    path("tea/new/", new),  # never reached
]

print(resolve("/tea/new/").func.__name__)
```

```text
by_slug
```

A more general pattern placed higher intercepts the specific one. Specific routes go first.

## Template lookup

Loaders look through the `DIRS` folders first, then — with `APP_DIRS = True` — the `templates/` of apps in `INSTALLED_APPS` order. The first file found wins: that is how admin and third-party templates are overridden. With `DEBUG = False`, compiled templates are cached.

**Context processors** add variables to every template rendered with a `request`: `request`, `user`, `messages`, `csrf_token`. A custom processor is a function `f(request) -> dict`; it runs on every render, so it must be cheap.

## How as_view works

`as_view()` returns an ordinary function. For every request it creates a new instance, calls `setup()`, then `dispatch()`, which picks a method from `http_method_names`. The arguments of `as_view(...)` become instance attributes.

```python
from django.conf import settings
from django.http import HttpResponse
from django.test import RequestFactory
from django.views import View

settings.configure()


class Counter(View):
    hits = []          # class attribute: shared by all requests
    greeting = "hi"

    def get(self, request):
        self.hits.append(1)
        self.count = getattr(self, "count", 0) + 1  # instance attribute: new on every request
        return HttpResponse(f"{self.greeting}: class={len(self.hits)} instance={self.count}")


factory = RequestFactory()
view = Counter.as_view(greeting="hello")
for _ in range(2):
    print(view(factory.get("/")).content.decode())
print([c.__name__ for c in Counter.__mro__])
```

```text
hello: class=1 instance=1
hello: class=2 instance=1
['Counter', 'View', 'object']
```

Instance attributes are isolated, class attributes are shared by all requests and threads. A mutable class attribute leaks state between users.

## Gotcha: callables in a template

A template calls a callable value with no arguments. A method with a side effect runs on a mere mention unless it is marked `alters_data = True`.

```python
from django.conf import settings

settings.configure(TEMPLATES=[{"BACKEND": "django.template.backends.django.DjangoTemplates"}])

import django
from django.template import Context, Template

django.setup()


class Cart:
    def count(self):
        return 3

    def clear(self):
        print("the cart was cleared!")

    def wipe(self):
        print("never called")

    wipe.alters_data = True


print(Template("count={{ cart.count }} [{{ cart.clear }}] [{{ cart.wipe }}]").render(Context({"cart": Cart()})))
```

```text
the cart was cleared!
count=3 [None] []
```

## View decorators

| Decorator | Effect |
|---|---|
| `require_GET`, `require_POST`, `require_http_methods` | 405 for other methods |
| `csrf_exempt`, `csrf_protect` | CSRF control |
| `login_required`, `permission_required` | access |
| `cache_page`, `never_cache` | caching |
| `gzip_page` | compression |

For classes, wrap the decorator in `method_decorator` or apply it to the result of `as_view()` in the URLconf.

## Interview questions

<details>
<summary>How does `path` differ from `re_path`?</summary>


`path` uses converters and converts types, `re_path` uses a regular expression and arguments stay strings.


</details>

<details>
<summary>What does `reverse` do for a route with an argument that does not fit?</summary>


It raises `NoReverseMatch`: no pattern accepts the values passed.


</details>

<details>
<summary>A function view or a class view?</summary>


A function reads more easily for one unusual operation. A class is convenient for inherited behaviour and a set of HTTP methods.


</details>

<details>
<summary>Why not keep request state in a class attribute?</summary>


There is one class per process; other requests, including other users', will see the values.


</details>

<details>
<summary>What is the MRO trap with mixins?</summary>


`LoginRequiredMixin` must be to the left of the base view class, otherwise its `dispatch` does not run first.


</details>

<details>
<summary>How does Django protect against XSS in templates and where does it not?</summary>


It escapes variables. It does not protect with `|safe`, `mark_safe`, `{% autoescape off %}`, inside `<script>` or in unquoted attributes. Data for JavaScript is passed with the `json_script` filter.


</details>

<details>
<summary>What does `{{ block.super }}` do?</summary>


It inserts the content of the same block from the parent template.


</details>

<details>
<summary>How to override a template of a third-party app?</summary>


Put a file with the same relative path into a `DIRS` folder or into an app listed earlier in `INSTALLED_APPS`.


</details>

<details>
<summary>What is Post/Redirect/Get for?</summary>


So that a page reload or the back button does not repeat a changing request.


</details>

<details>
<summary>What happens with a missing template variable?</summary>


An empty string is substituted (the `string_if_invalid` value). Typos therefore go unnoticed without tests.


</details>

## Code review checklist

- Specific routes come before general ones, routes are named.
- No mutable class attributes on views.
- Changing operations are POST only and redirect.
- `|safe` and `mark_safe` are not applied to user data.
- No queries in template loops.

## Related materials

- [01 · Project and apps](../01-project-and-apps/overview.en.md)
- [Python decorators](../../../python/modules/10-decorators-and-closures/overview.en.md)
- [FastAPI track](../../../fastapi/overview.en.md)

## Sources

- [URL dispatcher reference](https://docs.djangoproject.com/en/6.1/ref/urls/)
- [Template API](https://docs.djangoproject.com/en/6.1/ref/templates/api/)
- [Class-based views reference](https://docs.djangoproject.com/en/6.1/ref/class-based-views/base/)
