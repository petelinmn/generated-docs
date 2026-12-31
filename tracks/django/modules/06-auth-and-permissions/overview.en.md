---
title: "06 · Authentication and permissions"
lang: en
track: django
kind: module
doc: overview
slug: 06-auth-and-permissions
part: 2
levels: [1, 2, 3, 4]
tags: [django, authentication, authorization, sessions, permissions]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Authentication and permissions

🌐 [Русский](overview.ru.md) · **English**

> Authentication answers who is there, authorisation what that user may do. Django ships with users, passwords, sessions and permissions.

## In short

The module covers password storage, login and logout, protecting views, permissions and groups, access to others' objects and a custom user model.

## Key ideas

- A password is stored only as a salted hash.
- A login is remembered in a session; the cookie holds its key.
- `login_required` checks the login, not the owner of an object.
- Permissions are given to groups, not to people one by one.
- A custom user model is set before the first migration.

## Minimal example

```python
from django.conf import settings
from django.db import models


class Order(models.Model):
    owner = models.ForeignKey(settings.AUTH_USER_MODEL, on_delete=models.CASCADE)
    total = models.IntegerField()

    class Meta:
        permissions = [("refund_order", "Can refund an order")]
```

```python
import django
from django.conf import settings

settings.configure(
    SECRET_KEY="only-for-experiments",
    ROOT_URLCONF=__name__,
    ALLOWED_HOSTS=["testserver"],
    INSTALLED_APPS=[
        "django.contrib.auth", "django.contrib.contenttypes", "django.contrib.sessions", "shop",
    ],
    MIDDLEWARE=[
        "django.contrib.sessions.middleware.SessionMiddleware",
        "django.contrib.auth.middleware.AuthenticationMiddleware",
    ],
    DATABASES={"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": ":memory:"}},
)
django.setup()

from django.contrib.auth import authenticate, login, logout
from django.contrib.auth.decorators import login_required, permission_required
from django.core.management import call_command
from django.http import HttpResponse
from django.shortcuts import get_object_or_404
from django.urls import path
from django.views.decorators.http import require_POST

from shop.models import Order

call_command("migrate", run_syncdb=True, verbosity=0)


@require_POST
def sign_in(request):
    user = authenticate(request, username=request.POST.get("username"), password=request.POST.get("password"))
    if user is None:
        return HttpResponse("wrong username or password", status=401)
    login(request, user)
    return HttpResponse("ok")


@require_POST
def sign_out(request):
    logout(request)
    return HttpResponse("bye")


@login_required
def order_detail(request, pk):
    order = get_object_or_404(Order, pk=pk, owner=request.user)
    return HttpResponse(f"order {order.pk}: {order.total}")


@permission_required("shop.refund_order", raise_exception=True)
def refund(request, pk):
    return HttpResponse("refunded")


urlpatterns = [
    path("login/", sign_in),
    path("logout/", sign_out),
    path("orders/<int:pk>/", order_detail),
    path("orders/<int:pk>/refund/", refund),
]
```

```python
import logging

from project import Order

from django.contrib.auth.models import User
from django.test import Client

logging.disable(logging.WARNING)

anna = User.objects.create_user("anna", password="green-tea-2026")
boris = User.objects.create_user("boris", password="black-tea-2026")
mine = Order.objects.create(owner=anna, total=450)
other = Order.objects.create(owner=boris, total=900)

client = Client()
response = client.get(f"/orders/{mine.pk}/")
print(response.status_code, response["Location"])
print(client.post("/login/", {"username": "anna", "password": "nope"}).status_code)

response = client.post("/login/", {"username": "anna", "password": "green-tea-2026"})
cookie = response.cookies["sessionid"]
print(response.status_code, len(cookie.value), cookie["httponly"], cookie["samesite"])
print(client.session["_auth_user_id"] == str(anna.pk))

print(client.get(f"/orders/{mine.pk}/").content.decode())
print("foreign order:", client.get(f"/orders/{other.pk}/").status_code)
print("refund:", client.get(f"/orders/{mine.pk}/refund/").status_code)

client.post("/logout/")
print("after logout:", client.get(f"/orders/{mine.pk}/").status_code)
```

```bash
python web.py
```

```text
302 /accounts/login/?next=/orders/1/
401
200 32 True Lax
True
order 1: 450
foreign order: 404
refund: 403
after logout: 302
```

## When to use it and when not

| Task | Tool |
|---|---|
| A Django site | the built-in authentication and sessions |
| Login through an external provider | OpenID Connect on top of it (a third-party library) |
| An API for mobile clients | tokens (for example, with Django REST framework) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | users, passwords, login, sessions, `login_required` |
| [2. Advanced](advanced.en.md) | permissions and groups, object access, a custom user model |
| [3. Expert](expert.en.md) | backends, the permission cache, session security, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 06-auth-and-permissions level 5` |
| 6. Tests | not created yet — `/learn django 06-auth-and-permissions level 6` |

## Related materials

- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md)
- [07 · Django REST framework (Django)](../07-rest-framework/overview.en.md)
- [10 · Security (Django)](../10-security/overview.en.md)
- [08 · Authentication and authorization (FastAPI)](../../../fastapi/modules/08-security/overview.en.md)
