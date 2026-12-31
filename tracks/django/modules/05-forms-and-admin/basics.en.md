---
title: "05 · Forms and the admin: basics"
lang: en
track: django
kind: module
doc: basics
slug: 05-forms-and-admin
part: 1
tags: [django, forms, validation, admin, csrf]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Forms and the admin: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [views and templates](../02-views-urls-templates/basics.en.md), [models](../03-models-and-migrations/basics.en.md) · **Time:** ~2 h

## What this module is about

A "Tea Stall" customer places an order, and an employee adds products. In both cases the server receives a set of strings that cannot be trusted. Django solves two tasks: **forms** check input, the **admin** gives employees ready pages for working with models. By the end of the module the reader can:

- describe a form and read checked values;
- build a form from a model and process it in a view;
- explain what a CSRF token protects from;
- configure the object list in the admin.

## Model: an inspector at the door

A **form** is an inspector: it takes what was sent, checks it by the rules and lets converted values further. The rest of the code works only with what passed the check.

```mermaid
flowchart LR
  P["request.POST<br/>strings"] --> F["Form(data)"] --> V{"is_valid()"}
  V -->|"yes"| C["cleaned_data<br/>Python values"] --> S["save / act"]
  V -->|"no"| E["errors"] --> T["same page with messages"]
```

- A form without data is **unbound**: it is only shown.
- A form with data is **bound**: it can be validated.

## Setup

Forms need only a minimal configuration, the `bootstrap.py` file:

```python
import django
from django.conf import settings

settings.configure(INSTALLED_APPS=[], USE_I18N=False)
django.setup()
```

## The first form

```python
import bootstrap  # noqa: F401

from django import forms


class OrderForm(forms.Form):
    email = forms.EmailField()
    product = forms.ChoiceField(choices=[("sencha", "Sencha"), ("assam", "Assam")])
    quantity = forms.IntegerField(min_value=1, max_value=10)
    comment = forms.CharField(required=False, max_length=200)


good = OrderForm({"email": "anna@example.com", "product": "sencha", "quantity": "2"})
print(good.is_valid())
print(good.cleaned_data)

bad = OrderForm({"email": "anna", "product": "puer", "quantity": "50"})
print(bad.is_valid())
for field, errors in bad.errors.items():
    print(field, list(errors))

print(OrderForm().is_bound, bad.is_bound)
print(str(bad["quantity"]))
```

```bash
python forms_basic.py
```

```text
True
{'email': 'anna@example.com', 'product': 'sencha', 'quantity': 2, 'comment': ''}
False
email ['Enter a valid email address.']
product ['Select a valid choice. puer is not one of the available choices.']
quantity ['Ensure this value is less than or equal to 10.']
False True
<input type="number" name="quantity" value="50" min="1" max="10" required aria-invalid="true" aria-describedby="id_quantity_error" id="id_quantity">
```

Walkthrough:

- A form field sets the type and rules; all fields are required by default.
- `"2"` from the request became the number `2`; the missing `comment` became an empty string.
- `errors` holds a list of messages per field: **all** fields are checked at once.
- `ChoiceField` rejected a value outside the list even if it was substituted by hand.
- `str(bad["quantity"])` is the ready HTML of the field with the entered value and attributes.

## A model form in a view

To avoid describing fields twice, `ModelForm` takes them from the model. The model, `shop/models.py` (and an empty `shop/__init__.py`):

```python
from django.db import models


class Product(models.Model):
    name = models.CharField(max_length=50, unique=True)
    price = models.IntegerField()
    active = models.BooleanField(default=True)

    def __str__(self):
        return self.name
```

A project in one file `shopsite.py`: settings, form, view and addresses. The template is given as a string so that everything is visible.

```python
import django
from django.conf import settings

settings.configure(
    DEBUG=True,
    SECRET_KEY="only-for-experiments",
    ROOT_URLCONF=__name__,
    ALLOWED_HOSTS=["testserver"],
    INSTALLED_APPS=[
        "django.contrib.admin", "django.contrib.auth", "django.contrib.contenttypes",
        "django.contrib.sessions", "django.contrib.messages", "shop",
    ],
    MIDDLEWARE=[
        "django.contrib.sessions.middleware.SessionMiddleware",
        "django.middleware.csrf.CsrfViewMiddleware",
        "django.contrib.auth.middleware.AuthenticationMiddleware",
        "django.contrib.messages.middleware.MessageMiddleware",
    ],
    TEMPLATES=[{
        "BACKEND": "django.template.backends.django.DjangoTemplates",
        "APP_DIRS": True,
        "OPTIONS": {"context_processors": [
            "django.template.context_processors.request",
            "django.contrib.auth.context_processors.auth",
            "django.contrib.messages.context_processors.messages",
        ]},
    }],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
    STATIC_URL="/static/",
)
django.setup()

from django import forms
from django.contrib import admin
from django.core.management import call_command
from django.http import HttpResponse
from django.middleware.csrf import get_token
from django.shortcuts import redirect
from django.template import Context, Engine
from django.urls import path

from shop.models import Product

call_command("migrate", run_syncdb=True, verbosity=0)


class ProductForm(forms.ModelForm):
    class Meta:
        model = Product
        fields = ["name", "price"]


PAGE = Engine().from_string(
    '<form method="post">{% csrf_token %}{{ form.as_div }}<button>Save</button></form>'
)


def add_product(request):
    form = ProductForm(request.POST or None)
    if request.method == "POST" and form.is_valid():
        form.save()
        return redirect("add")  # Post/Redirect/Get
    return HttpResponse(PAGE.render(Context({"form": form, "csrf_token": get_token(request)})))


urlpatterns = [path("add/", add_product, name="add"), path("admin/", admin.site.urls)]
```

The admin of the next section is wired up here too; its `shop/admin.py` file is shown below. The check `check.py` uses a test client that enforces CSRF:

```python
import logging
import re

from shopsite import Product

from django.test import Client

logging.disable(logging.WARNING)  # hide the log line about the rejected request

client = Client(enforce_csrf_checks=True)

page = client.get("/add/").content.decode()
token = re.search(r'name="csrfmiddlewaretoken" value="([^"]+)"', page).group(1)
print("fields:", re.findall(r'name="(\w+)"', page)[1:])

print("without token:", client.post("/add/", {"name": "Sencha", "price": "450"}).status_code)
response = client.post("/add/", {"name": "Sencha", "price": "450", "csrfmiddlewaretoken": token})
print("valid:", response.status_code, response["Location"], Product.objects.count())

response = client.post("/add/", {"name": "Sencha", "price": "abc", "csrfmiddlewaretoken": token})
print("invalid:", response.status_code, re.findall(r"<li>(.*?)</li>", response.content.decode()))
```

```text
python check.py
```

```text
fields: ['name', 'price']
without token: 403
valid: 302 /add/ 1
invalid: 200 ['Product with this Name already exists.', 'Enter a whole number.']
```

Walkthrough:

- `ProductForm(request.POST or None)` is one code path for showing and submitting.
- A faulty submission returns the same page with a message and status 200.
- A successful one saves the object and answers 302: refreshing the page does not repeat the `POST`. This technique is called **Post/Redirect/Get**.
- `fields` lists the allowed fields: `active` cannot be set from the form.

## CSRF

**CSRF** is request forgery: another site makes the browser of a logged-in user submit a form to your site, and the browser attaches their cookies. Django requires a secret token in the form, which the other site does not know. Without it the answer is 403.

## The admin

The **admin** is ready pages for listing, adding and changing objects. A model is registered in `shop/admin.py`:

```python
from django.contrib import admin

from shop.models import Product


@admin.register(Product)
class ProductAdmin(admin.ModelAdmin):
    list_display = ["name", "price", "active"]
    list_filter = ["active"]
    search_fields = ["name"]
    actions = ["hide"]

    @admin.action(description="Hide selected products")
    def hide(self, request, queryset):
        count = queryset.update(active=False)
        self.message_user(request, f"Hidden: {count}")
```

The check `admincheck.py`:

```python
import re

from shopsite import Product

from django.contrib.auth.models import User
from django.test import Client

Product.objects.bulk_create([Product(name="Sencha", price=450), Product(name="Assam", price=320)])
client = Client()
print(client.get("/admin/shop/product/").status_code)

client.force_login(User.objects.create_superuser("admin", "admin@example.com", "secret-password-1"))


def rows(url):
    html = client.get(url).content.decode()
    return re.findall(r'<th class="field-name"><a href="[^"]+">([^<]+)</a>', html)


print(rows("/admin/shop/product/"))
print(rows("/admin/shop/product/?q=ass"))

ids = list(Product.objects.values_list("pk", flat=True))
response = client.post("/admin/shop/product/", {"action": "hide", "_selected_action": ids}, follow=True)
print(re.findall(r">(Hidden: \d+)<", response.content.decode()))
print(list(Product.objects.values_list("active", flat=True)))
print(rows("/admin/shop/product/?active__exact=1"))
```

```text
python admincheck.py
```

```text
302
['Assam', 'Sencha']
['Assam']
['Hidden: 2']
[False, False]
[]
```

Walkthrough:

- Without a login `/admin/` redirects to the login page (302).
- `search_fields` added search, `list_filter` a filter.
- An **action** applies to the selected rows.

In an ordinary project an administrator is created with `python manage.py createsuperuser`.

## When to use

**Forms are needed** wherever an HTML page accepts data. **The admin fits** employees who need access to data.

**The admin does not fit** customers: it has its own rights and looks, and complex business scenarios are awkward in it.

| Way of checking | Where | What it gives |
|---|---|---|
| `Form` | HTML pages | fields, errors, HTML |
| model validators and `full_clean` | any saving through forms | rules next to the data |
| database constraints | always | the last defence |

## Try it yourself

<details>
<summary>Remove `max_value=10` from the first form. What changes?</summary>


A quantity of 50 passes; `email` and `product` remain in `errors`.


</details>

<details>
<summary>Add `"active"` to `fields` of `ProductForm`. What will the user see?</summary>


A checkbox appears. If it is not ticked, `False` is saved: an unticked checkbox is not sent at all.


</details>

## Beginner mistakes

- ❌ Reading `request.POST` after validation → ✅ only `cleaned_data`.
- ❌ `fields = "__all__"` → ✅ list the fields.
- ❌ Forgetting `{% csrf_token %}` → ✅ in every `POST` form.
- ❌ Answering 200 after saving → ✅ redirect.

## Summary

- A form checks and converts input.
- `ModelForm` is built from a model.
- The CSRF token protects from foreign submissions.
- The admin is configured with a `ModelAdmin` class.

**Next:** who may add products and see other people's orders? [Module 06](../06-auth-and-permissions/overview.en.md) covers users and permissions.

## Related materials

- [Views, URLs and templates](../02-views-urls-templates/overview.en.md)
- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Pydantic models](../../../fastapi/modules/03-pydantic-models/overview.en.md)

## Sources

- [Working with forms](https://docs.djangoproject.com/en/6.1/topics/forms/)
- [Model forms](https://docs.djangoproject.com/en/6.1/topics/forms/modelforms/)
- [The Django admin site](https://docs.djangoproject.com/en/6.1/ref/contrib/admin/)
- [CSRF protection](https://docs.djangoproject.com/en/6.1/ref/csrf/)
